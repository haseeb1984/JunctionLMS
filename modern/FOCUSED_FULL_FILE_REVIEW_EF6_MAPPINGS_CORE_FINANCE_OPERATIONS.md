# Focused Full-File Review — EF6 Entity Mappings (Core, Finance, Attendance and Operations)

**Date:** 2026-10-25  
**Scope:** Full-file static review of 20 mapping files in `SeekerGateway.DataAccess/Maping/`. This is a focused batch, not a claim that all 61 mappings are closed. No database catalog or migration execution was performed.

## Files reviewed

- Identity and people: `UserMap.cs`, `StudentMap.cs`, `GuardianMap.cs`, `RoleMap.cs`, `RoleUserMap.cs`, `MenuPermissionMap.cs`
- Finance and files: `InvoiceMap.cs`, `SalaryPaymentMap.cs`, `MyDocumentMap.cs`, `EmailAttachmentMap.cs`, `SettingMap.cs`
- Attendance and exams: `StudentAttendanceMap.cs`, `UserAttendanceMap.cs`, `ExamMarkMap.cs`, `ExamScheduleMap.cs`, `PromotionMap.cs`
- Operational relationships: `LibraryIssueAndReturnMap.cs`, `TransportMemberMap.cs`, `HostelMemberMap.cs`, `NotificationMap.cs`

## Findings and design implications

### A. Credentials are embedded in business profiles
`UserMap`, `StudentMap` and `GuardianMap` all map a `Password` field with maximum length 100. Combined with the inspected controllers that compare/store submitted passwords and return password fields in grids, this is a strong reason to separate authentication from profiles in the rebuild. Use one identity/credential store with a modern password hasher; student, staff and guardian profile records link to identity records. Never serialize credentials.

### B. Role relationship model is ambiguous
`UserMap` requires a direct `RoleId`, while `RoleUserMap` also maps a required many-to-one User/Role assignment table. This establishes two role representation mechanisms in the schema. The canonical relationship, role cardinality and migration semantics must be resolved before designing authorization. Do not copy both structures blindly into the new domain model.

### C. No tenant key is visible in this batch
None of the 20 reviewed mapping files defines an explicit tenant/school/organization foreign key in its own mapping. This does not prove the entire legacy system has no indirect school scoping; however, the mappings themselves do not provide a visible universal tenant boundary. Modern tenant identity and tenant-scoped query/foreign-key rules must be explicit and tested.

### D. Delete cascades can destroy business history
Observed cascade-delete relationships include:
- RoleUser -> Role and User.
- MenuPermission -> Role.
- StudentAttendance -> Student; UserAttendance -> User.
- ExamMark/ExamSchedule -> ExamTerm.
- SalaryPayment -> SalaryGrade (cascade), while linked payment method and ledger expense are non-cascade.
- EmailAttachment -> EmailMessage.
- TransportMember -> TransportRoute.
- HostelMember -> HostelRoom.

The intended deletion semantics need deliberate review. Historical attendance, exam, payroll, messaging and financial records normally require restricted deletion, archival/soft deletion, or immutable ledger/history semantics rather than accidental cascading loss. Do not change all cascades uniformly; define per-entity retention and referential rules.

### E. Important uniqueness and domain constraints are not expressed in these mappings
No explicit unique index/constraint appears in these 20 mapping constructors for common business keys such as student registration/roll number, attendance natural keys, identity email/user name, or role assignment pair. Constraints may exist in SQL/migrations or validation elsewhere; this batch does not establish their absence from the whole database. The rebuild must define and test database-enforced uniqueness where required, including tenant/session scope.

### F. Optional dual ownership needs invariant validation
`MyDocumentMap` allows optional User and optional Student links; `TransportMemberMap` and `HostelMemberMap` likewise allow both links to be optional. The mapping does not enforce exactly one target, or prove that the chosen target belongs to the current tenant. Define whether a record must target exactly one principal, how staff/student records are scoped, and how access is authorized at download/read time.

### G. Exam, attendance and promotion relations need cross-entity validation
- Student attendance maps to Student, but the mapping does not encode uniqueness by student/date/session or attendance status rules.
- Staff attendance maps to User without an evident natural-key uniqueness rule in this mapping.
- ExamMark requires student, term, class, subject, section and grade relationships, but mapping alone does not ensure the selected student is actually in the selected class/section/session, or that marks are in range and publication/correction is authorized.
- Promotion ties a student to source/destination sessions and classes, destination section, next roll number and an exam mark. The mapping does not prove transactional batch promotion, source/destination consistency, roll-number uniqueness or eligibility.
- ExamSchedule maps term/class/subject/room, but schedule time conflicts and room/teacher collisions are business rules, not expressed here.

### H. Finance data requires stronger invariants than foreign keys
`InvoiceMap` links an invoice to a student and optionally a payment method, while `PaymentStatus` and `FeesHead` are text fields. `SalaryPaymentMap` links a salary grade, payment method and expense ledger head. These mappings do not establish payment transaction identity, idempotency, immutable line-item/pricing snapshots, balanced ledger postings, reversals, reconciliation, approval boundaries or tenant ownership. The new finance domain must model those explicitly. School fee collection and Junction SaaS subscriptions remain separate domains.

### I. Files and notifications must not be treated as authorization
- `MyDocumentMap` stores file name/extension and optional principal relationships; metadata alone cannot make a file private. Use opaque storage keys, private storage, content validation, malware scanning where supported, quotas, and authorized download endpoints.
- `EmailAttachmentMap` stores a `FileUrl` string. Do not expose arbitrary paths/URLs or trust a stored path as proof of ownership.
- `NotificationMap` stores table name, record ID-like details and process URL. A stored URL/resource reference is not an authorization decision; use typed resource references and re-check access when opened.
- `SettingMap` stores key/value/group strings. Generic settings must not become a secret store; platform configuration and tenant settings require separate scopes and access policies.

## Modern rebuild requirements from this batch

1. Centralize credentials in a framework-supported identity subsystem; remove profile password fields.
2. Choose one canonical role assignment model and document platform-vs-tenant roles.
3. Make tenant ownership explicit in tenant-owned records and relationships; enforce it in queries, foreign keys, background jobs, exports and file access.
4. Add database constraints for genuine uniqueness/invariants, with tenant/session scope where relevant.
5. Define delete/archive/retention rules before schema generation; preserve finance, attendance, exam and payroll history.
6. Use transactions and idempotency for attendance imports, exam publication/corrections, promotion batches and finance posting.
7. Use private object storage and authorized resource downloads; never treat URL/path metadata as authorization.
8. Separate platform settings, tenant settings, credentials and secret material.
9. Validate mapping decisions against the SQL script and migration, then against an actual disposable database catalog.

## Verification status

Static full-file inspection only. The schema reconciliation report previously recorded parsed SQL/EF alignment, but this batch did not rerun that comparison, build the legacy project, execute EF migrations, query a database, or run authorization tests. Findings about missing constraints refer only to what is visible in these mapping constructors and must not be misrepresented as proof that no equivalent SQL constraint exists.
