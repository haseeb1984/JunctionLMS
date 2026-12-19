# Junction LMS — Master System Flow & Functionality Map

**Document status:** Initial discovery baseline; incomplete until legacy source inventory and product-owner review are completed.  
**Baseline inspected:** 2026-10-24  
**Modern rebuild foundation:** `modern/rebuild-foundation`  
**Current working branch:** `work/legacy-mysql-local-setup` (single approved working branch; `main` remains separate).  
**Requirements register:** [`PHASE_1_DISCOVERY_AND_REQUIREMENTS_REGISTER.md`](PHASE_1_DISCOVERY_AND_REQUIREMENTS_REGISTER.md)  
**Canonical future-agent handoff:** [`AGENT_HANDOFF_AND_SYSTEM_GUIDE.md`](AGENT_HANDOFF_AND_SYSTEM_GUIDE.md) — read first to avoid repeating discovery.  
**Controller inventory:** [`LEGACY_CONTROLLER_INVENTORY.md`](LEGACY_CONTROLLER_INVENTORY.md)  
**Identity/access audit:** [`IDENTITY_AUTHORIZATION_AUDIT.md`](IDENTITY_AUTHORIZATION_AUDIT.md)  
**Safety rule:** No merge to `main`, production deployment, live-data migration, or production database changes without explicit approval.



## Identity and persistence audit update (source-level, not runtime verified)

The reference `BaseController` performs authentication/menu-permission handling in controller hooks and suppresses exceptions in those paths. The menu-permission, role-user, role and menu controllers expose CRUD-style actions over security configuration. These patterns require targeted verification; they do not alone prove a reachable bypass. The rebuild must use explicit fail-closed framework policies and tenant/resource checks on every request, not menu visibility.

The EF6 `SIContext` declares entity sets and mapping registrations across identity, academic, finance and optional operations domains. This establishes the breadth of the reference ORM model only. SQL-table parity, relationships, constraints, indexes and seed dependencies are still unverified. No tenant-aware persistence boundary was established by this context-level pass; tenant identity and authorization remain mandatory rebuild foundations.

**Next verification gate:** reconcile SQL tables against EF entities/maps, then build a route-to-role-to-tenant access matrix. Required negative cases include anonymous access, direct URL/API access without permission, cross-tenant CRUD/export/file access, unauthorized role/module grants, and authorization-store/cache failure. These tests have not been run.

## Legacy schema reconciliation update (static source inventory)

The checked-in SQL script contains 62 `CREATE TABLE` declarations, including `__MigrationHistory`. The EF6 context declares 61 `DbSet<T>` properties and 61 explicit mapping registrations; the remaining 61 SQL tables broadly align by count/name with the domain entity inventory. The script contains 91 foreign-key constraint additions detected by a static pattern scan. This is only a first-pass inventory: column types, primary keys, nullability, delete behavior, indexes/unique constraints and actual database behavior are not verified.

No matches for conventional `tenant`, `schoolid`, `organizationid` or `customerid` column names were found in the legacy SQL script. That is a warning that the sample schema does not visibly encode the required tenant boundary with these names; it is not a substitute for full entity/query review. The rebuild must model tenant ownership and tenant-aware constraints explicitly. No database was connected, and no build, migration or test was run.

## Entity spot-check update: identity, permission model and finance

A targeted read of the User/Student models and their EF mappings confirms that both legacy entities carry a required password string (mapped with a 100-character maximum). This reinforces the rebuild requirement to separate authentication credentials from student/staff profile data and use a vetted identity/password-hashing implementation. Actual database password contents were not inspected in this pass.

The legacy permission model has role-level and optional user-specific MenuPermission records with Create/Read/Update/Delete flags; RoleUser links roles and users. Precedence, deny semantics, multi-role policy and tenant boundaries remain unresolved. The new system must define these rules and enforce them in server-side authorization rather than relying on menu configuration.

The Invoice entity stores totals, due amount, discount, a payment-status string and optional payment-method relationship. That model alone does not establish an immutable payment/receipt/refund ledger. The rebuild needs explicit transaction semantics, idempotency, reconciliation and audit history.

## CRUD workflow and data-exposure audit update

A confirmed sensitive-data issue exists in the legacy Student grid source: `StudentController.GetGrid` explicitly includes the student's `Password` property in its JSON projection. The inherited authorization and runtime route have not been tested, but the rebuild must never return password or password-hash fields from any profile/list API.

