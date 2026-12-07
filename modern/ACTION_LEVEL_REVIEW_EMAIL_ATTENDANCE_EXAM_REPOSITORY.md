# Focused Review — Email, Attendance, Exam Marks and Repository Boundaries

**Date:** 2026-10-25  
**Review type:** Static source inspection only; no runtime behavior or exploitability inferred.

## 1. Generic repository boundary

Source: `SeekerGateway.Repository/Repository/BaseRepository.cs` and `IBaseRepository.cs`.

- Constructor creates a new `SIContext` and obtains a generic DbSet.
- `GetAll()` returns `_dbset.AsEnumerable()`; it does not add pagination or tenant scoping.
- `GetAllCustom()` and `GetAllIncluding(...)` expose unrestricted queryables. Callers must apply tenant, ownership, and pagination predicates.
- `GetById(object id)` delegates to `Find(id)`; it does not check tenant or resource ownership.
- `Edit(T entity)` marks the whole entity Modified, so direct binding of request entities can update fields beyond those intended by a particular screen.
- `ExecuteSqlQuery(string sql)` constructs a `SqlCommand` from a raw SQL string and calls `ExecuteScalar()`. The method itself offers no parameter API or SQL allowlist. All call sites must be located and classified before concluding whether user-controlled values can reach it. Connection cleanup is not protected by `using`/finally if execution throws.
- This base repository is SQL Server-specific (`System.Data.SqlClient`), so it cannot be treated as a provider-neutral abstraction for MySQL/PostgreSQL.

**Modernization decision:** remove generic raw SQL entry points from ordinary repositories; use EF parameterized LINQ/commands or narrowly named parameterized operations. Keep tenant scope and actor/resource authorization in explicit application services and enforce it at data access boundaries too. Use request DTOs and explicit property mapping, bounded pagination, and deterministic disposal/DI-managed context lifetime.

## 2. Email message and recipients

Source: `SeekerGateway/Controllers/Email/EmailMessageController.cs` and `EmailMemberController.cs`.

- `EmailMessage.GetGrid()` loads the full message table via `ToArray()` before projecting message subject, full `MailText`, sender, send date, student-target flag and approval fields. This creates a bulk disclosure/performance risk if the action is reachable by an overly broad actor; actual route-level access is not runtime-tested here.
- `EmailMessage.Create/Edit/MultiViewIndex` accept the full ORM entity; edit paths mark the whole entity Modified. The actions use `ValidateInput(false)` for message content, which requires a deliberate rich-text sanitization and safe-rendering strategy in a rebuild.
- Several email write actions return exception messages to the client. Modern APIs should return stable error codes and correlation IDs, with details restricted to server logs.
- `EmailMember.GetGrid()` loads all recipient rows and returns message subject, recipient user ID, read state and update date. It does not visibly constrain rows to the signed-in recipient in the inspected action body. Effective inherited checks and deployment reachability remain open, so this is not proof of unauthenticated access.
- The message controller's child grids filter by `EmailMessageId`, but a parent ID filter alone is not authorization. Parent message visibility, recipient relationship, tenant, and approval state must be checked on every child action.
- The source shows approval-related fields but does not establish a complete delivery pipeline, provider integration, recipient consent, retries, idempotency, bounce handling or delivery audit.

**Modernization decision:** model a message as tenant-owned content plus explicit audience/recipient records and states (draft, pending approval, approved, scheduled, sending, sent/failed/cancelled). Separate broad message metadata from privileged body access. Every message/recipient/attachment read or write must verify tenant and relationship. Add a provider abstraction, idempotent dispatch/outbox, retry policy, delivery events and audit trail only when those workflows are implemented.

## 3. Student attendance

Source: `SeekerGateway/Controllers/Attendance/StudentAttendanceController.cs`.

- `GetGrid()` materializes all attendance records before projection and returns student name, present flag and audit fields.
- Create/edit bind the full `StudentAttendance` entity; edit marks the whole entity Modified.
- The inspected action bodies do not visibly establish tenant/class/section/session ownership or a uniqueness rule for one attendance entry per student and attendance event/date. This is a static observation only; inherited authorization or database constraints may exist elsewhere.
- A single boolean `IsPresent` cannot distinguish absent, late, excused, remote, or corrected states without extra rules.

**Modernization decision:** define attendance session/date, roster eligibility, status enum, unique business key, correction reason and audit history. Verify student/class/section/session all belong to the same tenant; enforce staff assignment and role policy. Use transactional bulk attendance and test duplicates/concurrent submissions.

## 4. Exam marks

Source: `SeekerGateway/Controllers/Exam/ExamMarkController.cs`.

- `GetGrid()` materializes all marks and projects student name, exam term, class, subject, section, marks/marks obtained, grade, remarks and audit fields.
- Create/edit bind the ORM entity directly; edit marks the whole entity Modified. Related IDs are selected for UI forms, but UI dropdowns are not server-side proof that submitted IDs are valid or tenant-consistent.
- The inspected action bodies do not visibly enforce a coherent student/class/section/subject/exam-term relationship or validate that obtained marks are within allowed bounds.
- Delete removes a mark directly in the inspected controller; a modern grade workflow should define who can correct/publish marks and preserve an audit of changes.

**Modernization decision:** validate exam eligibility and all linked records in one tenant and academic session; validate maximum/obtained marks, grading scale and publication state server-side. Apply a unique key for the intended mark record, concurrency protection, approval/correction history and tests for invalid cross-tenant IDs and duplicate submissions.

## 5. Cross-cutting controls required for all four areas

1. Trusted tenant context resolved from authenticated server-side identity, never trusted from a submitted tenant ID.
2. Default-deny action policy plus record/relationship checks; menu visibility is not API authorization.
3. Narrow request/response DTOs; never serialize ORM entities wholesale.
4. Server-side validation of foreign keys, status transitions and business invariants.
5. Bounded pagination and filtering before materialization.
6. No exception details in client responses; correlate logs without leaking message bodies or student information.
7. Audit records for changes to attendance, grades, recipient membership and message approval.
8. Negative tests for cross-tenant identifiers, unauthorized recipient/body reads, over-posting, invalid mark ranges, duplicate attendance/marks, and disabled module access.

## Evidence and limitations

The observations above come from static source bodies. No build, test, HTTP request, database operation, migration, or runtime authorization verification was performed. Inherited authorization, database constraints, and other call sites may change runtime outcomes and must be inspected before final conclusions.
