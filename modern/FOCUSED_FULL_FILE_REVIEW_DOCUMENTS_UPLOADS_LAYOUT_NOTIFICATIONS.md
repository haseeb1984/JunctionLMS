# Focused Full-File Review — User Documents, Email Attachments, Assignment Uploads and Shared Layout

**Branch:** `work/phase-1-discovery`  
**Method:** Static source review; runtime behavior and exploitability not tested.  
**No application code, build, test, or database operation was performed.**

## Scope reviewed

- `SeekerGateway/Controllers/FileManager/MyDocumentController.cs`
- `SeekerGateway/Controllers/Email/EmailAttachmentController.cs`
- `SeekerGateway/Controllers/Class/AssignmentController.cs`
- `SeekerGateway/Controllers/Notification/NotificationController.cs`
- `SeekerGateway/Controllers/Users/GuardianController.cs`
- `SeekerGateway/Controllers/Users/StudentController.cs`
- `SeekerGateway/Controllers/Users/UserController.cs`
- `SeekerGateway/App_Start/BundleConfig.cs`
- `SeekerGateway/App_Start/UnityConfig.cs`
- `SeekerGateway/Views/Shared/_Layout.cshtml`

## Findings

### 1. Uploads and document metadata

- `MyDocumentController`, `EmailAttachmentController`, and `AssignmentController` pass posted files to `MicrosoftHelper.MSHelper.StarkFileUploaderCSharp` with the public application `~/Uploads` directory as destination. The helper implementation is in a compiled package DLL and its source is not present in the repository tree; extension/MIME/signature validation, randomized safe naming, size limits, path traversal defense, overwrite behavior, and malware scanning cannot be confirmed from source here.
- On create/edit paths, when no file is uploaded, controllers accept a hidden posted filename (`HideImage1`) as the stored file reference. This lets the client choose the referenced filename unless other server-side checks exist; none are visible in these action bodies.
- Upload actions use `ValidateInput(false)`. That setting disables request validation for the action and increases the importance of explicit validation/encoding.
- The controllers return exception messages in response content, which can disclose implementation/database details. Error responses should be stable and logged server-side.
- File metadata and related user/student/message/class identifiers are bound directly to entity models. Server-side ownership/tenant/resource checks and field allowlists are not visible in these actions.
- The shared `Uploads` path appears to serve application files as static content by convention. No authenticated download handler or private storage authorization boundary was established in the reviewed files. Sensitive student documents and email/assignment files must not be exposed through guessable public URLs.
- `MyDocumentController.GetGrid()` materializes the whole table with `ToArray()` and returns user/student/file metadata without a visible tenant or owner filter.
- `EmailAttachmentController.GetGrid()` returns attachment URLs and message subjects for all rows loaded by the action; no tenant/message-recipient filter is visible.
- Delete actions call `Find(id)` and delete the resulting entity without an explicit null check or visible tenant/resource ownership check. Exception catch may convert a missing record into a raw error message.
- Edit and MultiViewIndex paths mark the posted entity as fully Modified, creating over-posting risk. Use DTOs and load the authorized existing resource before applying permitted changes.

### 2. Student, guardian and user-related views/actions

- Previously reviewed grids and this batch show broad personal/profile data and client-supplied ID filtering patterns. An ID parameter is not proof that the caller is entitled to access that student/user/guardian record.
- `GuardianController` includes user-specific grids for related hostel members and documents filtered by a supplied user ID. These actions need relationship-based authorization (guardian-to-student or user-to-document) and tenant scoping, not just a query filter from request input.
- Student/user grids have previously been observed returning password fields. This is a confirmed static source concern in the earlier module review; credential material must never be included in profile DTOs or grids.
- Exact action-by-action outcomes should be reconciled with the full controller review matrix; this report does not claim every action in these three controllers has been independently exhaustively classified.

### 3. Notification URL and recipient authorization

- `NotificationController.GetGrid()` returns `ProcessToUrl`, details, table identifiers, recipient user/role IDs and read state for the rows loaded, with no visible tenant or recipient filter in this action.
- A stored process URL or `TableName/TableId` pair must not itself grant access. Opening a notification must re-authorize the underlying resource for the current principal and tenant.
- Create/Edit bind a complete `Notification` entity, use `ValidateInput(false)`, and set the entity state to Modified on edit. Explicitly validate allowed notification types, recipient scope, and destination; do not trust arbitrary stored URLs.

### 4. Shared layout and HTML injection sinks

- `_Layout.cshtml` uses `Html.Raw(Env.GetSiteSettings().SchoolName)` and `Html.Raw(Env.GetSiteSettings().Footer)`. If these database values can be changed by an insufficiently trusted user, stored HTML/script injection is possible. Confirm who can edit them; encode by default and allow only narrowly sanitized rich text if business requirements demand it.
- School name and footer are global cached settings in the current legacy helper, which is incompatible with tenant-specific branding unless redesigned with tenant-keyed settings/cache.
- The layout exposes a GET sign-out link (`/Account/signout`). State-changing sign-out should use POST with anti-forgery protection and proper cookie/session invalidation.
- User name and logo are emitted into the layout. Razor normally encodes ordinary expressions, but file URL construction and logo upload/serving policy still need safe path and content controls.
- Bundle configuration references legacy jQuery/Bootstrap/Respond assets. Dependency versions were inventoried separately; the modern rebuild should use supported, maintained packages and lock/scan dependencies.

### 5. Dependency injection and request configuration

- Unity registers `SIContext` to `SIContext` and sets MVC's dependency resolver. This does not by itself establish a scoped lifetime, consistent transaction boundary, or tenant-aware data access. Controller files also instantiate their own contexts directly, so dependency injection is not consistently applied.
- Web API is configured for attribute routes plus conventional `api/{controller}/{id}`; MVC uses a separate conventional route. The complete endpoint matrix must include both routing systems and any routes served by package/static files.

## Rebuild requirements

1. Store sensitive uploads in private tenant-aware storage; serve through authorized download endpoints or short-lived signed URLs with narrow scope.
2. Enforce extension allowlists, file signature/content checks, size quotas, safe generated object names, safe content disposition, malware scanning where appropriate, retention/deletion policy, and audit events.
3. Never trust hidden filename fields; server resolves the existing file reference after checking ownership.
4. Apply tenant and resource ownership checks before listing, viewing, editing, downloading, or deleting any document/attachment.
5. Use DTO allowlists and load existing authorized entities before updates; avoid broad entity-state Modified.
6. Return generic client errors and log diagnostic details server-side with correlation IDs.
7. Encode HTML by default; sanitize only explicitly permitted rich-text content. Remove unsafe `Html.Raw` for stored values unless a reviewed sanitizer and policy are in place.
8. Use POST + anti-forgery protection for state-changing actions, including sign-out.
9. Scope all school settings, cache keys, documents, notifications, users and recipient relationships to the authenticated tenant.

## Unresolved due to repository artifact boundary

- `MicrosoftHelper.dll` implementation is not available as source in the tree; upload validation cannot be certified from the XML metadata alone.
- No complete file-serving route inventory or runtime access-control proof has been performed.
- No build, test, DB, runtime, merge, or deployment was performed.