Sampled Invoice, StudentAttendance, ClassRoutine, Assignment, ExamMark, LibraryIssueAndReturn and Notice controllers use broad entity binding or broad DbSet queries in action bodies. This supports requirements for tenant-scoped queries, DTO allowlists, server-side relationship validation, safe error handling and audit history. It does not by itself prove every route is unauthenticated or exploitable; base-controller filters and runtime behavior remain unverified.

Assignment source confirms a file field/upload path, not a complete learner submission and feedback workflow. The new LMS must explicitly specify submissions, resubmissions, teacher feedback, grading and progress where required.

## Deployment and data-integrity audit update

The legacy `Web.config` includes a hard-coded privileged SQL credential, debug compilation enabled, detailed custom errors enabled and a .NET Framework 4.5.1 target. The inspected Release transform removes the debug attribute but does not establish a complete safe production configuration. The credential is intentionally not repeated in documentation. If live or reused, rotate/revoke it and review Git history/distributed copies; the rebuild must use least privilege and managed secret injection.

Model spot-checks show student attendance with a nullable present flag but no date/session field in the sampled entity; timetable records link class/section/subject/teacher/day/times; exam marks link student/term/class/subject/section and numeric marks; library circulation links book/member and issue/due/return dates. Define the missing business rules and integrity constraints explicitly during the rebuild. These observations do not prove that no validation exists elsewhere in legacy code.

No runtime host, database or credential was tested.

## 1. How to read this document

Every capability must eventually be labelled:
- **Legacy source found** — references exist in repository source; this does not prove the feature works in production.
- **Verified behaviour** — exercised in a safe environment with evidence.
- **Modern demo** — UI/sample data only; not a real persisted workflow.
- **Planned** — approved or proposed for the rebuild but not implemented.
- **Decision required** — owner must choose a business rule or deployment policy.
- **Out of scope** — explicitly excluded by product-owner decision.

Do not mark a feature as complete based only on a menu item, controller, view, entity, or SQL table.

## 2. End-to-end product lifecycle

1. **Install/provision** the environment and configure application URL, runtime, database provider/connection, file storage, email/SMS (if used), time zone, secrets and monitoring.
2. **First start** checks configuration and database connectivity; migrations are applied only through an approved release procedure, never implicitly against an unknown production database.
3. **Platform owner** creates a school/tenant, configures its branding, locale, academic calendar and subscription/licensing settings if commercial subscriptions are in scope.
4. **School administrator** configures academic years/terms, classes, sections, subjects, grading schemes, fee heads, payment methods, staff and role permissions.
5. **Users are provisioned** with least-privilege roles. Password setup/reset, account verification, session expiry and account recovery need defined policies.
6. **Daily operations**: admissions and guardian links; class/section assignment; attendance; timetable and teaching activities; exams/results; fees/payments; notices/documents; optional library, transport and hostel.
7. **Management** reviews operational and financial reports, exceptions, exports and audit events, subject to permissions.
8. **Operations** monitor service health, background jobs, storage, security alerts and backup status.
9. **Recovery** restores database and files together to a consistent point, verifies integrity, records the drill and confirms business access.
10. **Upgrade/release** runs readiness checks, backups, migration rehearsal, staging acceptance, explicit go-live approval and documented rollback/forward recovery.

This is the target workflow map, not a claim that these workflows have already been implemented.

## 3. Roles/personas to validate

- Junction platform owner / support operator
- School owner / school administrator
- Principal / academic coordinator
- Teacher
- Accountant / finance officer
- Admissions / registrar staff
- Librarian
- Transport coordinator
- Hostel warden
- Student
- Parent/guardian
- Auditor / read-only reviewer

**Decision required:** confirm which roles are needed for the first release, whether a person may hold multiple roles, and who can access cross-school/platform administration. Navigation visibility is not authorization; every API action and record access must be enforced server-side.

## 4. Functional domain map

### A. Platform and school setup
- Tenant/school creation and activation
- School profile, logo/branding, contact details, locale and time zone
- Academic year, terms/semesters, holidays and working days
- Classes, sections, subjects, rooms and grading configuration
- School-specific policies, numbering schemes and document templates
- Super-Admin-controlled module allocation/entitlements, with server-side enforcement — **required**
- Optional commercial subscription/plan limits — **decision required**

