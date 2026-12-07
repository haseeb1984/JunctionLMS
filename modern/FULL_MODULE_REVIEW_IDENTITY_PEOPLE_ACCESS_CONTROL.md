# Junction LMS — Complete Module Review: Identity, People & Access Control

**Date:** 2026-10-25  
**Branch:** `work/phase-1-discovery`  
**Scope:** Complete-file review of nine related controllers as one module: Student, Guardian, User, Visitor, Account, Role, RoleUser, MenuPermission and Menu. Related identity/model/base-controller findings are cross-referenced, but this report does not claim runtime authorization has been proven.

## Files reviewed in full

- `SeekerGateway/Controllers/Users/StudentController.cs`
- `SeekerGateway/Controllers/Users/GuardianController.cs`
- `SeekerGateway/Controllers/Users/UserController.cs`
- `SeekerGateway/Controllers/Users/VisitorController.cs`
- `SeekerGateway/Controllers/BaseIdentity/AccountController.cs`
- `SeekerGateway/Controllers/BaseIdentity/RoleController.cs`
- `SeekerGateway/Controllers/BaseIdentity/RoleUserController.cs`
- `SeekerGateway/Controllers/BaseIdentity/MenuPermissionController.cs`
- `SeekerGateway/Controllers/BaseIdentity/MenuController.cs`

## Executive assessment

This legacy module mixes account credentials, student/guardian/staff profiles, visitor records, role assignment and menu CRUD permissions. The modern rebuild must separate authentication identities from education/business profiles, define a single canonical role-assignment model, and enforce authorization at the server endpoint/resource level. The old UI/menu permission model cannot be carried forward as the only security boundary.

## Findings across the module

### 1. Credential exposure and identity/profile conflation — critical redesign priority

- Student and User grid projections include the legacy `Password` property. Guardian grid also includes `Password` (previously observed in its GetGrid projection).
- Account login compares the submitted password directly to the stored `Password` value; registration assigns the submitted password to `user.Password`. This is a plaintext-password pattern in source. Runtime exposure depends on deployment and actual data, but the implementation must not be retained.
- Student, User and Guardian models map password-like fields, while these records also represent profile/business data.
- Modern authentication must use a dedicated identity record and framework-supported adaptive password hashing; never return password, hash, recovery token or credential material from a profile/grid API.
- If any real credentials were ever stored in this legacy database or reused elsewhere, rotate them and assess exposure. Owner has stated supplied data is dummy/sample, but that does not make the implementation safe to reuse.

### 2. Registration and role escalation

- AccountController is a direct MVC `Controller`, not `BaseController`, and its login/register actions require independent route and authorization analysis.
- The inspected registration path assigns a fixed role ID in code and accepts a submitted password without a visible dedicated credential workflow. The public exposure of that route is not proven by static review alone.
- Student create/edit forms populate RoleId through a dropdown and bind the whole Student entity. Client-submitted role/profile relationship fields must never be trusted for privileged authorization.
- Modern public registration must not assign platform roles or permit self-service tenant/module entitlement changes. Only trusted platform Super Admin workflows may provision tenant entitlements and platform administration roles.
- Use an explicit account provisioning policy: platform admin, tenant admin, staff, student, guardian and visitor are different actor types with separate allowed transitions.

### 3. Conflicting role-assignment mechanisms

- The legacy User mapping has a direct RoleId relationship, while a separate RoleUser join entity links users and roles.
- Earlier login/identity tracing indicates the login path reads a role-user relationship; the precise precedence between direct RoleId and RoleUser is unresolved.
- MenuPermission includes required Role and optional User, with IsCreate/IsRead/IsUpdate/IsDelete flags. Effective precedence for role-level vs user-level overrides is not clearly established by the controller alone.
- Modern design must select one canonical role assignment strategy, define explicit inheritance/override rules if needed, and test conflict/deny precedence. Do not silently migrate both legacy mechanisms as equal sources of truth.

### 4. Authorization and tenant scope

