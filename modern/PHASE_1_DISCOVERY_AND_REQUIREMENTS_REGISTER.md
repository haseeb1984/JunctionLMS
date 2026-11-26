# Junction LMS — Phase 1 Discovery & Requirements Register

**Status:** Working baseline; discovery is not complete.
**Created:** 2026-10-24
**Working branch:** `work/legacy-mysql-local-setup`
**Branch policy:** one working branch for all phases; no additional phase/feature branches.
**Product:** Junction LMS — Powered by Junction Systems
**Safety:** Do not merge to `main`, deploy to production, connect to a live customer database, or perform destructive operations without explicit owner approval.

## 1. Purpose

Establish an evidence-backed functional inventory and approved product architecture before implementing production workflows. The purchased repository and its SQL script are reference material and contain sample/dummy data for this rebuild. The target is a fresh modern product; no production-data migration from the purchased sample database is planned.

This register records decisions, not claims that the corresponding functionality has already been implemented.

## 2. Agreed product decisions

| ID | Decision | Status | Implementation consequence |
|---|---|---|---|
| DEC-001 | Modern rebuild, not an incremental modernization of the legacy runtime | Agreed | Use the old source only to discover workflows, domain rules and requirements; do not carry forward unsafe implementation patterns. |
| DEC-002 | Frontend: React + TypeScript | Agreed | Keep frontend strongly typed and separated from backend/domain logic. |
| DEC-003 | Backend: ASP.NET Core targeting .NET 10 | Owner-approved target | Verify installed SDK/runtime and hosting constraints in the Phase 3 compatibility gate before implementation lock. |
| DEC-004 | Multi-tenant customer separation, tenant identity and authorization are core architecture | Agreed | Tenant scope must be enforced server-side across requests, data access, background jobs, files, exports, cache keys and audit events. |
| DEC-005 | Advanced Branch/Campus Management is optional | Agreed | Do not make campus hierarchy mandatory for the core tenant model. |
| DEC-006 | Modules are plug-and-play, but only the platform Super Admin controls customer module allocation | Agreed | During customer provisioning/configuration, Super Admin assigns/enables/disables the modules that customer is entitled to use. Customer/School Admin cannot change module allocation. Runtime enforcement is server-side; module allocation is separate from user role permissions. Enabling a module cannot imply that unimplemented code magically becomes available. |
| DEC-007 | MySQL is the initial target database | Owner-approved target | Use EF Core 10 with a maintained MySQL provider only after the Phase 3 compatibility spike verifies runtime/design-time support, migrations, transactions and critical queries. Do not claim PostgreSQL, SQL Server or MongoDB support without separate approval and provider-specific verification. |
| DEC-008 | Deployment targets include local/on-premises PC or server, VPS/web hosting and cloud/Azure | Agreed target | Document profile-specific prerequisites, persistent storage, TLS, operations and backup constraints. Validate each profile before claiming support. |
| DEC-009 | Secrets must not be hard-coded in source | Agreed | Use environment-based configuration or a secret manager; keep safe examples in source and never log secret values. |
| DEC-010 | Passwords use secure adaptive hashing | Agreed | Use a vetted framework hasher/identity stack; never store or return plaintext passwords. |
| DEC-011 | Account recovery is required | Agreed | Implement verified recovery, single-use expiring tokens, rate limits, non-enumerating responses, notifications and tenant-safe administrator-assisted recovery. |
| DEC-012 | Backup and restore are first-class capabilities | Agreed | Include database plus file consistency, retention, off-site copy, alerting, restore verification and documented recovery objectives. |
| DEC-013 | Testing is module/workflow based, risk based and evidence backed | Agreed | Avoid arbitrary test-per-line work. Test complete workflows, authorization boundaries, negative/failure paths and regression relevant to the change. |
| DEC-014 | No merge to `main` or production deployment without explicit approval | Agreed | Work on feature/work branches and use reviewable pull requests. |
| DEC-015 | Legacy database and seed records are dummy/sample data; production-data migration is not a target | Owner-confirmed | Build fresh schema and controlled development seed data. Do not infer that source-code credentials or unsafe patterns are safe just because sample records are dummy. |
| DEC-016 | Security, accessibility and compliance evidence must be tracked honestly | Agreed | Target WCAG 2.2 AA and use a risk-appropriate OWASP ASVS baseline; do not claim certifications/compliance without assessment evidence. |

## 3. Architecture principles

**Architecture decision update (2026-11-24):** The owner selected a fresh modern rebuild, React + TypeScript, ASP.NET Core targeting .NET 10, and MySQL as the initial database target. This supersedes any older provider-choice or incremental-modernization statements in this register. See `ADR-006-FRESH-MODERN-REBUILD.md` and `docs/IMPLEMENTATION-ROADMAP.md`. Phase 0 remains open; the selection does not claim implementation or provider/runtime verification.

1. **Tenant boundary first:** tenant identity is established by trusted server-side context, not an arbitrary client-supplied tenant ID. Cross-tenant access must fail closed.
2. **Authorization is server-side:** hiding a menu or button is not permission enforcement. Check actions, resources and object-level access.
3. **Secure identity lifecycle:** sign-in, sign-out, password setup/reset, recovery, session revocation, MFA/SSO extension points where appropriate, and administrative recovery policies are designed together.
4. **No secret leakage:** secrets are configuration, never committed source. Do not expose credentials in logs, API responses, exports, diagnostics or browser bundles.
5. **Provider-neutral domain boundaries, provider-specific verification:** provider abstraction must not pretend SQL dialects and migration behavior are identical.
6. **Persistent, auditable workflows:** demo/in-memory UI must be labelled as such and never described as production functionality.
7. **Super-Admin-controlled module allocation:** during customer provisioning/configuration, the platform Super Admin chooses which available modules are assigned/enabled for each tenant. Customer/School Admin can configure the school's data and users only within those assigned modules; they cannot enable, disable, purchase, or grant themselves additional modules. Enforce allocation on the server across APIs, background jobs, exports and integrations. Keep four concepts distinct: platform module availability, tenant entitlement/allocation, module runtime enabled state, and user role/permission. A future change to allocation is a privileged, auditable Super Admin action. Disabling a module must not leave unsafe API routes or scheduled jobs accessible.
8. **Operational readiness is product functionality:** health checks, structured logs, backup/restore, migrations, configuration validation, release/rollback guidance and support diagnostics.
9. **Data minimization:** return only the fields needed for the current actor and task; passwords and recovery secrets are never serialized.
10. **Evidence before claims:** distinguish planned, source-found, implemented-unverified and verified behavior.

## 4. Module inventory — discovery status

The entries below are domains to reconcile against source and owner requirements, not a statement that every feature is required in release one.

| Domain | Initial disposition | Discovery work still required |
|---|---|---|
| Platform/tenant provisioning | Core | Tenant lifecycle, initial owner setup, plans/entitlements decision, tenant-safe support operations |
| Authentication, users, roles, permissions, recovery | Core | Personas, permission matrix, account lifecycle, recovery channels and session policy |
| School profile, academic years/terms, classes, sections, subjects | Core candidate | Confirm mandatory first-release setup and academic rules |
| Admissions, students, guardians | Core candidate | Field inventory, guardian relationships, transfers/withdrawal, imports, privacy |
| Staff and HR | Audit then scope | Separate essential staff records from optional HR/payroll |
| Attendance | Audit then scope | Daily/period rules, correction/locking, reporting and guardian visibility |
| Timetable and teaching | Audit then scope | Confirm legacy source behavior and LMS teaching requirements |
| Learning content, lessons, assignments, submissions, feedback, progress | Product requirement to validate | Build complete learning workflows, not just school-administration screens |
| Exams, marks, grades, report cards, promotion | Audit then scope | Grading calculations, moderation, locking, correction and promotion rules |
| Fees, invoices, receipts, payments, refunds, expenses | Audit then scope | Financial invariants, numbering, partial payments, reconciliation and approvals |
| Notifications | Shared capability | In-app first; email/SMS/WhatsApp adapters only when configured and approved |
| Reports and exports | Shared capability | Role and tenant scoping, export permissions, data minimization |
| Documents/files | Shared capability | Storage abstraction, authorization, limits, safe upload/download and retention |
| Library | Optional module candidate | Confirm business need and exact source workflows |
| Transport | Optional module candidate | Confirm business need and exact source workflows |
| Hostel | Optional module candidate | Confirm business need and exact source workflows |
| Advanced Branch/Campus Management | Optional | Must not be a prerequisite for core tenant identity |
| Junction LMS subscription billing | Separate product decision | Do not confuse SaaS subscription billing with a school's student fee ledger |
| Online payment gateways | Optional integrations | Verify providers, merchant onboarding, webhook security, idempotency and reconciliation before claims |
| Backup/restore/disaster recovery | Core platform capability | Select scheduling mechanism by deployment profile and verify restores |
| Audit/security/operations | Core platform capability | Threat model, audit events, incident response, dependency inventory and monitoring |
| Localization/accessibility | Platform foundation | WCAG 2.2 AA target; locale, time zone, calendar and language requirements |
| Mobile app | Decision required | Do not assume native apps are required; assess responsive web and API requirements first |
| Advanced analytics/proctoring/AI | Not approved as must-have | Only add after a validated business case |

## 5. Initial source audit findings (sampled, not exhaustive)

These are source-level observations from the purchased reference repository. They do **not** prove a production exploit or that every action is reachable; inherited filters, views, hosting configuration and runtime behavior still need targeted review. Legacy code is reference material for the fresh rebuild, not a production patch target.

| Area | Source evidence | Observation / risk to carry into rebuild | Status |
|---|---|---|---|
| Database credentials | `SeekerGateway/Web.config`, `SIConnectionString` | Source contains a hard-coded privileged SQL Server credential. Do not repeat the secret in docs. If the credential was ever real or reused, rotate/revoke it and review repository history; use environment/secret-manager configuration and least privilege in the rebuild. | Source found; credential validity and history exposure not assessed |
| Password handling | `SeekerGateway/Controllers/BaseIdentity/AccountController.cs` | Account code directly compares a submitted password with a stored password field and assigns submitted password text to that field. Rebuild with vetted identity/password hashing and secure recovery; do not migrate the sample passwords. | Source found; runtime reachability not assessed |
| User-list projections | `SeekerGateway/Controllers/Users/StudentController.cs`, `SeekerGateway/Controllers/Users/UserController.cs` | Grid projections include a password property. Inspect response/view path to confirm exposure; rebuild must never return password hashes or secrets to browser-facing responses. | Potential data exposure; exact rendered response not verified |
| Assignment file upload | `SeekerGateway/Controllers/Class/AssignmentController.cs` | Upload handling writes into an application uploads directory; action uses `ValidateInput(false)` and returns exception text in response. File-type/size/content validation and safe error handling require review; rebuild must use generated storage keys, allowlists, limits, authorization and non-sensitive errors. | Source found; exploitability not assessed |
| Invoice CRUD | `SeekerGateway/Controllers/Accounting/InvoiceController.cs` | Grid reads invoice records and create/edit bind a full entity from the request. No tenant scoping is visible in these action bodies. Verify inherited authorization and query filters; rebuild must enforce tenant/resource authorization and explicit DTO allowlists on every operation. | Source found; inherited controls not fully assessed |
| Exam-mark CRUD | `SeekerGateway/Controllers/Exam/ExamMarkController.cs` | CRUD actions bind and persist the entity, and the grid projects student/exam/class/subject/section/grade details. Verify action-level permissions, tenant scoping and mark-range/business-rule validation; rebuild needs server-side authorization, validated DTOs, grade rules and audit history. | Source found; inherited controls and rules not fully assessed |
| Legacy authorization hook | `SeekerGateway/Controllers/BaseIdentity/BaseController.cs` | Authentication redirect and menu-permission logic are implemented in a base controller, while broad exception handlers suppress errors in initialization/action checks. This does not by itself establish secure fail-closed authorization; trace all routes, AJAX actions and exception paths. Rebuild must use explicit framework authorization policies and tenant/resource checks, with denial-by-default tests. | Source found; bypass/fail-open behavior not demonstrated |
| Login and registration | `SeekerGateway/Controllers/BaseIdentity/AccountController.cs` | Login directly compares the submitted password to the stored field; registration stores the submitted password and assigns a role before saving the new user. Review role assignment and persistence ordering as reference behavior only. Rebuild must hash passwords and enforce explicit account-provisioning/role-assignment policy. | Source found; registration runtime outcome not tested |
| Reference database and seed data | `db script.sql` | SQL script is a reference/sample artifact and includes password columns and sample insert statements. Per owner decision, do not import these records into the new system. | Migration excluded by decision |
| Deployment readiness | `modern/CLIENT_DEPLOYMENT_RUNBOOK.md` | Runbook correctly warns the current scaffold is not production-ready; it has now been aligned with fresh database setup and Super-Admin-only module allocation. | Documentation updated on discovery branch; runtime features remain unverified |

