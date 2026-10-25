# Action-Level Review — Announcements (Events, Holidays, News, Notices)

**Branch:** `work/phase-1-discovery`  
**Review date:** 2026-10-25  
**Scope:** Direct source-body review of four legacy MVC controllers. Static only; no app execution or exploitability testing.  
**Files reviewed:**  
- `SeekerGateway/Controllers/Announcement/EventController.cs` (source blob `52d7fb02cdd3d53eda361ccb748b8e1f413ee642`)
- `SeekerGateway/Controllers/Announcement/HolidayController.cs` (source blob `447ee2ea42bcbd032e5363165ac1e77f332c7ee6`)
- `SeekerGateway/Controllers/Announcement/NewsController.cs` (source blob `eb9a1861d321a85c7872d78c834348cb56ff5ccf`)
- `SeekerGateway/Controllers/Announcement/NoticeController.cs` (source blob `1f09f34a105f1c407f1a25de6324c84f13d08633`)

## 1. Shared routing and inherited authorization context

All four classes inherit `BaseController`, which is responsible for legacy menu/permission checks in the inspected design. The global MVC filter registration adds only `HandleErrorAttribute`; it does not establish a global authentication policy in the inspected `FilterConfig.cs`. MVC conventional routing is enabled and the BaseController implementation has exception suppression around authorization/menu paths, so the effective security decision for each action still requires inherited-base trace and runtime tests. No controller is marked action-level closed.

No explicit tenant/school predicate appears in the reviewed action bodies. The legacy schema/source review has not established a tenant key. This is a high-priority design gap for the modern rebuild; it is not proof of an exploit in any specific deployed legacy environment.

## 2. Common action surface (11 public actions per controller)

Each controller exposes the following public actions, with overloaded POST methods for the same action names:

| Action surface | Verb/attribute evidence | Source behavior | Review status |
|---|---|---|---|
| `Index()` | No explicit verb attribute | Returns view | Route and inherited authorization still open |
| `GetGrid()` | No explicit verb attribute; JSON allows GET | Materializes full DbSet with `ToArray()`, then projects fields into `aaData` | No pagination or visible tenant predicate; audience and data exposure need explicit policy |
| `Details(id)` | No explicit verb attribute | Finds by primary key, returns view/404 | No visible tenant/relationship predicate |
| `Create()` | No explicit verb attribute | Loads role dropdown for Event/Notice; otherwise returns view | Role list scope/authorization needs review |
| `Create(entity, ...)` | `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Binds legacy entity, checks ModelState, inserts and saves | Entity over-posting risk; permissive input validation; fields such as audit metadata should be server-owned |
| `Edit(id)` | No explicit verb attribute | Finds entity by primary key, returns edit view and sometimes role dropdown | No visible tenant/resource authorization predicate |
| `Edit(entity, ...)` | `[HttpPost]`, anti-forgery, `[ValidateInput(false)]` | Binds entity and sets EF state to Modified, then saves | Broad entity update/over-posting; no visible load-and-authorize-existing-resource step |
| `Delete(id)` | No explicit verb attribute | Loads record and returns confirmation view | No visible tenant/resource authorization predicate |
| `DeleteConfirmed(id)` | `[HttpPost, ActionName("Delete")]`, anti-forgery | Finds by ID, removes, saves | Null handling is inside broad try/catch; no visible tenant predicate or delete audit |
| `MultiViewIndex(id)` | No explicit verb attribute | Loads optional record and returns multi-view form; role dropdown for Event/Notice | Null/invalid ID behavior and route intent need verification |
| `MultiViewIndex(entity, ...)` | `[HttpPost]`, anti-forgery, `[ValidateInput(false)]` | Sets EF entity state to Modified and saves | For Event/Holiday/News/Notice this path uses Modified even when ID is absent/new; behavior depends on EF/key state and needs explicit create-vs-update design |

**Count:** 44 public action signatures across these four controllers (11 each, counting overloads). This count is limited to these reviewed files; it is not the total API surface.

## 3. Controller-specific findings

### EventController

- Grid projects ID, title, role name, place, date range, image path, details and audit metadata. It materializes all event rows first.
- Create/Edit/MultiViewIndex accept `HttpPostedFileBase EventImage` and hidden `HideImage1`; uploaded image goes through legacy `MicrosoftHelper.MSHelper.StarkFileUploaderCSharp` into `~/Uploads`. The hidden value can set the stored image path when no upload is present. Validate storage key/ownership rather than trusting client-provided path in modern design.
- `[ValidateInput(false)]` is applied to POST actions. Rich-text need, encoding, output context and sanitization are not established.
- Role audience is selected from `db.Roles`; the meaning and enforcement of role targeting at read time are not demonstrated by these CRUD actions.
- No explicit date-range validation, tenant filter, publishing state or immutable audit is visible in these action bodies.

### HolidayController

- Grid exposes title, from/to dates, note and audit metadata after loading all holidays.
- Create/Edit/MultiViewIndex bind the entire legacy entity; Edit and MultiViewIndex set entity state Modified.
- POSTs use `[ValidateInput(false)]` despite no proven need for rich HTML in holiday notes.
- No explicit date-range rule (from <= to), overlap rule, tenant scope, publish state or correction audit is visible.

### NewsController

- Grid returns title, publish date, image path, full news text and audit metadata for all records.
- Create/Edit/MultiViewIndex use the legacy uploader and hidden `HideImage1` path; same untrusted stored-path concern as Event.
- Full news body in a broad grid increases exposure and payload size. Modern list DTO should return summary/excerpt; detail endpoint should authorize and return the body.
- `[ValidateInput(false)]` means HTML handling needs a deliberate sanitization/output-encoding policy, not blanket trust.
- No draft/scheduled/published state, tenant filter, author permission or publication-time enforcement is visible.

### NoticeController

- Grid returns title, publish date, role target, full details and audit metadata for all rows.
- Create/Edit/MultiViewIndex bind full entity; role dropdown is loaded from all roles in the inspected action.
- Role targeting is stored metadata, not demonstrated authorization. Read visibility must be enforced on every list/detail/export based on tenant, audience, publication state and user membership.
- No draft/scheduled/published lifecycle or tenant predicate is visible.

## 4. Error handling and audit

- Write actions catch `Exception` and concatenate `ex.Message` into returned response text. This can leak internal details. Modern APIs should return stable problem responses with correlation IDs; log diagnostic detail server-side without secrets.
- Validation errors are concatenated with HTML break tags into a content response. Do not render raw exception/validation HTML in a client UI.
- Delete actions do not visibly record a deletion reason or immutable audit event.
- Audit fields (AddedBy, DateAdded, ModifiedBy, DateModified) are present in grids but the reviewed actions do not establish that these values are always server-derived or tamper-proof.

## 5. Modern rebuild requirements for this domain

1. Every record carries tenant ownership, with server-derived tenant context and tenant-scoped queries/updates/deletes.
2. Define publication lifecycle: Draft, Scheduled, Published, Archived (or an owner-approved simpler state model); enforce publish permission and publication time server-side.
3. Define audience targeting separately from authorization; validate allowed roles/groups within the same tenant. Ensure guardian/student/staff audience resolution is explicit.
4. Use request DTO allowlists and load existing record before updating; never accept tenant IDs, audit actors, or ownership fields from a general entity binder.
5. Rich text: only allow it if a real product need exists; sanitize HTML with a maintained allowlist sanitizer and encode at output. Do not disable validation as a substitute.
6. Image uploads use shared storage abstraction, server-generated keys, size/type/content checks, malware-scanning policy, tenant-scoped metadata and authorized access.
7. Add pagination, filtering and list summaries; avoid loading the entire table and returning full article bodies in grid rows.
8. Validate event/holiday date ranges and define timezone/calendar semantics. Prevent invalid dates; overlap policy is an owner decision.
9. Use explicit response status codes and safe problem details; no exception messages to clients.
10. Audit create/update/publish/archive/delete with actor, tenant, timestamp and relevant change metadata; define retention and permissions.
11. Tests: cross-tenant list/detail/update/delete; wrong audience; disabled module; unauthorized publish; invalid date range; forged hidden image key; malicious rich text; oversize/mismatched file; paging; duplicate/retry behavior.

## 6. Action-level status

| Controller | Source-body review | Auth/tenant/module evidence | Runtime tests | Closure |
|---|---|---|---|---|
| EventController | Complete for public action bodies in this focused pass | Open; inherited BaseController behavior and policy need separate trace | Not run | Open |
| HolidayController | Complete for public action bodies in this focused pass | Open | Not run | Open |
| NewsController | Complete for public action bodies in this focused pass | Open | Not run | Open |
| NoticeController | Complete for public action bodies in this focused pass | Open | Not run | Open |

This document records a focused static pass; it does not claim the legacy system is safe or these actions are exploitable. Next, trace the exact BaseController checks, permission cache behavior, route filters and views that render user-controlled content, then cover remaining domains and executable verification.
