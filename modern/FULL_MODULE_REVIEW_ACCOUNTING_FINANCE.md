# Junction LMS — Complete Module Review: Accounting & Finance

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Review mode:** Complete-file review of all six controllers in the Accounting folder, as one coherent module. This is a static review of controller behavior; corresponding views, identity/permission behavior, database constraints and runtime execution are not certified by this report.

## Files reviewed in full

1. `SeekerGateway/Controllers/Accounting/ExpenseController.cs`
2. `SeekerGateway/Controllers/Accounting/FeesHeadController.cs`
3. `SeekerGateway/Controllers/Accounting/IncomeController.cs`
4. `SeekerGateway/Controllers/Accounting/InvoiceController.cs`
5. `SeekerGateway/Controllers/Accounting/LedgerHeadController.cs`
6. `SeekerGateway/Controllers/Accounting/SalaryPaymentController.cs`

All six controller classes inherit `BaseController` and each creates a private `SIContext` directly. Standard actions include Index, GetGrid, Details, Create, Edit, Delete/DeleteConfirmed, and MultiViewIndex; LedgerHead also exposes child grids for salary payments, income and expenses. Most write actions use `[HttpPost]` and `[ValidateAntiForgeryToken]`; many additionally use `[ValidateInput(false)]`.

## Cross-cutting findings across the module

### A. Query volume and tenant boundary

- Standard `GetGrid()` actions call `ToArray()` on the entire relevant DbSet before projecting display columns.
- These queries have no visible pagination, sort allow-list or tenant predicate in the controller action.
- Detail/Edit/Delete paths load records using `Find(id)`; ownership and tenant scope are not visible in these action methods.
- LedgerHead's related grids filter by a parent ID but do not visibly establish tenant ownership of the parent or children.
- BaseController's shared checks may add menu/authorization behavior, but the action-level tenant/resource predicate is not visible here. The shared base's broad exception handling is documented separately and requires runtime verification.

**Modern requirement:** server-side tenant-scoped queries, resource authorization, DTO projection in SQL, bounded paging/sorting, and tests proving cross-tenant IDs cannot read or mutate records.

### B. Request binding, validation and errors

- Create actions bind legacy ORM entities directly (for example, `Create(Invoice ObjInvoice)`) and pass them to EF.
- Edit and MultiViewIndex write actions commonly set `db.Entry(entity).State = EntityState.Modified`, making the full submitted entity eligible for update.
- `ValidateInput(false)` is present on many writes, relaxing MVC request validation. It is not itself proof of XSS, but requires strict validation and safe output encoding wherever free text is accepted.
- Catch blocks return `ex.Message` in response content. That may expose internal implementation/database details and makes error handling inconsistent.
- Validation errors are concatenated into strings with HTML `<br/>`; callers/views must not treat these strings as trusted HTML.
- Anti-forgery attributes are present on the inspected POST writes, which is a positive control, but do not replace authorization, tenant scoping or safe binding.

**Modern requirement:** request/command DTOs, explicit field allowlists, server-controlled audit/tenant IDs, business validation, safe generic error responses with correlation IDs, and structured logs.

### C. Delete and accounting integrity

- DeleteConfirmed actions call EF Remove and SaveChanges for ledger heads, fee heads, invoices, income, expenses and salary payments; the controller code does not implement reversals, soft-delete policy, period locks or immutable accounting audit.
- Actual FK constraints may prevent some deletions, but the controller alone does not define the intended business rule.
- Amounts/statuses are accepted through bound entities. The controllers do not visibly enforce decimal precision/range, currency, duplicate prevention, idempotency, approval workflow or period close.
- Invoice fields include student, date, payment method, subtotal, discount, payment status, due amount, total, fee-head text and audit metadata. This grid shape does not establish a transaction ledger, payment allocation history, receipt sequence, immutable invoice snapshot or reconciliation.
- Income and expense controllers associate ledger head/payment method and date/amount; Income also associates a session year. Controller code does not prove period/tenant consistency, reversal handling or accounting reconciliation.
- FeesHead is a master with name/amount/note. A fee-head default amount should not silently change historical invoices; invoices need immutable snapshots and explicit effective-date policy.
- LedgerHead has ParentId and child grids. Validate parent belongs to same tenant, prevent cycles, and prevent deleting/repurposing a ledger head while referenced.
- SalaryPayment grid exposes pay components and totals (basic, allowances, deductions, gross/net, overtime, bonus, penalty, month, method and expense linkage). Controller binding does not establish server-side formula calculation, employee/pay-period eligibility, approval, payment status, reversals or separation of payroll from expense accounting.

