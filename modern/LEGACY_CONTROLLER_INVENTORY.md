# Junction LMS — Legacy Controller Inventory

**Branch:** `work/phase-1-discovery`  
**Source baseline:** legacy MVC controller tree inspected 2026-10-25  
**Status:** directory inventory and selected source spot-audits only; not a completed action-level security review.

## Purpose and evidence rules

This file is a reproducible index of the 65 `Controller.cs` paths present under `SeekerGateway/Controllers` on the discovery branch. A controller filename proves only that source file exists. It does not prove the feature works, that every action is reachable, that authorization is correct, or that the module is complete. No application was built or run and no HTTP endpoint was exercised for this inventory.

`RouteConfig.cs` uses the conventional MVC pattern `{controller}/{action}/{id}`. Actual effective access depends on controller/action attributes, inherited `BaseController` behavior, filters, initialization, and any service-level checks. `FilterConfig.cs` registers an error handler but does not itself establish authorization.

## Controller directory inventory

### Accounting (6)

- [x] `SeekerGateway/Controllers/Accounting/ExpenseController.cs`
- [x] `SeekerGateway/Controllers/Accounting/FeesHeadController.cs`
- [x] `SeekerGateway/Controllers/Accounting/IncomeController.cs`
- [x] `SeekerGateway/Controllers/Accounting/InvoiceController.cs`
- [x] `SeekerGateway/Controllers/Accounting/LedgerHeadController.cs`
- [x] `SeekerGateway/Controllers/Accounting/SalaryPaymentController.cs`
### Announcement (4)

- [x] `SeekerGateway/Controllers/Announcement/EventController.cs`
- [x] `SeekerGateway/Controllers/Announcement/HolidayController.cs`
- [x] `SeekerGateway/Controllers/Announcement/NewsController.cs`
- [x] `SeekerGateway/Controllers/Announcement/NoticeController.cs`
### Attendance (2)

- [x] `SeekerGateway/Controllers/Attendance/StudentAttendanceController.cs`
- [x] `SeekerGateway/Controllers/Attendance/UserAttendanceController.cs`
### BaseIdentity (7)

- [x] `SeekerGateway/Controllers/BaseIdentity/AccountController.cs`
- [x] `SeekerGateway/Controllers/BaseIdentity/BaseController.cs`
- [x] `SeekerGateway/Controllers/BaseIdentity/LayoutController.cs`
- [x] `SeekerGateway/Controllers/BaseIdentity/MenuController.cs`
- [x] `SeekerGateway/Controllers/BaseIdentity/MenuPermissionController.cs`
- [x] `SeekerGateway/Controllers/BaseIdentity/RoleController.cs`
- [x] `SeekerGateway/Controllers/BaseIdentity/RoleUserController.cs`
### Class (6)

- [x] `SeekerGateway/Controllers/Class/AssignmentController.cs`
- [x] `SeekerGateway/Controllers/Class/ClassRoutineController.cs`
- [x] `SeekerGateway/Controllers/Class/ClassesController.cs`
- [x] `SeekerGateway/Controllers/Class/SectionController.cs`
- [x] `SeekerGateway/Controllers/Class/SubjectController.cs`
- [x] `SeekerGateway/Controllers/Class/SyllabusController.cs`
### Dashboard (1)

- [x] `SeekerGateway/Controllers/Dashboard/HomeController.cs`
### Email (3)

- [x] `SeekerGateway/Controllers/Email/EmailAttachmentController.cs`
- [x] `SeekerGateway/Controllers/Email/EmailMemberController.cs`
- [x] `SeekerGateway/Controllers/Email/EmailMessageController.cs`
### Exam (7)

- [x] `SeekerGateway/Controllers/Exam/CertificateTypeController.cs`
- [x] `SeekerGateway/Controllers/Exam/ExamAttendanceController.cs`
- [x] `SeekerGateway/Controllers/Exam/ExamMarkController.cs`
- [x] `SeekerGateway/Controllers/Exam/ExamScheduleController.cs`
- [x] `SeekerGateway/Controllers/Exam/ExamSuggestionController.cs`
- [x] `SeekerGateway/Controllers/Exam/ExamTermController.cs`
- [x] `SeekerGateway/Controllers/Exam/PromotionController.cs`
### FileManager (1)

- [x] `SeekerGateway/Controllers/FileManager/MyDocumentController.cs`
### Hostel (4)

- [x] `SeekerGateway/Controllers/Hostel/HostelController.cs`
- [x] `SeekerGateway/Controllers/Hostel/HostelMemberController.cs`
- [x] `SeekerGateway/Controllers/Hostel/HostelRoomController.cs`
- [x] `SeekerGateway/Controllers/Hostel/HostelTypeController.cs`
### Library (3)

- [x] `SeekerGateway/Controllers/Library/LibraryBookController.cs`
- [x] `SeekerGateway/Controllers/Library/LibraryIssueAndReturnController.cs`
- [x] `SeekerGateway/Controllers/Library/LibraryMemberController.cs`
### Masters (11)

