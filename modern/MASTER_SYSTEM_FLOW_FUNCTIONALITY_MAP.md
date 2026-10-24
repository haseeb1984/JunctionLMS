# Junction LMS — Master System Flow & Functionality Map

**Document status:** Initial discovery baseline; incomplete until legacy source inventory and product-owner review are completed.  
**Baseline inspected:** 2026-10-24  
**Modern rebuild branch:** `modern/rebuild-foundation`  
**Safety rule:** No merge to `main`, production deployment, live-data migration, or production database changes without explicit approval.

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
- Optional subscription/plan/feature limits — **decision required**

### B. Identity, access and audit
- Sign-in/sign-out, password setup/reset, account recovery
- Users, roles, permissions and account lifecycle
- Staff/student/guardian account linking
- Session security, rate limiting and failed-login handling
- Audit trail for sensitive changes and financial actions
- Legacy password-hash compatibility/migration — **decision and technical spike required**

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

- **Legacy architecture found in source:** ASP.NET MVC 5 / .NET Framework 4.5.1, Entity Framework 6, SQL Server connection configuration and a legacy schema script. Full controller/action, view, mapping and database reconciliation is still required.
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