- Most profile/role/menu controllers inherit BaseController, which performs legacy menu/CRUD permission checks. The base implementation's broad exception handling around permission checks is separately flagged; its failure/default-deny behavior must be runtime-tested.
- List grids frequently call `ToArray()` on the full table; Details/Edit/Delete use `Find(id)`. These actions do not visibly scope the target record by tenant or enforce resource ownership in the action body.
- Menu URLs and CRUD flags are not a complete API authorization policy. Hidden menu items or a missing button do not prevent a direct HTTP request.
- Student-linked subgrids expose attendance, exam attendance/marks, promotion, library, transport, hostel, documents and invoices filtered by a supplied student ID. Filtering by ID alone does not prove that the caller is allowed to see that student or the related record.
- Guardian access must be relationship-based and verified on every record: only currently authorized linked students, with specific policy for custody/relationship changes and document/finance/attendance/results visibility.
- Tenant identity must be derived from trusted authentication/server context, not a submitted TenantId, StudentId, RoleId or menu permission field.

### 5. Sensitive profile data and broad projections

- Student grid includes personal/contact data, address, DOB, religion, blood group, guardian, class/section, email, password and audit fields.
- User/Guardian grids include personal, contact and role/profile fields; broad table grids increase the blast radius of a permission error.
- Visitor records include identity/contact/origin/reason/meet-to information and require narrowly scoped front-desk/security access and a retention policy.
- Replace grid projections with purpose-specific DTOs and minimum necessary fields; enforce paging and tenant filters in SQL before materialization.

### 6. Binding, upload and error behavior

- Student create/edit/MultiViewIndex bind the whole Student entity, set ProfilePicture from an upload helper or the client-supplied `HideImage1` field, and mark full entity Modified on edits.
- A hidden field containing an existing file name/path is client-controlled; it must not authorize arbitrary file selection or cross-tenant file reuse.
- Many CRUD writes use `ValidateInput(false)`, concatenate model errors with HTML, and return raw exception messages. These patterns require safe output encoding, structured logging and generic client error responses.
- Anti-forgery attributes appear on many POST writes, but do not substitute for endpoint authorization, resource ownership, safe binding or upload validation.

### 7. Role/menu/permission administration

- RoleController, RoleUserController, MenuPermissionController and MenuController expose broad CRUD over role definitions, user-role links, menu routes and CRUD flags.
- MenuPermission grid returns role/user associations and permission flags; controller CRUD uses direct entity binding and whole-entity Modified state.
- Menu hierarchy uses ParentId and menu URLs; validate hierarchy/cycles, normalize route identifiers, and do not treat a mutable MenuURL as a policy definition.
- Changes to roles/permissions should be restricted to explicitly authorized administrators, audited, applied atomically, and invalidate permission/session caches. Define default-deny behavior for missing or conflicting grants.

## Modern target design

1. **Identity:** one secure authentication principal with adaptive password hashing, verified recovery, MFA policy for privileged roles, session/token revocation and credential-safe APIs.
2. **Profiles:** separate StudentProfile, GuardianProfile, StaffProfile and Visitor records linked to identity only where sign-in is allowed; profile tables never store credentials.
3. **Roles:** one canonical tenant-aware role assignment model with explicit platform vs tenant roles and server-enforced separation.
4. **Authorization:** endpoint policies plus resource-based authorization; trusted tenant context on every tenant-owned query and write; guardian-to-student relationship checks.
5. **Platform control:** only platform Super Admin can configure tenant modules/entitlements and platform-wide roles; tenant admins cannot self-enable modules or elevate platform access.
6. **Permissions:** explicit action/resource policies rather than UI menu flags alone; deny by default; audited changes and cache invalidation.
7. **Data minimization:** paginated DTOs, no credential material in responses, purpose-limited access to personal/sensitive fields and defined retention.
8. **Uploads:** generated server-side object IDs, allow-listed content types/extensions, size limits, content inspection, private storage and authorization on download.
9. **Testing:** whole-module tests for role escalation, login hashing, registration abuse, cross-tenant student/guardian access, direct-ID access, stale permission cache, anti-forgery, password reset and file ownership.

## Verification limits

Static source review only. No build, automated tests, HTTP requests, runtime login/authorization tests, database operations or exploit attempts were performed. Public route exposure, actual data, effective BaseController checks and deployed behavior remain unverified. Overall weighted audit baseline remains **44% complete / 56% remaining**.