### B. Identity, access and audit
- Sign-in/sign-out, password setup/reset, account recovery
- Users, roles, permissions and account lifecycle
- Staff/student/guardian account linking
- Session security, rate limiting and failed-login handling
- Audit trail for sensitive changes and financial actions
- Fresh identity implementation with secure password hashing and verified account recovery; no legacy password/data migration is planned because the reference database contains dummy/sample data.

### C. Admissions, students and guardians
- Enquiry/application if required
- Admission and unique student identifier
- Student profile, contacts, address and emergency contacts
- Guardian/parent association and permitted access
- Document upload/access controls
- Class/section assignment, status changes, transfers and withdrawal
- Import/export, duplicate detection and data correction
- Student history and retention/deletion policy

### D. Staff and HR-related records
- Staff profile and employment status
- Role, department, assigned subjects/classes
- Attendance and leave if supported by confirmed legacy behaviour
- Payroll/salary if in scope; calculations and approvals need explicit rules

### E. Attendance and timetable
- Daily/period attendance, late/absent/excused states
- Teacher attendance-taking and correction permissions
- Duplicate submission prevention and edit history
- Attendance summaries, alerts and parent visibility
- Timetable, substitutions, room/teacher conflict checks
- Calendar, holidays and school working-day rules

### F. Teaching and learning
- Subjects, syllabus/curriculum coverage
- Assignments/homework and due dates
- Learning resources/documents
- Student/teacher views and completion tracking
- Notifications and parent visibility

### G. Exams, marks and academic progression
- Exam/assessment setup and schedules
- Subject maximum marks, weightings and grading rules
- Mark entry, validation, moderation/approval and locking
- Result calculations, report cards and transcripts
- Promotion/repeat/transfer decisions and certificates
- Recalculation/versioning and correction audit trail

### H. Fees and finance
- Fee heads, schedules, class/student-specific charges
- Discounts, scholarships, concessions and penalties
- Invoice generation, due dates and arrears
- Receipts, partial payments, refunds, reversals and allocation
- Outstanding balances and reconciliation
- Income/expense ledgers and approvals
- Salary/payroll and accounting integration if required
- Financial reports, export and audit trail

**Critical acceptance rules to define:** currency and decimal precision, invoice numbering, payment allocation, refund/reversal policy, permissions, closing periods, and reconciliation totals.

### I. Communications and documents
- Notices, events, holidays and announcements
- Email/SMS/push provider configuration if used
- Templates, delivery status and retry handling
- Secure document upload/download, size/type limits and malware scanning policy
- Data retention and access logs

### J. Library
- Catalogue, copies/barcodes, members
- Issue/return/renewal/reservation
- Due dates, fines and lost/damaged items
- Stock and circulation reports

### K. Transport
- Routes, stops, vehicles and capacity
- Drivers/attendants and assignments
- Student route allocation and transport fees
- Maintenance/expiry records if required
- Transport reports and parent-facing details

### L. Hostel
- Buildings/rooms/beds and capacity
- Student allocation, occupancy and transfers
- Hostel charges, incidents and records
- Occupancy and fee reports

### M. Reports and administration
- Role-scoped dashboards and reports
- Search, filtering, pagination and exports
- Import templates, validation errors and reconciliation reports
- Audit log review, configuration changes and support diagnostics
- Data retention, privacy requests and operational status

### N. Deployment, database, storage and disaster recovery
- Supported hosting profile: local/on-prem PC or server, VPS/web hosting, Azure/cloud
- Database provider strategy and provider-specific migration support
- File storage adapter: local filesystem, persistent server volume or Azure Blob
- Database and file backup coordination, encryption, retention and off-site copy
- Scheduled execution mechanism appropriate to hosting environment
- Backup verification, alerts, restore drills, recovery objectives and runbook
- Upgrade/migration readiness, health checks, logs, monitoring and rollback

## 5. Critical workflows to document step by step

For each workflow, record: actor/permission, preconditions, screen/API, validation, database writes, file writes, notifications, audit events, failure/retry behaviour, reports affected, and acceptance evidence.

1. First installation and configuration validation
2. Create school/tenant and first administrator
3. Login, logout, password reset and account recovery
4. Academic year/class/section/subject setup
5. Student admission and guardian association
6. Student transfer/withdrawal and record retention
7. Staff creation and class/subject assignment
8. Attendance entry, correction, lock and reporting
9. Exam creation, mark entry, result calculation and report card
10. Fee setup, invoice, partial payment, receipt, refund and reconciliation
11. Notice/document publishing and secure access
12. Library issue/return/fine
13. Transport and hostel allocation (if in scope)
14. Import/export and data correction
15. Scheduled backup, verification, alert and restore drill
16. Application upgrade, database migration and rollback
17. Incident response and audit review

