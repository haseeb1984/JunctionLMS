# Authorization and Routing Trace — Legacy MVC

**Branch:** `work/phase-1-discovery`  
**Review date:** 2026-10-25  
**Evidence:** Static source only. No runtime exploitability or tests verified.

## Files inspected

- `SeekerGateway/Controllers/BaseIdentity/BaseController.cs`
- `SeekerGateway/App_Start/RouteConfig.cs`
- `SeekerGateway/App_Start/FilterConfig.cs`
- `SeekerGateway/Global.asax.cs`
- `SeekerGateway/Web.config`

## Source observations

### Controller initialization and authentication

`BaseController.Initialize` calls `Env.GetUserInfo("name")`; if the result is empty it redirects to `~/Account/login` and calls `Response.End()`. The entire check is wrapped in an empty `catch (Exception)`. If `Env.GetUserInfo` throws before the redirect, this method does not explicitly deny the request in the catch. This is a fail-closed concern, not proof that a particular endpoint is exploitable. `AccountController` is outside this base-controller guard according to the previously reviewed source.

### Action/menu authorization

`OnActionExecuting` reads role/user identifiers, loads a global `AllMenuBar` cache based on all `MenuPermissions`, then compares controller/action URLs and CRUD flags. Its outer authorization logic is enclosed in a broad empty catch. Therefore, exceptions in role parsing, cache loading, menu lookup or permission evaluation may allow execution to continue rather than explicitly deny it. Exact effective behavior needs a controlled runtime test and complete call-path review.

Additional source concerns:
- Only action names in the hard-coded CRUD list receive specific create/read/update/delete mapping. Other action names are treated as generic actions and require all four CRUD flags to be true, which is not a robust action-policy model.
- If a matching menu URL is not found, this code does not explicitly deny the request.
- In the branch where no user/role-specific menu permission is found, AJAX requests are exempted from the redirect check via the `X-Requested-With: XMLHttpRequest` header. Header values are client-controlled; this is not a suitable authorization boundary.
- A global `AllMenuBar` cache is populated for 60 minutes; menu permission mutations attempt a 2-millisecond expiry. This is an unusual invalidation approach and does not establish immediate, reliable revocation across all cache paths.
- The inner active-menu UI lookup also suppresses exceptions. UI menu state must never be relied on for authorization.

### Global filters and routes

`FilterConfig` registers only `HandleErrorAttribute` as a global MVC filter; no global `AuthorizeAttribute` appears in that file. The default route is `{controller}/{action}/{id}`. `Global.asax` registers MVC routes, Web API, bundles, Unity and antiforgery claim configuration. This alone does not establish that all endpoints are unauthenticated: controller base classes, attributes, Web API configuration, OWIN middleware and other filters must also be traced.

### Configuration

The inspected `Web.config` contains a hard-coded privileged SQL login, `customErrors mode="Off"`, `debug="true"`, and targets .NET Framework 4.5.1. Do not copy the credential into documentation or commit history. If it may be valid or reused, rotate/revoke it and assess history, forks and distributed copies. Modern deployments must use secret management, least privilege, debug off, safe error handling and supported runtime versions.

## Required modern design

- Central authentication and explicit endpoint policies; default deny.
- Resource-based authorization in the same service/query path that reads or mutates the resource.
- Trusted tenant context from authenticated membership, never a request-supplied tenant ID alone.
- Separate platform roles, tenant roles, module entitlement and action permissions.
- Explicit action policies, not controller/action string matching or CRUD flag combinations.
- Fail closed on permission-store/cache/service errors.
- Reliable permission/session revocation and cache invalidation.
- UI navigation is presentation only; direct API/URL calls must receive identical server-side enforcement.
- Web API and MVC endpoints must be inventoried separately.
- Safe error responses; detailed diagnostics only in protected server logs.

## Verification matrix

