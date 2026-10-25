# Action-Level Review: Login, Registration, Session and Credential Handling

**Branch:** `work/phase-1-discovery`  
**Review date:** 2026-10-25  
**Evidence level:** Static source inspection only. No build, runtime test, database connection, or live-data access was performed.

## Files inspected

- `SeekerGateway/Controllers/BaseIdentity/AccountController.cs`
- `SeekerGateway/App_Start/Startup.Auth.cs`
- `SeekerGateway/Utility/Env.cs`
- `SeekerGateway/SeekerGateway.csproj`

## Findings

### Login

The POST login action reads `email` and `password` from `FormCollection` and queries `Users` for a matching username and password string, while checking `IsActive` and `CanLogin`. On success it builds a cookie identity with name, role ID and user ID claims. This matches the previously observed plaintext-style credential comparison and does not use the ASP.NET Identity password hasher in the inspected action.

The action has `[HttpPost]` but no visible `[ValidateAntiForgeryToken]` attribute. The login flow does not show model-bound validation, normalization, rate limiting, lockout, MFA, or a generic anti-enumeration strategy beyond one shared invalid-credentials message. These controls may exist elsewhere, but were not established by this action.

### Registration

The public-looking GET/POST registration actions accept a username and password field from `FormCollection`; the POST directly assigns the submitted password to `User.Password`. It creates a `RoleUser` with a fixed `RoleId = 1` and sets `UserId = user.Id` before calling `SaveChanges()`. The action has no visible anti-forgery attribute or model validation, and no explicit authorization/tenant provisioning policy in this controller. The exact persistence outcome for the relationship depends on EF mapping and must be checked; do not assume the user-role link is correct or incorrect without that mapping review.

**Required rebuild rule:** public self-registration must never assign platform roles. Provisioning of platform Super Admin and tenant administration must use trusted, audited workflows. Use separate identity records, adaptive password hashing, verified contact/recovery, rate limits, antiforgery protection for cookie-authenticated browser mutations, and explicit account lifecycle states.

### Sign-out and session lifecycle

The sign-out action is a GET and signs out the application cookie, then expires cookie names. State-changing sign-out via GET is vulnerable to unwanted cross-site triggering; use a POST with antiforgery protection for browser cookie auth. The modern design must support revocation of sessions/tokens after password reset, role change, tenant membership change or account disablement.

### Cookie authentication

`Startup.Auth.cs` registers OWIN application-cookie authentication with login path `/Account/login` and external sign-in cookie middleware. The inspected configuration does not explicitly set cookie Secure, HttpOnly, SameSite, expiry, sliding expiration or validation/revocation behavior; defaults and host configuration may apply, so effective settings need runtime/configuration verification. Third-party providers are commented out.

### Fixed-key encryption helper

`Env.Encrypt` and `Env.Decrypt` use DES with a fixed literal key and the same bytes as IV. DES and fixed-key encryption are unsuitable for modern password storage or protecting secrets. Repository code search did not return call sites for `Env.Encrypt`/`Env.Decrypt`; this is **not proof of zero usage** because the search index may be incomplete. Continue with a local complete-source search when repository files are available. Do not assume the helper protects passwords absent call-site evidence.

### Dependency/runtime age

The inspected project file targets .NET Framework 4.5.1 and references older MVC, OWIN, Identity, Newtonsoft.Json and Web API packages. This reinforces the already-decided modern rebuild strategy; do not treat these packages as a recommended baseline.

## Modern acceptance criteria

1. Passwords use framework-supported adaptive one-way hashing; plaintext passwords are never persisted, projected or logged.
2. Login is rate-limited, generic on failure, monitored and supports secure recovery; account active/locked state is enforced server-side.
3. Cookie settings are explicitly hardened and verified for the chosen deployment profile.
4. Browser state-changing requests including logout are POST + antiforgery protected; API authentication uses its appropriate threat model.
5. Platform Super Admin creation is a controlled bootstrap/recovery process, never public self-registration.
6. Role and tenant membership claims are issued from trusted server state and revoked/invalidated when memberships or permissions change.
7. Tenant context is not inferred from a username or trusted from client-supplied fields.
8. No secret, password, token or credential hash appears in response DTOs, logs or broad grids.
9. Tests cover brute-force/rate limiting, invalid/disabled accounts, CSRF, logout, session revocation, role escalation, cross-tenant access and credential non-disclosure.

## Unresolved checks

- Reconcile `User`, `RoleUser`, Identity-related mappings and seed dependencies.
- Inspect login/register views, all login callers and any other credential verification path.
- Inspect full OWIN cookie defaults/effective production configuration.
- Search every source file for `Env.Encrypt`, `Env.Decrypt`, DES, password fields and credential projections using a complete local checkout.
- Verify all API controllers and filters independently of MVC controller guards.
- No tests were run; no vulnerability has been runtime-proven.