## 6. Current verified status snapshot

- **Reference-only legacy architecture found in source (not a production migration target):** ASP.NET MVC 5 / .NET Framework 4.5.1, Entity Framework 6, SQL Server connection configuration and a legacy schema script. Full controller/action, view, mapping and database reconciliation is still required.
- **Legacy domain evidence:** entity sets/source references cover identity/access, students/guardians, staff, academic setup, attendance, assignments, exams, finance, library, transport, hostel, documents and communications. Each workflow must be checked against actual controller/service logic and safe evidence.
- **Modern foundation:** React + TypeScript/Vite frontend and ASP.NET Core API scaffold exist on a separate rebuild branch. A health endpoint and sample dashboard UI exist.
- **Modern demo limitation:** dashboard metrics, student rows and attendance/activity content are sample data. The Add Student interaction is in-memory only and is not a persisted student workflow.
- **Not implemented/verified in modern rebuild:** production authentication, tenant isolation, persistent student APIs/database, complete LMS workflows, provider adapters, backup/restore automation, production hosting and end-to-end acceptance.
- **Verification caveat:** do not claim clean build, passing tests, live database compatibility or deployment unless the specific operation is actually run and recorded.

## 7. Discovery checklist and evidence register

For every legacy controller/action, view, model, EF mapping, SQL table, job, report, upload and external integration, record:
- Source path and symbol
- Business purpose and actor
- Inputs, validation and permissions
- Reads/writes and relationships
- Side effects: files, email/SMS, payments, reports
- Error paths and known gaps
- Status label from section 1
- Safe evidence or test needed
- Modern target module and migration priority
- Product-owner decision, owner and date

Reconcile three independent sources where available: application code, EF mappings and database schema. Treat the SQL script as a source artifact until compared with an authorized schema-only export. Never use production data for exploratory tests.

## 8. Release gates

A module is not “done” until its business rules and permissions are approved, API/UI are connected to persistent data, migration is reviewed, targeted tests cover critical rules and security boundaries, documentation is updated, and evidence is recorded.

Production release additionally requires staging acceptance, security/configuration review, verified backup and restore, operational ownership, rollback/forward-recovery plan, known-gap acceptance and explicit go-live approval.

## 9. Decisions still needed from product owner

- Confirm first-release personas and modules; identify must-have versus later.
- Choose tenancy model (shared database with tenant keys vs database per school).
- Confirm initial supported production database and hosting profile.
- Confirm licensing/white-label/redistribution rights.
- Define academic grading, promotion, fee, refund, payroll and attendance-correction rules.
- Confirm notification, payment, identity and document-storage integrations.
- Define data migration scope, downtime tolerance, retention and recovery objectives.
- Confirm whether student/guardian self-service portals and mobile apps are in initial scope.

## 10. Change-control rule

Update this map, requirements inventory, architecture/configuration guide, deployment runbook and release/change log whenever an approved workflow, configuration, data model, integration or operational procedure changes. Keep implementation status separate from planned design. Do not merge to `main` or deploy to production without explicit approval.


## 11. Legacy source audit — first pass (2026-10-24)

**Scope of this pass:** repository directory inventory plus targeted reads of the dashboard, identity/role/permission, student/guardian, EF context and web configuration. This is a source inspection only; no application was built, run, connected to a database or tested. Findings below are not production-behaviour verification.

### 11.1 Source evidence found

