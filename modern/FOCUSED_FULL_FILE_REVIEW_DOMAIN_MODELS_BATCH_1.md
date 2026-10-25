# Junction LMS — Full-File Review: Domain Models Batch 1

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** 20 complete source files under `SeekerGateway.Models/Models/` fetched from the audit branch and read in full. This is static source review, not runtime or database verification.

## Files reviewed

1. `AppSetting.cs`
2. `Assignment.cs`
3. `CertificateType.cs`
4. `ClassRoutine.cs`
5. `Classes.cs`
6. `Designation.cs`
7. `EmailAttachment.cs`
8. `EmailMember.cs`
9. `User.cs`
10. `Student.cs`
11. `Guardian.cs`
12. `Role.cs`
13. `RoleUser.cs`
14. `Menu.cs`
15. `MenuPermission.cs`
16. `Invoice.cs`
17. `Income.cs`
18. `Expense.cs`
19. `SalaryPayment.cs`
20. `StudentAttendance.cs`

## Findings grounded in these model definitions

### 1. Identity and people profiles

- `User`, `Student`, and `Guardian` each define a `Password` property. User has a 100-character string limit; Student and Guardian also define password strings with a 100-character limit.
- User, Student, and Guardian also carry a `RoleId`; User separately exposes a `RoleUser` collection. This confirms duplicate role representation in the model shape, but not how every controller interprets it.
- The profile classes contain contact, demographic, address, social/profile and relationship data. Modern API DTOs should be purpose-specific and omit credentials, private profile fields, and unrelated relationships by default.
- Student has direct Guardian, Class, Section and Role links; it also carries roll/registration number, discount and audit-like Added/Modified fields. Those links alone do not enforce that guardian, class and section belong to the same tenant or that section belongs to the selected class.
- User includes designation, gender, salary grade/type, teacher relationships and attendance/membership/document collections. Staff profile, login identity, employment/payroll and resource ownership should be separate concerns in the rebuild.

### 2. Role and menu permission shape

- `Role` links to users, guardians, students, menu permissions, notices and events.
- `RoleUser` is a separate user-to-role join entity, while User also has direct RoleId. Define a single canonical authorization model and explicit migration mapping after verifying legacy semantics.
- `MenuPermission` has a required RoleId, optional MenuId and UserId, and CRUD booleans. This is a legacy navigation/CRUD representation, not a sufficient modern authorization model on its own. The target must enforce server-side policies for actions, tenant/resource ownership and module entitlements even when no menu is rendered.
- `Menu` stores database-backed MenuText, MenuURL, ParentId, SortOrder and MenuIcon. Treat text as encoded text; validate URLs and icon identifiers against allowlists rather than concatenate database values into raw HTML.

### 3. Tenant settings and school configuration

- `AppSetting` includes school name/address/contact, currency and symbol, language, logo, running year, social links and footer. The model has no explicit TenantId property.
- This is evidence about this model class only; it does not prove that all legacy settings are unscoped elsewhere. In the rebuild, tenant-owned settings must be explicitly associated with a tenant, while platform-wide configuration remains separate and Super Admin controlled.
- Footer, school name, logo and social URLs are content/output boundaries. Validate URLs and encode display content; rich HTML, if required, needs a constrained sanitizer and an explicit authoring policy.

### 4. Academic domain

- `Classes` stores class name/alias, teacher and fee values (monthly tuition, admission, exam and certificate fee) and links to sections, subjects, syllabus, routines, students, assignments, exam schedule/suggestions/marks and promotions.
- `ClassRoutine` requires class, section, subject, teacher, day, start/end time and room. The model does not itself validate start-before-end, class/section consistency, teacher/room overlap, or active session.
- `Assignment` stores title, class, subject, deadline, optional file/note, running year and audit-like fields. It models assignment metadata, not student submission, feedback, grading, or resubmission lifecycle.
- `CertificateType` stores certificate text, school name, footer texts and background references. Treat template fields as potentially unsafe HTML/content; define authorized editing and output-encoding rules.
- `StudentAttendance` stores StudentId and nullable IsPresent plus audit-like fields. A nullable Boolean does not define absent/late/excused/holiday statuses or a unique attendance business key. Define session/date/period semantics, duplicate prevention and audited corrections.

### 5. Finance and payroll

- `Invoice` contains student, date, payment method, subtotal, discount, status text, due amount, total and FeesHead text. Amounts/status are nullable or free-form in places; the class alone does not prove immutable invoice lines, payment transactions, reconciliation, idempotency or reversals.
- `Income` and `Expense` have amount/date, ledger head, payment method and running year. Enforce positive/valid amounts, tenant-owned references, accounting-period rules, balanced posting where applicable, and auditable reversal rather than silently overwriting posted transactions.
- `SalaryPayment` stores salary components and derived-looking totals (allowances, deductions, gross/net, overtime, bonus, penalty), month, payment method and an ExpenseId-like relationship. Client-supplied derived totals must not be trusted; calculations, period uniqueness, approvals, posting/reversal and payroll-to-ledger consistency need server-side transactional rules.
- The reviewed model properties do not show currency/precision constraints or idempotency keys. Confirm actual SQL mappings and catalog before claiming database constraints are absent.

### 6. Email attachment and recipient relationships

- `EmailAttachment` links to EmailMessage and stores FileUrl plus nullable IsDeleted. `EmailMember` links a message to a recipient user and stores read state/date.
- FileUrl is not authorization. Modern downloads must use private storage, opaque identifiers and checks for tenant, message membership and recipient/role access. Recipient membership must be checked server-side for reading messages and attachments.
- These models do not demonstrate actual provider delivery, retry semantics, attachment scanning or retention behavior.

## Modern rebuild requirements derived from this batch

1. Central framework identity with secure password hashing; profile entities must not carry passwords.
2. One canonical role/permission model plus explicit platform Super Admin, tenant-admin and resource-level policies.
3. Explicit TenantId ownership and tenant-aware foreign-key/service validation for every tenant-owned record.
4. Narrow request/response DTOs; no direct persistence-entity binding to public requests.
5. Database constraints for stable business keys, with transactional validation for cross-entity rules.
6. Explicit status enums and audited corrections for attendance, invoice/payment, payroll and academic workflows.
7. Server-calculated finance/payroll totals, immutable issued records, idempotent posting and audited reversals.
8. Private file storage and relationship-authorized downloads; no trust in stored file URLs.
9. Safe encoding/URL validation for school settings, menu metadata and certificate templates.
10. Pagination and scoped queries for all list/grid endpoints.

## Verification limits and remaining work

- These 20 model files were read in full from `work/phase-1-discovery`; this does not close their controllers, all other model classes, all mapping classes, routes, repositories or SQL constraints.
- No build, tests, HTTP request, DB connection, migration, schema/catalog query or runtime authorization check was performed.
- The 44% weighted audit estimate remains unchanged. Static file coverage alone does not close action-level or executable verification gates.
- Next batch: review the remaining model files in coherent groups, then cross-check model definitions against their EF6 mappings, SQL schema and complete controller actions.
