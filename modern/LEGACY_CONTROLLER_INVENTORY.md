# Junction LMS — Legacy Controller Inventory

**Branch:** `work/phase-1-discovery`  
**Source baseline:** legacy MVC controller tree inspected 2026-10-25  
**Status:** directory inventory and selected source spot-audits only; not a completed action-level security review.

## Purpose and evidence rules

This file is a reproducible index of the 65 `Controller.cs` paths present under `SeekerGateway/Controllers` on the discovery branch. A controller filename proves only that source file exists. It does not prove the feature works, that every action is reachable, that authorization is correct, or that the module is complete. No application was built or run and no HTTP endpoint was exercised for this inventory.

`RouteConfig.cs` uses the conventional MVC pattern `{controller}/{action}/{id}`. Actual effective access depends on controller/action attributes, inherited `BaseController` behavior, filters, initialization, and any service-level checks. `FilterConfig.cs` registers an error handler but does not itself establish authorization.

## Controller directory inventory

### Accounting (6)

- [ ] `SeekerGateway/Controllers/Accounting/ExpenseController.cs`
- [ ] `SeekerGateway/Controllers/Accounting/FeesHeadController.cs`
- [ ] `SeekerGateway/Controllers/Accounting/IncomeController.cs`
- [ ] `SeekerGateway/Controllers/Accounting/InvoiceController.cs`
- [ ] `SeekerGateway/Controllers/Accounting/LedgerHeadController.cs`
- [ ] `SeekerGateway/Controllers/Accounting/SalaryPaymentController.cs`
### Announcement (4)

- [ ] `SeekerGateway/Controllers/Announcement/EventController.cs`
- [ ] `SeekerGateway/Controllers/Announcement/HolidayController.cs`
- [ ] `SeekerGateway/Controllers/Announcement/NewsController.cs`
- [ ] `SeekerGateway/Controllers/Announcement/NoticeController.cs`
### Attendance (2)

- [ ] `SeekerGateway/Controllers/Attendance/StudentAttendanceController.cs`
- [ ] `SeekerGateway/Controllers/Attendance/UserAttendanceController.cs`
### BaseIdentity (7)

- [ ] `SeekerGateway/Controllers/BaseIdentity/AccountController.cs`
- [ ] `SeekerGateway/Controllers/BaseIdentity/BaseController.cs`
- [ ] `SeekerGateway/Controllers/BaseIdentity/LayoutController.cs`
- [ ] `SeekerGateway/Controllers/BaseIdentity/MenuController.cs`
- [ ] `SeekerGateway/Controllers/BaseIdentity/MenuPermissionController.cs`
- [ ] `SeekerGateway/Controllers/BaseIdentity/RoleController.cs`
- [ ] `SeekerGateway/Controllers/BaseIdentity/RoleUserController.cs`
### Class (6)

- [ ] `SeekerGateway/Controllers/Class/AssignmentController.cs`
- [ ] `SeekerGateway/Controllers/Class/ClassRoutineController.cs`
- [ ] `SeekerGateway/Controllers/Class/ClassesController.cs`
- [ ] `SeekerGateway/Controllers/Class/SectionController.cs`
- [ ] `SeekerGateway/Controllers/Class/SubjectController.cs`
- [ ] `SeekerGateway/Controllers/Class/SyllabusController.cs`
### Dashboard (1)

- [ ] `SeekerGateway/Controllers/Dashboard/HomeController.cs`
### Email (3)

- [ ] `SeekerGateway/Controllers/Email/EmailAttachmentController.cs`
- [ ] `SeekerGateway/Controllers/Email/EmailMemberController.cs`
- [ ] `SeekerGateway/Controllers/Email/EmailMessageController.cs`
### Exam (7)

- [ ] `SeekerGateway/Controllers/Exam/CertificateTypeController.cs`
- [ ] `SeekerGateway/Controllers/Exam/ExamAttendanceController.cs`
- [ ] `SeekerGateway/Controllers/Exam/ExamMarkController.cs`
- [ ] `SeekerGateway/Controllers/Exam/ExamScheduleController.cs`
- [ ] `SeekerGateway/Controllers/Exam/ExamSuggestionController.cs`
- [ ] `SeekerGateway/Controllers/Exam/ExamTermController.cs`
- [ ] `SeekerGateway/Controllers/Exam/PromotionController.cs`
### FileManager (1)

- [ ] `SeekerGateway/Controllers/FileManager/MyDocumentController.cs`
### Hostel (4)

- [ ] `SeekerGateway/Controllers/Hostel/HostelController.cs`
- [ ] `SeekerGateway/Controllers/Hostel/HostelMemberController.cs`
- [ ] `SeekerGateway/Controllers/Hostel/HostelRoomController.cs`
- [ ] `SeekerGateway/Controllers/Hostel/HostelTypeController.cs`
### Library (3)

- [ ] `SeekerGateway/Controllers/Library/LibraryBookController.cs`
- [ ] `SeekerGateway/Controllers/Library/LibraryIssueAndReturnController.cs`
- [ ] `SeekerGateway/Controllers/Library/LibraryMemberController.cs`
### Masters (11)

