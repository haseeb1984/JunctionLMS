# Action-Level Review — Academic Structure (Classes, Sections, Subjects, Class Routine)

**Branch:** `work/phase-1-discovery`  
**Review date:** 2026-10-25  
**Method:** Public action signatures and full source files inspected; selected action bodies/patterns traced statically. No build, runtime or DB tests.  
**Files and source blobs:**
- `SeekerGateway/Controllers/Class/ClassRoutineController.cs` — `a9feceed1048328d071a2567ced6fd4f4b000024`
- `SeekerGateway/Controllers/Class/ClassesController.cs` — `510f427e420761e95d5f6e99e728062a38749c5b`
- `SeekerGateway/Controllers/Class/SectionController.cs` — `8a4a86ed59f8adef070d4a41beec647ca036b3d8`
- `SeekerGateway/Controllers/Class/SubjectController.cs` — `e7882a2a53caeb4571419a4a81d5cdce08f74977`

## 1. Scope and counts

| Controller | Public action signatures found | Grid/list helpers | Tenant key text found in controller |
|---|---:|---:|---|
| ClassRoutineController | 11 | 1 | No |
| ClassesController | 21 | 12 | No |
| SectionController | 15 | 5 | No |
| SubjectController | 18 | 8 | No |
| **Total** | **65** | **26** | **No conventional TenantId/SchoolId/OrganizationId/CustomerId term found in these files** |

Counts come from public method-signature scan and are an inventory aid; overloaded Create/Edit/MultiViewIndex methods count separately. “No tenant key text” means no conventional key token found in these action files; it does not prove no external scoping layer exists.

## 2. Common CRUD pattern and risks

All four controllers inherit legacy `BaseController`. They use a per-controller `SIContext`, standard MVC Index/GetGrid/Details/Create/Edit/Delete/MultiViewIndex actions, and return `Json(..., JsonRequestBehavior.AllowGet)` for grid helpers. Typical patterns:
- `GetGrid` materializes a full DbSet with `ToArray()`, then projects values.
- POST create binds the ORM entity directly, checks `ModelState.IsValid`, inserts and saves.
- POST edit and MultiViewIndex set `db.Entry(entity).State = EntityState.Modified` rather than loading the existing record and applying an allowlisted update.
- POST methods include `[ValidateAntiForgeryToken]` and several also use `[ValidateInput(false)]`.
- Exceptions are caught and `ex.Message` concatenated into the response.
- No visible tenant predicate in the action bodies. Inherited permission checks, route reachability and external filters still require separate tracing.

These patterns are confirmed source observations, not proof of a reachable exploit. The new application must not copy the broad binding/error/list patterns.

## 3. Controller-specific findings

### ClassRoutineController

- Grid returns class, section, subject, teacher, day, start/end time, room and audit fields for all routine records loaded.
- Create/edit dropdowns query classes, sections, subjects, users/teachers and days independently. No explicit validation in the reviewed action establishes that selected class, section, subject and teacher belong together and to the same tenant.
- No visible collision detection for teacher, room, class/section, overlapping time ranges or duplicate day/time slots.
- Modern requirements: tenant-scoped reference lists, valid class-section relationship, qualified teacher/subject assignment, timezone/period semantics, collision constraints checked transactionally, and audited changes.

### ClassesController

- Class grid includes monthly tuition fee, admission fee, exam fee, certificate fee and assigned teacher. These class fee fields must not be treated as a student invoice or ledger balance.
- Teacher dropdown uses a magic predicate `RoleId == 3`; the meaning of role ID 3 is implicit and brittle.
- This controller exposes numerous related grid endpoints: sections, subjects, syllabus, class routines, students, assignments, exam schedules, exam suggestions, exam marks and promotions. These are not just a CRUD controller; each nested query must independently authorize access and scope to tenant and parent resource.
- The `StudentGetGrid` helper starts from students filtered by class ID and projects student-related information including names, guardian, phone, date of birth and address fields in the source. This is sensitive personal data and must not be returned to every caller who can access a class grid.
- The helper methods often call `ToArray()` before projection, and multiple class/section/subject helpers retrieve child data by integer ID. Ensure the parent ID itself is authorized and tenant-scoped before returning children.
- Modern requirements: policy-based teacher eligibility instead of magic role IDs; separate fee schedule from invoices; purpose-specific student DTOs; page and filter child grids; authorize every related domain independently.

