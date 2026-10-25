# Full-File Module Review — Email, Hostel, Library and Transport

**Branch:** `work/phase-1-discovery`  
**Scope:** Static full-file reads of 12 MVC controller files. No build, tests, runtime, or database activity.

## Files reviewed

- Email: `EmailMemberController.cs`, `EmailMessageController.cs`
- Hostel: `HostelController.cs`, `HostelMemberController.cs`, `HostelRoomController.cs`, `HostelTypeController.cs`
- Library: `LibraryBookController.cs`, `LibraryIssueAndReturnController.cs`, `LibraryMemberController.cs`
- Transport: `TransportMemberController.cs`, `TransportRouteController.cs`, `TransportVehicleController.cs`

## Cross-cutting action-level findings

Across the reviewed controllers, the common generated CRUD pattern is visible: grids frequently call `ToArray()` before projection; details/edit/delete use `Find(id)`; edits assign the posted entity state to `EntityState.Modified`; and `ValidateInput(false)` appears on several create/edit/multiview actions. These patterns create unbounded list/over-fetching risk, weak resource ownership boundaries, over-posting risk and increased output-encoding burden. They are not proof that every route is exploitable; runtime authorization and view behavior were not tested.

No explicit tenant predicate or per-resource ownership check was visible in the reviewed grid/detail/edit/delete action bodies. The legacy system is single-tenant-shaped; a modern multi-tenant rebuild must enforce tenant filtering centrally and at service/query boundaries.

## Email module

### EmailMemberController
- `GetGrid()` materializes all email-member rows and returns message subject, recipient user ID, read state and update date without a visible tenant or recipient filter.
- CRUD uses direct `Find(id)` and full-entity update patterns.
- Message membership must be authorized against both the message and recipient; a user-supplied ID alone is not authority.

### EmailMessageController
- `GetGrid()` returns sender ID, subject, full `MailText`, send date, student flag, approval status and approver metadata for all loaded messages. Full body text should not be included in broad list DTOs unless needed and authorized.
- `EmailMemberGetGrid(id)` and `EmailAttachmentGetGrid(id)` use a caller-provided message ID. The message must first be authorized for the current tenant and actor, and the member/attachment records must be scoped through that authorized message.
- The presence of `IsApproved`, `ApprovedBy`, and `ApprovedDate` fields does not establish an approval workflow or enforce that only approved messages can be sent. Delivery, retries, provider credentials, and audit behavior were not established by these controllers.
- Attachment URL safety and private file delivery are covered separately in `FOCUSED_FULL_FILE_REVIEW_DOCUMENTS_UPLOADS_LAYOUT_NOTIFICATIONS.md`.

## Hostel module

### HostelController, HostelTypeController, HostelRoomController, HostelMemberController
- Grids materialize whole sets before projection and expose hostel names, addresses/contact numbers, room numbers, seat capacity, price, user/student association and audit fields without visible tenant filtering.
- Child grids such as room/member lookups take supplied parent IDs. Parent-to-child association must be checked within the current tenant before returning records.
- `HostelRoom` has capacity and price fields, but the controller does not establish bed allocation constraints, occupancy invariants, duplicate assignment prevention, date ranges, billing, or transactional admission/removal rules.
- `HostelMember` can associate user/student and room; controller actions do not visibly enforce mutually valid identities, room capacity, or no duplicate active occupancy.
- Deletion behavior around rooms/hostels with current occupants depends on database relationships and business policy; it was not executed or inferred from controllers alone.

## Library module

### LibraryBookController
- Grid returns book identifiers, ISBN, title, edition, author, language, price, quantity, shelf/almira and cover picture. No tenant filtering or pagination is visible.
- Cover upload uses the shared uploader and accepts hidden filename when no new file is uploaded; see upload review for helper uncertainty.
- The model appears to combine title/catalogue information with a quantity field. Rebuild should decide whether title/edition is a catalogue item and physical inventory is represented by separate copy/barcode records.

### LibraryMemberController
- Grid exposes library ID and linked user/student identity without visible tenant/owner filter.
- Child grid uses a supplied library-member ID to fetch issue/return data; authorize the member first and scope transactions through it.

### LibraryIssueAndReturnController
- Grid returns book title, library member ID, issue/due/return dates and audit fields across all loaded rows.
- Controller CRUD does not establish stock reservation, copy-level availability, active-loan uniqueness, overdue calculation, renewals, fines, lost/damaged states, or concurrent checkout protection.
- Issue/return should be a transactional domain operation with explicit actor audit, policy checks, and idempotent state transitions, not unrestricted entity CRUD.

## Transport module

### TransportRouteController
- Grid exposes route title, start/end, fare and assigned vehicle; child grid uses caller-provided route ID. Tenant and route ownership are not visibly enforced in the action bodies.
- The controller does not establish vehicle capacity checks, stop ordering, student pickup/drop-off assignment, fare policy, or conflict prevention when a vehicle is assigned to multiple active routes.

### TransportVehicleController
- Grid returns vehicle number/model, driver, license, contact and note. No tenant predicate is visible.
- License expiry, driver authorization, capacity, vehicle maintenance/availability and assignment conflicts are not enforced visibly in these CRUD actions.

### TransportMemberController
- Grid returns route title and linked user/student identity without visible tenant filter.
- The controller does not establish a single active transport assignment, effective dates, route capacity, student eligibility, pickup/drop-off details or fee ledger integration.

## Rebuild requirements

1. Tenant-scoped queries and resource ownership checks for every list, detail, child-grid, update, and delete action.
2. Paginated/projected DTOs; do not materialize entire tables before filtering/paging.
3. Load authorized existing records before applying explicitly allowed field updates; avoid binding persistence entities directly from HTTP input.
4. Separate message composition, approval, delivery, retries, recipient state and attachment access into auditable workflows.
5. Hostel room occupancy and library circulation require transactional invariants and concurrency-safe operations.
6. Transport routes, vehicles, students, capacity and assignment periods need explicit constraints and conflict validation.
7. Define soft-delete/archive policy for records with financial, attendance, circulation or historical references.
8. Apply server-side validation independent of UI and enforce tenant scope in background jobs and exports as well as HTTP requests.

## Verification boundary

This is a source-level review, not a runtime security certification. No test/build/database action was performed. No application code was changed.
