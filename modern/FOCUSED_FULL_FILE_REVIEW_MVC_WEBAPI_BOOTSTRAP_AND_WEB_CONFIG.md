# Junction LMS — Full-File Review: MVC/Web API Bootstrap, Authentication Startup & Web Configuration

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Complete reads of `WebApiConfig.cs`, `RouteConfig.cs`, `Startup.Auth.cs`, `Startup.cs`, `Global.asax.cs`, the full project/package configuration and `Web.config`. The large project file was read in full; this report records material configuration observations rather than reproducing its generated item lists.

## 1. Routing surfaces

- MVC route is the conventional `{controller}/{action}/{id}`, with Home/Index defaults.
- Web API registers attribute routes and a conventional `api/{controller}/{id}` route.
- Therefore endpoint discovery cannot be based on MVC controller filenames alone. Attribute-routed Web API controllers and `ApiController` inheritance must be enumerated separately, and every API action needs an auth/tenant review.
- The route configuration itself does not add an authorization policy. Whether an endpoint is protected depends on controller/action attributes, filters, inherited behavior and runtime configuration.

## 2. Startup and authentication

- OWIN Startup calls `ConfigureAuth`, which configures application cookie authentication with login path `/Account/login` and an external sign-in cookie.
- `Global.asax` registers Web API, MVC global filters, MVC routes, bundles, anti-forgery claim identifier and Unity dependency injection.
- The inspected startup sequence does not itself register a global Web API authorization filter or tenant-resolution policy. This is not proof that no individual endpoint has protection; controller-level policies and other pipeline configuration still require a branch-wide inventory.
- The MVC global filter registry was separately inspected and showed `HandleErrorAttribute`, not a global authorization filter. Thus do not assume all MVC/Web API routes are protected merely because OWIN cookie auth is configured.
- Cookie authentication configuration does not by itself establish secure cookie flags, session revocation, CSRF protection on every unsafe action, or a secure password workflow. These require explicit configuration and endpoint review.

## 3. Effective Web.config risks

- The connection string is hard-coded in source and uses the SQL Server `sa` account. The secret is deliberately not reproduced here. If valid or reused, rotate/revoke it, review repository history and copies, and use least-privilege credentials from a secret manager/environment.
- `customErrors mode="Off"` and compilation `debug="true"` are set, which are unsafe defaults for a production deployment because they can expose diagnostic detail and reduce production hardening.
- `trust level="Full"` is configured. It is not by itself proof of a vulnerability, but the legacy application must not rely on partial-trust sandboxing as a security boundary.
- ASP.NET authentication mode is `None` while OWIN cookie auth is configured; this can be a valid OWIN arrangement, but the effective pipeline must be verified in a deployed test environment.
- SQL Server is the only EF provider declared; the connection configuration does not create portable MySQL/PostgreSQL support.

## 4. Legacy dependency/configuration baseline

- Web project targets .NET Framework 4.5.1 and includes legacy MVC 5, Web API 5.0.0, ASP.NET Identity 1.0, OWIN 3.0.1, EF6 6.2.0, Newtonsoft.Json 6.0.4 in packages.config, jQuery 1.10.2, Bootstrap 3.0.0, Unity 5.2.0 and related packages.
- The project file contains two Newtonsoft.Json reference entries with different HintPaths (one points at the 6.0.4 package and another at 5.0.6), while packages.config declares 6.0.4. This is a configuration inconsistency requiring build/reference resolution verification; it is not proof of which assembly is loaded at runtime.
- Package age is a reason to inventory/upgrade and scan, not a standalone claim that each package is exploitable. A full transitive advisory scan has not been run.

## 5. Modern rebuild requirements

1. Use a single explicit API routing strategy and generate a complete route/action inventory in CI.
2. Require default-deny authorization policies for APIs and MVC actions; resolve tenant identity from a trusted authenticated context and enforce tenant/resource ownership server-side.
3. Treat menu visibility as presentation, never as the security boundary.
4. Define secure cookie settings, anti-forgery strategy, session revocation and account recovery explicitly.
5. Remove source-controlled secrets; rotate any live/reused credentials and review git history/forks/copies.
6. Production configuration must disable debug and detailed errors; return safe error IDs and log details server-side.
7. Pin supported dependencies, remove duplicate/conflicting assembly references, and scan direct plus transitive packages.
8. Build and run tests against the target deployment profile before making runtime claims.

## Verification limits

Static file inspection only. No build, package restore, dependency advisory scan, HTTP request, runtime auth test, database connection or migration was performed. Endpoint-level authorization inventory remains incomplete. Overall weighted audit baseline remains **44% complete / 56% remaining**.