- **Single dashboard implementation located so far:** `SeekerGateway/Controllers/Dashboard/HomeController.cs` with `SeekerGateway/Views/Home/Index.cshtml`. It builds one summary dashboard with counts/amounts for users, roles, assignments, email messages, employees, expenses, documents, guardians, hostel members, income, library members, news/notices, students, transport members and visitors; it also calculates counts by role names such as Teacher, Accountant, Librarian and Receptionist. This is evidence for one aggregate dashboard, not separate dashboards per role.
- **Role and menu permission administration exists in source:** `RoleController.cs`, `RoleUserController.cs`, `MenuController.cs`, `MenuPermissionController.cs` and related views. The menu-permission model/controller includes create/read/update/delete flags and role/user associations. This does not by itself prove all endpoints are consistently protected.
- **Student and guardian CRUD source exists:** `StudentController.cs`, `GuardianController.cs`, corresponding views and EF sets. Student data references guardian, role, gender, class, section, roll/registration numbers, discount and profile picture.
- **Academic/operations source folders exist:** attendance, classes, exams, assignments, hostel, library, transport, announcements/notifications, accounting and settings. Corresponding EF sets include attendance, exam marks/schedules/grades, promotions, library circulation, transport routes/vehicles/members, hostel rooms/members, fees heads, invoices, payment methods, income, expenses and salary payments. Exact workflow completeness remains unverified.
- **Payments:** a `PaymentMethod` entity/set and invoice/income/expense structures exist. No online gateway/webhook integration has been verified in this pass.
- **Branch/Campus and multi-tenancy:** no branch/campus/tenant implementation was identified in the targeted source paths/searches so far. This is not proof of absence across the entire repository; complete inventory and schema reconciliation remain open.
- **Database provider:** inspected EF context and web configuration are wired to Entity Framework 6 and a SQL Server connection. MySQL/PostgreSQL support is not evidenced by this source.
- **Runtime/configuration:** web configuration targets .NET Framework 4.5.1 and contains debug mode enabled and custom errors disabled. Treat this as a production hardening gap until confirmed otherwise in the actual deployment config.

### 11.2 High-priority security findings for remediation

- The inspected login action compares the submitted password directly to a stored `User.Password` value. The student list query/view also includes a Password column. This is strong source evidence of unsafe credential handling and possible password disclosure. Do not expose credentials; redesign authentication with an appropriate password-hashing scheme, remove password fields from all list/API responses, and plan a safe credential reset/migration. Validate the pattern across the whole codebase.
- The checked-in web configuration contains a privileged database credential in plaintext. It is intentionally not reproduced here. Treat the credential as exposed: rotate/revoke it if it may still be active, remove secrets from source/configuration, use managed secret configuration and a least-privilege database account.
- The inspected `BaseController` performs login and menu-permission checks, but the logic is custom and relies on menu records/cache. It needs a complete action-by-action authorization review; menu visibility must not be treated as sufficient API/server-side authorization.
- The inspected student/guardian grid actions return broad entity fields, including sensitive fields. Review all grid/API responses for data minimization and object-level authorization.

### 11.3 Audit status and next evidence needed

- **Legacy source found:** broad domain areas above; role/permission entities and controllers; one aggregate dashboard; payment-method/invoice structures.
- **Additional source areas inspected:** student/staff/guardian records, student/staff attendance, assignments, classes/subjects/timetable, exam terms/schedules/marks/grades/promotion, invoice/fee heads/income/expenses/payroll, visitors, notices/news/notifications and library circulation.
- **Source-level risks recorded:** hard-coded privileged database credential; plaintext password comparison/storage in legacy account code; password fields in student/staff/guardian grid projections; broad exception suppression in the legacy menu-permission hook; assignment upload/error-handling concerns; CRUD paths requiring explicit resource/tenant authorization and DTO validation review.
- **Not yet verified:** every controller action/view, inherited filters, exact route authorization, schema constraints/foreign keys, code-to-schema parity, upload implementation safety, notification delivery, full payment/reconciliation behavior, tenant/campus entities across all source areas, build/runtime compatibility and live behavior.
- **Next audit pass:** complete source-to-feature matrix; reconcile SQL tables/columns/relationships with EF entities; inspect default roles/menu records and settings; review transport/hostel and external integrations; resolve MVP/module scope and architecture decisions. No production access or database writes are used for discovery.
- **Data scope:** the purchased database/seed records are dummy/sample data and are not migrated to the fresh rebuild. No legacy password migration is required.
- **Module governance:** platform Super Admin alone allocates modules to each customer during configuration. Customer/School Admin cannot self-enable modules; backend enforcement must cover APIs, jobs, exports, files and integrations.
- **Evidence status:** these are source findings only. No modern build, automated test, runtime workflow or deployment has been verified by this audit pass.

## Trust, Security, Compliance, Accessibility and Engineering Standards (baseline policy)

This is the required control framework for the modernization. It is a target and verification plan, not a claim of certification or current compliance.