### Immediate risk-handling notes

1. Treat the hard-coded credential as exposed source material: rotate/revoke if it was ever valid, remove it from active configuration, and assess Git history and any forks/copies. A repository edit alone does not erase history.
2. Do not patch the purchased legacy application as the production product; implement secure equivalents in the modern rebuild and retain the source findings as acceptance criteria.
3. For every CRUD/upload/financial action, confirm inherited filters, action-level authorization, object-level tenant checks, DTO binding, validation and error responses before rating severity or claiming exploitability.
4. The audit is still partial. Findings above are deliberately labelled by evidence level; they are not a complete security certification.

## 6. Functional domain audit — attendance, teaching and examinations (initial source pass)

The following is a controller-level review of the reference source. Views, entity validation, database constraints, complete action paths, and inherited authorization must still be reconciled before a domain can be called fully audited.

| Domain | Reference evidence | What appears in source | Rebuild requirements / unresolved checks | Status |
|---|---|---|---|---|
| Student attendance | `SeekerGateway/Controllers/Attendance/StudentAttendanceController.cs` | List/grid, details and create/edit-style CRUD patterns; grid reads attendance rows and projects student name, present flag and audit fields. | Define attendance date/session, class/section, period vs daily model, allowed status values, duplicate prevention, correction/locking, bulk marking, authorized correction history, reports and tenant scoping. Do not assume the boolean present flag covers leave/late/excused states. | Reference source found; business rules not established |
| Staff attendance | `SeekerGateway/Controllers/Attendance/UserAttendanceController.cs` | List/grid and CRUD pattern for staff/user attendance, projecting username and present flag. | Confirm shift/schedule needs, date uniqueness, correction approvals, privacy and staff-vs-student policy separation. | Reference source found; business rules not established |
| Assignments | `SeekerGateway/Controllers/Class/AssignmentController.cs` | Assignment listing includes title, class, subject, deadline, file, note and academic year; create/edit flow is present. | LMS rebuild must distinguish teacher-created task, student submission, submission timestamp, resubmission policy, feedback/grade, late policy, file access, notification and progress state. A teacher-side assignment record alone is not a complete learning workflow. | Partial reference workflow; learner submission path not confirmed in this controller |
| Classes and fees | `SeekerGateway/Controllers/Class/ClassesController.cs` | Class record projects name/alias, teacher and several fee amounts. | Keep class setup separate from student fee ledger; define fee policy, currency, effective dates and whether class fees are merely defaults. Never infer paid balances from class fee fields. | Reference source found; financial semantics need owner decision |
| Timetable | `SeekerGateway/Controllers/Class/ClassRoutineController.cs` | Routine records relate class, section, subject, teacher, day, start/end time and room. | Validate start before end, overlaps by room/teacher/class, timezone/calendar rules, teacher availability, substitutions and who may publish/edit a timetable. | Reference source found; conflict rules not verified |
| Subjects and marks | `SeekerGateway/Controllers/Class/SubjectController.cs`, `SeekerGateway/Controllers/Exam/ExamMarkController.cs` | Subject metadata includes class/teacher and pass/full marks; exam-mark grid projects student, exam term, class, subject, section, mark fields, grade and remark. | Establish mark scale, maximum/obtained range, weighting, grade boundaries, rounding, missing/absent handling, moderation, correction approval, result publication and immutable audit history. Verify server-side validation rather than trusting posted entity values. | Partial reference workflow; grading rules not established |
| Exam schedule | `SeekerGateway/Controllers/Exam/ExamScheduleController.cs` | Exam-term/class/subject/date/time/room/note fields are projected; CRUD pattern is present. | Validate schedule conflicts, date/time ranges, exam-term windows, room capacity if applicable, publication/cancellation and notification behavior. | Reference source found; rules not verified |
| Shared CRUD/authorization pattern | The sampled controllers inherit `BaseController` and expose grids plus entity-bound create/edit actions. | A common base hook handles menu permissions; broad exception handling exists in that hook. Controller snippets do not prove each action is correctly authorized or tenant-scoped. | Rebuild with explicit authorization policies, resource-level tenant checks, DTO allowlists, validation, structured safe errors and tests for direct API/action access. UI/menu visibility is not a security boundary. | Architecture requirement; legacy runtime behavior not tested |

### Required end-to-end acceptance journeys for these domains

These are proposed meaningful workflow tests, not tests that have been run:

1. **Attendance:** authorized teacher marks attendance for their assigned class/session; duplicate submission is handled deterministically; an unauthorized teacher cannot read or alter another class/tenant's records; an approved correction is audited and appears in reports.
2. **Timetable:** authorized scheduler creates a valid period; overlapping teacher/room/class assignments are rejected according to approved rules; a permitted edit persists after reload and is visible only to the intended tenant/roles.
3. **Assignment:** teacher publishes task with due date and allowed materials; assigned student submits a file/text response; invalid/oversized or unauthorized file access is denied; teacher feedback/grade and student progress persist.
4. **Exams/results:** authorized staff schedules an exam without prohibited conflicts; marks outside configured bounds are rejected; grade calculation matches approved examples; publication/correction follows approval policy and leaves an audit trail.

No runtime build or tests have been run as part of this source pass. Acceptance tests must be implemented/run against the modern rebuild only when the corresponding workflow exists and its rules are agreed.

## 7. Functional domain audit — finance and academic progression (initial source pass)

This is a controller-level source review only. It is not a validation of accounting correctness, database constraints, permissions at runtime, or regulatory suitability.

| Domain | Reference evidence | What appears in source | Rebuild requirements / unresolved checks | Status |
|---|---|---|---|---|
| Student invoices / fees | `SeekerGateway/Controllers/Accounting/InvoiceController.cs`, `FeesHeadController.cs` | Invoice grid includes student, date, payment method, subtotal, discount, payment status, due amount, total and fee-head text; fee-head CRUD exposes name/amount/note. | Define invoice line items, currency, invoice numbering, issue/void rules, discount authorization, tax if applicable, partial payments, receipts, refunds/reversals, balance invariants, reconciliation, audit history and idempotency. Do not treat a payment-status field as proof of a secure payment workflow. | Reference CRUD found; ledger semantics and payment workflow not verified |
| Income and expenses | `SeekerGateway/Controllers/Accounting/IncomeController.cs`, `ExpenseController.cs` | Records reference ledger head, payment method, amount, date, academic year and note. | Define approval and posting rules, permitted account heads, currency/decimal precision, correction/reversal rather than destructive edit, period locking, receipt/evidence attachment, reports and tenant scoping. | Reference CRUD found; accounting controls not verified |
| Payroll | `SeekerGateway/Controllers/Accounting/SalaryPaymentController.cs` | Grid projects salary components such as basic salary, allowances, deductions, gross/net salary, overtime, bonus/penalty, month and payment method. | Payroll is sensitive and may be optional. Confirm scope; define formula ownership, rounding, statutory deductions by jurisdiction, salary-period uniqueness, approvals, payslips, access restrictions and audit retention. Never infer formula correctness from field names. | Reference fields found; formula and legal rules not verified |
| Academic progression | `SeekerGateway/Controllers/Exam/PromotionController.cs` | Promotion grid links student, source/destination sessions, current/destination classes, destination section, exam-mark remark and next roll number. | Define eligibility, failed/incomplete results, repeat/hold rules, capacity, duplicate promotion prevention, destination roll-number uniqueness, transactional updates and reversible/audited corrections. Verify promotion changes student placement consistently, not only a history row. | Reference workflow found; rules and transaction behavior not verified |
| Exam term / grading configuration | `SeekerGateway/Controllers/Exam/ExamTermController.cs`, `SeekerGateway/Controllers/Masters/ExamGradeController.cs` | Exam terms reference academic year and start date; grade records contain name, point and mark-from/mark-to boundaries. | Define date ranges, overlapping grade bands, inclusive/exclusive boundaries, gaps, rounding, grade-point rules, academic-year association and whether grading schemes can vary by program/tenant. Add validation and deterministic boundary tests. | Reference fields found; calculation behavior not verified |

### Finance invariants and meaningful acceptance journeys

These are proposed requirements and tests, not executed test results:

1. Invoice totals are calculated server-side from validated line items/discount policy; clients cannot submit arbitrary due/paid totals.
2. A payment is recorded exactly once under retry/duplicate webhook conditions; receipt and ledger balances reconcile; reversal/refund is an auditable compensating transaction.
3. A user without the required finance permission cannot read/export another tenant's invoices, payroll, income or expense data by changing an identifier or directly calling an endpoint.
4. Period close/locking prevents prohibited backdated edits; authorized corrections retain an audit trail.
5. Grade-band boundary cases are deterministic, and promotion validates eligibility and destination uniqueness inside a transaction.

### Product boundary

School fee collection is a school operational ledger. Junction's own SaaS subscription billing is a separate product capability and must not share concepts or reports accidentally. Online gateway integrations remain unverified until provider adapters, signed webhook verification, idempotency, reconciliation and merchant onboarding are implemented and tested.

## 8. Functional domain audit — people, communications and library (initial source pass)

