# Junction LMS — Controller Surface Sweep: Route and Inheritance Inventory

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Branch-local tree inventory of the `SeekerGateway/Controllers/` C# files (65 paths) plus source reads in coherent batches to classify inheritance, routing attributes and direct raw-SQL helper usage. This is a surface sweep, not a complete semantic audit of all 65 controllers' actions.

## Inventory observations

- The branch tree contains 65 C# files under `SeekerGateway/Controllers/`.
- No controller filename in that directory contains “Api” or “API”. This does not prove there are no Web API controller types elsewhere in the repository; class inheritance and endpoint discovery must include the full C# tree.
- Web API configuration still registers both attribute routes and the conventional `api/{controller}/{id}` route. A route template can exist even when the API controller set is empty; verify by scanning every C# file for `ApiController`, `IHttpActionResult`, `HttpResponseMessage`, and `[Route]`, not by filename alone.
- The inspected controller samples predominantly use MVC `BaseController` and scaffold-style `[HttpPost]` attributes for form writes. `AccountController` and `LayoutController` directly inherit MVC `Controller`, so they do not automatically inherit BaseController's menu/authorization checks. Account routes require independent security review; Layout actions require output-cache and content-context review.
- A pattern sweep across the controller files reviewed in these batches found no direct invocation of `ExecuteSqlQuery(` and no direct `SqlCommand`, `ExecuteSqlCommand`, or `FromSql` token. This narrows where the repository's raw-SQL helper may be called but does not rule out raw SQL elsewhere, dynamic SQL through differently named APIs, or calls in services/helpers outside the controller directory.
- Common `[HttpPost]` attributes show the verb on write actions; they do not by themselves establish authorization, anti-forgery validation, tenant scoping, DTO validation, or business-rule enforcement.

## Priority follow-up

1. Finish an exhaustive branch-local C# type scan for every class deriving from `ApiController` and all Web API attributes/routes.
2. Build an action-level matrix for each MVC controller: verb, inherited/base authorization, explicit attributes, anti-forgery coverage, CRUD permission check, tenant predicate, resource ownership check, binding type, validation, query paging and error behavior.
3. Trace the `BaseController` checks into every action and test failure/default-deny paths; broad exception catches in shared auth/menu logic remain a concern but are not proof of a bypass.
4. Inspect all non-controller C# files and project sources for SQL execution, file-serving endpoints and custom HTTP handlers.
5. Treat Account and Layout separately because they bypass `BaseController` inheritance.
6. Keep endpoint authorization and tenant isolation as server-side requirements independent of menu visibility.

## Verification limits

Static source inspection only. No build, HTTP request, authentication test, runtime route enumeration, database connection or exploit attempt was performed. This sweep does not claim every controller action is fully audited. Overall weighted audit baseline remains **44% complete / 56% remaining**.
