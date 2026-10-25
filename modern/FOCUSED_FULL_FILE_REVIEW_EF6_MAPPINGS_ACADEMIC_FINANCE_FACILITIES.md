# Full-File Review — Remaining EF6 Mappings (Academic, Communication, Finance, Facilities and Masters)

**Date:** 2026-10-25  
**Scope:** Complete-file static review of the remaining 41 mapping files. Together with the prior 20-file mapping batch, all 61 files under `SeekerGateway.DataAccess/Maping/` have now received a focused full-file review. This is not runtime/schema closure.

## Files included in this batch

- Academic/teaching: AppSetting, Assignment, CertificateType, ClassRoutine, Classes, ExamAttendance, ExamGrade, ExamSuggestion, ExamTerm, FeesHead, MDay, Section, SessionYear, Subject, SubjectType, Syllabus.
- Communications/content: EmailMember, EmailMessage, Event, Holiday, News, Notice.
- Finance: Expense, Income, Language, LedgerHead, PaymentMethod, SalaryGrade, SalaryType.
- Facilities/library/transport: HostelType, Hostel, HostelRoom, LibraryBook, LibraryMember, TransportRoute, TransportVehicle.
- Masters/navigation: Designation, Gender, GuardianRelation, ExamGrade, Language, MDay, Menu, PaymentMethod, SalaryGrade, SalaryType, SubjectType.
- The exact full file set is represented by these branch-local paths; review observations below are based on the mapping constructors, not assumptions about controller behavior.

## Findings

### 1. Academic records are tied to classes, subjects and sessions, but cross-entity validity is not encoded by FK mapping alone

- `AssignmentMap` requires Class, Subject and RunningYear; `SyllabusMap` has the same general relationships. `ClassRoutineMap` links class, section, subject, teacher, day and room. `SubjectMap` links subject type, class and teacher; pass/full marks are mapped as strings with a maximum length of 50.
- `ExamTermMap` links a running year; `ExamAttendanceMap` links student, exam term and subject; `ExamSuggestionMap` links exam term, class and subject; `ExamGradeMap` defines a grade name; `ExamScheduleMap` was reviewed in the previous batch.
- The mappings do not by themselves prove that a section belongs to the chosen class, that a teacher is assigned to that subject/class, that a student is enrolled in the selected session, that exam dates/rooms do not conflict, or that marks are numeric and within configured bounds.
- Rebuild requirements: typed numeric grading configuration, explicit grading scale/effective session, enrollment-aware validation, exam lifecycle states, publication/correction permissions, uniqueness constraints, and transactionally safe schedule/promotion operations.

### 2. Cascade-delete risk also exists in the academic tree

Observed cascade paths include Class -> Assignment, Class -> ClassRoutine, Class -> Section, Class -> Subject, Class -> Syllabus; ExamTerm -> ExamAttendance, ExamSuggestion and ExamTerm-linked child mappings reviewed in the previous batch. These may be convenient for disposable masters but can erase historical records if used on live academic entities. Define retention/archive behavior before reproducing cascade semantics. Historical assignments, results, attendance and published exam data should not disappear merely because a master record is deleted.

### 3. Tenant ownership is not explicit in this mapping set

The 41 mapping constructors reviewed here do not add a universal tenant/school/organization key. `AppSettingMap` includes school branding/configuration fields and links Language and RunningYear, but no tenant identifier is visible in this mapping. This finding is limited to these mappings and does not prove no legacy scoping exists elsewhere. In the rebuild, every tenant-owned resource and relation needs a defined tenant boundary; shared global catalogs (e.g., language, gender, payment method templates) must be explicitly classified as global vs tenant-owned.

### 4. School configuration and platform configuration must be separate

`AppSettingMap` holds school name, address, phone, currency, language, logo, running year, social links and footer. The shared layout separately renders school name/footer as raw HTML in the reviewed view. Treat school configuration as tenant-owned content, encode it on output, and do not let tenant settings affect platform configuration or secrets. A selected running year should be validated as belonging to the same tenant and active configuration.

### 5. Finance maps do not establish accounting correctness

- `IncomeMap` links ledger head, payment method and running year.
- `ExpenseMap` links ledger head and payment method.
- `LedgerHeadMap` supports an optional parent ledger head.
- `FeesHeadMap` stores a name/note; the previously reviewed `InvoiceMap` stores fee head and payment status as strings.
- `SalaryGradeMap`, `SalaryTypeMap` and `PaymentMethodMap` are masters.