| Domain | Reference evidence | What appears in source | Rebuild requirements / unresolved checks | Status |
|---|---|---|---|---|
| Students and guardians | `SeekerGateway/Controllers/Users/StudentController.cs`, `GuardianController.cs` | Student records include guardian, contact/address, DOB, class/section, roll/registration, discount and profile fields; guardian records include relation, contact, profession and address. Both sampled grid projections include a password field. | Keep credentials separate from student/guardian profile data; define guardian-to-student many-to-many/relationship rules, multiple guardians, emergency contacts, consent/visibility, admissions, transfers/withdrawal, duplicate detection, safe import/export and tenant-safe access. Exclude password fields from every response. | Reference CRUD found; password projection is a source-level data-exposure risk; relationship rules not established |
| Staff/users | `SeekerGateway/Controllers/Users/UserController.cs` | User grid filters by role name or a role-ID threshold and projects profile/contact, employment, salary grade/type and account status fields; the projection includes password. | Define account vs employment profile, staff lifecycle, deactivation/session revocation, role assignment authority, private HR field access, multi-role rules and least-privilege exports. Avoid magic role-ID thresholds; use explicit role/policy semantics. | Reference CRUD found; credential projection and role-filter assumptions need review |
| Visitors | `SeekerGateway/Controllers/Users/VisitorController.cs` | Visitor log fields include name, phone, origin, person to meet, reason, remarks and visit date. | Confirm reception workflow, minimum necessary personal data, retention/deletion, access restrictions and whether check-in/check-out or approval is required. | Reference CRUD found; lifecycle/privacy policy not established |
| Notices and news | `SeekerGateway/Controllers/Announcement/NoticeController.cs`, `NewsController.cs` | Notice records include publish date, role targeting and details; news records include publish date, image and text. | Define draft/publish/archive, audience/tenant scoping, scheduling, safe rich-text handling, media validation, accessibility, notifications and edit history. Role-targeted notice visibility must be enforced server-side, not just hidden in UI. | Reference CRUD found; publish/audience behavior not fully verified |
| Notifications | `SeekerGateway/Controllers/Notification/NotificationController.cs` | Notification records project table name/ID, details, process URL, read status, recipient user/role and audit fields. | Rebuild with tenant-bound recipient resolution, authorized deep links, read/unread semantics, delivery/retry/idempotency, retention, privacy-safe content and channel adapters only when configured. Never trust a client-supplied URL/recipient without validation. | Reference fields found; delivery pipeline not verified |
| Library circulation | `SeekerGateway/Controllers/Library/LibraryIssueAndReturnController.cs` | Issue/return record references book, member, issue date, due date and return date. | Confirm inventory/copy-level tracking, member eligibility, due-date rules, overdue/fine policy, renewals, lost/damaged books, duplicate active loans and atomic availability updates. Separate library membership from platform login identity. | Reference workflow found; inventory and fine rules not established |

### People/data-protection acceptance journeys (proposed, not run)

1. A tenant-authorized registrar creates a student and links one or more permitted guardians; duplicate registration/roll numbers are handled according to approved scope and the record persists after reload.
2. A guardian can access only linked student information explicitly permitted by policy; changing student IDs or URLs cannot cross tenant or relationship boundaries.
3. Staff deactivation revokes applicable sessions and blocks subsequent protected requests; changing a role requires a separately authorized action and produces an audit record.
4. A notice reaches only the intended tenant/roles; direct API access by an excluded user is denied.
5. Library checkout rejects unavailable copies or duplicate active loans; return updates availability once, including safe handling of retries.

## 9. Functional domain audit — optional operations and configuration (initial source pass)

| Domain | Reference evidence | What appears in source | Rebuild requirements / unresolved checks | Status |
|---|---|---|---|---|
| Library catalogue | `SeekerGateway/Controllers/Library/LibraryBookController.cs` | Book fields include title, book ID, ISBN, edition, author, language, price, quantity, storage location and cover picture. | Distinguish title-level bibliographic records from physical copies; define unique barcode/copy identity, stock adjustments, duplicate ISBN handling and file/image validation. | Reference CRUD found; inventory model needs confirmation |
| Transport assignment | `SeekerGateway/Controllers/Transport/TransportMemberController.cs` | Member record can reference route plus optional user or student. | Define who is eligible, whether student/staff assignment is exclusive, route/stop/vehicle capacity, effective dates, fees, safeguarding and tenant-scoped parent visibility. | Reference relationship found; operational rules not established |
| Hostel allocation | `SeekerGateway/Controllers/Hostel/HostelMemberController.cs` | Member record references room and optional user or student. | Define bed-level occupancy, room capacity, dates, overlapping stays, gender/safeguarding rules where applicable, fees, incidents and move-out. Room-level assignment alone may not prevent over-occupancy. | Reference relationship found; capacity/occupancy rules not established |
| School settings | `SeekerGateway/Controllers/Setting/AppSettingController.cs` | Settings include school identity/contact, currency, language, logo, academic year, location and social links. | In the multi-tenant rebuild, settings must be tenant-scoped and must not accidentally become global mutable platform settings. Define locale/time-zone/currency behavior and safe branding uploads. | Reference settings found; tenancy boundaries not established |
| Generic settings | `SeekerGateway/Controllers/Setting/SettingController.cs` | Generic setting grid exposes setting key, value and group. | Classify settings as public, tenant-configurable, platform-only or secret. Never display secret values in grid/API; restrict writes and audit security-sensitive changes. | Reference settings found; sensitive setting classification not verified |
| EF model inventory | `SeekerGateway.DataAccess/1 EF/SIContext.cs` | Entity Framework 6 context uses `SIConnectionString` and declares entity sets for identity, academic, student/guardian, attendance, exams, finance and operations. | Reconcile each DbSet and relationship against SQL tables, views, constraints and migrations. EF entity presence alone does not prove table parity, referential integrity or runtime behavior. | Source found; full schema reconciliation pending |

### Optional module activation acceptance requirements (proposed, not implemented/tested)

- Platform Super Admin can allocate only modules that exist and are available in the platform release.
- Customer/School Admin cannot add or remove entitlements, even by direct API request or altered client payload.
- A disabled module denies its protected API, jobs, exports, file access and integration entry points; hiding a menu is not sufficient.
- Re-enabling a module validates dependencies and configuration without silently fabricating missing data or enabling unimplemented functionality.
- Allocation changes record actor, tenant, previous/new state, timestamp and reason; caches and background workers observe the change safely.
- Existing tenant data is preserved according to a documented disable/retention policy; module disable is not an implicit data deletion.

## 10. Identity, menu-permission and persistence mapping audit (source pass)

### Identity and access-control observations

| Evidence | Source observation | Risk / rebuild acceptance requirement | Evidence status |
|---|---|---|---|
| `SeekerGateway/Controllers/BaseIdentity/BaseController.cs`, `Initialize` | Authentication redirect is wrapped in a broad `catch (Exception)` that suppresses errors. | An exception during identity lookup must not accidentally allow an unauthenticated request to proceed. Use framework authentication middleware and explicit fail-closed policies; test missing/invalid identity and dependency failure paths. | Source pattern confirmed; runtime bypass not demonstrated |
| `SeekerGateway/Controllers/BaseIdentity/BaseController.cs`, `OnActionExecuting` | Menu-based access logic is centralized in a base controller and wrapped in a broad exception handler that suppresses errors. It derives role/user IDs from session-like helper values, reads menu permissions from shared cache, and branches differently for AJAX requests. | Menu navigation cannot be the security boundary. Rebuild must enforce authenticated identity, tenant scope, role/permission and resource ownership in server-side policies for every API/action, including AJAX, exports, downloads and background jobs. Exceptions must deny access or return a safe error; no authorization failure should be silently swallowed. | Source pattern confirmed; exploitability requires targeted route/runtime tests |
| `SeekerGateway/Controllers/BaseIdentity/MenuPermissionController.cs` | Grid loads all menu-permission rows; create/edit actions accept a bound entity and persist it. The controller inherits `BaseController`. | Confirm exact effective permission model and whether a privileged administrator boundary exists. Rebuild needs explicit platform-vs-tenant admin policies, DTO allowlists, tenant-safe queries, audit records and tests against direct requests. | CRUD pattern confirmed; effective authorization not fully assessed |
| `SeekerGateway/Controllers/BaseIdentity/RoleUserController.cs` | Role/user association grid reads all role-user rows; create/edit actions bind and persist the association. | Prevent users from assigning platform-level roles or changing another tenant's role assignments. Enforce role-assignment allowlists, tenant boundaries, least privilege and audit history on the server. | CRUD pattern confirmed; effective authorization not fully assessed |
| `SeekerGateway/Controllers/BaseIdentity/RoleController.cs` and `MenuController.cs` | Role and menu CRUD patterns exist; grids read the corresponding records. | Treat role definitions and route/menu metadata as privileged configuration. Do not assume menu visibility grants authorization or that a role label is a trusted security claim. | Source found; runtime policies not verified |

### EF model inventory — what this pass establishes

- `SeekerGateway.DataAccess/1 EF/SIContext.cs` declares EF6 `DbSet` properties for identity/access, school setup, people, attendance, teaching, exams, finance, notifications/email, library, transport, hostel and documents.
- The same context explicitly registers mapping classes in `OnModelCreating`, including maps for those declared entity sets. This confirms a broad legacy ORM model, **not** that every SQL table is represented, every relationship is correct, or the application can successfully run against the script.
- SQL table-by-table parity, primary/foreign keys, unique constraints, nullability, indexes, delete behavior and seed dependencies remain **pending**. The legacy SQL script is sample/reference data and will not be migrated into the rebuild.
- The legacy context connects by the named `SIConnectionString`; no tenant-aware query filter or tenant key is established by this context-level inspection. This is not a claim that every entity has been checked. The rebuild must define tenant ownership explicitly and enforce it in persistence and authorization, with cross-tenant negative tests.

### Required role/permission verification matrix (not yet executed)

1. Anonymous request to every protected route/API is denied, including AJAX and file endpoints.
2. Authenticated user without the relevant permission is denied by direct URL/API request even if the menu item is hidden.
3. Tenant A cannot read, create, update, delete, export, upload, download or associate records belonging to Tenant B.
4. School Admin cannot allocate modules or grant platform Super Admin roles.
5. Platform Super Admin can allocate only released/available modules and every allocation change is audited.
6. A permission-store/cache/database failure does not turn into allow-by-default behavior.
7. Read/create/update/delete permissions are tested independently; one permission flag cannot accidentally imply the others.
8. Role changes and module-allocation changes invalidate relevant caches and apply consistently to APIs and background jobs.

**Execution status:** These are acceptance requirements only. No build, runtime security test, database connection, migration, or destructive operation was performed in this pass.

## 11. Legacy SQL script vs EF6 inventory — first-pass reconciliation

A source-level inventory was performed against `db script.sql` and `SeekerGateway.DataAccess/1 EF/SIContext.cs` on the discovery branch.

| Check | Observed result | Interpretation |
|---|---|---|
| SQL `CREATE TABLE` declarations | 62 | Includes `__MigrationHistory`; this is a script inventory, not proof the database was installed or executed. |
| EF6 `DbSet<T>` declarations | 61 | The context declares 61 domain entity sets. |
| Explicit EF mapping registrations | 61 | `OnModelCreating` registers 61 mapping classes, matching the DbSet count. |
| Domain tables vs DbSets/maps | 61 domain tables after excluding `__MigrationHistory`; names broadly correspond to the 61 context entities | Initial count/name-level alignment looks promising; column, type, nullability, key, relationship and mapping parity has not yet been proven. |
| SQL foreign-key constraints | 91 FK constraint additions detected by source-pattern scan | Requires per-constraint validation and comparison with mapping classes; do not treat the count alone as integrity verification. |
| Tenant/school/customer ownership columns | No matches for `tenant`, `schoolid`, `organizationid` or `customerid` in this SQL script | Strong signal that the reference schema does not express the required tenant boundary using those conventional column names. Full model review is still required; rebuild must not inherit this limitation. |
| Database indexes and uniqueness | Not reconciled in this pass | Extract and verify unique constraints/indexes separately, especially identity, attendance, invoices, exam marks and library circulation. |

### Reconciliation limits and next steps

- This was a static text inventory of the checked-in SQL script and EF context, not a live database inspection. No SQL server was contacted and no migration/build/test was run.
- The SQL script's `__MigrationHistory` table is framework history metadata, not a product domain entity expected as a DbSet.
- Next, compare each of the 61 entity mappings against the matching table's columns, primary key, foreign keys, delete behavior, indexes and nullability. Then inspect seed insert order and role/menu data, while excluding the sample data from the modern rebuild.
- The new schema must explicitly represent tenant ownership and enforce tenant-aware uniqueness and relationships. Do not merely add a tenant column without reviewing every foreign key, unique key, query, background job and file/export path.
- Because this is a modern rebuild, the output of this reconciliation is a requirements/risk checklist; it is not a migration plan for carrying the legacy schema forward.