## Controller-by-controller notes

### 1. ExpenseController
- Grid materializes every expense and displays ledger head, payment method, amount, date, running year and note.
- Create inserts the submitted Expense entity; Edit and MultiViewIndex mark submitted entity Modified.
- Delete performs a direct entity removal.
- No action-level tenant predicate, pagination, duplicate/idempotency protection, approval or reversal workflow is visible in the controller.

### 2. FeesHeadController
- Grid materializes all fee heads and displays name, amount and note.
- Direct entity binding is used for create/edit; edit uses whole-entity Modified state.
- Delete directly removes the fee-head record.
- Define fee-head applicability, currency/precision, default vs student-specific fees, effective dates and how historical invoices retain prior fee amounts.

### 3. IncomeController
- Grid materializes all income rows and projects ledger head, payment method, amount, date, session year and note.
- Create/Edit use direct entity binding; writes do not visibly validate that ledger head, payment method and session belong to the same tenant.
- Define accounting period, source reference, duplicate prevention, approval, reversals and reconciliation with the ledger.

### 4. InvoiceController
- Grid materializes all invoices and returns student name, date, payment method, subtotal, discount, status, due amount, total, fee-head text and audit fields.
- Create inserts a submitted Invoice; Edit/MultiViewIndex use whole-entity Modified state; Delete removes the invoice.
- No visible server-side calculation guarantees that subtotal, discount, total and due amount agree. PaymentStatus is not a substitute for a payment transaction ledger.
- Modern flow should generate invoice numbers server-side, snapshot line items and pricing, calculate totals on the server, record payments separately, support partial payments/refunds/reversals, prevent duplicate payment requests, and reconcile receipts.

### 5. LedgerHeadController
- Grid materializes all ledger heads and exposes Head, Note and ParentId.
- ParentId is user-selectable and no cycle or referenced-ledger protection is visible.
- Child grids expose SalaryPayment, Income and Expense rows filtered by supplied parent ID; they materialize the matching results with no visible pagination.
- Enforce tenant-scoped tree structure, cycle prevention, stable ledger identifiers, accounting-period rules and safe deletion/merge policy.

### 6. SalaryPaymentController
- Grid materializes all salary-payment records and returns compensation components, totals, month, payment method, ledger/expense label and audit fields.
- Create accepts a submitted SalaryPayment entity; Edit/MultiViewIndex mark it fully Modified; Delete removes it.
- The controller does not visibly recalculate gross/net totals from trusted salary rules or validate period uniqueness/employee eligibility.
- Modern payroll requires server-calculated totals, versioned salary policy, attendance/leave/overtime inputs as appropriate, approvals, payslip snapshots, payment settlement status, reversal/adjustment records, restricted access and immutable audit.

## Priority remediation order

1. Tenant and resource authorization for every list/detail/write/delete endpoint.
2. Replace whole-entity binding with command DTOs and explicit updates.
3. Move financial calculations to tested server-side domain services; never trust submitted totals/status/audit fields.
4. Replace hard deletes of financial records with controlled void/reversal workflows and immutable audit, subject to accounting/legal policy.
5. Add idempotency and unique business keys for invoices/payments/pay periods; reconcile payment records to receipts/ledger.
6. Add paging/sorting/filter allow-lists and avoid materializing complete tables.
7. Stop returning raw exception messages; encode validation errors and remove unnecessary `ValidateInput(false)`.
8. Add tenant-crossing, tampering, duplicate-payment, rounding, reversal, concurrency and period-lock tests at the module level.

## Verification limits

No build, automated tests, HTTP requests, database connection, migrations or sample SQL execution were performed. Findings describe controller source only; views, BaseController runtime behavior, schema constraints and actual deployment exposure require separate verification. Overall weighted audit baseline remains **44% complete / 56% remaining**.