- [x] `SeekerGateway/Controllers/Masters/DesignationController.cs`
- [x] `SeekerGateway/Controllers/Masters/ExamGradeController.cs`
- [x] `SeekerGateway/Controllers/Masters/GenderController.cs`
- [x] `SeekerGateway/Controllers/Masters/GuardianRelationController.cs`
- [x] `SeekerGateway/Controllers/Masters/LanguageController.cs`
- [x] `SeekerGateway/Controllers/Masters/MDayController.cs`
- [x] `SeekerGateway/Controllers/Masters/PaymentMethodController.cs`
- [x] `SeekerGateway/Controllers/Masters/SalaryGradeController.cs`
- [x] `SeekerGateway/Controllers/Masters/SalaryTypeController.cs`
- [x] `SeekerGateway/Controllers/Masters/SessionYearController.cs`
- [x] `SeekerGateway/Controllers/Masters/SubjectTypeController.cs`
### Notification (1)

- [x] `SeekerGateway/Controllers/Notification/NotificationController.cs`
### Setting (2)

- [x] `SeekerGateway/Controllers/Setting/AppSettingController.cs`
- [x] `SeekerGateway/Controllers/Setting/SettingController.cs`
### Transport (3)

- [x] `SeekerGateway/Controllers/Transport/TransportMemberController.cs`
- [x] `SeekerGateway/Controllers/Transport/TransportRouteController.cs`
- [x] `SeekerGateway/Controllers/Transport/TransportVehicleController.cs`
### Users (4)

- [x] `SeekerGateway/Controllers/Users/GuardianController.cs`
- [x] `SeekerGateway/Controllers/Users/StudentController.cs`
- [x] `SeekerGateway/Controllers/Users/UserController.cs`
- [x] `SeekerGateway/Controllers/Users/VisitorController.cs`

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

## Controller-file source pass status (2026-10-25)

All 65 controller source files listed in this inventory have now been fetched and subjected to a static source-pattern pass. This closes the **file-discovery/source-read pass** only; the checkboxes mean the file was located and reviewed for action shape/common patterns, not that every action has passed a full authorization/business-rule review or test. The action-level review matrix above remains the authority for completion of each endpoint.

### Cross-cutting patterns confirmed in the sampled CRUD controllers

- Common controller methods include Index/GetGrid/Details/Create/Edit/Delete/MultiViewIndex and helper grids; some modules expose additional relationship grids. These helper endpoints also require explicit authorization, tenant and module checks.
- Broad `.ToArray()` grids, global `Find(id)` lookups, direct entity binding/`EntityState.Modified`, physical deletion, and raw `Exception.Message` response construction recur across many controllers. This is a source-pattern finding, not proof every endpoint is reachable or exploitable.
- No conventional `TenantId`, `SchoolId`, `OrganizationId` or `CustomerId` term was found in the 65 controller files in this pass. This does not exclude tenant enforcement elsewhere, but confirms the controller layer does not visibly express a standard tenant predicate in the inspected code.
- Sampled CRUD POST actions commonly use anti-forgery attributes, but this must not be generalized to account actions, Web API, AJAX/file routes, or every verb. Account login/register/signout require separate handling; signout is GET in the inspected source.
- Credential-related fields occur in account/user/student/guardian/role-related source paths; student/staff/guardian profile projections must not expose credentials in the rebuild.
- Upload calls are delegated to an external helper not found as checked-in source; validation guarantees and download authorization remain unknown.

### Action-level status is not closed

This file pass is static discovery, not proof of endpoint security. Still outstanding: trace every action's inherited filters and actual route/verb, role/permission, module entitlement, tenant/object ownership, relationship validation, response fields, side effects, and failure behavior; then execute positive and negative integration tests in a safe environment. No build, database, runtime, penetration, integration or restore test was run.


## Reconciliation update — current working branch (2026-11-24)

- **Current working branch:** `work/legacy-mysql-local-setup` (the header above records the historical discovery branch on which this inventory was first created).
- **Current source cross-check:** parsed the 65 `Compile Include` entries under `Controllers` in `SeekerGateway/SeekerGateway.csproj` at the current working-branch HEAD. All 65 paths are accounted for in `modern/AUDIT_PROGRESS_AND_ACTION_MATRIX.md`; no compile-listed controller path was missing from that audit document.
- **Evidence boundary:** this is a source-file inventory/action-pattern reconciliation, not proof every action is correctly authorized, every route is reachable, or each business workflow is complete. Controller action review remains static; no build, runtime, browser, API, database, upload/download or negative authorization tests have been run.
- **Important discovered systemic issue:** multiple legacy grid projections serialize password properties from User, Student or Guardian entities. The specific controller/action observations and modern acceptance requirements are recorded in the audit progress matrix. This is a source-level exposure finding; no exploitation or current production deployment is asserted.
- **Next gate:** reconcile controller actions with Razor view forms/AJAX callers, entity relationships/EF mappings and the approved functional requirements. Build a route/action × role × tenant × resource access matrix and identify missing business workflows before Phase 1 can be signed off.