These mappings do not prove balanced journal postings, account-type restrictions, valid parent-tree constraints, closed-period controls, currency precision, approval, idempotency, reversal, reconciliation, receipt numbering or immutable pricing snapshots. Modern finance needs explicit decimal precision/currency, typed states, append-only transaction history, audited corrections and transactionally consistent postings. School fee collection and Junction's own SaaS subscription billing remain separate.

### 6. Communications, notices and public-facing content need publication and recipient rules

- `EmailMessageMap` stores subject and unbounded `MailText`; `EmailMemberMap` links recipients to messages.
- `NoticeMap` and `EventMap` target a role, not a tenant-scoped audience structure in these mappings.
- `NewsMap` stores title, image and text; `HolidayMap` stores title/note.
- The mapping layer does not define draft/scheduled/published states, delivery attempts, provider message IDs, retry/idempotency, recipient-level authorization, delivery receipts, retention, or audience scoping.
- Modern notifications should separate authored content from delivery jobs and delivery attempts. Enforce tenant + audience scope at query time; render user-supplied content safely; avoid broad grids returning message bodies and recipient metadata.

### 7. Library, hostel and transport need operational invariants

- `LibraryBookMap` stores price as a string and title/BookId/ISBN/edition/author/language/location/cover fields; it does not distinguish catalog title from individual physical copies. `LibraryMemberMap` allows optional User and Student relationships; `LibraryIssueAndReturnMap` was reviewed in the previous batch.
- `HostelMap`, `HostelRoomMap`, `HostelTypeMap` establish master relationships; `HostelMemberMap` in the prior batch allows optional User and Student links. Capacity, occupancy, bed assignment, date overlap, fees and exactly-one-principal rules are not expressed in these mapping constructors.
- `TransportRouteMap` includes a free-form `AssignVehicle` string, while `TransportVehicleMap` stores vehicle/driver/license/contact fields as strings. The route-to-vehicle assignment is not expressed as a typed FK in this map; validate vehicle existence, tenant, capacity, driver qualification/license expiry and route overlap in the new model.
- `VisitorMap` stores personal contact, origin, person to meet and visit reason; restrict access and define retention because it is personal data.

### 8. Navigation hierarchy and master data are not authorization

`MenuMap` has optional self-referencing parent and fields for MenuText, MenuURL and MenuIcon. Parent-child integrity, allowed route IDs and XSS-safe rendering are not established by the mapping. `Role`/permission behavior was reviewed separately. UI menus must not be the only enforcement layer. For global catalogs such as gender/language/day/type, decide whether they are platform-shared or tenant-customizable, and enforce uniqueness within the intended scope.

### 9. Schema-level uniqueness and numeric typing need explicit confirmation

The mapping constructors generally define primary keys, lengths and relationships but show few explicit unique constraints in the reviewed files. This is not proof that SQL scripts/migrations lack indexes. Reconcile each intended invariant against SQL migration and actual disposable database catalog. Particularly review uniqueness for tenant/session class/section names, subject codes, schedule slots, library copy IDs, vehicle registration, role/menu permission combinations, payment/receipt references, and ledger hierarchy. Do not keep monetary, marks, quantities, dates or state values as free-form strings where the domain needs typed values.

## Required follow-up

1. Complete cross-file reconciliation for all 61 mappings against the SQL script and EF migration, then verify against a disposable database catalog.
2. Inventory actual controller/action call sites for the academic, finance, communication and facility relationships; mapping-only findings do not prove an endpoint is exploitable.
3. Define tenant/global ownership and scoped uniqueness for every entity.
4. Design archival/deletion rules before generating modern migrations.
5. Add server-side domain validators, database constraints and integration tests for academic consistency, financial idempotency/reversal, schedules, occupancy and file/message authorization.
6. Keep platform Super Admin module entitlements separate from tenant roles; optional modules must be denied server-side when disabled.

## Verification status

All 61 EF6 mapping files have received focused full-file static inspection across two reports. This does not close all model classes, SQL schema semantics, controller behavior, runtime authorization, builds, migrations or tests. No database operations, builds, HTTP requests, merge or deployment were performed as part of this review.
