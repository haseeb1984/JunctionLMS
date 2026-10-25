# Junction LMS — Complete Module Review: Academic Structure, Timetable & Learning Materials

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Review mode:** Complete-file static review of six related academic controllers as one module.

## Files reviewed in full

- `SeekerGateway/Controllers/Class/ClassesController.cs`
- `SeekerGateway/Controllers/Class/SectionController.cs`
- `SeekerGateway/Controllers/Class/SubjectController.cs`
- `SeekerGateway/Controllers/Class/ClassRoutineController.cs`
- `SeekerGateway/Controllers/Class/SyllabusController.cs`
- `SeekerGateway/Controllers/Class/AssignmentController.cs`

The module links class masters to sections, subjects, class routines, syllabus files, assignments, students, exam schedules/suggestions/marks and promotions. Common controller pattern: direct SIContext, full-table or class-filtered `ToArray()`, direct entity binding, whole-entity Modified updates, physical deletes, `ValidateInput(false)` on many writes and raw exception messages.

## Cross-cutting findings

### 1. Tenant and relationship integrity
- Main grids materialize full tables; class-related child grids filter by the submitted class ID but do not visibly prove the caller may access that class or that related records belong to the same tenant.
- Details/Edit/Delete use `Find(id)`; action-level tenant/resource checks are not visible.
- Foreign keys alone cannot prove the selected teacher, section, subject, session and class all belong to the same tenant or are mutually consistent.
- Modern queries must start from trusted tenant context, verify every referenced entity in that scope and apply server-side pagination before materialization.

### 2. Entity binding and destructive edits
- Create binds full ORM entities; Edit/MultiViewIndex frequently set `EntityState.Modified`.
- Client-supplied foreign keys can reassign a record to another class/teacher/section/session unless explicitly validated.
- Delete actions physically remove classes, sections, subjects, routines, syllabus and assignments; dependency and retention behavior needs explicit domain policy.
- Use command DTOs and load the existing tenant-scoped entity before applying a field allow-list.

### 3. Unbounded grids and data minimization
- `ClassesController` exposes a large set of child grids: sections, subjects, syllabus, routines, students, assignments, exam schedules, suggestions, marks and promotions.
- Its StudentGetGrid includes a broad student profile projection, including the legacy Password field; credential material must never be returned in modern APIs.
- Related grids call `ToArray()` before projection, limiting database-side filtering/projection and creating memory/performance risks.

## Controller-by-controller review

### ClassesController
- Class grid exposes class name/alias, teacher and fee fields (monthly tuition, admission, exam, certificate).
- Teacher selection filters by hard-coded `RoleId == 3`; magic numeric role IDs should be replaced with stable role/policy identifiers.
- Class child grids expose student personal data and academic records across many domains. These need separate permissions and purpose-specific DTOs, not one broad class permission.
- Class fee fields are master/default configuration; they do not establish student-specific fee assessment, invoices or a financial ledger.
- PromotionGetGrid and PromotionGetGrid1 perform effectively duplicate queries for promotions filtered by PromoteToClassId; consolidate and ensure one canonical behavior.
- No visible checks establish that selected teacher is active/eligible, that class/teacher is tenant-scoped, or that deletion is safe with linked records.

### SectionController
- Section is related to Class and Teacher. Mapping-level review notes the required Class relationship and cascade-delete configuration from Class to Section.
- Controller must verify class and teacher belong to the same tenant and that section names/codes are unique within the intended scope.
- Changing a section/class/teacher should not silently invalidate students, routines, marks or historical reports.
- Parent class deletion needs a deliberate policy, not accidental cascade loss of academic history.

### SubjectController
- Subject fields include subject name/code, author, type, class, teacher, pass/full marks and note.
- Validate subject code uniqueness within its intended scope, pass mark <= full mark, valid non-negative mark bounds, and teacher/class eligibility.
- The FK relationships do not prove the subject, teacher, class and any exam marks are aligned to the same tenant/session.
- Subject changes must preserve historical assessment interpretation and prevent deletion while referenced without a defined archive/migration policy.

### ClassRoutineController
- Routine data includes class, section, subject, teacher, day, start/end time and room.
- Validate start < end; prevent overlapping room, teacher, class/section and subject slots according to policy; define timezone and school-day boundaries.
- Ensure section belongs to selected class, subject is assigned to that class and teacher is authorized/qualified for the slot.
- No transactional conflict detection or concurrency-safe scheduling rule is established by CRUD controller actions.

### SyllabusController
- Syllabus links title, class, subject, running session/year, file and extra note.
- Upload uses the legacy file helper into `~/Uploads`; if no new upload is supplied, a client-provided `HideImage1` field supplies the stored filename/path.
- Validate class-subject-session consistency, effective dates/version, upload content/size/type and authorized downloads.
- Do not overwrite/delete an old syllabus version if historical assignment/exam use needs to remain auditable.

### AssignmentController
- Assignment records include title, class, subject, deadline, file, note and running session/year.
- File handling follows the same upload-or-client-hidden-filename pattern.
- Validate deadline/session boundaries, class-subject alignment, teacher authorization, publication status and audience.
- The controller manages assignment metadata/file only; it does not establish student submissions, late submission rules, resubmission, feedback, grading, plagiarism/scan workflow or a submission audit.
- Download must authorize the current student/staff against the assignment and tenant; a stored filename/URL alone is not authorization.

## Modern target design

1. Tenant-scoped academic structure with stable IDs and explicit session/term lifecycle.
2. Role/policy-based teacher eligibility rather than magic RoleId values.
3. DTO-based commands and projections; server-generated audit fields; explicit relationship validation.
4. Class/section/subject/session consistency checks at application and database levels.
5. Timetable conflict service with transaction/concurrency safeguards and explainable conflict errors.
6. Versioned syllabus/material records, private object storage, safe upload pipeline and authorized file delivery.
7. Assignment lifecycle: draft/published/closed, audience, deadline/timezone, submission records, late/resubmission policy, grading/feedback and audit.
8. Historical academic records must remain interpretable when a class/teacher/subject is renamed or archived.
9. Paged grids with tenant filter before projection; never include credential fields.
10. Whole-module tests for cross-tenant references, wrong-class subject/section, teacher reassignment, schedule conflicts, deadline boundaries, file spoofing, historical record retention, concurrency and duplicate submission handling.

## Verification limits

Static controller review only. No build, tests, HTTP requests, DB operations, file upload tests or runtime authorization checks were performed. Related views, helper implementation and actual schema/runtime constraints require separate verification. Overall weighted audit baseline remains **44% complete / 56% remaining**.