**Execution status:** Static source inventory only; schema parity and runtime integrity remain unverified.

## 12. Entity and mapping spot-check — identity, permissions and invoices

| Entity/mapping | Source-level evidence | Rebuild consequence | Status |
|---|---|---|---|
| User model and `UserMap` | `SeekerGateway.Models/Models/User.cs` declares a required `Password` string; `SeekerGateway.DataAccess/Maping/UserMap.cs` limits it to 100 characters. The controller audit separately found direct password comparison/assignment. | Do not carry this field contract forward. Use a vetted identity implementation with adaptive hashes, credential reset/change flows and no password/hash fields in response DTOs. | Confirmed source design; runtime/storage contents not independently inspected |
| Student model and `StudentMap` | `SeekerGateway.Models/Models/Student.cs` also declares a required `Password` string; the mapping applies a 100-character maximum. Student records include guardian, class, section, roll/registration and contact fields. | Separate learner profile from authentication credentials. Link an optional identity account through a deliberate relationship; define age-appropriate account provisioning and guardian access. Avoid duplicating credentials on the student profile. | Confirmed source design; learner sign-in flow not fully traced |
| MenuPermission model/map | Model contains RoleId, optional UserId, MenuId and IsCreate/IsRead/IsUpdate/IsDelete flags. Mapping requires Role and permits optional Menu/User. | Define whether permissions are role defaults, user overrides, or both; specify precedence and deny semantics. Enforce the result in server-side policies and audit privilege changes. UI menu configuration alone is not authorization. | Source fields/relationships confirmed; effective policy remains unresolved |
| RoleUser model/map | Role-user join stores RoleId and UserId; mapping requires both and configures cascading deletes. | Decide whether multi-role assignment is supported. Add tenant-safe assignment rules, role allowlists and audit events; review cascade behavior against account-retention requirements. | Source fields/relationships confirmed; product rule pending |
| Invoice model/map | Invoice stores student, date, payment method, subtotal, discount, payment status, due amount, total, fee-head text and audit fields; payment method is optional. No dedicated payment transaction entity is established by this model alone. | Define invoice/receipt/payment/refund ledger semantics, immutable transaction history, currency/rounding, numbering, partial payment allocation, idempotency and reconciliation. Do not treat a status string or due amount as a verified accounting ledger. | Model shape confirmed; complete finance workflow unresolved |

### Tenant-safety note

The sampled User, Student, MenuPermission, RoleUser and Invoice entity contracts do not declare an obvious tenant ownership field. This is a limited spot-check, not a claim about every legacy entity or inherited query. The new design must explicitly define tenant ownership and protect all relationships and lookup paths; never trust client-supplied tenant IDs without validating them against authenticated server-side context.

## 13. CRUD controller and workflow spot-check

The following are source-level observations from the listed controller files. Because these controllers inherit `BaseController`, this pass does not establish whether every route is reachable by an unauthenticated user; inherited authorization, routes, filters and views must be verified. The findings are still concrete rebuild requirements.

| Source | Confirmed source pattern | Rebuild requirement |
|---|---|---|
| `SeekerGateway/Controllers/Users/StudentController.cs`, `GetGrid` | JSON grid projection explicitly includes `c.Password` alongside student contact/profile fields. | Never serialize credential material. Remove credential fields from student DTOs entirely; use an explicit response allowlist and regression test that responses contain no password/hash/token fields. Treat the legacy response as sensitive even if current data is dummy. |
| `SeekerGateway/Controllers/Accounting/InvoiceController.cs` | Grid loads invoices without a visible tenant filter; POST Create binds the full `Invoice` entity; POST Edit marks the submitted entity as modified. Exceptions are returned through response content. | Use tenant-scoped query handlers and narrow create/update DTOs. Calculate totals server-side, constrain mutable fields, preserve transaction/audit history, and return safe error identifiers rather than exception details. |
| `SeekerGateway/Controllers/Attendance/StudentAttendanceController.cs` | Grid loads attendance records without a visible tenant filter; create binds a full entity and edit marks a submitted entity modified. | Define attendance session/date/status/recording actor and correction rules. Enforce tenant/class/section scope, duplicate prevention, correction audit and server-calculated ownership. |
| `SeekerGateway/Controllers/Class/ClassRoutineController.cs` | Grid queries all routines; create/edit bind the full routine entity; dropdowns draw classes, sections, subjects and teachers from unscoped sets in the action bodies. | Validate that class, section, subject and teacher belong to the same tenant and valid academic context; prevent teacher/room/time conflicts transactionally. |
| `SeekerGateway/Controllers/Class/AssignmentController.cs` | Assignment records include title, class, subject, deadline, file, note and session; upload helper writes under `~/Uploads`. The controller record alone does not show student submissions/feedback. | Validate uploads by allowlisted type/size/content, generate safe server filenames, store outside executable web root or behind authorized download endpoints, and implement submission/feedback/progress workflows if confirmed as required. |
| `SeekerGateway/Controllers/Exam/ExamMarkController.cs` | Create/edit accept a full mark entity and persist it; dropdowns provide student, exam term, class, subject, section and grade. | Validate all relationships are consistent and tenant-scoped; enforce maximum marks, grading rules, moderation/approval and audit history; define controlled corrections and publication. |
| `SeekerGateway/Controllers/Library/LibraryIssueAndReturnController.cs` | Create/edit bind and persist the full circulation entity; record fields include book/member/issue/due/return dates. | Track physical copy/availability, enforce no invalid double-issue or return transitions, calculate overdue status/fees only by approved rules, and audit circulation changes. |
| `SeekerGateway/Controllers/Announcement/NoticeController.cs` | Notice grid loads notice rows and exposes title, publish date, target role and details; create/edit bind the full entity. | Scope notices to tenant, validate target audiences and publish windows, sanitize rich text, and distinguish draft/published/archived states. |

### Cross-cutting conclusions

- Several sampled CRUD controllers use direct entity binding and `EntityState.Modified`. This is an over-posting and state-integrity risk pattern that must be replaced with request DTOs and explicit allowed-field updates; runtime exploitability is not asserted here.
- Sampled grids query broad DbSets without a tenant filter visible in the action body. Since tenant ownership is mandatory for Junction LMS, tenant scope must be enforced by a trusted server-side context and checked on every related entity, not supplied as an arbitrary client parameter.
- Many actions catch exceptions and return `ex.Message` in response content. The rebuild should log diagnostic detail server-side with correlation IDs and return stable, non-sensitive error responses.
- A visible assignment file record does not prove a student submission workflow exists. Keep submission, resubmission, feedback, grading and progress as requirements to confirm rather than claiming they exist in the legacy app.

**Execution status:** Source inspection only. No routes were invoked, no exploit was attempted, and no build/test/runtime checks were run.

## 14. Deployment configuration and data-integrity spot-check

### Legacy configuration risks

- `SeekerGateway/Web.config` contains a SQL connection string with a privileged SQL Server login and a hard-coded password. The literal credential is deliberately not reproduced here. If the credential is live or reused anywhere, rotate/revoke it, inspect history and distributed copies, and replace it with a least-privilege identity delivered through an approved secret store/environment configuration. Editing the file alone does not erase Git history.
- The same config sets `customErrors` to `Off`, compilation debug to `true`, and targets .NET Framework 4.5.1. These are legacy reference findings, not a claim about any deployed environment. The rebuild must use supported runtimes, production-safe error handling, debug disabled in production, secure headers/cookies/TLS and environment-specific configuration validated by deployment checks.
- `Web.Release.config` removes the debug attribute but does not, in the inspected content, provide a concrete production connection-string override or replace the custom-error setting. Do not assume a Release transform makes the legacy config safe.
- No production host, live SQL Server, runtime configuration or actual credential validity was tested.

### Data integrity and domain rules surfaced by model spot-check

| Domain | Source evidence | Requirement to specify in rebuild |
|---|---|---|
| Student attendance | `StudentAttendance` stores StudentId and nullable boolean `IsPresent`; no attendance date/session field appears in the sampled entity. | Define date/session, statuses (present/absent/late/excused as approved), class/session scope, duplicate prevention, attendance edits and audit history. |
| Timetable | `ClassRoutine` links class, section, subject, teacher, weekday and start/end times. | Validate start before end; prevent class/section, teacher and room overlaps; verify the selected subject/teacher is valid for the class and tenant. |
| Exam marks | `ExamMark` links student, term, class, subject, section, mark, obtained mark and grade. | Define maximum marks and numeric precision, obtained-mark bounds, grading algorithm, duplicate result key, moderation and publication workflow. |
| Library circulation | `LibraryIssueAndReturn` links book/member with issue, due and optional return dates; mapping requires book/member and configures non-cascading deletes. | Define physical-copy inventory, issue/return state transitions, date validity, member eligibility and concurrent issue prevention. |

These are model-shape observations and required domain decisions, not assertions that all validation is absent elsewhere in the application.

**Execution status:** Static configuration/model inspection only. No secret was tested, no credential was used, and no host/database was contacted.

## 15. Discovery procedure and evidence rules

For each domain, inspect and reconcile:
- Controllers/actions and their call paths
- Views and browser-facing request/response shapes
- Models, validation, relationships and mapping configuration
- EF context and entity sets
- SQL schema and seed statements as reference artifacts
- Roles, menu permissions and any action/resource checks
- File, email, notification, payment and scheduled-job side effects
- Error handling, duplicate submission/idempotency and data integrity
- Relevant configuration, dependency versions and licensing notices

Record every finding with source path and symbol, purpose, inputs, actor/permissions, reads/writes, side effects, gaps, modern target, evidence required and status. A menu, controller, entity or SQL table alone does not prove a working feature.

### Status vocabulary

- **Not assessed**
- **Reference source found**
- **Partially implemented in reference**
- **Potential defect / risk**
- **Planned for rebuild**
- **Implemented — unverified**
- **Verified with evidence**
- **Decision required**
- **Out of scope (reason recorded)**

Never claim 100% completion until the declared scope, evidence and acceptance gates are complete. If a source search is limited, state its scope; “not found” is not proof of universal absence.

## 16. Test strategy

Use module-level and end-to-end acceptance tests rather than arbitrary line-by-line test creation.

For each module, define:
- Normal business journey(s)
- Validation and business-rule boundaries
- Authentication, role permission, tenant isolation and object-level authorization
- Persistence and relationship integrity
- Failure paths, retries, duplicate submissions and external dependency failure
- Relevant accessibility checks
- Regression scope based on shared architecture and risk
- Recorded test evidence, defects and unresolved limitations

Critical shared components (tenant resolution, authorization, authentication/recovery, financial writes, migrations and backup/restore) require broader regression because their impact crosses module boundaries. Do not label a test as passed unless it was actually run and results were observed.

## 17. Immediate work sequence

1. **Freeze the discovery baseline:** confirm branch safety and preserve `main`.
2. **Inventory reference source:** enumerate controllers/actions, views, models, mappings, SQL tables, configurations, dependencies and license notices.
3. **Build source-to-feature matrix:** link each discovered feature to its evidence and target module; identify duplicates, gaps and unverified assumptions.
4. **Define MVP and decisions:** separate must-have school/LMS workflows from optional modules and integrations.
5. **Lock architecture records:** tenant strategy, auth/recovery, module activation, database provider, file storage, deployment profiles and backup design.
6. **Update system-flow map and deployment runbook:** keep prerequisites, configuration, flows, risks and release gates synchronized.
7. **Implement one vertical slice at a time:** start with tenant-safe identity/configuration foundation, then a complete representative workflow; avoid isolated UI-only features.
8. **Verify and report:** run only justified tests, document actual results, and request owner decisions where rules are genuinely ambiguous.

