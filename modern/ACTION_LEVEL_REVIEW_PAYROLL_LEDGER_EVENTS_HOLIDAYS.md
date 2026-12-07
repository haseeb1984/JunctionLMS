# Junction LMS — Action-Level Review: Payroll, Ledger Heads, Events and Holidays

**Status:** static source review only. No runtime authorization, build, database or endpoint tests were run.

## Files inspected
- `SeekerGateway/Controllers/Accounting/SalaryPaymentController.cs`
- `SeekerGateway/Controllers/Accounting/LedgerHeadController.cs`
- `SeekerGateway/Controllers/Announcement/EventController.cs`
- `SeekerGateway/Controllers/Announcement/HolidayController.cs`

## Findings

### Salary payments
- `GetGrid()` materializes all salary-payment rows before projecting salary grade, base pay, allowances, deductions, gross/net, overtime, bonus, penalty, month, payment method, expense ledger and audit-like metadata. Pagination and tenant predicates are not visible in the action body.
- Detail/edit actions use `Find(id)` without a tenant-scoped lookup visible in the inspected source. Create/edit bind the ORM entity directly.
- Treat submitted salary totals as untrusted. Calculate gross/net and all components server-side from approved policies; validate payroll period, employee eligibility, salary grade, currency/precision and related ledger/payment references.
- Define payroll approvals, period locking, duplicate-period prevention, payment settlement/reversal, payslip access, segregation of duties and immutable audit history. Do not assume the legacy fields prove these rules exist.

### Ledger heads
- Grid loads all ledger-head rows and projects head, note and parent ID; details/edit/delete use global ID lookups in the inspected actions.
- Create/edit bind the full ORM entity. Validate parent relationships within tenant, prevent cycles, protect referenced heads, and define whether posted entries prevent renaming/retirement/deletion.
- Define whether income and expense heads share one hierarchy or use explicit account types; do not infer accounting semantics from a nullable parent ID alone.

### Events
- Grid loads all event rows and returns title, role audience, place, dates, image, details and audit-like fields. Pagination and tenant scope are not visible in the action body.
- Create/edit accept an uploaded image, call a shared upload helper to write under `~/Uploads`, and also accept a hidden existing-image field. Helper guarantees and download/media access controls are unverified.
- Validate date ranges and audience within the tenant, sanitize rich text, enforce upload size/content policy, generate opaque storage keys, and model draft/published/archived states and timezone behavior explicitly.
- A role target field does not by itself prove delivery or correct audience enforcement.

### Holidays
- Grid loads all holiday rows and projects title, date range, note and audit-like fields; details/edit/delete use global IDs in inspected action bodies.
- Create/edit bind ORM entities directly; error handlers return exception messages.
- Validate start/end ordering, overlap policy, academic calendar/session and tenant scope. Decide whether holidays affect attendance, timetable, exam scheduling and notifications; these downstream effects are not established by this controller review.

## Cross-cutting requirements
- Add tenant-scoped query and resource authorization for every action, including detail/edit/delete and file access.
- Use DTO allowlists, pagination, safe errors and audit events; do not trust client-provided role IDs, tenant IDs, approval flags, payroll totals or file names.
- Prefer reversible/archivable records over physical deletion where other records or audit/legal history depend on them.
- Add risk-based tests for cross-tenant access, invalid/cyclic ledger parents, referenced-head deletion, payroll formula tampering, duplicate payroll period, invalid date ranges, unauthorized audience, malicious upload, safe error responses and pagination.

**Limitations:** controller inheritance, route filters, shared upload helper internals, database constraints and service-layer behavior were not fully traced. These observations do not prove effective runtime exposure or exploitability.