### Security and privacy
- Use OWASP ASVS as the application security verification baseline (select and document the appropriate target level during threat modelling); use the OWASP Top 10 as an awareness checklist, not as a substitute for verification.
- Follow secure-by-default design: deny-by-default authorization, server-side checks on every protected operation, least privilege, object-level access checks, validated inputs, safe output encoding, CSRF protection where applicable, secure session/cookie settings, rate limits on sensitive endpoints, and safe error responses.
- Multi-tenant identity and tenant-scoped authorization are mandatory core controls. Every tenant-owned query, command, background job, file, export, cache key, and audit event must preserve tenant boundaries. Tenant isolation cannot be switched off for a customer.
- Passwords must use a modern, vetted password-hashing implementation; never store or return plaintext passwords. Design a safe legacy-account migration/reset plan. Protect secrets using environment/secret-management facilities; never commit credentials.
- Encrypt data in transit; define encryption-at-rest requirements based on hosting/database capabilities and data classification. Minimize sensitive data in logs and API responses.
- Use threat modelling, abuse-case review, dependency and secret scanning, static analysis, and targeted dynamic/security testing. Record findings, severity, owner, remediation and retest evidence.
- Maintain audit trails for security-sensitive actions and configuration changes; define retention and access rules for logs.

### Trust, resilience and operations
- Document data classification, collection purpose, access, retention, deletion, export and backup handling. Tenant data must not leak through support tooling, telemetry, search, reports or backups.
- Define incident response, vulnerability reporting, security patching, backup retention, restore verification, recovery objectives (RPO/RTO), and customer communication procedures.
- Keep a software bill of materials (SBOM), dependency inventory, release notes, known-risk register and evidence trail for releases. Verify licenses and rights before redistribution or removing legacy attribution.
- Require peer review and release approval; do not merge to `main` or deploy to production without explicit approval.

### Accessibility and UX
- Target WCAG 2.2 Level AA for user-facing web experiences, subject to documented scope and any applicable legal requirements. Verify with automated checks plus manual keyboard-only, focus order/visibility, semantic structure, labels/instructions, error handling, contrast, zoom/reflow, screen-reader, and accessible authentication checks.
- Accessibility is an acceptance criterion for shared design-system components and each major workflow, not a one-time homepage scan. Automated tools alone cannot establish WCAG conformance.
- Include responsive layouts, meaningful accessible names, non-colour-only status cues, reduced-motion considerations, and accessible tables/forms/dialogs.

### Standards and quality gates
- API and architecture: documented API contracts (e.g. OpenAPI), versioning/deprecation policy, consistent error format, idempotency for retryable operations, and explicit provider capability declarations.
- Data: reviewed schema/migrations, tenant-aware constraints, indexes, referential integrity, data portability/export, and tested backup/restore. Database providers are supported only after provider-specific migration and integration verification.
- Engineering: pin and review dependencies, use supported runtime versions, reproducible builds, code review, formatting/linting, static analysis, and proportionate automated tests based on risk. Do not run unrelated or redundant tests.
- Release gate: no unresolved critical/high security issue without documented risk acceptance by the authorized owner; no release without required security/accessibility evidence, backup/restore evidence, migration plan, rollback plan and sign-offs.
- Compliance mapping: maintain a control register with requirement, applicability, implementation location, evidence, status, owner and review date. Determine applicable privacy, education-record, child-data, consumer, tax/payment and hosting laws per target customer jurisdiction and contract with qualified counsel. Do not claim GDPR, FERPA, PCI DSS, ISO 27001 or SOC 2 compliance/certification without a scoped assessment and evidence.

### Verification status and rule
Every control is labelled `Not assessed`, `Planned`, `Implemented—unverified`, `Verified with evidence`, `Not applicable (reason recorded)`, or `Exception accepted (owner/date/expiry recorded)`. Source-code presence is not proof of runtime behaviour; automated scans are not proof of complete security or accessibility. Current legacy findings and all gaps remain tracked separately until retested.



## Role and permission controller review (static source, not runtime verified)

The legacy identity controllers implement role, role-user, menu and menu-permission CRUD and expose grid endpoints. A role grid projection includes a user password field; the login/register path also compares/stores password strings directly. This is a confirmed unsafe source pattern, not a claim about a tested live exploit. The inherited `BaseController` wraps authentication/menu access logic in broad exception suppression, so fail-closed behavior is not established. No runtime tests were run.