## 18. Open decisions (do not silently assume)

- Shared database with tenant keys versus database-per-tenant; consider hybrid only if justified.
- Which database provider is supported first and which are later candidates.
- First-release role/persona matrix and whether users can hold multiple roles.
- Whether Junction LMS commercial subscription/plan enforcement is in scope for the first release.
- Exact grading, promotion, attendance correction, fee/refund, payroll and invoice-numbering rules.
- Required language(s), calendars and time-zone behavior.
- Email provider and recovery policy for users without registered email.
- Required integrations and their customer onboarding/credential ownership.
- RPO/RTO, backup retention, off-site storage and operator responsibility by hosting profile.
- Licensing and written rights for white-label, derivative works and redistribution.

## 19. Definition of done for Phase 1

Phase 1 discovery is complete only when:
- All in-scope source areas have a recorded inspection status.
- The source-to-feature matrix covers identified controllers/actions, views, models/mappings and SQL tables, with unresolved mappings called out.
- Product owner has approved MVP modules and critical business rules.
- Architecture decisions and unresolved decisions are documented.
- Security, accessibility, deployment, backup/restore and recovery requirements are reflected in the system-flow map and runbook.
- No unsupported claim is presented as verified behavior.
- No changes have been merged to `main` or deployed to production.

**Current phase status:** In progress. This document is a working register; the full audit and implementation have not been completed or runtime-verified.


## Identity and authorization audit update — role/menu controllers (static source review)

**Evidence reviewed:** `AccountController.cs`, `BaseController.cs`, `RoleController.cs`, `RoleUserController.cs`, `MenuController.cs`, and `MenuPermissionController.cs` on the discovery branch. No runtime request or exploit test was performed.

- The legacy login query compares the submitted password directly with `User.Password`; the registration action assigns the submitted password directly to that property. Rebuild authentication using a vetted identity stack and adaptive password hashing; do not migrate this credential implementation.
- `RoleController.RoleUserGetGrid` and `RoleController.MenuPermissionGetGrid` project user/permission data; the former role controller's `UserGetGrid` projection includes `c.Password`. Treat this as a confirmed sensitive-field projection in source. Whether a particular grid is reachable and rendered to an unauthorized viewer depends on the inherited controller hook, routing and views and remains unverified.
- Role, role-user, menu and menu-permission controllers expose CRUD-style actions over authorization configuration. The sampled actions bind posted entities and mark them modified, so the rebuild must use explicit DTOs/allow-listed fields, validate grants against the acting administrator's authority, and audit role/permission changes.
- `BaseController.Initialize` and `OnActionExecuting` suppress exceptions around authentication/menu authorization. The code also uses menu records as part of access checks. This creates a fail-open risk that must be tested, but source inspection alone does not establish a working bypass.
- The login action derives a role claim from the first role-user relation. Multiple-role semantics, missing-role handling, session invalidation after role changes and cache invalidation were not established by this review.
- Menu visibility is not authorization. Every endpoint, including grid, export, AJAX, file, background-job and direct URL/API paths, needs server-side policy and resource/tenant checks.

**Required modern acceptance cases (not yet run):** anonymous request to every protected route; authenticated user without permission calling actions directly; attempted role escalation; missing/duplicate role assignments; authorization-store/cache failure must deny by default; stale session after role revocation; sensitive-field response scan confirming passwords and secrets never appear; cross-tenant role/user/menu manipulation must be rejected.


### Additional account-lifecycle observations

- The legacy `register` GET/POST actions are present on `AccountController`; the POST assigns a fixed role ID and accepts a password without visible model validation or an anti-forgery attribute in the inspected action. Whether public registration is intended or route-restricted elsewhere has not been established. In the rebuild, customer user provisioning must follow an explicit policy; tenant users must never self-assign platform roles or module entitlements.
- The legacy `signout` action is a GET action. The modern application should use a state-changing POST with anti-forgery protection where cookie authentication is used, revoke/expire the session appropriately, and test CSRF and session invalidation.
- These are source-review findings only. No live endpoint was called and no exploitability claim is made.


## Entity and mapping spot-check — identity separation and financial boundaries

**Evidence reviewed:** `UserMap.cs`, `StudentMap.cs`, `RoleUserMap.cs`, `MenuPermissionMap.cs`, and `InvoiceMap.cs` under `SeekerGateway.DataAccess/Maping`. Static source review only.

- `UserMap` maps `User.Password` with a 100-character maximum and requires direct `Role`, `Designation`, `Gender`, `SalaryGrade` and `SalaryType` relationships. Authentication identity is mixed with staff/employment profile fields. The modern design should separate credential/account identity from staff profile and employment/payroll records.
- `StudentMap` separately maps `Student.Password` and a required `RoleId`, alongside school/class/section fields. Student profile data should not own credentials; student/guardian access should be represented through identity links and explicit relationship policies.
- `UserMap` has a direct `RoleId` relationship while `RoleUserMap` also models user-to-role associations. The legacy role model therefore has two apparent assignment mechanisms. Their runtime semantics and seed dependencies are unresolved; the rebuild must choose one canonical role-assignment model and test migration/provisioning rules.
- `MenuPermissionMap` allows optional menu and user references, requires a role, and configures cascade delete for the role relation. The effect of nullable or overlapping role/user grants on effective permissions needs explicit rules; do not carry implicit precedence forward.
- `InvoiceMap` requires a student, optionally references a payment method, and maps status and fee-head text. This mapping alone does not establish a payment transaction ledger, idempotency key, provider reconciliation, immutable receipt history, tenant ownership or accounting-grade audit trail.
- No live database was connected and no migrations/tests were run. These are design risks to resolve, not proof of runtime failure.

**Modern acceptance criteria:** account credentials are held only by the identity subsystem; role assignment has one canonical model; tenant and resource scopes are enforced in persistence/service boundaries; invoice issuance and payment settlement are distinct state transitions; payment callbacks are idempotent; financial corrections are audited rather than silently overwriting history.


## Controller/action and authorization spot-audit — first-pass matrix

**Evidence reviewed:** controller source for StudentController, UserController, StudentAttendanceController, UserAttendanceController, AssignmentController, ClassRoutineController, ExamMarkController, InvoiceController, MenuPermissionController, and BaseIdentity/BaseController. Static source review only; no endpoints or database were run.

| Domain / controller | Observed legacy action/data surface | Modern requirements and verification gate |
|---|---|---|
| Students | Index, grid, details, create/edit/delete patterns; grid projects profile/contact, guardian, class/section, role, registration and password fields | Student profile separated from identity credentials; tenant-scoped list/detail/write; field-level DTOs; guardian relationship access; no credential values in projections |
| Staff / users | Employee and user listing; grid includes staff profile/employment fields, account flags and password field; default filtering uses a role-name parameter or numeric RoleId > 4 | Explicit role and employment policies; no magic role-ID thresholds; least-privilege projections; staff profile, account state and payroll permissions separated |
| Student attendance | Grid exposes student and boolean IsPresent; create binds an entity and persists it | Define attendance status, date/session/class scope, uniqueness, correction/approval and audit rules; validate student belongs to tenant/class; prevent duplicate records |
| Staff attendance | Grid exposes user and boolean IsPresent; entity-bound create and persistence pattern | Define shifts/leave/attendance states if in scope; tenant/resource scoping; duplicate prevention, correction history and permission matrix |
| Assignments | Grid includes title, class, subject, deadline, file, note and academic session; upload helper writes under application Uploads | Treat teacher assignment creation separately from student submissions, feedback and grading; enforce class/subject ownership; file type/size/content validation, safe storage, download authorization and non-leaking errors |
| Timetable / class routine | Class, section, subject, teacher, weekday, start/end time and room are exposed; entity-bound create pattern | Validate class-section-subject-teacher consistency, time ranges and conflicting teacher/room/class schedules; tenant scope and audit changes |
| Exam marks | Grid includes student, exam term, class, subject, section, obtained/full marks, grade and remark; entity-bound create pattern | Server-side mark bounds and enrollment checks; grading policy/version; draft/submit/approve/publish lifecycle if required; prevent duplicate marks and audit corrections |
| Fee invoice | Grid exposes student, date, payment method, subtotal, discount, status, due, total and fee-head text; create persists an invoice entity | Separate invoice issuance from payment transactions and reversals; derive totals server-side; immutable receipt/audit trail; idempotent payment processing; tenant ownership and reconciliation |
| Menu / permissions | Menu permission CRUD exposes role, optional user, menu and CRUD flags. BaseController.OnActionExecuting attempts to resolve menu grants, but wraps the overall check in a broad exception handler | Menu visibility must never be the security boundary. Implement centralized server-side authorization policies, default-deny behavior and resource/tenant checks; define role-vs-user grant precedence; test every endpoint and HTTP verb. Broad exception suppression in legacy authorization is a high-priority review signal, not proof by itself that a bypass is exploitable |

### Cross-cutting observations from this sample

- The sampled grid actions commonly serialize full-table query results and return them as JSON; the student/staff projections explicitly include password fields. Rebuild must use purpose-specific response DTOs and tenant-filtered pagination rather than exposing persistence entities.
- The inspected create actions often accept an ORM entity as a request model. This creates over-posting risk unless the binding surface is constrained; the rebuild should accept validated command DTOs and set protected ownership/audit fields server-side.
- BaseController uses menu CRUD flags as part of action handling and catches exceptions around the overall authorization check. Static inspection cannot establish the exact runtime outcome for every route, inherited filter or AJAX call. A complete route-by-route authorization matrix and negative tests remain mandatory.
- No controller in this sample demonstrates a tenant predicate in the displayed query. That is not a complete proof that no other layer adds scope, but the modern design must make tenant scoping explicit and centrally testable.
- Controller naming and a CRUD screen do not prove a complete user workflow. In particular, an assignment record is not proof of student submission/feedback, and an invoice record is not proof of a payment ledger.

### Next audit gates

1. Finish controller/action inventory across all controller folders, including GET/POST verbs, uploads/downloads, exports, AJAX endpoints and inherited authorization behavior.
2. Map each action to roles, tenant scope, data sensitivity and module entitlement; record unresolved evidence instead of assuming permissions from menu names.
3. Inspect corresponding views and model validation for student/staff attendance, assignment submission, exams and finance; identify UI-only rules that require server enforcement.
4. Define acceptance journeys and negative tests from business workflows, then run only after the modern implementation and test environment are ready. No tests are claimed as run in this discovery pass.


## Controller/action audit — second domain sample

**Evidence reviewed:** SalaryPaymentController, ExpenseController, PromotionController, ExamScheduleController, AppSettingController and MyDocumentController. Static source inspection only.

| Domain | Directly observed in inspected controller | Rebuild requirements / open questions |
|---|---|---|
| Payroll | Salary payment grid exposes salary grade, basic pay, allowances, deductions, gross/net, overtime, bonus, penalty, month, payment method and expense ledger head | Define payroll period and employee linkage; establish server-owned calculation rules, rounding, approval, payment/reversal state, restricted payroll permissions and immutable audit. Do not trust client-supplied gross/net totals. |
| Expenses | Expense grid exposes ledger head, payment method, amount, date, running year and note | Define accounting period/tenant, valid ledger relationships, authorization thresholds, attachment/receipt requirements, reversal/correction behavior and reports; validate amounts and period state server-side. |
| Promotion | Promotion grid links student, source/destination academic sessions and classes, destination section/roll and an exam-mark remark | Define eligibility, repeat/skip/graduate rules, destination capacity and roll-number uniqueness; make bulk promotion transactional, previewable and auditable with a safe rollback/correction process. |
| Exam scheduling | Schedule grid exposes term, class, subject, date, start/end time, room and note | Validate term/class/subject consistency, nonnegative duration, room/teacher/student conflicts, and publish/change notifications. |
| School configuration | App settings grid exposes school identity/contact, currency/symbol, language, logo, academic year, location, social links and footer | Split platform configuration from tenant-owned school settings. Apply tenant scope and audit changes; define localization/currency semantics and safe logo/file handling. Secret values must not be stored or returned as ordinary settings. |
| Documents | MyDocument grid exposes optional user/student association, title, file name, extension and size | Define private ownership and sharing rules, tenant-scoped metadata, malware/content checks, storage abstraction, safe download authorization, retention/deletion and audit. A file identifier must not grant access by itself. |