1. Unauthenticated requests to every controller/action class, including AJAX and direct URL requests.
2. Force exceptions in identity lookup, permission cache load and permission lookup; assert deny-by-default.
3. Call non-CRUD actions with missing menu entries and with a spoofed AJAX header.
4. Test GET/POST and alternate HTTP verbs against mutation actions.
5. Revoke permissions and sessions, then test immediately and after cache expiry.
6. Test both MVC and Web API pipelines and verify every endpoint has an explicit policy.
7. Test cross-tenant resource IDs independently of menu permissions.

Do not label any of these tests passed until executed and recorded with exact command/environment/evidence.


## Additional identity-helper and Web API observations

Reviewed `SeekerGateway/Utility/Env.cs`, `SeekerGateway/App_Start/WebApiConfig.cs`, and `SeekerGateway/Startup.cs`.

- `Env.GetUserInfo` reads the current principal's claims: name from `ClaimTypes.Name`, user ID from `ClaimTypes.Sid`, and role ID from `ClaimTypes.Role`. It uses `SingleOrDefault()`; duplicate matching claims can throw, and callers must not treat missing/malformed claims as authorized. Combined with the empty catches in `BaseController`, claim parsing errors need explicit fail-closed handling.
- `Env.Encrypt`/`Decrypt` use DES with a fixed literal key/IV derived from the same hard-coded bytes. This is not suitable for password storage or modern secret protection. The call sites and data stored using this helper still need inventory; do not assume it is used for passwords without evidence. Passwords require adaptive one-way hashing; secrets require managed keys and authenticated encryption where appropriate.
- The inspected `WebApiConfig` registers attribute routes and a conventional `api/{controller}/{id}` route, but does not register an authorization filter in that method. `Startup.Configuration` calls `ConfigureAuth(app)`; that partial method and all Web API controllers/attributes must be traced before drawing conclusions about effective API protection.

Add verification for duplicate/missing claims, claim tampering/session invalidation, every Web API controller, and inventory of all `Env.Encrypt`/`Env.Decrypt` call sites. These are static findings only; no runtime tests were performed.


## 2026-10-25 follow-up: startup pipeline and account-controller exception

Direct source reads reconfirmed the following:

- `Global.asax.cs` registers `WebApiConfig`, `FilterConfig`, `RouteConfig`, bundles, antiforgery claim type and Unity. `FilterConfig` registers only `HandleErrorAttribute`; this is not an authorization filter.
- `Startup.cs` invokes `ConfigureAuth(app)`. `Startup.Auth.cs` configures an application cookie and external sign-in cookie, but the shown options specify only authentication type and login path. Do not infer the full effective hosting security from these lines alone.
- `WebApiConfig` registers attribute and conventional routes, without a visible authorization filter in that method. The actual set of Web API controllers and any controller/action attributes must still be inventoried as a separate route set.
- `AccountController` directly inherits MVC `Controller`, not `BaseController`; therefore the `BaseController.Initialize` and menu-check code cannot be assumed to protect its actions. Its inspected login/register POSTs do not show `ValidateAntiForgeryToken`; login compares a stored password field directly, registration assigns the submitted password and fixed role ID, and signout is a GET action. These are direct source observations. Effective exposure, view token behavior, and host middleware still require route/runtime verification.
- `BaseController.OnActionExecuting` has a broad outer catch that suppresses exceptions, and the missing-menu branch permits an AJAX-request branch to continue. `X-Requested-With` is client-controlled. This is a fail-closed design defect indicator, not a claim of a confirmed exploit. Test direct requests with spoofed headers and injected permission-store/claim failures in a safe environment.

### Action-level route/auth evidence still open

No source-only method-count script can prove effective authorization. To close this, generate a route table from MVC action descriptors and Web API configuration, include inherited class/base attributes and HTTP verbs, then pair every action with required actor, module entitlement, tenant predicate, resource ownership, side effects and positive/negative test evidence. No runtime route enumeration or test has been run in this audit.
