# Junction LMS — Complete Module Review: Announcements & Calendar

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Review mode:** Complete-file static review of the four Announcement controllers as one module.

## Files reviewed in full

- `SeekerGateway/Controllers/Announcement/EventController.cs`
- `SeekerGateway/Controllers/Announcement/HolidayController.cs`
- `SeekerGateway/Controllers/Announcement/NewsController.cs`
- `SeekerGateway/Controllers/Announcement/NoticeController.cs`

Each controller inherits `BaseController`, creates an `SIContext`, and exposes the common Index/GetGrid/Details/Create/Edit/Delete/MultiViewIndex pattern. Write actions generally have `[HttpPost]` and `[ValidateAntiForgeryToken]`; many also use `[ValidateInput(false)]`. Create/Edit/MultiViewIndex use direct entity binding; Edit/MultiViewIndex often mark the full entity Modified. Exceptions are returned to the caller as text.

## Module behavior and findings

### Event
- Grid loads all events into memory and projects title, target role, place, from/to dates, image, details and audit fields.
- Event create/edit accepts an uploaded EventImage or the client-provided `HideImage1` value, then stores the submitted event entity.
- No visible date-order validation (FromDate <= ToDate), role audience policy, tenant predicate, publication state, upload validation or safe HTML rendering policy is implemented in this controller.
- A role audience field is not equivalent to per-recipient authorization; audience must be resolved against the authenticated tenant and current role membership at read/delivery time.

### Holiday
- Grid materializes all holidays and exposes title, from/to dates, note and audit metadata.
- Create/edit binds the entire Holiday entity; edit marks all fields Modified.
- No visible date-range validation, overlapping-holiday policy, academic-session/tenant scope or published/effective-state workflow is implemented here.
- Decide whether holidays are tenant-wide, campus-specific (optional module), academic-session-bound or region-specific; enforce the selected scope consistently.

### News
- Grid materializes all news rows and exposes title, date, image, text and audit metadata.
- Image handling follows the same upload-or-client-hidden-filename pattern as Event.
- News content is user-controlled content. Controller `ValidateInput(false)` relaxes MVC request validation; it does not establish safe HTML sanitization or safe output encoding in the views.
- No visible draft/scheduled/published state, publish/unpublish authorization, tenant scoping, audience policy, image ownership or content moderation workflow is established by the controller.

### Notice
- Grid materializes all notices and exposes title, publish date, role target, details and audit metadata.
- Notice's role target needs a defined audience model. The controller does not prove the audience is tenant-scoped or that users are authorized when opening a notice.
- No visible draft/scheduled/published state, expiry, acknowledgment/read receipt, revision history or delivery record is established here.
- Do not treat a stored target role or a hidden menu item as access authorization.

## Cross-cutting risks

1. **Tenant and resource scope:** list actions call `ToArray()` over the table, and record actions use `Find(id)`; explicit tenant/resource ownership is not visible in the controller body. Shared BaseController behavior is not a substitute for tested resource-level scope.
2. **Content injection:** Event, News and Notice include free-text fields; several write actions use `ValidateInput(false)`. Views must be reviewed for raw HTML rendering, JavaScript string concatenation and unsafe URL construction. Static controller findings alone do not prove exploitability.
3. **Upload trust:** Event/News accept an existing filename/path via a hidden form field if no new file is uploaded. A client-controlled hidden value must not decide storage identity or file ownership.
4. **Over-posting:** direct binding and whole-entity Modified state can allow client-supplied fields (including audit/relationship/publication fields) to be overwritten.
5. **Performance:** each GetGrid materializes the complete table, without visible paging, tenant filtering or sort allow-list.
6. **Errors:** exception messages are returned to callers; validation messages are concatenated with HTML breaks. Use structured server logs, correlation IDs and generic client errors.
7. **Publication and lifecycle:** content needs explicit draft, scheduled, published, expired/archived states with authorized transitions and timestamps; a date field alone is not a publication workflow.
8. **Audience delivery:** define whether content is visible on login, via dashboard, email, push or another channel. A database row does not prove delivery; record delivery attempts/results separately where needed.

## Recommended modern behavior

- Tenant-owned content rows with trusted tenant context; optional campus/branch scope only if the optional module is enabled.
- Typed DTOs and explicit writable-field allowlists; server-generated IDs and audit timestamps.
- Validate dates and lifecycle transitions in a domain service.
- Separate authoring permission from publish permission; audit edits and publication changes.
- Sanitize allowed rich text with a maintained allow-list sanitizer, encode ordinary text, and test views for stored/DOM XSS.
- Store media under generated opaque IDs in private storage; validate extension, content signature, size and image decoding; never trust a submitted filename/path.
- Server-side paging and tenant filtering before projection.
- Audience checks on every read and on notification/link opening; optional delivery receipts and acknowledgment records.
- Whole-module tests for cross-tenant reads/writes, role audience mismatch, invalid date ranges, unsafe markup, upload spoofing, scheduled publication, duplicate delivery and concurrent edits.

## Verification limits

No build, tests, HTTP requests, database connection, migration or upload exploit attempts were performed. Views and helper implementation are outside this controller-only report and remain to be inspected. Overall weighted audit baseline remains **44% complete / 56% remaining**.