### Additional cross-cutting design constraints

- Payroll and expense amounts must be calculated/validated server-side and changes must be traceable. The legacy grid fields do not establish correct formulas or accounting controls.
- Promotion should be a domain operation, not an unrestricted row insert: it can change a student's academic placement and therefore needs eligibility validation, transaction boundaries and an auditable result.
- School branding/configuration and platform-wide settings are different security scopes. The customer-facing school administrator must never gain platform Super Admin controls by editing generic settings.
- File metadata is not proof of safe file content or authorization. The modern storage service must enforce tenant/resource authorization on every upload, preview and download, regardless of local disk or cloud provider.
- These are requirements derived from inspected controller fields and patterns, not claims that every listed workflow exists or is broken in the legacy runtime. Related models, views, routes and inherited policies still require review.


## Controller/action audit — family access, exam attendance, notices and configuration

**Evidence reviewed:** GuardianController, VisitorController, ExamAttendanceController, ExamSuggestionController, NoticeController, NewsController, FeesHeadController, and SettingController. Static source review only.

| Domain | Source evidence observed | Modern acceptance requirements |
|---|---|---|
| Guardian / family records | Guardian grid projects contact/address, profession, relation, profile/about fields and a Password property | Treat guardian contact and family links as sensitive; remove credentials from all projections; enforce guardian-to-student relationship checks for every student record, document, invoice, attendance and result endpoint |
| Visitor register | Grid returns visitor identity/contact, origin, intended staff member, reason, remarks and visit date | Limit visibility to authorized office/security staff; define retention and deletion; avoid broad exports; audit access to sensitive visitor logs |
| Exam attendance | Grid projects student, exam term, subject, present flag and audit fields | Validate the student is eligible for that exam/subject and within the tenant; define duplicate keys, correction authority and reconciliation with published exam results |
| Exam suggestions | Records contain title, exam term, class, subject, suggestion text and note | Define intended audience and visibility; ensure student-facing content is only published to the correct class/term; sanitize rich text and audit publication/edit history |
| Notices / news | Notice grid contains title, publish date, role-target field and details; news grid includes title/date/image/text | Distinguish draft, scheduled and published states; enforce audience targeting server-side, tenant ownership, safe rich-text/media handling and publication audit. A role label in a row does not by itself prove correct delivery or access control |
| Fee heads | Grid contains fee-head name, amount and note | Define fee-head lifecycle, effective dates and whether amount is a default versus a binding charge; preserve historical invoice amounts when fee configuration changes; tenant-scope every fee head |
| Generic settings | Setting grid exposes key, value and group as ordinary fields | Do not use generic settings as a secret store. Classify keys, allowlist editable values, restrict platform settings to Super Admin, scope school settings to their tenant and audit security-relevant changes |

### Confirmed source-level sensitive-data exposure in this sample

GuardianController.GetGrid explicitly includes Guardian.Password in its projected output. This is a source-level finding, not proof that an unauthenticated user can reach the action; effective exposure depends on routing, inherited authorization, deployment configuration and runtime behavior. The rebuild requirement is unconditional: no API response, grid, export, log or error payload may expose a credential, password hash, reset token or authentication secret.

### Cross-cutting authorization rules to carry into the route matrix

- Guardian access must be relationship-based, not merely “logged in” or “guardian role.” A guardian may access only the student records explicitly linked to that identity and allowed by product policy.
- Role-targeted notice delivery must check tenant, publication state, audience, and individual/resource permissions on the server; hiding a link is not access control.
- Generic key/value settings are a potential privilege boundary. Module allocation and platform-wide configuration remain Super Admin responsibilities; school administrators cannot grant modules or change platform security settings.
- Retention, export and audit requirements apply to visitor logs, family data, student documents, exam records and finance records. Retention periods and local legal requirements remain product decisions to confirm, not assumptions made by this audit.


## Optional operations and communications — evidence status refinement

**Evidence reviewed:** HostelController, NotificationController and related previously inventoried model/controller directories. Static source review only; controller path/name mismatches in this repository mean some controller files were not found at the expected paths, so no claims are made about their action implementations without matching source evidence.

- Hostel controller exposes a grid for hostel name/type, address and contact details. This confirms a hostel master-data surface, not a complete accommodation workflow. Room occupancy, capacity enforcement, student allocation, move-out, fees, safeguarding and tenant ownership require model/view/action review.
- Notification controller exposes notification records with table name, table ID, details and a process URL. A stored notification row does not prove delivery, authorization or safe deep-link behavior. Modern notifications should reference typed domain events/resources, enforce authorization again when opened, avoid exposing sensitive details in payloads, and track delivery/read/failure state only where the product requires it.
- The legacy project has email-related controller/model areas, but expected controller paths for message/attachment files did not resolve in this branch. Their actual endpoints and delivery behavior remain unverified; do not infer email delivery, attachment security or notification-provider support from folder names.
- Library, transport and hostel module names indicate potential domain areas, but inventory alone is not evidence of end-to-end workflows. Each optional module needs explicit entitlements, data model, authorized actions, failure behavior and acceptance journeys before being marked complete.
- Optional modules must be safe when disabled: API calls, background work, navigation, exports, files and integrations must all respect the tenant entitlement. Hiding a menu entry is insufficient. Re-enabling a module must restore only implemented, configured functionality and must not bypass authorization or data migration checks.

**Evidence limitation:** Static reads of individual controllers are partial samples. The complete route table, all HTTP verbs, global filters, inherited controller behavior, views, file download routes, background jobs and runtime authorization still need a systematic pass. Findings should be marked confirmed, suspected or not verified rather than presented as runtime conclusions.

## Additional controller evidence — library, transport, email and routing (static source review)

The actual controller paths have been resolved by listing the repository directories; earlier failed attempts used incorrect guessed filenames and should not be read as evidence that these modules are absent.

- `SeekerGateway/Controllers/Library/LibraryBookController.cs` exposes book catalogue metadata (title/identifier/ISBN/edition/author/language/price/quantity/location/cover image). `LibraryIssueAndReturnController.cs` links a book and member with issue/due/return dates. Copy-level inventory, renewals, reservations, fines, duplicate prevention and tenant scoping are not established by these reads.
- `SeekerGateway/Controllers/Transport/TransportRouteController.cs` exposes route title/start/end/fare/assigned vehicle; `TransportVehicleController.cs` exposes vehicle number/model, driver, licence, contact and note; `TransportMemberController.cs` links a route to optional user/student records. Capacity, driver credential expiry, assignment conflicts, billing and tenant isolation remain unverified.
- `SeekerGateway/Controllers/Email/EmailMessageController.cs` grid projection includes the full message body (`MailText`) along with subject, sender and approval-related fields. `EmailMemberController.cs` records recipient/read state; `EmailAttachmentController.cs` records file URL and soft-delete state. These are source records only: external email delivery, approval enforcement, retries, recipient authorization and delivery receipts are not verified. Modern list APIs should not return full message bodies by default.
- `SeekerGateway/Controllers/FileManager/MyDocumentController.cs`, library cover uploads and email attachment uploads write through a shared helper to `~/Uploads`. The helper's filename generation, content validation, size limits, malware scanning and protected-download behavior were not verified. Do not assume file extensions or stored URLs are safe.
- `SeekerGateway/App_Start/RouteConfig.cs` uses a conventional `{controller}/{action}/{id}` MVC route. `FilterConfig.cs` registers `HandleErrorAttribute`; this global error filter does not itself establish authentication/authorization. Each controller inherits `BaseController`, but its effective route/action authorization still needs tracing across initialization, action filters, menu permission logic and error paths.
- The sampled grid actions commonly materialize full tables using `ToArray()` before projecting string-array JSON. Create/edit actions commonly bind ORM entities directly and may return exception messages. Modern endpoints require pagination, request DTO allowlists, tenant-scoped queries, server-side relationship validation and non-sensitive error responses.

**Evidence boundary:** these are static source observations. No routes were invoked, no HTTP authorization tests were run, no email was sent, no file upload was executed, and no database was connected. Continue route-to-role-to-module-to-tenant mapping before assigning exposure or exploitability conclusions.


## Governance clarification — single working branch and phase merge policy (2026-11-26)

The owner’s explicit operating instruction is the controlling branch workflow: maintain exactly one working branch, `work/legacy-mysql-local-setup`, in addition to `main`. All phases continue on this same working branch; do not create separate phase/feature branches. A phase may be merged into `main` only after its complete exit gate is evidenced and the owner’s phase sign-off is obtained; then continue the next phase on the same working branch. No force-push/history rewrite, and no deletion or merge of historic branches without explicit approval. This clarifies DEC-014: no merge occurs before the applicable phase gate and owner sign-off.


## Phase 1 module-to-evidence reconciliation — consolidated status (2026-11-26)

This section consolidates the source inventory and focused reviews recorded above. It is a **discovery coverage/status register**, not an approval of release-one scope and not proof of end-to-end legacy runtime behavior. "Source found" means the named legacy records/controllers/mappings were inspected at source level. Unless explicitly stated otherwise, modern production implementation and runtime acceptance are **NOT VERIFIED / NOT RUN**.

