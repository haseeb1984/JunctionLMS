# Focused Review — File Uploads, Documents, Finance and Staff Attendance

**Date:** 2026-10-25  
**Method:** Static source inspection; no runtime requests or database access.

## 1. Uploads and document records

Inspected `MyDocumentController`, `EmailAttachmentController`, and `AssignmentController`.

### Confirmed source patterns
- Document and email attachment controllers save uploaded files beneath `Server.MapPath("~/Uploads")` through `MicrosoftHelper.MSHelper.StarkFileUploaderCSharp`.
- When a new upload is not supplied, the POST actions accept a hidden form field (`HideImage1`) as the persisted filename/path. Hidden form values are client-controlled and cannot be trusted as file ownership or storage references.
- The controllers accept full `MyDocument` / `EmailAttachment` ORM objects and mark complete entities Modified during edits. That permits fields beyond the intended upload to be submitted unless constrained elsewhere.
- Document `GetGrid()` materializes the full table before projection and includes associated user/student names, filename, extension, size and audit metadata.
- Email attachment `GetGrid()` materializes all attachment rows and returns the related message subject, `FileUrl`, and deletion state. The grid itself does not establish the caller's authorization to the parent message.
- Some upload/write actions catch exceptions and return `ex.Message` to the caller.
- The repository contains a `SeekerGateway/Uploads` directory with sample files. Their presence does not establish how production files are stored, served, scanned, or authorized.
- The helper implementation and every upload/download/serve call site were not fully located in this pass. Therefore file type/size/path validation, randomized naming, malware scanning, and whether uploads are served as executable/static content remain open rather than assumed safe or unsafe.

### Required rebuild design
1. Upload through a dedicated storage service; persist an opaque file ID and metadata, not a user-supplied path.
2. Validate extension, detected MIME/content signature, size, file count and permitted formats server-side; reject path separators and traversal. Generate storage keys server-side.
3. Store private student, guardian, assignment, and message attachments outside the public web root or in private object storage. Deliver via an authorized endpoint or short-lived scoped URL.
4. Authorize the tenant, parent resource, and relationship on both upload and every download; a file ID/URL alone is never authorization.
5. Add malware scanning/quarantine where appropriate, safe content-disposition/content-type, audit events, retention/deletion rules and storage cleanup for replaced files.
6. Do not allow hidden client fields to choose an existing file reference; replacement must load and authorize the existing server-side record.
7. Avoid returning raw exception messages and avoid full-table grids.

## 2. Finance: invoice, income, expense, fee heads and salary payment

Inspected controller source for `InvoiceController`, `IncomeController`, `ExpenseController`, `FeesHeadController`, and `SalaryPaymentController`. This review is a focused pattern review, not a full accounting workflow audit.

- CRUD screens use legacy ORM entities as action parameters; edit paths commonly set `EntityState.Modified`. Modern APIs must accept narrow DTOs and calculate monetary fields server-side.
- Broad grid queries commonly materialize the full table with `ToArray()` before projecting fields. Apply tenant/accounting-period scope and pagination before materialization.
- Exception details are returned in some legacy write paths. Replace them with stable problem responses and server-side correlation logs.
- The controller patterns do not, by themselves, establish payment-provider integration, transaction idempotency, reconciliation, immutable receipts, reversal flows, accounting period locks, approval thresholds, or atomic posting. These remain requirements to define and verify, not claims that the legacy app has none anywhere.
- Fee-head defaults must not silently rewrite historical invoices. An invoice should snapshot charge description, amount, currency, discount, due date and relevant policy when issued.
- Salary totals, deductions and net pay must be computed and validated server-side from approved payroll inputs; do not trust client-submitted gross/net totals.
- Income/expense and salary payment records need tenant-owned ledger/account references, permissions, period rules, reversals rather than destructive edits where financial history has been posted, and a full audit trail.

### Rebuild verification scenarios
- Cross-tenant invoice, fee-head, ledger and payroll IDs are rejected.
- A duplicate payment callback/request cannot post twice (idempotency key + unique constraint).
- Failed/partial payment leaves a consistent state; reconciliation can explain provider and ledger differences.
- Reversal/refund retains original transaction and links the compensating entry.
- Issued invoice amounts remain stable when a fee head changes later.
- Payroll values are recomputed server-side and cannot be over-posted.
- Concurrent edits/postings are protected by transactions/concurrency tokens.
- Closed accounting periods reject new postings unless an explicitly authorized reopening process is used.

## 3. Staff attendance

Inspected `UserAttendanceController`.

- The grid materializes all staff attendance records and includes user name, presence flag and audit metadata.
- Create/edit accept the full ORM entity; edit marks it Modified.
- The action body does not visibly establish a unique attendance business key, tenant/user relationship, attendance date/session, or correction workflow. Other layers/constraints have not been fully inspected.
- A boolean presence field alone cannot represent late, leave, remote, excused, missed-punch, or corrected states without a documented rule set.

**Required rebuild design:** define attendance period/date and status vocabulary; enforce staff membership in the tenant; constrain entry to authorized supervisors/self-service rules; prevent duplicates; preserve corrections with actor, timestamp and reason; apply transactional bulk entry and tests for concurrent submissions.

## 4. Evidence limits and next gates

- No upload helper implementation or all file-serving routes were fully enumerated.
- Finance flows, database constraints, and any payment integrations require end-to-end tracing.
- No build, tests, HTTP requests, database reads/writes, migrations, merge or deployment occurred.
- Do not claim exploitability solely from these static patterns; confirm effective authorization, routing and database constraints before severity classification.
