# Action-Level Review: Upload Paths, File Access & API Baseline

**Branch:** `work/phase-1-discovery`  
**Review type:** Static source review only. No application was run, no files were uploaded/downloaded, no database was accessed, and no security test was executed.  
**Purpose:** Record what the checked-in source demonstrates and what remains unverified; do not treat these observations as proof of runtime exploitability.

## 1. Source inspected

- `SeekerGateway/Controllers/Class/AssignmentController.cs`
- `SeekerGateway/Controllers/Email/EmailAttachmentController.cs`
- `SeekerGateway/Controllers/FileManager/MyDocumentController.cs`
- `SeekerGateway/Controllers/Library/LibraryBookController.cs`
- `SeekerGateway/Controllers/Setting/AppSettingController.cs`
- `SeekerGateway/App_Start/Startup.Auth.cs`
- `SeekerGateway/App_Start/WebApiConfig.cs`
- `SeekerGateway/App_Start/FilterConfig.cs`
- `SeekerGateway/Startup.cs`
- `SeekerGateway/SeekerGateway.csproj`
- `modern/api/JunctionLms.Api/Program.cs` and `appsettings.json`

## 2. Upload path and helper boundary

The inspected upload actions call `MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(upload, Server.MapPath("~/Uploads"))`. This is used by at least assignment files, email attachments, library cover images and school logo settings; the document controller follows the same shared-helper pattern.

The helper implementation was **not found as checked-in source** in the reviewed tree. The legacy web project references `MicrosoftHelper.dll` from `packages/MicrosoftHelper/MicrosoftHelper.dll`. Therefore, this review cannot verify the helper's filename generation, extension allowlist, MIME/content-signature validation, size limits, path traversal resistance, overwrite behavior, malware scanning, or error handling. Do not assume these controls exist or are absent until the actual DLL/source and call contract are examined.

### Observed design concerns

- Upload destinations resolve to a shared web-application `~/Uploads` directory. Public web accessibility, directory configuration and download handlers were not verified; the fact that a path is under `Uploads` alone does not prove public access.
- Several edit/create actions accept a hidden field such as `HideImage1` when no new file is uploaded. That makes the submitted existing-file reference part of the request and requires server-side ownership/tenant validation. A hidden field is not trusted authority.
- Uploading and changing the database record are performed in the controller flow. Failure/cleanup behavior for an orphaned file, partial DB save, replacement or deletion was not established.
- Some actions use `[ValidateInput(false)]`; this disables MVC request validation for those actions and must not be mistaken for file validation or safe rich-text sanitization.
- Broad exception text is returned to callers in several controller actions. Modern responses should expose stable, non-sensitive error codes/messages while recording diagnostic details server-side.
- Generic grids expose stored file references or metadata. They should not become a substitute for an authorization-checked file retrieval endpoint.

## 3. Required modern file architecture

1. Introduce an `IFileStorage` abstraction with separately configured local/persistent-volume and Azure Blob adapters only when each is implemented and tested.
2. Store opaque generated object keys, not client-controlled paths. Preserve the original filename only as sanitized display metadata.
3. Apply server-side limits and allowlists by business purpose; verify file signatures where appropriate, normalize/reject dangerous names, and scan high-risk uploads when the deployment supports scanning.
4. Keep private documents and message attachments private. Download must resolve the stored object key, then authorize the caller against tenant, owner/guardian relationship, resource, module entitlement and action permission before streaming the content.
5. Do not accept a client-supplied file URL/key as proof of ownership. Validate any retained file reference against the existing authorized record.
6. Treat logos and book cover images as a distinct media policy from student records, identity documents and email attachments.
7. Make upload + metadata persistence failure-safe: remove abandoned objects where appropriate, avoid deleting a previous valid object until replacement succeeds, and log object/record correlation IDs without logging sensitive content.
8. Define retention, deletion, backup and restore behavior for both metadata and file bytes. Database restore without corresponding files (or vice versa) is not a complete restore.
9. Test oversized files, spoofed content types, mismatched extensions/signatures, traversal-like filenames, duplicate names, unauthorized cross-tenant reads, guardian/student relationship checks, disabled-module access, deleted records, interrupted uploads and storage outages.