| Domain | Legacy evidence located/reviewed | Confirmed source-level observations | Required modern acceptance / unresolved gate | Discovery disposition |
|---|---|---|---|---|
| Platform / tenant lifecycle | Tenant/branch searches; schema and EF context; settings and role controllers | No tenant key or tenant query filter was identified in the reviewed legacy schema/context; platform-vs-school boundary is a new-system requirement | Owner must choose tenancy storage topology; define tenant lifecycle, trusted resolution, platform support access, entitlement lifecycle and cross-tenant negative tests | Legacy tenant feature **not evidenced in inspected scope**; modern tenant foundation **planned, not implemented/verified** |
| Authentication / identity / roles | Account, User, Student, Guardian, Role, RoleUser, Menu, MenuPermission, BaseController, OWIN/bootstrap and related views | Plaintext password compare/storage patterns and password-bearing projections found; direct RoleId and RoleUser coexist; menu-based checks and broad catches exist | Role/persona matrix, multi-role precedence, provisioning/recovery, session revocation, default-deny resource policies, CSRF, credential-free DTOs and direct-route negative tests | Static source findings recorded; runtime authorization **NOT RUN** |
| School profile / academic setup | Classes, Section, Subject, SessionYear, Setting, AppSetting, reference masters, mappings | School settings, academic-year/class/section/subject and master-data CRUD source exists | Approve mandatory MVP setup; define academic-year transitions, numbering, locale/timezone, master ownership and change history | Reference CRUD found; rules and complete workflow **PARTIAL / OPEN** |
| Admissions / students / guardians | Student, Guardian, Visitor controllers, views, models and mappings | Student/guardian profile and related child-grid surfaces exist; password fields occur in sampled projections/forms; relationship ownership checks not established | Admission identifiers, guardian-to-student relationship authorization, duplicate handling, transfers/withdrawals, imports, retention and credential/profile separation | Source found; end-to-end admission and family access **OPEN** |
| Staff / HR / payroll | User, UserAttendance, Designation, SalaryGrade/Type, SalaryPayment | Staff profile/attendance and salary component records exist; role filtering includes legacy magic role conventions in reviewed code | Decide HR/payroll scope; define employment lifecycle, shifts/leave, payroll formulas, rounding, approvals, period locks, statutory rules and restricted access | Reference source found; scope and rules **DECISION REQUIRED** |
| Attendance | StudentAttendance and UserAttendance controllers, views, mappings | Attendance records include student/user and presence flag; sampled grids materialize records broadly | Define daily vs period attendance, status taxonomy, session/date uniqueness, correction/approval/locking, guardian visibility, audit and duplicate prevention | Reference source found; business rules **DECISION REQUIRED** |
| Timetable / teaching / learning | ClassRoutine, Syllabus, Assignment, classes/subjects and associated views | Routine and syllabus CRUD exists; assignment metadata/file flow found; no proof of student submission/feedback workflow from inspected source | Define timetable conflict/availability rules; LMS content, assignment submission/resubmission, late policy, feedback, grading, progress and student/teacher journeys | Reference source **PARTIAL**; LMS workflow requirements need owner validation |
| Exams / results / promotion | ExamTerm, ExamSchedule, ExamAttendance, ExamMark, ExamGrade, ExamSuggestion, Promotion, CertificateType | Exam setup, marks, attendance, grade bands, promotion and certificate records exist; mappings show relationships/cascade behavior | Define grading boundaries/weightings, moderation, publication/locking, correction/versioning, exam eligibility, promotion eligibility/capacity/transactionality and report cards | Reference source found; domain rules and complete result lifecycle **OPEN** |
| School fees / finance | FeesHead, Invoice, PaymentMethod, LedgerHead, Income, Expense, SalaryPayment, EF mappings | Invoice stores totals/status/due fields; no dedicated payment transaction ledger is established by the inspected Invoice model; income/expense/payroll CRUD exists | Define currency/precision, invoice numbering, line items, server calculations, partial payment allocation, receipts, refunds/reversals, idempotency, approvals, period close and reconciliation | Reference CRUD found; financial lifecycle **DECISION REQUIRED** |
| Junction SaaS subscription billing | No verified legacy SaaS subscription domain in reviewed controller/schema inventory | Must remain distinct from school fee collection | Decide first-release scope, plans, entitlement rules, billing provider, invoicing/tax jurisdiction and webhook/reconciliation controls | **PRODUCT DECISION REQUIRED**; not to be inferred from school finance |
| Library | LibraryBook, LibraryMember, LibraryIssueAndReturn and mappings | Catalogue/member/circulation source exists; ownership links are optional in sampled mappings; book copy inventory semantics not established | Decide module scope; define copy/barcode inventory, issue/return/renewal/reservation, fines, lost/damaged, stock reconciliation and member authorization | Reference source found; operational rules **OPEN** |
| Transport | TransportRoute, TransportVehicle, TransportMember and mappings | Route/vehicle/member records exist; TransportMember requires Route and cascades on route delete; User and Student links independently optional | Decide module scope; define stops, vehicle/route capacity, driver assignments, effective dates, student allocation, fee linkage and history-safe reassignment | Reference source found; capacity/ownership rules **OPEN** |
| Hostel | Hostel, HostelType, HostelRoom, HostelMember and mappings | Room/member records exist; HostelMember requires Room and cascades on room delete; User and Student links independently optional | Decide module scope; define beds, occupancy, allocation/transfer, capacity, charges, incident records and history-preserving room changes | Reference source found; occupancy rules **OPEN** |
| Communications / notices / events / notifications | Notice, News, Event, Holiday, Notification, EmailMessage, EmailMember, EmailAttachment | Records/controllers exist; email message grids expose body/recipient-related fields; notification rows include recipient and deep-link fields | Define draft/publish/audience, recipient resolution, authorized deep links, delivery/retry/idempotency, channel/provider configuration, privacy and retention | Reference source found; delivery and audience enforcement **NOT VERIFIED** |
| Documents / uploads | MyDocument, Assignment, Syllabus, profile, News/Event, LibraryBook, AppSetting, ExamSuggestion, EmailAttachment upload call sites | Multiple controllers write to shared `~/Uploads`; upload helper implementation is in compiled dependency; sampled owner IDs are caller-editable/optional | Private tenant-scoped storage, content/type/size checks, malware policy, safe filenames, authorization on upload/preview/download/export, retention and audit | Call sites found; helper guarantees and runtime file access **UNKNOWN / NOT RUN** |
| Reports / exports / dashboards | Home/dashboard and controller grids/export controls; role-related grids | Broad table materialization and cross-domain aggregates appear in reviewed actions; password/message/financial data appears in selected projections | Inventory every report/export; define role/tenant/module/resource scopes, pagination, data minimization, reconciliation and export audit | Partial source review; exhaustive report/action matrix **OPEN** |
| Localization / accessibility / mobile | Requirements and UI assets; no complete accessibility/mobile audit | No evidence sufficient to claim WCAG conformance or native mobile capability | Decide languages/calendars/timezones and responsive-web vs native-app scope; run automated plus manual WCAG 2.2 AA checks on implemented workflows | Accessibility target **PLANNED**; mobile **DECISION REQUIRED** |
| Backup / restore / deployment / operations | Project/configuration/dependency files and deployment notes | Legacy config and provider mismatches reviewed; no modern production hosting/backup proof | Verify each hosting profile, secrets, TLS, persistent storage, DB+file backup consistency, RPO/RTO, restore drills, monitoring and rollback | Requirements documented; operational verification **NOT RUN** |
| Audit / security / privacy / licensing | Auth pipeline, controllers, mappings, uploads, project/license artifacts sampled | Several high-risk static patterns identified; no security certification or full license-rights determination | Threat model, data classification/retention, audit events, incident process, jurisdiction/legal applicability and written redistribution/white-label rights | Static risk register open; legal/security sign-off **REQUIRED** |

### Evidence coverage limits and Phase 1 blockers

1. **Controller files are not action-level closure.** The 65 legacy MVC controller files have been inventoried and reconciled to the project compile inventory, but the action-by-action matrix remains open. HTTP verb, route, inherited/global filters, actor, module entitlement, tenant predicate, resource ownership, DTO fields, side effects and failure behavior must be recorded for every action, including AJAX, upload, download and export paths.
2. **Views are not exhaustively paired.** Focused view and caller traces exist for high-risk flows, but a complete controller-action-view-JavaScript pairing and request serialization/anti-forgery proof is not yet available. The compiled AJAX/upload helper behavior remains unknown.
3. **Schema comparison is static.** The reviewed EF6 migration and generated MySQL SQL agree on the recorded table/column/FK name counts, but no disposable database migration/catalog test has been run. This is not a live schema or provider-compatibility result.
4. **Business behavior is not inferred from CRUD.** Invoices do not prove a payment ledger; assignment metadata does not prove learner submissions; exam/attendance/promotion rows do not settle academic policy; library/transport/hostel records do not settle inventory or capacity behavior.
5. **Modern implementation status remains separate.** The React demo and API scaffold are not production workflows. Tenant middleware artifacts previously identified as premature/unverified are not evidence of tenant security. No production authentication, tenant isolation, persistent domain APIs, complete workflows or deployment are verified.
6. **Runtime evidence is outstanding.** No legacy or modern end-to-end runtime test, live DB catalog inspection, provider migration test, authorization negative suite, file-upload abuse test, backup/restore drill or deployment-profile verification is claimed here.

### Phase 1 exit-gate checklist (current result)

| Exit requirement | Current result | Closure evidence still required |
|---|---|---|
| All in-scope source areas have inspection status | **PARTIAL** | Path-level disposition for remaining first-party source, non-MVC endpoints, jobs, exports, downloads and integrations |
| Controller/action/view/model/schema traceability | **PARTIAL** | Complete route/action and caller matrix; unresolved links explicitly listed |
| MVP modules and priorities approved | **OPEN — OWNER DECISION** | Signed must-have / optional / excluded module list |
| Critical roles and business rules approved | **OPEN — OWNER DECISION** | Role/action/resource matrix and approved academic, finance, HR and operations rules |
| Architecture decisions documented | **PARTIAL** | Resolve tenancy topology, identity/recovery, provider/hosting constraints and operational ownership where required |
| Security/accessibility/deployment/backup requirements synchronized | **PARTIAL** | Complete control/acceptance register and deployment/restore runbook with owners and evidence plan |
| No unsupported verification claims | **PASS FOR THIS REGISTER UPDATE** | Maintain explicit static vs runtime labels in subsequent work |
| Phase owner sign-off | **NOT REQUESTED / NOT GRANTED** | Owner reviews and approves the completed Phase 1 evidence package |

**Phase 1 status remains IN PROGRESS.** This matrix does not approve or exclude any module beyond decisions already recorded, does not authorize application implementation ahead of the roadmap gates, and does not close Phase 1. No build, tests, database operation, migration, merge or deployment was performed for this reconciliation.


## First-party endpoint, export, helper and integration surface reconciliation (2026-11-27)

### Web API and route surface
- Re-read `SeekerGateway/SeekerGateway.csproj` (65 MVC controller Compile entries; project targets .NET Framework 4.6.2), `App_Start/WebApiConfig.cs` and `Global.asax.cs` on the approved single working branch.
- `Global.asax` registers `GlobalConfiguration.Configure(WebApiConfig.Register)`; `WebApiConfig` enables attribute routes and registers conventional `api/{controller}/{id}`.
- Repository code search for `ApiController` and `HttpResponseMessage` returned no indexed matches. Combined with the 65 controller Compile entries (all previously inventoried as MVC Controller/BaseController classes), this provides evidence that no first-party Web API controller is present in that compiled controller set. It is **not** proof that no dynamically loaded, external, generated or otherwise unindexed endpoint exists.
- No Web API authentication/authorization filters are registered in the inspected `WebApiConfig`. The API route registration alone does not establish an actual endpoint or its reachability. API endpoint inventory remains **NOT VERIFIED / NO CONTROLLER FOUND IN REVIEWED SOURCE SET**.

### Exports, reports and downloads
- Re-inspected Student and Invoice list views. Both configure DataTables Buttons with `copyHtml5`, `excelHtml5`, `csvHtml5`, `pdfHtml5` and `print`; sampled Role, User, Menu, Notice, Event and other list views show the same client-side export pattern.
- The inspected export controls operate on the table data already returned to the browser; this is evidence of client-side table export, not a separately authorized server-side export/download endpoint.
- The Student table explicitly includes a Password column and its corresponding grid projection was previously found to include Student.Password. Client-side export therefore inherits the sensitivity of the underlying grid response; hiding a column in the UI is not a data-access control.
- Earlier targeted source searches did not locate a dedicated MVC FileResult/FileStreamResult/FileContentResult action. That search was not exhaustive across every action and compiled helper, so dedicated download coverage remains **OPEN**. Shared `~/Uploads` references and private-download authorization requirements remain in the existing upload audit.

