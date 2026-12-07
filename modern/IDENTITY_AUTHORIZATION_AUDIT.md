# Junction LMS — Identity and Authorization Audit

**Branch:** `work/phase-1-discovery`  
**Status:** Static source review only; no runtime security tests performed.

## Files inspected

- `SeekerGateway/Controllers/BaseIdentity/BaseController.cs`
- `SeekerGateway/Controllers/BaseIdentity/AccountController.cs`
- `SeekerGateway/Controllers/BaseIdentity/MenuPermissionController.cs`
- `SeekerGateway/Controllers/BaseIdentity/RoleUserController.cs`
- `SeekerGateway/Controllers/BaseIdentity/RoleController.cs`
- `SeekerGateway/Controllers/BaseIdentity/MenuController.cs`
- `SeekerGateway/Utility/Env.cs`
- `SeekerGateway/App_Start/Startup.Auth.cs`
- `SeekerGateway/App_Start/RouteConfig.cs`
- `SeekerGateway/App_Start/FilterConfig.cs`
- `SeekerGateway/Global.asax.cs`

## Findings from source

1. **Password verification:** the inspected login action compares the submitted password directly with `User.Password`. This is a source-level finding; it does not establish the stored value for every account. The rebuild must use a maintained identity implementation with adaptive password hashing and must not reuse legacy password values.
2. **Registration and role assignment:** the inspected registration POST accepts form values directly and assigns a fixed role ID. No anti-forgery attribute or explicit model-validation gate is visible on that action. Public exposure and effective runtime reachability were not tested. Modern public registration must never self-assign a platform role; provisioning and initial admin grants must be controlled.
3. **Logout method:** the inspected signout action is not constrained to POST. For browser cookie authentication, make state-changing logout a POST protected against CSRF.
4. **Broad exception handling in authorization path:** `BaseController.Initialize` catches exceptions around the identity redirect, and `OnActionExecuting` catches exceptions around role/menu authorization logic. In the inspected control flow, a failure in claim parsing, cache/database access or permission evaluation can be swallowed and execution can continue. This is a high-priority fail-closed requirement; whether other middleware/filters block the request was not tested.
5. **Menu checks are not sufficient authorization:** the base controller checks menu URL metadata and CRUD flags. The inspected logic treats some unknown URLs differently for AJAX requests and uses a coarse flag check for non-CRUD actions. Menu visibility must not be the authorization boundary. Require explicit action policies plus resource and tenant checks.
6. **Permission cache invalidation:** the code uses a global menu cache and separate per-user menu caches with different expiry/update paths. Stale permissions are a design risk. Define consistent invalidation for permission edits, role/user changes and session revocation.
7. **Role assignment ambiguity:** source includes both a direct role field on the user model and a user-role join table; login reads the first role-user relationship for its role claim. Define one canonical role model and explicit semantics for multiple roles.
8. **Permission administration:** sampled menu-permission create/edit actions bind ORM entities directly. Use validated command DTOs, enforce privilege-granting policy server-side, prevent tenant/platform role confusion, and audit grants/revocations.
9. **Routing/global filters:** the MVC route is `{controller}/{action}/{id}`; the global MVC filter registration shown is `HandleErrorAttribute`. Neither route shape nor an error handler establishes authentication. Review every action and any inherited/global policy.
10. **Authentication middleware:** OWIN cookie authentication is configured with `/Account/login` as its login path. Account controller actions do not inherit `BaseController`, so their protection must be designed and assessed separately.

## Required modern acceptance criteria

- Anonymous protected requests are denied consistently; authorization exceptions fail closed.
- Missing permissions produce 403 for direct calls, AJAX, exports and file access, irrespective of navigation visibility.
- Platform Super Admin powers are separate from tenant-admin permissions; tenant admins cannot grant platform roles or manage another tenant.
- Tenant context is resolved from trusted identity/session context, never accepted solely from client-supplied tenant IDs.
- Passwords use adaptive hashes; login and recovery are rate-limited, non-enumerating and audited without logging credentials.
- Cookie-authenticated state-changing requests have anti-forgery protection; logout is POST.
- Role changes, account disablement and recovery have defined session/cache invalidation.
- Negative tests cover invalid/missing claims, permission-store/cache failures, unknown actions, stale caches, ambiguous role assignments and cross-tenant identifiers.

## Verification boundary

No login, logout, registration, route, authorization bypass, cache behavior or database write was executed. Findings above are static source observations and design requirements, not claims of a confirmed production exploit. No build or automated tests are claimed.
