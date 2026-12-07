# Focused Security Review — Legacy BaseController Authorization and Routing

**Source:** `SeekerGateway/Controllers/BaseIdentity/BaseController.cs`  
**Blob:** `d0ac9d72a91cf7f611108b5d2bb4cdaa512f9b30`  
**Reviewed:** 2026-10-25  
**Scope:** Direct source trace of `Initialize`, `OnActionExecuting`, menu lookup/cache, CRUD permission mapping and AJAX fallback. Static analysis only; no runtime exploit test.

## Confirmed source behavior

1. `Initialize` calls `Env.GetUserInfo("name")`; when empty it redirects to `~/Account/login` and ends the response. The entire check is inside `catch (Exception) { }`. If claim parsing/access throws, the method swallows the exception and does not explicitly deny/abort the request in the catch.
2. `OnActionExecuting` reads `roleid` and `userid`, route area, action/controller names and a process-wide cache key `AllMenuBar`. The entire authorization/menu-check flow is wrapped in an empty catch. If parsing, cache loading, database query or policy logic throws, this method does not explicitly deny the action in the catch.
3. Permission lookup is based on menu URL, role ID and optional user ID. For recognized CRUD page names it checks one CRUD flag. For non-CRUD action names, it denies only when a matching role/user menu record exists and any CRUD flag is false; this is a coarse mapping, not an action-specific policy.
4. If no menu entry for the computed URL exists, non-AJAX requests are redirected to unauthorized, but AJAX requests are not redirected by that branch. The method then continues. This is a source-level authorization gap candidate; exact reachability and consequences require runtime testing.
5. `AllMenuBar` is global application cache with a 60-minute lifetime; when menu-permission changes occur in selected POST actions, cache refresh is inserted with a 2 millisecond expiry. There is also a separate per-user/role `jApMenuBar...` cache used for menu expansion. Cache invalidation and effective permission revocation need verification.
6. The registered global MVC filter in `App_Start/FilterConfig.cs` is `HandleErrorAttribute`; the inspected code does not show a global authorization filter that would independently guarantee denial.
7. The MVC AccountController does not inherit this BaseController (previous source review). Therefore the BaseController cannot be assumed to protect account actions.

## Risk statement

**High-priority fail-closed design concern:** both the login-presence gate and action permission check swallow exceptions without an explicit deny. The missing-menu AJAX branch also does not deny. These patterns may allow a request to continue without a successful authorization decision. This is stronger evidence than a generic “catch may be risky” note, but still a static finding: no deployed exploit or runtime bypass has been demonstrated.

## Required modern behavior

- Use ASP.NET Core authentication middleware and explicit authorization policies; unauthenticated requests receive 401 and authenticated-but-forbidden requests receive 403.
- Do not implement authorization as a menu lookup. Menus are a UI projection of permissions, never the policy enforcement layer.
- Deny by default when policy, tenant membership, entitlement, permission store or cache cannot be evaluated.
- Define named permissions per action/use case, not a generic “all CRUD flags must be true” check for every non-CRUD endpoint.
- Apply resource authorization after loading the resource in the trusted tenant scope.
- Avoid broad catch blocks around authorization. If an error occurs, log a correlation ID and fail closed.
- Permission changes must invalidate all relevant caches or use versioned/short-lived policy snapshots with bounded revocation delay.
- Tenant and module checks must apply to AJAX, exports, nested grids, background jobs and direct HTTP calls equally.
- Use tests to verify unauthenticated requests, missing claims, invalid role/user IDs, permission DB/cache outage, missing menu mapping, AJAX header spoofing, stale cache after revocation, resource from another tenant and disabled module all deny.

## Status

Source trace completed for this base controller's primary authorization flow. Runtime behavior, filter interactions, all action routes, cache race behavior and practical exploitability remain unverified. This finding should be treated as a foundational blocker for the modern authorization design, not as permission to assume the entire legacy application is exploitable.