## 4. Endpoint observations

### Assignment files
The inspected create/edit actions accept an uploaded assignment file or `HideImage1`, call the shared helper and store the returned value on the assignment entity. Create and edit bind the ORM entity directly. The grid includes the stored assignment-file value. Submission workflows, private retrieval controls, student submission/feedback and resource-level authorization require separate verification.

### Email attachments
Create/edit accept an uploaded file or `HideImage1`, call the shared helper and store the returned value on the attachment entity. The generic grid includes the attachment reference and deletion flag. Actual message-recipient authorization, attachment retrieval behavior, delivery workflow and soft-delete semantics require separate verification.

### Student/staff documents
The document grid includes user/student names, title, filename, extension and size. The controller's create/edit pattern accepts an upload or hidden existing reference. Documents linked to a student or user require tenant scoping and relationship-based authorization for listing, metadata, preview and download. The inspected grid uses full-table materialization; a tenant-scoped, paginated query should be used in the rebuild.

### Library cover images and school logo
Library cover image and school logo uploads use the same helper and shared destination. These images have different sensitivity from private student documents but still need file validation, controlled metadata, safe rendering and storage lifecycle behavior. School settings must be tenant-scoped; a school must not overwrite another tenant's logo by manipulating IDs or references.

## 5. Authentication/API configuration boundary

- Legacy OWIN `Startup.Auth.cs` configures an application cookie and external sign-in cookie, with the login path `/Account/login`. The inspected file does not explicitly set cookie security/expiry options. Framework defaults, hosting behavior and other configuration were not fully resolved here.
- `WebApiConfig.Register` maps attribute routes and the conventional `api/{controller}/{id}` route. No authorization filter is registered in that file. This alone does **not** prove that all Web API endpoints are unprotected; controller attributes, base classes, filters and other configuration must be traced.
- `FilterConfig` registers `HandleErrorAttribute` as the global MVC filter in that file. This is an error-handling filter, not a global authorization policy.
- The modern `JunctionLms.Api/Program.cs` is currently a minimal scaffold: development-only CORS for localhost frontend origins, OpenAPI mapping in development, `/health` and a root status response. It has no observed business endpoints, persistence, authentication, tenant context, module entitlement or authorization setup in this file. The health endpoint is not evidence of a functioning LMS module.
- The current modern `appsettings.json` contains logging and `AllowedHosts` only; no database provider or credentials are configured there. Keep credentials out of committed configuration.

## 6. Rebuild acceptance criteria

- Centralized authentication and default-deny authorization for every endpoint.
- Explicit policies for platform Super Admin, tenant administration and each end-user persona.
- Trusted tenant context derived from authenticated identity/server-side routing, never from a client-controlled tenant ID alone.
- Tenant/resource checks for metadata, file upload, preview, download, deletion and background processing.
- Module entitlement checks on API and file paths, not just navigation.
- Typed request/response DTOs; no direct ORM entity binding for write endpoints.
- Private storage by default for sensitive files; short-lived signed access only where appropriate and only after authorization.
- Safe error responses, structured audit events and operational monitoring.
- Integration tests for both allowed and denied access across two tenants, including forged IDs and direct URL/API access.
- A verified storage adapter and documented backup/restore behavior before calling file storage production-ready.

## 7. Evidence status and next actions

**Verified by source inspection:** the named legacy controllers call the external `StarkFileUploaderCSharp` helper and store its returned reference; the modern API source is still a minimal scaffold; the inspected legacy route/filter configuration files do not themselves register a global authorization policy.

**Not verified:** helper internals, upload/download runtime behavior, web-server directory exposure, all API controller protections, effective OWIN cookie defaults, malware scanning, database/file consistency, build, tests or runtime behavior.

**Next:** locate the exact helper DLL/package or obtain its source and inspect safely; inventory every file-reference renderer and retrieval route; trace all Web API controllers/attributes/base classes; then reconcile SQL DDL, EF entities and mappings. Keep this phase static/read-only until an explicit test environment and scope are approved.
