# Junction LMS — Finance, Documents and Uploads Action Review

**Branch:** `work/phase-1-discovery`  
**Review date:** 2026-10-25  
**Evidence:** static inspection of selected legacy MVC actions only. No runtime tests, file upload attempts, database checks, or payment processing tests have been run.

## Scope and boundaries

Sampled:
- `Accounting/InvoiceController.cs`
- `Class/AssignmentController.cs`
- `FileManager/MyDocumentController.cs`
- `Email/EmailAttachmentController.cs`

These controllers inherit `BaseController`, whose broad exception handling around authentication/permission checks is separately documented in `IDENTITY_AUTHORIZATION_AUDIT.md`. Inherited menu checks do not prove object-level authorization, tenant isolation, or secure file delivery.

## Action review matrix

| Action / route pattern | Verb evidenced | Source observation | Security / business-rule gap to resolve | Modern acceptance rule |
|---|---|---|---|---|
| `Invoice/GetGrid` | Conventional GET; JSON `AllowGet` | Reads all invoice entities with `ToArray()`; projects student name, date, payment method, subtotal, discount, status, due amount, total and fee head | No tenant predicate or paging visible in action. Broad financial fields appear in a grid response. | Tenant-scoped paginated query; response DTO tailored to role; guardian/student visibility only through verified relationship; no cross-tenant totals or exports. |
| `Invoice/Details/{id}` | Conventional GET | `db.Invoices.Find(id)`, then returns full invoice model | No tenant/relationship predicate visible in action; record ID lookup alone is not authorization. | Load by tenant + ID, then enforce financial permissions and student/guardian relationship policy. |
| `Invoice/Create` | GET form; POST has `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | POST binds `Invoice` ORM entity directly and saves it; catches and returns exception text | No visible server-side recalculation, tenant ownership check, relationship validation, immutable amount snapshot, idempotency key, payment ledger or audit event in this action. | Accept an allowlisted invoice command; derive tenant and actor server-side; validate student/fee/session; calculate totals server-side using versioned rules; snapshot line items and discounts; create immutable financial event/audit record. |
| `Invoice/Edit/{id}` POST | POST with anti-forgery attribute | Binds invoice entity and marks it `Modified` | Entity replacement may permit protected field edits. No visible rule distinguishing draft correction from issued/paid invoice, or reversal/credit-note flow. | Do not overwrite posted financial facts. Use explicit draft editing, void/reversal/credit-note workflows, reason and approver where required, and append-only payment/adjustment events. |
| `Assignment/GetGrid` | Conventional GET; JSON `AllowGet` | Reads all assignments and returns title, class, subject, deadline, file path, note and session | No tenant/class membership predicate or paging visible. File reference returned broadly. This controller shows assignment records, not proof of student submission/feedback/grading workflows. | Scope assignments by tenant, session, class and learner/teacher entitlement; use safe file IDs and authorized download handlers; define submissions, due-date policy, feedback, grading and progress workflows explicitly. |
| `Assignment/Create` / `Edit` POST | POST with anti-forgery attribute | Binds full assignment entity; accepts uploaded file or hidden existing file name; writes to shared `~/Uploads`; returns exception text on failure | Hidden file-name fields can be tampered with; class/subject/session compatibility, tenant ownership and upload helper guarantees not established. `ValidateInput(false)` is present. | Use DTO allowlist; verify class/subject/session belong to same tenant and are compatible; never trust a hidden file path/name; validate size, extension and content signature; generate opaque storage keys; malware-scan where supported; store outside executable web root; return safe errors. |
| `MyDocument/GetGrid` | Conventional GET; JSON `AllowGet` | Reads all document rows and returns associated user/student, title, file name, extension and size | No tenant predicate, paging, or viewer-specific ownership policy visible. Document metadata itself can be sensitive. | Scope list and metadata by tenant plus user/student ownership and explicit permissions; paginate; avoid exposing physical storage paths or guessable filenames. |
| `MyDocument/Details/{id}` | Conventional GET | Finds by global ID and returns full document model | No tenant or user/student relationship authorization visible. Actual download action and its policy require separate tracing. | Authorize metadata and download independently; verify the requesting user's permitted relationship to linked user/student; use short-lived authorized download URLs or an authenticated streaming endpoint. |
| `MyDocument/Create` / `Edit` POST | POST with anti-forgery attribute | Binds full document entity; accepts uploaded file or hidden filename; uses shared `~/Uploads`; direct entity modification on edit | Client may potentially alter ownership links or file metadata through binding; helper validation and safe storage guarantees are unknown. | Create/update DTO allowlist; derive tenant/owner from trusted context unless a privileged actor explicitly selects a valid owner; immutable server-generated storage key; validate content and size; audit metadata and file changes. |
| `EmailAttachment/GetGrid` | Conventional GET; JSON `AllowGet` | Reads all attachments and returns message subject, `FileUrl` and deletion flag | File URL can leak storage details or permit direct access; tenant/message recipient access is not shown. | Return safe attachment IDs, not raw storage paths; verify access to parent message and tenant for every metadata/download request; enforce soft-delete and retention policy. |
| `EmailAttachment/Create` / `Edit` POST | POST with anti-forgery attribute | Binds attachment entity and accepts upload or hidden file name; uses shared `~/Uploads` | Parent message authorization, tenant ownership, uploader safety, hidden-field tampering and delivery lifecycle are not established. | Verify parent message tenant and permission; use secure file pipeline; record uploader/audit; attachment download inherits message access policy; external delivery and retries are separate tested workflows. |

## Static findings

1. Invoice create/edit actions bind a full ORM entity. The inspected actions do not visibly establish server-calculated totals, a transaction ledger, idempotent payment handling, reconciliation, or immutable correction/reversal semantics. This does not prove those features are absent elsewhere; their implementation is not established by these actions.
2. Invoice grid reads all invoice rows before projection, with no tenant filter or paging visible in this action.
3. Assignment, document and email attachment controllers use a shared upload helper and `~/Uploads`; the helper's validation and storage guarantees have not been verified in this pass.
4. Several create/edit actions accept a hidden filename field when no new file is uploaded. Client-supplied filename/path data must not be treated as trusted storage identity.
5. Document and attachment controllers load by global numeric ID in the sampled details actions. Tenant ownership and object-level authorization are not visible in these action bodies.
6. Raw exception messages are appended to client responses in sampled create/edit flows. Error details can reveal internal implementation data; modern responses must be safe and correlated with server-side logs.
7. An assignment record has content/deadline/file metadata, but this sample does not prove learner submissions, feedback, grading, plagiarism checks, progress tracking or notification delivery exist.

## Modern finance model requirements

- Keep **school fee billing** separate from **Junction SaaS subscription billing**: different customers, authorization, ledgers, payment providers, reconciliation and reporting.
- Model invoice, invoice lines, adjustments/discounts, payment attempts, confirmed payments, allocations, refunds/reversals and receipts as distinct concepts where the selected business scope requires them.
- Treat provider webhooks as untrusted and potentially duplicated/out of order; verify signatures, use idempotency keys, reconcile against provider state, and never mark a payment paid solely from a client redirect.
- Do not silently rewrite issued or paid invoices. Record adjustments/reversals with actor, timestamp, reason and references.
- Calculate monetary values server-side using fixed decimal types and explicit currency/rounding rules; persist historical line-item and discount snapshots.
- Tenant-scoped unique identifiers and relationships must be enforced in application logic and database constraints where supported.

## Modern file handling requirements

- Store files behind an abstraction (local persistent storage or supported object storage), not hardcoded physical paths.
- Generate opaque server-side object IDs; never trust client-supplied paths, extensions, MIME types or hidden filename fields.
- Enforce maximum size, allowlisted content types/extensions and file-signature checks; sanitize display names; block executable content; scan where appropriate.
- Keep private files outside public web root. Every metadata read and download must authorize tenant, parent resource and user relationship.
- Use short-lived scoped download links only when their access model is explicit; revocation, expiry, retention and deletion must be defined.
- Log upload/download/deletion decisions without logging file contents or secrets.

## Acceptance tests required (not run)

- Tenant A cannot list, view, alter, export or download Tenant B invoices, assignments, documents or email attachments by changing IDs, filters or hidden fields.
- An unauthorized guardian cannot view unrelated student invoices, assignments, documents or message attachments.
- Client-submitted totals, tenant IDs, owner IDs, file paths and storage keys are ignored or rejected unless explicitly permitted and validated.
- Duplicate/out-of-order payment webhook and retry events do not double-credit or double-receipt; invalid signatures do not change payment state.
- Issued/paid invoices cannot be silently edited; authorized correction produces an auditable adjustment/reversal.
- Oversized, mismatched-content, disallowed and executable uploads are rejected; errors do not reveal stack traces or internal paths.
- Direct file URLs cannot bypass authorization; deleted/expired/retained files follow policy.
- Responses are paginated and do not leak raw storage paths, secrets, unrelated tenant data or broad sensitive metadata.

## Completion boundary

This is a focused static action review, not a full finance or upload audit. The shared upload helper, all delete/download endpoints, payment workflows, data-layer constraints, and runtime authorization still require dedicated inspection. No test execution or production readiness is claimed.