**Rebuild direction:** use framework authentication with adaptive password hashing; keep credentials out of profile entities and API projections; define explicit platform Super Admin, tenant administrator, staff, student and guardian permission boundaries; enforce authorization at each API/resource and tenant scope; restrict module allocation to platform Super Admin; use allow-listed request DTOs and audited privileged changes. Menu configuration is UI navigation, not the security boundary.

**Verification gate:** create a route/action inventory and negative authorization suite before marking security complete. Cover direct calls, missing permission records, authorization-store failure, role escalation, stale sessions, sensitive-field leakage and cross-tenant attempts. These remain open.


### Account lifecycle: registration and sign-out (static review)

The inspected legacy `AccountController` includes a registration POST that assigns a fixed role ID and stores the submitted password directly, without visible anti-forgery protection on that action; registration intent and external route restrictions remain unknown. Its sign-out action is GET-based. Modern account provisioning must prevent self-assigned platform privileges, validate invitation/registration policy, hash passwords, use anti-forgery protection for cookie-authenticated state changes, and invalidate sessions on logout or privilege revocation. These are source observations; no endpoint was exercised.


## Entity mapping review — identity and invoice model

Targeted EF6 mapping reads show credentials embedded in both `User` and `Student` entities; staff account data also directly requires designation, salary grade/type and a role. Separately, the mappings include both `User.RoleId` and a `RoleUser` join entity, so role assignment has two apparent representations whose actual runtime semantics remain unresolved. The modern system should separate identity credentials from student/staff domain profiles and define a single canonical role-assignment model.

The legacy `MenuPermission` mapping permits optional menu/user links while requiring a role and cascading on role deletion. Effective permission precedence and nullable-record behavior need explicit definition and negative tests. The `Invoice` mapping links a student and optional payment method and stores status/fee-head text; it does not by itself establish a payment ledger, idempotent settlement, tenant ownership or immutable financial audit history.

No runtime tests or live database operations were performed. Modern design gate: tenant-scoped resource access, one role model, identity-only credentials, explicit invoice/payment states and audited/idempotent settlement.

## Controller/domain spot-audit — second and third passes (static source only)

This section records additional source-level findings from targeted controller reads. It is not an exhaustive route inventory, and no endpoint was exercised. Where inherited authorization, filters, service-layer checks or runtime routing have not been traced, the finding is explicitly limited to the inspected action/source.

### People, attendance, exams and communications

- **Guardian records:** the inspected guardian grid projection includes a `Password` property. Do not expose credentials or hashes from any modern list/detail endpoint. Guardian access must be relationship-scoped to the linked student and permitted data categories; knowing a student or guardian ID is not authorization.
- **Visitor records:** the grid includes visitor identity/contact/origin, person to meet, reason and visit date. Define least-privilege visibility, retention and access auditing for reception/security and management roles.
- **Exam attendance:** the grid links student, term and subject with a present flag. Define valid assessment eligibility, tenant/class enrolment checks, duplicate prevention, correction/locking and audit semantics.
- **Exam suggestions:** title, term, class, subject, suggestion and note fields are present. Specify intended audience, draft/published state, content sanitization and visibility rules.
- **Notices and news:** source records include publish dates, role targeting/details and image/text fields. A record alone does not establish scheduling, delivery, read tracking or secure media handling. Define publication state, audience resolution, tenant scope, safe rich-text/media handling and delivery evidence.
- **Notifications:** the inspected notification grid contains a table name, table ID, details and process URL. Treat these as untrusted references, not authorization. Use typed resource identifiers, re-authorize access when opened, avoid sensitive payloads in notification text, and record delivery/read/failure only where actually implemented.
- **Assignments:** source confirms assignment metadata and an upload path, but the sampled source does not establish a complete student submission, resubmission, feedback, grading and progress workflow. Treat those as requirements to implement/verify rather than claiming they already exist.

### Finance, configuration and documents

