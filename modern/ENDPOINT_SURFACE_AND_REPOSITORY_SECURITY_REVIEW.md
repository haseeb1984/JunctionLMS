# Endpoint Surface Review — Legacy Web API and Modern Minimal API

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Static source inspection only. This is not a runtime security test.

## Findings established from source

### Legacy MVC + Web API host

- `SeekerGateway/Global.asax.cs` registers both `GlobalConfiguration.Configure(WebApiConfig.Register)` and MVC `RouteConfig.RegisterRoutes`. The application therefore has two routing systems, not MVC alone.
- `SeekerGateway/App_Start/WebApiConfig.cs` enables attribute routing with `config.MapHttpAttributeRoutes()` and also registers the conventional route `api/{controller}/{id}`, with optional `id`.
- `SeekerGateway/App_Start/RouteConfig.cs` registers conventional MVC `{controller}/{action}/{id}`; route inspection alone does not establish effective authorization.
- `SeekerGateway/App_Start/FilterConfig.cs` registers only MVC `HandleErrorAttribute` as a global MVC filter. This file does not show a global authorization filter. It does not prove that no other authorization is applied through controller attributes, Web API configuration, OWIN, or hosting.
- A recursive tree inspection on this branch contained 209 C# files. Within the returned tree, the non-controller source paths showed no separate legacy Web API controller folder, and the 65 files under `SeekerGateway/Controllers/` are MVC-style controller files. Repository code search returned no matches for `ApiController` / `System.Web.Http.ApiController`, but that search indexes the default branch rather than this audit branch; therefore **absence of Web API controllers is not yet conclusively established**.
- No request was sent to the legacy app and no route table was executed. Attribute routes, inherited attributes, custom selectors, external handlers, IIS mappings, and endpoints introduced through configuration remain open.

### Repository abstraction

- `SeekerGateway.Repository/Repository/BaseRepository.cs` creates its own `SIContext` in the constructor and provides generic `GetAll`, `GetAllCustom`, `GetAllIncluding`, `GetFindBy`, `GetById`, `Insert`, `Delete`, `Edit`, `Save`, and `ExecuteSqlQuery`.
- `GetAll()` wraps the DbSet with `AsEnumerable()`; that does not itself impose tenant filters or pagination.
- `GetAllCustom()` returns an unrestricted `IQueryable<T>`; callers must add authorization, ownership, and tenant constraints explicitly.
- `GetById(object id)` uses `Find(id)` and does not itself validate tenant/resource ownership.
- `Edit(T entity)` marks the entire supplied entity as `Modified`, which makes broad entity binding / over-posting a concern wherever callers bind client input directly.
- `ExecuteSqlQuery(string sql)` accepts a raw SQL string and executes it with `SqlCommand`; no parameterization or allowlist is enforced by this method itself. Each call site must be traced. This is a high-priority review target, not proof that a reachable call site is exploitable.
- Repository construction owns a new context per repository instance; disposal/lifetime behavior and transaction boundaries must be reviewed at call sites. No database was accessed.

### Modern minimal API scaffold

- `modern/api/JunctionLms.Api/Program.cs` currently maps only `GET /` and `GET /health`, and maps OpenAPI only when the environment is Development.
- The health endpoint returns a fixed `status = "ok"`; it does not test database, storage, migrations, queue/provider health, or readiness. Treat it as a process/liveness indicator only until dependency-aware health checks are implemented.
- CORS policy `LocalFrontend` allows localhost Vite origins and is added only in Development. No production CORS policy is configured in this file; deployment policy remains an open configuration task.
- The inspected file contains no authentication/authorization registration, tenant resolution, module entitlement enforcement, persistence registration, domain endpoints, rate limiting, or audit middleware. The API is therefore a scaffold, not a functional secured LMS API. Other startup/configuration files still need a full dependency/configuration trace before making broader claims.
- Root endpoint calls itself a scaffold. No build or HTTP request was run.

## Required modern design controls

1. Make endpoint inventory machine-readable across MVC, Web API, minimal APIs, route attributes, handlers, background jobs, file endpoints and integration callbacks.
2. Establish a single explicit authorization pipeline per host; all domain routes deny by default unless a policy is intentionally attached.
3. Apply trusted tenant context and tenant-aware query/resource checks in the service/data layer; generic repository methods must not be mistaken for scoped access.
4. Replace raw SQL string execution with parameterized commands or tightly constrained named operations; inventory every call site before removal.
5. Replace client-bound ORM updates with narrow request DTOs and explicit property mapping.
6. Add health/readiness semantics separately: liveness should not leak dependency details; readiness should verify required dependencies safely.
7. Define production CORS origins from validated configuration and reject wildcard/reflective origin behavior for credentialed requests.
8. Add API authentication, authorization, rate limits where appropriate, request validation, safe error handling, correlation IDs and audit events before domain endpoints are exposed.

## Open evidence gates

- Enumerate every `ApiController` subclass and attribute route using branch-local source inspection (not default-branch code search).
- Inspect `SeekerGateway.csproj`, NuGet references, `Web.config`, OWIN startup/auth and all route registrations to establish effective runtime stack and auth.
- Trace every `ExecuteSqlQuery` call site and classify static vs input-derived SQL.
- Inspect modern API project file, appsettings/environment handling, dependency injection and tests.
- Build and execute in a clean supported environment; do not use production credentials/data.
- Add negative tests for unauthenticated access, cross-tenant resource IDs, disabled module routes, dependency outage and unsafe SQL input.

## Verification status

**Static source review only.** No build, tests, HTTP requests, DB reads/writes, migrations, merge to `main`, or deployment were performed.


## Additional project and dependency baseline

### Legacy web project

- `SeekerGateway/SeekerGateway.csproj` targets **.NET Framework 4.5.1** and uses the classic non-SDK web-project format.
- The project references ASP.NET MVC 5.2.3, Web API 5.0.0, Entity Framework 6.2.0, ASP.NET Identity 1.0.0, OWIN 3.0.1 and Newtonsoft.Json 6.0.4; `packages.config` also lists jQuery 1.10.2 and Bootstrap 3.0.0.
- This is an old dependency/runtime baseline and should be treated as legacy-only reference material, not a suitable starting point for the new production runtime. The exact security exposure of each package has not been established in this pass; run a current dependency/security scan as a separate verification gate.
- Building the classic project may require compatible Windows/MSBuild/Visual Studio web targets and the old package restore path. A build result must not be inferred from the project file alone.

### Modern API project

- `modern/api/JunctionLms.Api/JunctionLms.Api.csproj` targets `net10.0`, enables nullable reference types and implicit usings, treats warnings as errors, and references `Microsoft.AspNetCore.OpenApi` 10.0.0.
- `appsettings.json` contains logging levels and `AllowedHosts` limited to localhost and 127.0.0.1. This is scaffold configuration, not proof of a production host/domain configuration.
- Whether .NET 10 is available and supported in the intended build/hosting environments remains an owner/environment verification item. No SDK check or build was run.

