# Junction LMS — Action-Level Review: Income, Expenses and Fee Heads

**Evidence status:** static source inspection only; no build, endpoint execution, database connection or runtime authorization test was performed. Findings describe inspected action bodies and do not prove effective exposure after inherited filters/services.

## Scope inspected
- `SeekerGateway/Controllers/Accounting/ExpenseController.cs`
- `SeekerGateway/Controllers/Accounting/FeesHeadController.cs`
- `SeekerGateway/Controllers/Accounting/IncomeController.cs`

## Observations

### ExpenseController
- `GetGrid()` materializes `db.Expenses.ToArray()` and then projects ledger head, payment method, amount, date, running year and note. Pagination and tenant predicates are not visible in this action body.
- `Details`, `Edit`, `Delete` and `MultiViewIndex` use global `Find(id)` lookups; tenant/resource-scoped lookup is not visible in these actions.
- Create/edit POSTs bind the ORM `Expense` entity directly. The sampled POST actions include anti-forgery validation, but direct entity binding still requires allow-listed DTOs and server-side validation.
- Delete physically removes the row. Posted financial entries should normally be corrected through audited reversal/void workflows, with period/approval rules, rather than silently erased.
- Exceptions are returned as response text, including `ex.Message`; modern APIs must log safe diagnostics server-side and return a stable, non-sensitive error shape.

### FeesHeadController
- `GetGrid()` loads all fee-head rows before projecting ID, name, amount and note; pagination and tenant scope are not visible in the action body.
- Details/edit/delete use `Find(id)` without a tenant-scoped lookup visible in the action body. Create/edit bind the full ORM entity.
- Physical delete is offered. Define how fee heads referenced by invoices are protected and whether retirement/archiving is safer than deletion.
- A fee-head amount alone does not define the actual charge. Product rules must clarify default vs binding amounts, class/student overrides, effective dates, discounts/concessions, due dates and immutable invoice snapshots.

### IncomeController
- `GetGrid()` materializes all income rows, projecting ledger head, payment method, amount, date, running year and note. Pagination and tenant predicates are not visible in the action body.
- Details/edit/delete use global `Find(id)`; create/edit bind the ORM entity directly. Delete physically removes records.
- POST actions include anti-forgery validation in the inspected source, but exception messages are returned to the caller.
- Validate ledger head, payment method and accounting period within the current tenant; enforce server-side amount/currency rules, approval thresholds, period closing, duplicate prevention and audited correction/reversal.

## Cross-cutting rebuild requirements
1. Use tenant-scoped repositories/query services and object-level authorization on every read/write/delete/export.
2. Use request DTO allowlists; never trust client-supplied tenant IDs, foreign keys, totals, approval state or audit fields.
3. Add bounded pagination, stable sorting and filter allowlists; avoid materializing full tables for grids.
4. Separate draft transactions from posted transactions. Define immutable posting, reversal/void, reconciliation and audit semantics before implementing finance.
5. Protect historical invoices from later fee-head changes by storing approved charge/discount/tax/currency snapshots on issued documents.
6. Return safe error codes/messages; keep exception details in protected server logs.
7. Add meaningful tests for cross-tenant access, invalid foreign keys, negative/precision boundary amounts, closed periods, unauthorized delete/reversal, duplicate retry, audit history and pagination.

## Not established by this review
Inherited `BaseController` behavior, all effective routes, database constraints, service-layer validation, tenant isolation, accounting correctness and runtime exploitability were not traced or tested. Do not label these workflows secure or complete based on this source review.