- **Fee heads:** a name, amount and note are present. Decide whether amounts are defaults or binding charges, how effective dates work, and how issued invoices preserve historical charge/discount snapshots.
- **Payroll and salary payments:** source exposes salary grade, base pay, allowances, deductions, gross/net, overtime, bonus, penalty, month and payment method, with an expense-ledger relationship. Calculations, period locking, approvals, settlement/reversal and accounting treatment require explicit rules and server-side recomputation.
- **Expenses:** records include ledger head, payment method, amount, date, running year and note. Enforce tenant-scoped valid references, period/closing rules, approval thresholds and audited correction/reversal rather than silently editing posted transactions.
- **Promotion:** source links student, source/destination session and class, destination section/roll and an exam remark. Define eligibility, destination roll uniqueness, atomic bulk processing, failure recovery and an immutable promotion history.
- **Exam schedules:** term/class/subject/date/time/room fields are present. Validate start/end order, duration, room and teacher/resource conflicts, enrolment/tenant scope and concurrent schedule edits.
- **My documents:** source includes optional user/student links, title, file name/extension/size. Enforce owner/tenant checks on upload, metadata, download and delete; validate content rather than trusting extensions; use storage abstraction, safe generated storage keys, size limits, scanning policy and retention controls.
- **School settings:** the inspected app-setting source includes school name/contact, currency/language, logo, academic year/location and social links. Separate tenant-editable school configuration from platform-only configuration and secrets. Generic settings tables must never serve as a secret vault.
- **Library/transport/email path discovery:** the actual controller paths have now been located under `SeekerGateway/Controllers/Library`, `/Transport` and `/Email`; initial failed lookups were incorrect path guesses, not missing features. Targeted source reads are summarized below. This still does not establish end-to-end completeness or runtime behavior.

### Cross-cutting implementation constraints

1. Build the remaining route/action inventory from the actual repository tree and trace inherited base-controller filters, attributes, service checks and route configuration before assigning endpoint exposure status.
2. For every route, record HTTP verb/route, authentication requirement, platform-vs-tenant actor, module entitlement, resource-level permission, tenant predicate, request DTO, response fields, side effects and negative test evidence.
3. Avoid entity binding for write endpoints and broad unbounded grid queries. Use allow-listed DTOs, server-side relationship validation, pagination, sorting/filter allowlists and tenant-scoped query services.
4. A module entitlement check must cover direct API calls, scheduled/background work, exports, files and integrations. Hiding a navigation item is not a control.
5. Treat stored notification URLs, uploaded filenames, file extensions, role IDs and client-supplied tenant IDs as untrusted input. Authorize the target resource on every access.
6. No build, endpoint test, database connection, migration, deployment or live-data operation was performed for these observations. The audit status remains **static source review; behavior unverified**.
### Additional source evidence after resolving controller paths

- **Library catalogue and circulation:** `LibraryBookController` exposes grid fields including title, book identifier, ISBN, edition, author, language, price, quantity, location and cover image. `LibraryIssueAndReturnController` links a book and library member with issue, due and return dates. The inspected grid actions materialize the full corresponding table before projecting rows; upload code writes under `~/Uploads`. This does not prove copy-level inventory, barcode uniqueness, reservations, renewals, fines or tenant isolation. Modern design should distinguish a catalogue title from individually trackable copies where circulation rules require it.
- **Transport routes and vehicles:** `TransportRouteController` exposes route title, start/end, fare and assigned vehicle; `TransportVehicleController` exposes vehicle number/model, driver, licence, contact and note. These source records do not establish vehicle capacity, driver credential expiry, student route allocation correctness, transport billing or safety/compliance workflows. Define unique identifiers, capacity/assignment validation and tenant-scoped access.
- **Email messages, members and attachments:** `EmailMessageController.GetGrid` projects sender ID, subject, full `MailText`, send date and approval-related fields; `EmailMemberController` exposes recipient user ID and read state; `EmailAttachmentController` stores an attachment file URL and soft-delete flag, with upload to `~/Uploads`. The source fields suggest message/member/attachment records and an approval concept, but do not prove SMTP/provider delivery, recipient authorization, retry handling, delivery receipts or safe attachment download. Do not return full message bodies in broad grids; authorize sender/recipient/tenant access and keep uploaded content behind a protected storage/download service.
- **Shared pattern in sampled controllers:** grid actions use unbounded `ToArray()` calls and create string-array JSON projections; create/edit actions commonly bind ORM entities directly and return exception messages in response content. These patterns warrant pagination, DTO allowlists, explicit field-level validation and safe error handling in the rebuild. They do not alone prove that every route is externally reachable or exploitable; inherited filters and runtime routing still need tracing.
- **Upload validation status:** the sampled library cover, email attachment and document actions use a common upload helper and server upload directory. The helper's validation guarantees, generated filename behavior, allowed content types, size limits, malware scanning and download authorization were not established by these controller reads and must not be assumed.
