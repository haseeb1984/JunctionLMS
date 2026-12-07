# Action-Level Review — Library Catalogue/Members and Visitor Register

**Review date:** 2026-10-25  
**Scope files:**
- `SeekerGateway/Controllers/Library/LibraryBookController.cs` — blob `67e0656fe731910ce3bfd19d25bfe09db7379f43`
- `SeekerGateway/Controllers/Library/LibraryMemberController.cs` — blob `b93d7745d6e0dc041a080f0791101cae1c385462`
- `SeekerGateway/Controllers/Users/VisitorController.cs` — blob `9ee556179f3eeab730d621f7332fd17631899c77`

Static source review only; no runtime or DB tests.

## 1. Inventory

| Controller | Public action signatures | Additional child-grid actions |
|---|---:|---:|
| LibraryBookController | 12 | LibraryIssueAndReturnGetGrid |
| LibraryMemberController | 12 | LibraryIssueAndReturnGetGrid |
| VisitorController | 11 | None observed |
| **Total** | **35** | **2 child-grid signatures included in totals** |

All three inherit `BaseController`. The controllers have no explicit `[Authorize]` attribute in the reviewed source. This is not by itself proof of anonymous access because inherited controller behavior and routing still apply. The BaseController's empty catches and AJAX missing-menu behavior are separately documented in `FOCUSED_SECURITY_REVIEW_LEGACY_BASECONTROLLER_AUTHORIZATION.md`.

## 2. LibraryBookController

- Grid loads all books with `db.LibraryBooks.ToArray()` and returns title, book ID, ISBN, edition, author, language, price, quantity, storage location (AlmiraNo), cover path and audit fields.
- Create/Edit/MultiViewIndex accept an uploaded cover picture and a hidden `HideImage1` value; source uses the legacy uploader into `~/Uploads`. Client-supplied stored path must not be trusted in modern code.
- Three POST paths use `[ValidateInput(false)]`, broad entity binding and write operations; edits use EF `EntityState.Modified`.
- Related `LibraryIssueAndReturnGetGrid(id)` is a child-resource surface. The requested book ID must be authorized and tenant-scoped before listing issue/return data.
- Catalogue title, ISBN/edition and quantity do not establish a robust physical-copy model. One title can have multiple individually tracked copies with barcodes/statuses; this is a modern design decision to confirm rather than assuming a single quantity field is enough.

## 3. LibraryMemberController

- Grid returns library ID, optional linked user name, optional student name and audit fields for all library members.
- Member identity may link to either a user or a student in the source projection; eligibility and mutual exclusivity are not established by the grid action.
- `LibraryIssueAndReturnGetGrid(id)` exposes circulation records by member ID; enforce member ownership, tenant, permitted staff roles and field minimization.
- Standard CRUD uses direct entity binding, full-table grid materialization and EF Modified updates; error handling pattern returns `ex.Message` in response text.
- Modern rules to define: member eligibility, copy assignment, maximum active loans, due dates, renewals, lost/damaged handling, fines if applicable, return validation, duplicate actions and concurrency. Do not invent fines or limits without owner approval.

## 4. VisitorController

- Grid returns visitor name, phone, origin, person being visited, reason, remarks, visit date and audit fields for all visitor records.
- These fields are personal and operationally sensitive. Restrict access to authorized front-desk/security/school leadership roles, scope records by tenant/site, avoid broad export/list exposure, and set retention/deletion rules.
- Standard CRUD binds entity models and sets EF state to Modified on edit. No tenant predicate or explicit role policy is visible in these action bodies.
- Modern workflow should define check-in/check-out state, host confirmation, badge/identity handling if required, retention, emergency/audit access and correction history; the legacy CRUD surface alone does not establish these behaviors.

## 5. Shared findings and target requirements

1. Tenant scope is not visible in these controller action bodies; every book/member/loan/visitor query and mutation must be scoped server-side.
2. Avoid unpaged `ToArray()` grids; use DB-side paging/filtering and purpose-specific DTOs.
3. Use request DTO allowlists; never accept tenant, ownership or audit actor fields from client-bound entities.
4. Replace the legacy upload folder and hidden file path with the shared private storage abstraction, server-generated keys, content validation and authorized downloads.
5. Return safe error responses; never send exception text to clients.
6. Use transactions/concurrency checks for issuing/returning a copy and updating availability.
7. Ensure library circulation endpoints authorize the member, physical copy, borrower and tenant relationship; an integer ID is not authorization.
8. Add audit events for issue, renewal, return, lost/damaged status and visitor check-in/out.
9. Tests: cross-tenant book/member/loan access; unauthorized visitor PII; forged cover path; oversize/invalid cover file; concurrent last-copy checkout; double return; invalid member link; pagination limits; safe handling of missing IDs.

## 6. Status

Focused static review recorded. No runtime tests were run. These controllers remain open until inherited authorization and route behavior are traced, domain rules are agreed, and negative tests pass.