### Compiled helper dependency and external integration clues
- The project references `packages/MicrosoftHelper/MicrosoftHelper.dll`; its XML documentation is present but does not include implementation source.
- The XML documentation enumerates `StarkAjaxFormSubmiter` overloads, `StarkFileUploaderCSharp`, DataTable helpers, and `ExchangeRateFromAPI` / `GetMaxMindOmniData`. It describes exchange-rate conversion and IP-to-country lookup capabilities, but does not establish provider URLs, authentication, TLS behavior, data handling, error handling or whether these methods are called in active workflows.
- The same helper XML documents legacy `System.Data.SqlClient.SqlConnection` helper methods. These are dependency capabilities only; their active call sites and runtime use have not been established.
- Source-index searches for Hangfire, Quartz, BackgroundService, Task.Run, SmtpClient, SendGrid, Twilio, WhatsApp and HttpClient returned no indexed matches. The project package list reviewed does not show a dedicated background-job or messaging-provider package. This is **negative search evidence only**, not proof that no scheduled work, SMTP, HTTP integration or job exists (framework APIs, indirect dependencies, scripts and unindexed files may still be involved).
- The legacy package manifest confirms ASP.NET Web API 5.0.0 and old OWIN/social-provider packages (Facebook, Google, Microsoft Account and Twitter). Package presence does not establish that OAuth providers are configured or usable; provider credentials/configuration and login flows remain unverified.

### Modern acceptance and open traceability
1. Build a definitive endpoint inventory from compiled and dynamically loaded assemblies, including MVC, API, static file middleware, webhooks and any future background workers.
2. Define each export/download as an explicit server-side use case with tenant, actor, module, resource and field-level authorization; apply bounded queries, sensitive-field exclusion, audit events and retention controls.
3. Treat client-side DataTables exports as disclosure of every field delivered in the grid response. DTO minimization must happen before data reaches the browser.
4. Inventory every external integration by call site, provider, purpose, data classification, credentials/secrets, timeout/retry/idempotency, consent/legal basis, failure handling and tenant boundary.
5. Do not carry forward helper DLL behavior by assumption. Replace legacy compiled helpers with owned, testable services only after the requirements and compatibility are approved.
6. Add integration tests for unauthorized exports/downloads, cross-tenant files, sensitive columns, provider timeouts/retries and background-job tenant context once those features are in approved scope.

### Status and verification boundary
- Web API route registration: **CONFIRMED IN SOURCE**; first-party API controller: **NOT FOUND IN REVIEWED COMPILED MVC SOURCE / NOT EXHAUSTIVELY VERIFIED**.
- Client-side export controls: **CONFIRMED IN SAMPLED VIEWS**; all views and server-side export/download endpoints: **OPEN**.
- Compiled helper API names: **CONFIRMED FROM XML DOCUMENTATION**; helper implementation, call sites and provider behavior: **UNKNOWN / NOT VERIFIED**.
- Background-job and messaging integration searches: **NO INDEXED MATCHES**; absence is not proven.
- No build, runtime, HTTP, browser, database, upload/download or provider tests were run. No application code or database was changed. Phase 1 remains **IN PROGRESS**; no merge to `main` was performed.


## View-level grid, export and public-upload reference sweep (2026-11-27)

### Sampled first-party list views rechecked on the working branch
The following Razor list views were fetched directly from `work/legacy-mysql-local-setup` and their script/configuration references inspected:
- `Views/Student/Index.cshtml` → `/Student/GetGrid`
- `Views/Guardian/Index.cshtml` → `/Guardian/GetGrid`
- `Views/User/Index.cshtml` → `/User/GetGrid/Admin`
- `Views/Role/Index.cshtml` → `/Role/GetGrid`
- `Views/EmailMessage/Index.cshtml` → `/EmailMessage/GetGrid`
- `Views/MyDocument/Index.cshtml` → `/MyDocument/GetGrid`
- `Views/LibraryBook/Index.cshtml` → `/LibraryBook/GetGrid`
- `Views/Assignment/Index.cshtml` → `/Assignment/GetGrid`
- `Views/EmailAttachment/Index.cshtml` → `/EmailAttachment/GetGrid`

All nine sampled list views configure browser-side DataTables buttons for Excel, CSV, PDF and Print; the Student, Guardian, User and Role samples also expose Copy. These are concrete view-to-grid caller links, but not a complete inventory of all list views or all actions. The User grid's `Admin` route segment is a filter argument in the UI, not evidence of an authorization boundary.

### Upload path exposure in rendered views
- Student, Guardian, User, MyDocument, LibraryBook, Assignment and EmailAttachment sampled grids render image/file references using direct `/Uploads/` URLs.
- Shared `_Layout.cshtml` renders the configured logo from `~/Uploads/@Env.GetSiteSettings().Logo`.
- This confirms that at least these UI flows expect uploaded assets to be directly addressable under the web application path. It does not prove IIS/static-file runtime reachability or disclose the exact authorization behavior of a deployed server; those remain **NOT RUNTIME VERIFIED**.
- Combined with previously inventoried controller upload writes to `Server.MapPath("~/Uploads")`, this establishes a legacy public-path coupling that the rebuild must not silently reproduce for private student, guardian, staff or document records.

### Security and modern acceptance
1. Grid response DTOs must exclude secrets and private fields before they reach the browser; browser column visibility/export configuration is not authorization.
2. Private documents and sensitive profile files must use opaque storage keys and authorized download/preview endpoints; public static URLs are only for explicitly public assets.
3. Each grid must apply tenant, actor, module and resource policies before query execution, with bounded server-side pagination and field minimization.
4. Every export must inherit the same policy as the underlying report and record export actor, scope, time and data classification where required.
5. Complete the path-level view-to-action matrix for every first-party view, including modal/partial views, AJAX callbacks, nested grids and upload forms.

### Status
- Nine high-value list-view caller paths: **STATICALLY INSPECTED**.
- Client-side export configuration in those nine views: **CONFIRMED**.
- Direct `/Uploads/` references in seven sampled grids plus shared layout: **CONFIRMED**.
- All list views, every JavaScript callback, all download endpoints and effective static-file authorization: **OPEN / NOT VERIFIED**.
- No runtime/browser/HTTP/upload/download tests, build or database operations were performed. Phase 1 remains **IN PROGRESS**.

## 14. Razor composition, nested-grid and client interaction trace (2026-11-27)

**Scope and evidence:** Static source inspection on `work/legacy-mysql-local-setup`. This batch fetched the branch versions of `Views/Role/MultiViewIndex.cshtml` (blob `5ed77e37d6881cb814ed1f83ea1237b29230b258`), `Views/Student/MultiViewIndex.cshtml` (`4aa463f01886d0b664183a4c18f9b6334ac655dc`), `Views/Guardian/MultiViewIndex.cshtml` (`ed4be3f15e9bfa3edf50edd50f26aacc634295b7`), `Views/Visitor/MultiViewIndex.cshtml` (`0c9c630673c12db46a9d99ed319c56eb2e23c827`), `Views/Hostel/MultiViewIndex.cshtml` (`dc60250ad96d7ad02e142a82bb983fcbf5ddad8e`), `Views/EmailMember/MultiViewIndex.cshtml` (`67fa4c7225e41cf3e32cdcca248993bcc45fa1f6`), `Views/Home/Index.cshtml` (`0f61031ca9295c212f65518ea2d2da3f005387bc`), shared layout and shared header script files. Search results are used as discovery leads only; all cited view files above were fetched from the working branch.

### Confirmed UI-to-endpoint relationships
- Role multi-view contains seven nested grids: RoleUser, MenuPermission, User, Guardian, Student, Notice and Event, each calling a dedicated `GetGrid`-style action with `ViewBag.IsWorking` appended to the URL. Its create links load RoleUser, MenuPermission, User, Guardian, Student, Notice and Event forms through the custom `StarkAjaxLink` helper.
- Student multi-view contains nine nested grids: StudentAttendance, ExamAttendance, ExamMark, Promotion, LibraryMember, TransportMember, HostelMember, MyDocument and Invoice. Each URL passes the current student route value; related create links use `StarkAjaxLink`. Student form also uses AJAX dropdown-create helpers for Guardian, Role, Gender, Classes and Section.
- Guardian multi-view contains a Student child grid with the current guardian route value and an AJAX create link for Student; its dropdown-create helper is used for GuardianRelation and Role.
- Hostel multi-view exposes a HostelRoom child tab; sampled Visitor and EmailMember multi-views have no additional child-grid tab.
- These are UI route relationships only. They do not prove server-side ownership, tenant scoping, or authorization of parent/child records; previous controller audit recorded those as open risks.

### Shared UI and JavaScript findings
- Sampled multi-view pages invoke `Layout/DTMultiViewOtherCssJs`; the shared layout invokes `Layout/HeaderCssJs`. This confirms shared script injection points, not the helper's implementation.
- `Views/Layout/HeaderCssJs.cshtml` installs global jQuery `ajaxSetup` callbacks that only show/hide the loader. No anti-forgery header injection is visible in that shared setup. The custom AJAX form/link/dropdown helpers are compiled in `MicrosoftHelper.dll`; multipart encoding, anti-forgery token transport, response parsing and failure behavior remain unknown.
- `Views/Home/Index.cshtml` contains an app-authored `BindLastRegister(days)` function that POSTs `lastDay` to `/Home/LineChart`. This is a distinct dashboard data endpoint and must be included in API authorization, tenant-scoping, bounded aggregation and privacy review.
- Searches for `$(document).ready`, `$.ajax(`, `XMLHttpRequest`, and custom AJAX helper call sites also returned vendor-library matches (jQuery, CKEditor, FullCalendar, unobtrusive AJAX and validation libraries). Those vendor hits are not evidence of app-owned business workflows. No complete app-owned JavaScript asset inventory has yet been established; inline Razor scripts and helper-generated behavior remain part of the surface.

### Upload-form cross-reference and limitations
- Targeted search for `type="file"` confirms browser upload controls in the Create/Edit views for User (profile picture and resume), Student and Guardian (profile picture), News and Event (image), Syllabus, Assignment, CertificateType, ExamSuggestion, LibraryBook (cover), MyDocument and EmailAttachment. The earlier controller/helper audit links these fields to `StarkFileUploaderCSharp` writing into `~/Uploads`; AppSetting logo and any additional upload entry points still require a complete branch-specific view/controller cross-reference.
- Several Edit forms retain existing filenames through hidden `HideImage*` fields. Treat these as untrusted client input; modern update commands must preserve or replace stored object references server-side and must never accept a client-supplied storage path as authority.
- Search for `@Html.Partial` and `RenderPartial` returned no indexed results. This is not proof that partial rendering is absent: search indexing and generated/helper-driven composition may omit matches. A repository-tree-backed complete `Views/**` enumeration is still outstanding.

### Modern rebuild acceptance requirements
1. Replace custom compiled AJAX helpers with explicit typed client/API contracts; make anti-forgery/CSRF behavior explicit where cookie authentication is used, and expose consistent validation/error/loading states.
2. Every nested-grid request must derive tenant and actor from authenticated server context, verify parent-child ownership before querying, apply module/resource policy before data access, and enforce paging, sorting and field allow-lists. Never trust route IDs as authorization.
3. Dashboard aggregates and exports must enforce the same tenant, role, module and data-visibility policies as the underlying records, with bounded queries and audit events where sensitive.
4. Upload endpoints must validate authorization, size, extension and content signature; generate opaque server-side object keys; store private documents outside public web roots; scan/inspect where appropriate; and serve downloads/previews only through authorization-checked handlers. Public logos/marketing assets must be deliberately separated from private student/guardian/staff documents.
5. Remove hidden filename/path authority and audit-field overposting; preserve existing objects only by resolving a server-owned record after authorization.
6. Build and maintain a complete view/partial/component-to-endpoint matrix from a repository-tree inventory, including app-owned JavaScript, AJAX helpers, nested grids, dashboard widgets and all upload forms.

**Verification status:** Static inspection only. No browser, HTTP, upload, download, anti-forgery, tenant-isolation or negative-authorization tests were run. No build/runtime/database operations were performed. Phase 1 remains IN PROGRESS; this batch does not authorize Phase 2, implementation, merge or deployment.
