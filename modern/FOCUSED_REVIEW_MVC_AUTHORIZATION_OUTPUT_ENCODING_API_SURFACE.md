# Focused Review — Legacy MVC Authorization, Razor/JavaScript Output and API Surface

**Date:** 2026-10-25  
**Scope:** Branch-local static inspection of routing, filters, base controller, layout and selected views. No runtime exploit test performed.

## 1. Authorization and routing evidence

- `Global.asax.cs` registers Web API routes, MVC global filters, MVC routes and Unity.
- `WebApiConfig.Register` enables attribute routing and conventional `api/{controller}/{id}` routing.
- `FilterConfig.RegisterGlobalFilters` registers only MVC `HandleErrorAttribute`; it does not register a global authorization filter in this file. This is not proof that no other authentication mechanism exists.
- The inspected `BaseController.Initialize` and `OnActionExecuting` wrap identity/menu permission logic in broad `catch (Exception) { }` blocks. If identity parsing, cache shape or permission lookup throws, the exception is swallowed and execution may continue. This is a fail-open design concern requiring controlled tests and a rebuild-time default-deny policy.
- Menu permission lookup is URL/action-name based, relies on cached menu rows, and applies special CRUD-name mapping. For non-CRUD actions the code checks all four CRUD flags together rather than expressing the specific operation's permission. Some unregistered routes are treated differently for AJAX requests. Menu visibility/URL checks are not a substitute for explicit endpoint, resource and tenant authorization.
- Global `AllMenuBar` cache lasts up to 60 minutes except one narrow menu-permission mutation path that requests a very short refresh. Per-user menu cache is separate. Permission changes can therefore be inconsistent or stale.
- `LayoutController` and `AccountController` inherit directly from `Controller`, not `BaseController`; therefore the base-controller menu checks do not automatically cover them. Their effective protection must be established independently.
- A branch-local tree scan found 209 C# files and routing configuration, but no clearly named Web API controller source file. This is not yet a conclusive endpoint inventory: inspect all type declarations/base classes, attribute-routed actions, OWIN middleware, handlers, areas and any compiled/external components before declaring the surface complete.

## 2. Output encoding and stored-XSS sinks to remediate

### Layout
`SeekerGateway/Views/Shared/_Layout.cshtml` emits `Env.GetSiteSettings().SchoolName` and `Env.GetSiteSettings().Footer` using `Html.Raw`. The school name is also rendered into the title after removing only literal `<sup>` tags. If these settings can be changed by an untrusted or insufficiently authorized actor, untrusted HTML/script can reach a raw HTML sink. Effective exploitability and input controls were not tested.

**Modern requirement:** treat school name/footer as text by default. If limited rich text is a product requirement, use a reviewed allowlist sanitizer, enforce strict admin authorization and test stored payloads across every render context.

### DataTables JavaScript renderers
Inspected `Views/EmailAttachment/Index.cshtml`, `Views/MyDocument/Index.cshtml` and `Views/Assignment/Index.cshtml`. Client-side `mRender` callbacks concatenate returned field values into HTML strings, including links and image `src` values. These fields include message subjects, filenames, titles, and related display text. If values contain attacker-controlled markup/quotes, string concatenation can create DOM injection. This is a source-level sink, not a verified exploit.

**Modern requirement:** render untrusted values as text nodes or use DOM APIs with safe property assignment; encode contextually; validate allowed image/file IDs; never build raw HTML strings from database fields. Use a safe component grid and security tests for stored XSS in titles, subjects, filenames, footer and school name.

### Raw HTML email body
`EmailMessageController.GetGrid()` includes full `MailText` and the message create/edit actions use `ValidateInput(false)`. The grid is also broad and materializes all messages. If email body HTML is rendered in an unsafe context, stored HTML/script risk exists; the exact rendering path and sanitizer were not fully traced here.

## 3. Sign-out and account actions

- The shared layout links to `~/Account/signout` via a GET URL. State-changing logout should use a POST with anti-forgery protection (or a framework-supported safe logout mechanism) and revoke the relevant session/cookie.
- The inspected login POST has no visible `ValidateAntiForgeryToken` attribute and reads credentials from `FormCollection`; anti-forgery policy and cookie settings need end-to-end review.
- Earlier review findings remain: legacy login compares submitted password to a stored field directly, registration stores the submitted password directly and assigns a fixed role ID. Modern identity must use framework password hashing, no self-service platform-role assignment, DTO validation, anti-forgery protections and session revocation.
- These observations do not establish internet reachability or runtime exploitability; route protection and configuration need to be tested in an isolated environment.

## 4. Repository and SQL execution boundary

`BaseRepository<T>.ExecuteSqlQuery(string sql)` creates a SQL Server `SqlCommand` directly from a single SQL string, executes a scalar and manually closes the connection. Its public interface has no parameter argument. This boundary cannot express safe parameter binding through this method. Call sites were not conclusively enumerated; do not assume the method is or is not called. Remove this helper from the modern architecture; use EF Core LINQ or narrowly scoped, explicitly parameterized commands, with cancellation, transactions where needed, and deterministic disposal.

The same generic repository exposes unrestricted `GetAllCustom`, `GetAllIncluding`, `GetById` and whole-entity `Edit`; tenant/resource scoping and field allowlists must live in explicit application services/repositories rather than being presumed by generic helpers.

## 5. Required verification gates

1. Build an exhaustive route/action inventory including MVC, Web API, attribute routes, filters, handlers, jobs, exports and file serving.
2. Test unauthenticated, wrong-role, cross-tenant and wrong-resource requests against a disposable environment.
3. Test permission updates against cache invalidation and default-deny behavior.
4. Run stored-XSS tests for settings, titles, subjects, message body and filenames in all display contexts.
5. Trace every raw SQL helper call site and eliminate unparameterized boundaries.
6. Confirm sign-in/out, CSRF, cookie, reset and session-revocation policies.
7. Run supported build and security test suites only in a clean environment; record commit SHA, commands and results.

**Status:** Static findings only. No build, tests, HTTP requests, database operations, migration, merge or deployment performed.