### SectionController

- Section grid includes class name, section name, assigned teacher and note.
- Related helpers include class routines, students, exam marks and promotions. Student helper includes personal data in the source projection; this needs explicit permission and minimum-data output.
- Create/edit dropdowns query classes and users. No action-level evidence enforces that a selected teacher is authorized for the class/tenant or that the section belongs to the selected class.
- Modern requirements: unique section identity within class and academic session (owner to confirm session semantics), teacher assignment constraints, cross-tenant relationship rejection, protected student details and safe bulk/child list behavior.

### SubjectController

- Subject grid includes name/code, author, subject type, class, teacher, pass/full marks, notes and audit fields.
- Create/edit dropdowns load subject types, classes and users; action bodies do not establish that all selected references belong to the same tenant or that teacher assignment is valid.
- Related grids expose syllabus, class routines, assignments, exam schedules, exam suggestions, exam attendance and exam marks.
- Pass/full mark constraints, grading scale, subject-code uniqueness and relationship to academic session are not enforced visibly in these controller action bodies.
- Modern requirements: validate positive marks and `passMark <= fullMark`, uniqueness within the agreed tenant/session scope, reference integrity, teacher eligibility and independent policy checks for related academic resources.

## 4. Cross-cutting security and correctness findings

1. **Cross-resource authorization:** primary-key `Find(id)` and child filters by `ClassId`, `SectionId` or `SubjectId` do not themselves prove tenant/resource ownership.
2. **Over-posting:** direct entity binding can accept fields beyond those intended for the form. Use request DTOs with allowlisted properties and derive tenant/audit fields on the server.
3. **Unpaged grids:** bulk `ToArray()` creates scalability and data-minimization issues; use database-side filtering, sorting and bounded pagination.
4. **Sensitive student details:** student/guardian/contact/address fields should be returned only to actors with an explicit need, not generic grid access.
5. **Magic role ID:** replace `RoleId == 3` with named role/policy or teacher eligibility rule; migrate seed/reference assumptions deliberately.
6. **Fail-closed requirement:** BaseController authorization/menu exceptions and cache behavior must be traced separately. A failed permission lookup must deny.
7. **Exception leakage:** return safe status/problem responses; log details server-side with correlation ID.
8. **Validation and relationships:** validate every foreign key in the same tenant and ensure section/class/subject/teacher associations are consistent.
9. **No demonstrated audit semantics:** grid audit columns exist, but this review did not establish that actors/timestamps are server-derived or immutable.
10. **Module boundary:** class/section/subject/routine and related academic helpers must be blocked server-side when the corresponding tenant module entitlement is disabled; hiding a menu is insufficient.

## 5. Modern workflow-level test requirements

- Tenant A cannot enumerate or access Tenant B classes, sections, subjects, routines, students or nested related grids.
- A valid class ID from another tenant cannot be supplied to any child grid.
- A teacher/subject/section combination that crosses tenant or academic scope is rejected.
- Teacher role/policy is checked without hard-coded numeric role assumptions.
- Duplicate/overlapping timetable entries are rejected under concurrent requests.
- Pass mark cannot exceed full mark; invalid marks/schedule references are rejected server-side.
- Generic class/section grids do not expose guardian phone, student DOB/address or unrelated student data.
- Disabled academic module blocks direct APIs, exports, jobs and related child-grid routes.
- DTO over-posting cannot change tenant, audit, ownership or privileged fields.
- Paging bounds maximum result size and stable ordering; database failures return safe errors.

## 6. Closure status

All 65 signatures in this focused inventory were identified and source patterns recorded, but none is marked fully closed. Exact inherited authorization, view/form bindings, domain model constraints, external route behavior and runtime tests remain open. Do not count this as security certification or functional verification.
