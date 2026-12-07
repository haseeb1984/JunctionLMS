# Action-Level Review: Communications, Settings and Facility Masters

**Branch:** `work/phase-1-discovery`  
**Review date:** 2026-10-25  
**Evidence level:** Static source review only. No build, runtime test, database connection, or live-data access was performed. These observations do not establish effective exploitability; controller inheritance, filters, routes, views, helpers, and other layers still require tracing.

## Reviewed source files

- `SeekerGateway/Controllers/Email/EmailAttachmentController.cs`
- `SeekerGateway/Controllers/Announcement/NoticeController.cs`
- `SeekerGateway/Controllers/Announcement/NewsController.cs`
- `SeekerGateway/Controllers/Setting/AppSettingController.cs`
- `SeekerGateway/Controllers/Setting/SettingController.cs`
- `SeekerGateway/Controllers/Hostel/HostelRoomController.cs`
- `SeekerGateway/Controllers/Hostel/HostelTypeController.cs`
- `SeekerGateway/Controllers/Transport/TransportVehicleController.cs`
- `SeekerGateway/Controllers/Library/LibraryMemberController.cs`

## Observations and implications

### Email attachments

The grid materializes all attachment rows with `ToArray()` and returns subject, stored file URL and deletion flag. Detail/edit/delete actions use global `Find(id)` lookups. Create/edit accept an ORM entity and can set the stored path from a newly uploaded file or a hidden `HideImage1` value; upload uses `StarkFileUploaderCSharp` into `~/Uploads`. Error responses append exception messages. This source does not establish file validation, generated-name safety, private storage, parent-message authorization, or authorized download behavior.

**Rebuild requirements:** bind attachments to a tenant-scoped authorized message; use request DTOs; never trust a client-provided storage path; use opaque storage keys and private object storage; validate extension/content/size and scan where appropriate; authorize every download; keep generic grids free of sensitive attachment metadata; use safe errors and audit changes.

### Notices and news

Both controllers show full-table grid materialization and global ID-based detail/edit/delete lookups in the inspected actions. Create/edit bind posted ORM entities directly. Notice grids include details and role-target fields; news create/edit uses the shared upload helper for images. Rich-text input validation is disabled on selected POST actions. Exception text is returned in the response.

**Rebuild requirements:** explicit tenant scope; DTO allowlists; safe rich-text sanitization; safe image upload pipeline; draft/scheduled/published lifecycle; audience/role targeting with server-side authorization; publication timestamps and audit trail; paginated grids; safe errors. Publishing a notice is not the same as successfully delivering email/SMS/push notifications.

### Platform and tenant settings

`AppSettingController` uses full-table grid materialization, global ID lookup, direct entity binding and shared upload helper for logos. `SettingController` returns setting keys and values in its grid and uses similar CRUD patterns. The reviewed actions do not establish tenant scoping or secret handling.

**Rebuild requirements:** split platform-wide configuration from tenant-owned school settings; allow only platform Super Admin to change platform settings and tenant-authorized administrators to change their own school profile; never store secrets in generic key/value settings; use typed, validated configuration for security-sensitive values; protect logos through the storage abstraction; audit changes and prevent cross-tenant edits.

### Hostel room/type, transport vehicle and library member masters

The inspected CRUD grids materialize all rows. Detail/edit/delete use global primary-key lookups; create/edit bind posted ORM entities; exception text is returned. Hostel room grids include a related member list filtered by room ID, hostel-type grids include hostels filtered by type ID, and library-member grids include issue/return records filtered by member ID. Those relationship filters are not, by themselves, proof of tenant/resource authorization.

**Rebuild requirements:**
- Hostel: scope rooms/types to the tenant and hostel; validate room capacity, occupancy dates and overlapping assignments; preserve move-in/out and assignment history.
- Transport vehicle: scope to tenant; validate passenger capacity, route assignment, driver/licence/safety records and effective dates.
- Library member: validate the member’s tenant and allowed member identity; scope circulation history; do not permit identifier knowledge to reveal another tenant's records.
- All masters: request DTOs, explicit relationship checks, pagination, safe errors, auditable changes, and deletion rules that preserve financial/circulation/occupancy history.

## Cross-cutting acceptance checks

1. Anonymous and unauthorized actors cannot access list, detail, create, edit, delete, publish or download actions.
2. Tenant A cannot enumerate, read, modify, delete, publish or download Tenant B resources by changing IDs or query parameters.
3. A tenant admin cannot modify platform-wide settings or allocate modules.
4. Stored file URLs and resource IDs never bypass authorization.
5. Client-supplied hidden paths and over-posted fields are ignored/rejected.
6. Invalid/malicious rich text and spoofed/oversized uploads are rejected or safely sanitized.
7. Large datasets use server-side pagination and tenant-scoped filters.
8. Failures return safe messages and leave no partial/unaudited side effects.
9. Audit history and retention rules are defined before destructive deletion is implemented.

## Remaining verification

- Trace actual routes, global filters, `BaseController`, and action-specific authorization to determine effective access; do not infer unauthenticated exposure from these action bodies alone.
- Inspect `StarkFileUploaderCSharp` and all download/view endpoints.
- Confirm announcement delivery implementation, approval/publish semantics, and notification retry/audit behavior.
- Reconcile entity relationships, foreign keys, uniqueness, tenant ownership, and deletion dependencies against EF mappings and SQL.
- Add these findings to the master map/register and handoff index only after verifying current file contents and successful commits.
