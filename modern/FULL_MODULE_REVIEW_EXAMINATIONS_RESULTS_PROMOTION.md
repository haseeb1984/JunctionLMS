# Junction LMS — Complete Module Review: Examinations, Results & Promotion

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Complete-file static review of seven controllers in one module.

## Files reviewed in full
- `SeekerGateway/Controllers/Exam/CertificateTypeController.cs`
- `SeekerGateway/Controllers/Exam/ExamAttendanceController.cs`
- `SeekerGateway/Controllers/Exam/ExamMarkController.cs`
- `SeekerGateway/Controllers/Exam/ExamScheduleController.cs`
- `SeekerGateway/Controllers/Exam/ExamSuggestionController.cs`
- `SeekerGateway/Controllers/Exam/ExamTermController.cs`
- `SeekerGateway/Controllers/Exam/PromotionController.cs`

These controllers generally inherit BaseController, create SIContext directly, bind EF entities directly, use `EntityState.Modified` for edits, materialize grids using `ToArray()`, physically delete rows, use anti-forgery on many POST actions, frequently disable request validation, and return exception messages as response content.

## Module findings

### Exam terms and schedules
- ExamTerm provides child grids for schedules, suggestions, attendance and marks, filtered by a supplied ExamTerm ID. The parent term is not visibly checked against trusted tenant context in those child actions.
- ExamSchedule grid includes class, subject, exam date, start/end time, room and note. CRUD actions do not visibly validate start < end, room/teacher/class/section conflicts, subject-class alignment, term/session alignment or duplicate schedule slots.
- ExamTerm deletion physically removes the term. Mapping review indicates required child FKs with cascade delete for several exam records; intended preservation/archival policy must be explicit before modernizing. Actual deployed DB constraints still require catalog verification.
- Define exam lifecycle: draft, scheduled, published, in-progress, locked, finalized and archived; prohibit unsafe schedule/result mutation after publication or finalization without audited override.

### Exam marks and grades
- ExamMark records connect student, term, class, subject, section and grade; the mapping requires these relationships, but controller-level validation does not establish they all belong to the same tenant, session, class roster and exam.
- Submitted mark fields include total/full mark and obtained mark, grade and remark. Controller CRUD does not visibly enforce non-negative values, obtained <= maximum, grading thresholds, decimal precision, eligibility or consistent recalculation.
- A direct edit can overwrite the full entity; no visible version/concurrency check, approval, change reason, before/after history or finalization lock.
- Grade/maximum marks should be policy-versioned or snapshotted so historical results remain reproducible after grading policy changes.

### Exam attendance
- Grid materializes all exam attendance rows and exposes student, term, subject and IsPresent.
- Create accepts submitted StudentId, ExamTermId and SubjectId; controller does not visibly verify student eligibility or consistency among term, subject and class.
- Edit marks the whole entity Modified; delete physically removes the row. No visible duplicate-prevention key, correction audit or status model beyond Boolean IsPresent.

### Exam suggestions
- Suggestion grid includes title, term, class, subject, suggestion text and note.
- Direct entity binding and broad listing apply; tenant/resource scope, audience visibility, publish lifecycle and edit history are not established by the controller.
- If suggestions contain exam-sensitive information, role and student audience policies must be explicit and enforced on every read.

### Promotion
- Promotion binds Student, current/promoted sessions, current/promoted classes, destination section, ExamMark and next roll number.
- Create/Edit do not visibly validate that the student belongs to the source class/session, the exam mark belongs to the same student/term, the destination section belongs to the target class, or the sessions are valid consecutive/approved sessions.
- No visible transaction coordinates promotion with student class/session/section changes. A Promotion row alone does not prove the student's actual enrollment was updated.
- No visible unique destination roll-number check, duplicate promotion prevention, bulk atomic operation, eligibility policy, approval, rollback or audit workflow.
- Promotion GetGrid materializes all promotions. Cross-tenant and relationship checks are not visible in the action body.

### Certificate type
- CertificateType grid includes certificate name, school name, certificate text, footer text and background.
- Create/Edit/MultiViewIndex accept rich/free text with `ValidateInput(false)`; safe rendering of certificate text and footer content must be reviewed in the views.
- Background upload uses the legacy uploader into `~/Uploads`; if no file is uploaded, a client-controlled `HideImage1` value is used. Do not trust submitted paths or filenames.
- Certificate type is a template/configuration record, not proof of a secure issuance process. Modern issuance needs recipient authorization, immutable issue number, issued-at snapshot, issuer audit, revocation/reissue rules and private artifact access.

## Cross-cutting risks
1. **Tenant/resource scope:** full-table grids and `Find(id)` paths do not visibly establish tenant ownership in action bodies.
2. **Over-posting:** whole EF entity binding and `EntityState.Modified` expose relationship, status and audit fields to tampering unless separately restricted.
3. **Unbounded queries:** `ToArray()` before projection creates memory/performance risks and makes tenant/data minimization less reliable.
4. **Direct deletes:** marks, attendance, terms and promotion history need controlled correction/archive semantics rather than casual physical deletion.
5. **Raw errors:** exception text can reveal internals; use structured logs and generic responses with correlation IDs.
6. **Validation relaxation:** `ValidateInput(false)` requires a specific reason and safe rich-text handling; ordinary numeric/date/remark fields should not need it.
7. **Business consistency:** FK validity alone does not prove student, class, section, subject, session, exam term and grade form a consistent academic record.

## Modern target design
- Tenant-scoped exam term and roster eligibility checks on every operation.
- Exam lifecycle with publish/lock/finalize transitions, explicit permissions and audited override.
- Schedule conflict service with transaction/concurrency control.
- Server-side mark calculations and grade assignment using versioned grading rules; validate ranges and preserve historical snapshots.
- Unique keys for exam attendance and student/term/subject mark records as appropriate.
- Audited corrections with reason and old/new values; prevent silent post-finalization edits.
- Promotion as a domain transaction: eligibility, destination validation, roll uniqueness, student enrollment update, history record and audit committed atomically.
- Certificate template separation from issued certificate records and private generated artifacts.
- DTO allowlists, server-side paging, trusted tenant context and purpose-specific response shapes.
- Whole-module tests for cross-tenant access, invalid mark ranges, subject/term mismatch, duplicate attendance, schedule collisions, finalized-result tampering, promotion consistency/roll collision, unsafe certificate HTML and upload spoofing.

## Verification limits
Static source review only. No build, tests, HTTP requests, database operations, schema catalog query or runtime authorization tests were performed. Related views, service/helper code, and actual DB constraints remain to be checked. Overall weighted audit estimate remains **44%** until the progress rubric is recalculated from a full evidence ledger; this report itself is not runtime verification.
