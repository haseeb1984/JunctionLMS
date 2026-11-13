# JunctionLMS / SeekerGateway — Gaps and Verification Register

> These are documentation and engineering verification items. They do not mean the owner-tested application is non-functional.

## Source-inventory verification
1. Expand each module into controller/action, view, model/entity, repository and service-level capabilities.
2. Record exact roles and authorization rules for student, teacher, administrator and any additional staff roles found in source.
3. Inventory reports, filters, exports, imports, notifications, payment/fee methods and integrations only where implemented.
4. Map database entities and relationships to the student, teacher, attendance, examination, fee, library and hostel workflows.
5. Identify any modules or screens not represented in the current high-level inventory.

## Build and runtime verification
- Confirm supported Visual Studio/MSBuild workloads and the required .NET Framework 4.5.1 targeting pack.
- Confirm SQL Server version, connection configuration and deployment prerequisites.
- Establish a reproducible clean build on a compatible Windows environment.
- No dedicated automated test suite was identified in the reviewed repository tree; confirm whether tests exist outside the inspected paths.

## Security and operations
- Review authentication and authorization coverage across every controller/action.
- Verify organization/tenant boundaries wherever records are associated with an institution or campus.
- Review input validation, anti-forgery protection, file handling and audit logging.
- Document database backup, restore, deployment and rollback procedures.
- Assess legacy .NET Framework support and plan modernization based on compatibility and risk.

## Evidence discipline
Do not mark a capability absent solely because it is missing from this document. Check source before classifying it. Do not add speculative modules or integrations to the implemented inventory.

## Direct controller/security findings (source-reviewed 2026-11-13)

- **Student grid exposes a password property:** `StudentController.GetGrid()` selects `Student.Password` into the JSON `aaData` response. Confirm whether this field is ever populated with a credential; remove it from the response and ensure stored student credentials are not recoverable. This is a concrete response-data exposure in the reviewed source, independent of the UI.
- **Legacy credential handling:** `AccountController.login(POST)` compares the submitted password directly with `User.Password`; the registration action assigns the submitted password directly to the model. No password-hashing operation is visible in this controller. Verify the database/model and all account creation paths, then migrate to a modern salted password hash with a safe migration plan.
- **Registration controls:** the public `register(POST)` action creates a user and assigns role ID 1 without visible anti-forgery validation, model validation, duplicate-account checks, or an explicit activation/login policy in the action. Verify global filters and model/database constraints; add explicit safeguards before relying on public registration.
- **Menu authorization is configuration-dependent:** `BaseController.OnActionExecuting()` derives access from cached `MenuPermissions`. If a URL is absent from the menu-permission set, the code does not apply a uniform deny-by-default rule; in the unmatched branch, non-AJAX requests are redirected but XMLHttpRequest requests are allowed through. Verify every action's menu registration and replace this fallback with explicit server-side authorization for all requests.
- **Authorization exception handling:** `BaseController.Initialize()` and `OnActionExecuting()` broadly catch and suppress exceptions. This can conceal failed identity/permission evaluation and make the effective access decision difficult to reason about. Replace silent catches with fail-closed behavior and protected diagnostics.
- **Non-CRUD action permission semantics:** for a matched non-CRUD action, the base controller denies access if any of read/create/update/delete is false, rather than checking the one permission relevant to that action. Confirm intended policy for JSON/grid/helper endpoints and define explicit action-level permissions.
- **Student data scope:** `StudentController.GetGrid()` reads the full `Students` set with `ToArray()` and no visible institution, class, section, or current-user filter in that action. Verify whether the product is single-institution and whether the caller is meant to see every student; enforce the correct data boundary server-side.
- **File upload verification:** student profile images and My Document uploads call the shared `StarkFileUploaderCSharp` helper and write under `~/Uploads`. Inspect that helper for extension/MIME/content validation, generated filenames, size limits, path safety and executable-file prevention; controller usage alone does not prove those protections.
- **Anti-forgery is present on the reviewed Student and EmailMessage create/edit/delete POST actions, but this must not be generalized to every controller without a full action-by-action audit.**

These findings are code-review observations, not a claim that the owner-tested product is currently unavailable. Prioritize credential exposure and password storage, then authorization fallback/data scope and upload validation.



## Further controller and dependency tracing

- **Upload helper is an external binary dependency:** the MVC project references `MicrosoftHelper.dll` from `packages\\MicrosoftHelper\\MicrosoftHelper.dll` in `SeekerGateway.csproj`. Controllers call `MicrosoftHelper.MSHelper.StarkFileUploaderCSharp(..., Server.MapPath("~/Uploads"))`, but the helper implementation is not in the inspected controller source and is supplied as a DLL. Extension allowlists, MIME/content sniffing, size limits, randomized naming, overwrite behavior, path handling and executable-file protection therefore remain unverified until the exact DLL/source or package documentation is inspected.
- **Student data grid exposure confirmed:** `StudentController.GetGrid()` materializes all students with `db.Students.ToArray()` and serializes `c.Password` into the returned `aaData` rows. The reviewed action does not show an institution/class/section/current-user filter. Remove credential material from JSON and scope the query according to the intended school/tenant permissions.
- **Document grid scope needs verification:** `MyDocumentController.GetGrid()` similarly materializes `db.MyDocuments.ToArray()` without a visible owner/student filter in the action. Confirm whether a higher-level filter guarantees tenant and student isolation; otherwise scope it before serialization.
- **Permission fallback is explicitly AJAX-sensitive:** when a controller/action URL is known to the menu table but no matching user-specific or role-level permission row is found, `BaseController.OnActionExecuting()` redirects non-AJAX requests but does not call the deny/redirect path when `IsThisAjaxRequest()` is true. That is a concrete fail-open path for unmatched AJAX requests, not merely a general concern. Enforce authorization independently of request type.
- **Non-CRUD action policy is overbroad:** for an action not classified as one of the named CRUD pages, the base controller redirects if any one of IsRead/IsCreate/IsUpdate/IsDelete is false. This can deny legitimate read-only or action-specific operations to users who have the relevant permission but not all four flags. Define explicit permission requirements per action.
- **Legacy runtime/dependency context:** the web project targets .NET Framework 4.5.1 and references ASP.NET MVC 5.2.3 / Entity Framework 6.2.0 plus the external MicrosoftHelper DLL. Treat modern-runtime compatibility and the helper DLL's provenance/patchability as deployment and maintenance considerations; do not infer that the application is nonfunctional from its legacy target alone.
