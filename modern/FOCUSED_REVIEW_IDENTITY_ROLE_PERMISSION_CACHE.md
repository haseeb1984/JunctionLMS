# Focused Review — Identity Claims, Role Administration and Permission Cache

**Date:** 2026-10-25  
**Method:** Static inspection of branch-local source. No runtime authorization test or database access.

## 1. Claim parsing and identity assumptions

In `SeekerGateway/Utility/Env.cs`:
- `GetUserInfo` reads name, user ID and role ID from claims using `SingleOrDefault()`. Duplicate claims of the same type can throw; several callers parse returned strings directly as integers. Identity extraction should be centralized, typed, validated and fail closed.
- `GetUserRoleOrUsername` also uses `SingleOrDefault()` on claims.
- `BaseController.Initialize` redirects when the name claim is empty, but swallows any exception. `OnActionExecuting` similarly wraps role/user parsing and menu-permission logic in broad exception handling. An authorization check that errors must deny/abort the request, not silently continue.
- This is a source-level control-flow concern; runtime behavior and actual reachable bypasses were not tested.

## 2. Role and permission administration data exposure

In `RoleController`, related grids include credential fields:
- `UserGetGrid` projects `User.Password`.
- `GuardianGetGrid` projects `Guardian.Password`.
- `StudentGetGrid` projects `Student.Password`.

These grids are reached through a controller inheriting `BaseController`, but the actual route-level/effective authorization must be verified. The static source establishes that the response projection includes the password field; it does not prove unauthenticated reachability. Modern APIs must never serialize passwords, password hashes, reset tokens or other credential material in list/detail DTOs.

The role administration controller also exposes broad identity/profile details, role assignments and permission flags in related grids. Each operation should be limited to an explicit platform/school administrative permission and tenant scope. Do not treat a role ID or menu entry as sufficient proof of privilege.

## 3. Permission cache and authorization policy

- `Env.GetMenuBarPage` caches per-user menu permissions under a key derived from user ID and role ID for 50 minutes.
- `BaseController` separately uses an `AllMenuBar` cache. Menu-permission mutations trigger a special refresh path, but this is not a unified invalidation contract across all permission-changing actions.
- Cache expiry and mutation-path asymmetry can leave stale UI permissions. The UI cache is not the primary authorization boundary; every server action must check current effective policy/resource access.
- The legacy policy is menu URL/action-name and CRUD-flag based. The modern system needs explicit permission codes/policies for operations and resource-level authorization, with reliable invalidation/versioning.

## 4. Stored HTML construction in navigation

`Env.GetMenuBarPage`/private `GetMenuBar` build navigation markup by concatenating database fields including `MenuIcon`, `MenuText` and `MenuURL`, then return `MvcHtmlString.Create(sb.ToString())`. This is a raw HTML output sink. If those database values can be influenced by an insufficiently authorized user or imported data, markup/attribute injection may be possible. Runtime exploitability was not tested.

Modern requirement: render menu items through normal Razor/component encoding; validate route destinations against known route IDs rather than storing arbitrary URL fragments; treat icon values as a fixed allowlist; never return hand-built raw HTML containing database values. Test stored-XSS payloads in every navigation field.

## 5. Legacy encryption utility

`Env.Encrypt` and `Env.Decrypt` use DES with a fixed key/IV derived from a constant string. DES is obsolete and deterministic reuse of a fixed IV is not appropriate for modern secret protection. A static search has not yet established all call sites, so do not assume it protects any particular field or that it is unused. Replace with framework password hashing for passwords; for reversible secrets use a managed key and authenticated encryption, preferably a platform secret store where suitable.

## 6. Repository boundary and API surface

- `BaseRepository<T>.ExecuteSqlQuery(string sql)` creates a SQL Server command directly from a single string, calls `ExecuteScalar`, casts the result to `int`, and manually closes the connection. It exposes no parameter argument and does not use deterministic cleanup on exception. Its call sites remain to be enumerated.
- `GetAll`, `GetAllCustom`, `GetAllIncluding`, `GetById` and whole-entity `Edit` do not automatically enforce tenant/resource ownership or field allowlists.
- Web API attribute routing and conventional `api/{controller}/{id}` routing are configured. The global MVC filter file only registers `HandleErrorAttribute`; that fact alone does not establish the full Web API auth pipeline. A complete route/type/handler/filter inventory remains open.

## 7. Required test cases and controls

1. Missing, malformed and duplicate identity claims must fail closed without running a protected action.
2. Verify role/user/guardian/student grids never return credential material.
3. Test role/permission mutation followed immediately by protected requests; permission revocation must take effect according to a documented invalidation SLA.
4. Cross-tenant role, user, student and guardian IDs must be denied.
5. Stored-XSS payloads in menu icon, text and URL must render inertly or be rejected.
6. Enumerate and review all call sites of the raw SQL helper and DES utility.
7. Add explicit authorization policies to every MVC/API action and resource query in the rebuild.

**Status:** Static source findings only. No build, tests, HTTP requests, database operations, migration, merge or deployment performed.