- [ ] `SeekerGateway/Controllers/Masters/DesignationController.cs`
- [ ] `SeekerGateway/Controllers/Masters/ExamGradeController.cs`
- [ ] `SeekerGateway/Controllers/Masters/GenderController.cs`
- [ ] `SeekerGateway/Controllers/Masters/GuardianRelationController.cs`
- [ ] `SeekerGateway/Controllers/Masters/LanguageController.cs`
- [ ] `SeekerGateway/Controllers/Masters/MDayController.cs`
- [ ] `SeekerGateway/Controllers/Masters/PaymentMethodController.cs`
- [ ] `SeekerGateway/Controllers/Masters/SalaryGradeController.cs`
- [ ] `SeekerGateway/Controllers/Masters/SalaryTypeController.cs`
- [ ] `SeekerGateway/Controllers/Masters/SessionYearController.cs`
- [ ] `SeekerGateway/Controllers/Masters/SubjectTypeController.cs`
### Notification (1)

- [ ] `SeekerGateway/Controllers/Notification/NotificationController.cs`
### Setting (2)

- [ ] `SeekerGateway/Controllers/Setting/AppSettingController.cs`
- [ ] `SeekerGateway/Controllers/Setting/SettingController.cs`
### Transport (3)

- [ ] `SeekerGateway/Controllers/Transport/TransportMemberController.cs`
- [ ] `SeekerGateway/Controllers/Transport/TransportRouteController.cs`
- [ ] `SeekerGateway/Controllers/Transport/TransportVehicleController.cs`
### Users (4)

- [ ] `SeekerGateway/Controllers/Users/GuardianController.cs`
- [ ] `SeekerGateway/Controllers/Users/StudentController.cs`
- [ ] `SeekerGateway/Controllers/Users/UserController.cs`
- [ ] `SeekerGateway/Controllers/Users/VisitorController.cs`

## Spot-audit evidence already recorded

| Area | Source observations | Current evidence status |
|---|---|---|
| Identity/access | Account lifecycle, role, role-user, menu and menu-permission patterns; plaintext password comparison/storage and password-bearing projections observed in sampled files. | Static source finding; no runtime authorization test. |
| Students/guardians | Student and guardian grid projections include password fields; profile and credential concerns recorded. | Static source finding; effective endpoint exposure unverified. |
| Attendance/teaching/exams | Student/staff attendance, assignments, class routine, exam marks/schedules/attendance/suggestions and promotion source reviewed in samples. | Source evidence; business rules and workflow completeness unresolved. |
| Finance | Fee heads, invoices, expenses, income and salary payments sampled. Invoice status does not establish a payment ledger. | Source evidence; accounting semantics unresolved. |
| Library | Book catalogue and issue/return controllers found; book/member/date fields and upload path observed. | Static source evidence; copy-level inventory and circulation rules unresolved. |
| Transport | Routes, vehicles and transport-member controller paths found. | Static source evidence; capacity, assignment rules and tenant scope unresolved. |
| Email/communications | Message/member/attachment records found; message grid includes full message body and attachment URL fields. | Source evidence; external delivery and recipient authorization unverified. |
| Documents | MyDocument includes user/student association and file metadata; uploads use a shared helper and `~/Uploads`. | Source evidence; helper guarantees/download authorization unverified. |
| Hostel | Hostel master, room/type and member controller paths found. | Source evidence; occupancy/capacity workflows unresolved. |
| Notices/notifications/settings | Notices/news/events/holidays/notification and school/general settings controllers found. | Source evidence; delivery, audience, tenant and privilege boundaries unresolved. |

## Required action-level review matrix

For each action, add one row to a follow-on matrix with:

1. Controller/action and actual route/HTTP verb.
2. Authentication requirement and inherited/global filters.
3. Actor/role and permission key; platform Super Admin versus tenant admin distinction.
4. Module entitlement required; whether API/background/export/file paths also enforce it.
5. Tenant identity source and tenant predicate; object-level ownership/relationship checks.
6. Request binding/DTO allowlist and server-side relationship validation.
7. Data read/write, file/email/payment side effects, and audit event.
8. Response fields and sensitive-data review.
9. Failure/error behavior and whether failures deny access by default.
10. Targeted positive and negative acceptance tests, execution result and evidence link.

## Priority order

1. Identity, account provisioning/recovery, roles and permissions.
2. Tenant creation, module allocation/entitlement and tenant context propagation.
3. Student/guardian/staff APIs and sensitive profile/document access.
4. Finance/payment state, invoices, receipts, payroll and reversal semantics.
5. Attendance, assignments/submissions, exams/results and promotion.
6. Upload/download, email/notification, library/transport/hostel.
7. Reports/exports, generic settings, logs, background jobs and operational recovery.

## Completion rule

Do not mark the legacy audit or modern module complete because this index exists. Close an action only when its code path has been traced, the business rule and access boundary are specified, implementation is reviewed, and the relevant targeted tests have been executed in a safe environment. No tests are claimed by this inventory.