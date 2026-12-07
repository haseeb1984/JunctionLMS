# Junction LMS — Action-Level Access Review (Identity & People)

**Branch:** `work/phase-1-discovery`  
**Review date:** 2026-10-25  
**Evidence type:** static source inspection only. No build, database, browser, HTTP, or runtime security test has been performed.

## Scope

This pass traces representative actions in:
- `AccountController`
- `BaseController`
- `RoleController`
- `RoleUserController`
- `MenuPermissionController`
- `StudentController`
- `GuardianController`
- `UserController`

This is an action-level sample, not yet a complete audit of all actions in the 65-controller inventory. Conventional MVC routing is configured as `{controller}/{action}/{id}`; effective access can still be affected by attributes, inherited behavior, filters, hosting configuration, and service/data-layer checks.

## Action review matrix

| Action / route pattern | Verb evidenced in source | Source behavior | Access / tenant evidence | Required modern rule |
|---|---|---|---|---|
| `Account/login` | GET and POST overloads; POST marked `[HttpPost]` | POST reads email/password from `FormCollection`, compares submitted password directly to `User.Password`, then builds claims from the first role-user relationship | `AccountController` inherits MVC `Controller`, not `BaseController`. No explicit anti-forgery attribute or rate limit visible in this action. No runtime reachability test. | Use established identity framework and adaptive password hashing; validated request DTO; generic login failure; throttling/monitoring; secure cookie/session policy; explicit account status; canonical role/permission resolution; never store or compare plaintext passwords. |
| `Account/register` | GET and POST; POST marked `[HttpPost]` | POST binds from `FormCollection`, assigns submitted value to `User.Password`, inserts user and a `RoleUser` row with fixed `RoleId = 1` | No explicit anti-forgery attribute, visible model validation, invitation/provisioning policy, or tenant assignment in this action. Whether public registration is reachable/configured is unverified. | No public self-assignment of platform roles. Tenant users must be provisioned through an authorized tenant-scoped workflow; platform Super Admin role only through controlled platform provisioning. Add anti-forgery protection where cookie-authenticated browser forms are used. |
| `Account/signout` | No explicit verb attribute; action is reachable by conventional routing | Signs out and expires authentication/verification cookies | State-changing logout action does not visibly require POST or anti-forgery protection. Runtime route behavior not tested. | Use POST for state-changing browser action with anti-forgery protection; revoke/invalidate session according to policy; clear cookies using current framework APIs. |
| `BaseController.Initialize` | Runs during MVC controller initialization | Redirects unauthenticated user based on `Env.GetUserInfo("name")`; catches and ignores all exceptions around the check | A failure in the authentication check may allow execution to proceed; this is a source-level fail-open risk, not a demonstrated exploit. | Central authentication middleware; exceptions and missing/invalid identity must deny by default. Do not swallow authorization exceptions. |
| `BaseController.OnActionExecuting` | Runs before actions on controllers inheriting `BaseController` | Uses role/user values from `Env`, menu cache and CRUD flags; checks some URLs and redirects when no menu permission is found | Entire permission check is inside broad catch that ignores exceptions. Some unmatched AJAX requests are treated differently. Menu CRUD flags are not sufficient evidence of object-level, API, file, export, or background-job authorization. | Use explicit default-deny policy authorization per endpoint and operation; validate resource ownership and tenant on every read/write; use consistent API responses; no broad catch that bypasses denial. Menu visibility is UX only, not the security boundary. |
| `Role/GetGrid`, `Role/Details`, `Role/Create`, `Role/Edit`, `Role/Delete` | Reads by conventional GET; create/edit actions have POST attributes in sampled source | Reads all roles; create/edit bind ORM entity; edit sets entity state to modified | Controller inherits `BaseController`, but actual effective authorization depends on the base check and runtime configuration. No explicit platform-versus-tenant scope is visible in sampled actions. | Platform role catalogue and tenant role assignments must be separate. Protect role/permission administration with dedicated platform/tenant policies; use allowlisted DTOs; audit privileged changes. |
| `RoleUser/GetGrid`, `Create`, `Edit`, `Delete` | Grid/details by conventional GET; mutation actions have POST attributes in sampled source | Lists role-user joins and binds `RoleUser` entities for mutation | User/role relationship validation, privilege-escalation prevention and tenant relationship checks are not evident in sampled actions. | Server must validate target user, role assignability and tenant ownership. Prevent tenant admins from assigning platform roles or permissions beyond their authority. Enforce uniqueness and audit role changes. |
| `MenuPermission/GetGrid`, `Create`, `Edit`, `Delete` | Grid/details by conventional GET; create/edit have POST attributes in sampled source | Reads all menu permission rows; mutations bind `MenuPermission` entities | Role and user-specific permission precedence is unresolved. Tenant boundary is not evident in sampled action. Base-controller cache invalidation is incomplete/complex and not runtime-verified. | Use a canonical permission model and explicit policy checks; audit every privilege change; invalidate/version permission caches predictably; tests must verify changes take effect immediately and cannot cross tenants. |
| `Student/GetGrid` | Conventional GET; JSON uses `AllowGet` | Materializes all students with `ToArray()`; response includes profile/academic fields and `Student.Password` | No tenant predicate or pagination visible in this action. Effective endpoint access and other layers are unverified. | Return paginated, purpose-built DTOs with no credential fields; scope by tenant before query execution; authorize the caller for each student/guardian relationship. |
| `Student/Details/{id}` | Conventional GET | Looks up student by global numeric ID and returns full model to view | No tenant predicate visible in action. Inherited menu check is not equivalent to record-level authorization. | Load by tenant + ID and authorize relationship/role; return only fields allowed for this caller. Cross-tenant ID substitution must fail. |
| `Student/Create` | GET form; POST marked `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | POST binds a full `Student` entity, accepts image/file name fields, persists entity and returns raw exception message on failure | Anti-forgery is present on this sampled POST. Binding can permit over-posting unless model binding is constrained. Guardian/class/section/role relationship and tenant checks are not evident in the inspected section. `ValidateInput(false)` increases the importance of safe output handling. | Use a create DTO allowlist; derive tenant from trusted authenticated context; validate guardian/class/section/session belong to same tenant and are assignable; validate and safely store files; return safe error codes/messages; audit creation. |
| `Student/Edit/{id}` and POST edit | GET; POST attributes and body require continued review beyond current excerpt | GET loads by ID and populates role/guardian/class/section choices | Record-level tenant scope and permitted field changes not established by this excerpt. | Tenant-scoped load; allowlist editable fields; prevent client changes to identity, tenant, role, audit fields and protected relationships unless explicitly authorized. Test cross-tenant ID tampering. |
| `Guardian/GetGrid` | Conventional GET; JSON uses `AllowGet` | Materializes all guardians; response includes contact/profile fields and `Guardian.Password` | No tenant predicate/pagination visible in this action. Effective endpoint access not runtime-tested. | Purpose-built DTO with no credentials; tenant scope and role-based minimization; guardians may access only explicitly linked students and allowed records. |
| `Guardian/Details/{id}` | Conventional GET | Looks up guardian by global numeric ID and returns full model | No tenant predicate or relationship authorization visible in action. | Tenant-scoped record lookup plus guardian/student relationship policy; reject cross-tenant and unrelated-record access. |
| `Guardian/Create` | GET form; POST marked `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` | Binds full guardian entity, uploads profile image through shared helper, persists entity; returns raw exception text | Anti-forgery is present on sampled POST; DTO allowlist, relationship/tenant validation and uploader guarantees remain unverified. | Use create DTO; derive tenant from trusted context; validate relationships and file content/size; safe errors; audit creation. |
| `User/GetGrid` | Conventional GET; JSON uses `AllowGet` | Filters by role name or, when omitted, uses magic condition `RoleId > 4`; materializes rows and includes `User.Password`, employment and account status fields | No tenant predicate/pagination visible. Magic role-ID threshold has undocumented semantics. Effective endpoint access unverified. | Purpose-specific paginated DTO; never expose password/hash/reset secrets; explicit role/category predicates instead of numeric thresholds; tenant-scoped query and field-level authorization. |
| `User/Create` | GET form; POST is marked `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ValidateInput(false)]` in sampled excerpt | Binds a full user/profile entity plus upload fields | Full method and service/data validation not exhaustively traced in this pass. | Separate identity credentials from staff profile; controlled account invitation/provisioning; tenant-scoped profile and role assignment; safe upload pipeline. |

## Confirmed source findings from this pass

1. The login action directly compares the submitted password with the stored `User.Password` value. Registration writes the submitted password into that property. This is a static source finding; no database contents or live account was tested.
2. Student, guardian and staff grid projections include their `Password` property. This confirms the source projection includes the field, not that an unauthenticated user can reach the endpoint.
3. The base controller wraps authentication/permission logic in broad exception handlers that ignore exceptions. This is a high-priority fail-closed design risk; exploitability has not been runtime-verified.
4. Role assignment has both `User.RoleId` and `RoleUser` relationship records in the inspected source. Which mechanism is canonical remains unresolved.
5. Student/guardian/user grid queries call `ToArray()` before projection and show no tenant predicate or paging in these actions. Other layers may exist, so this is a scoped source observation, not a system-wide proof.
6. Role, role-user and menu-permission mutations bind ORM entities directly. The action-level sample does not establish adequate field allowlisting or prevention of privilege escalation.
7. Student/guardian POST create methods include anti-forgery attributes, but this does not by itself establish tenant ownership, object-level authorization, safe upload handling, or over-posting protection.

## Modern acceptance tests required (not run)

- Unauthenticated caller cannot access protected platform or tenant endpoints; authorization infrastructure failure denies access.
- Tenant A cannot read, edit, export, download, or infer Tenant B's student, guardian, staff, class, document or finance records by changing IDs or filters.
- A guardian can access only linked students and only permitted attendance, assignment, result, invoice and document data.
- Tenant administrators cannot create/assign platform Super Admin roles or grant unallocated modules.
- Disabled module is denied through direct API, background jobs, exports, file URLs and integrations—not merely hidden in navigation.
- Login rejects wrong credentials without revealing whether an account exists; rate limits and monitoring work; password hashes are adaptive and salted.
- No user/staff/student/guardian API response contains plaintext password, password hash, recovery token, session token or other secret.
- Role/permission changes are audited and become effective according to a defined cache invalidation/versioning rule.
- Invalid cross-tenant guardian/class/section/session references are rejected before persistence.
- State-changing browser actions reject missing/invalid anti-forgery tokens where cookie authentication is used.
- Errors returned to clients contain no stack trace, SQL details, credential values or internal exception text.

## Completion boundary

This pass improves traceability but does **not** close the legacy security audit. The modern implementation should follow the acceptance criteria rather than copy these legacy patterns. No test execution, build success, exploit confirmation, or production readiness is claimed.
