# ADR-0001: Initial authentication and identity architecture (proposal)

- Status: APPROVED — owner approved Option A on 2026-12-02. The approval selects ASP.NET Core Identity with first-party secure cookies as the direction; it does not approve an external IdP or waive the required implementation/security gates.
- Date: 2026-12-02
- Scope: Phase 3 architecture decision for the fresh Junction LMS rebuild.
- Constraints: React + TypeScript; ASP.NET Core .NET 10; MySQL initial database; modular monolith; tenant isolation; local/on-prem, VPS/web hosting, and Azure/cloud deployments.

## Decision to be made

Choose the initial user authentication mechanism and decide whether Junction LMS needs a separately operated identity provider (IdP) from day one. This is distinct from application authorization, tenant membership, school roles, and module entitlements.

## Options considered

### A. ASP.NET Core Identity with first-party secure cookies

Use ASP.NET Core Identity as the user/account store and credential-management framework. React talks to the API through a same-origin /api route (reverse proxy in production and dev proxy locally). The API issues an HttpOnly, Secure cookie; state-changing requests are protected against CSRF. Do not store session credentials in browser localStorage/sessionStorage.

Advantages: first-party .NET integration; relational persistence compatible with the approved MySQL direction subject to provider tests; no separate IdP service/vendor account; portable across hosting profiles; .NET 10 returns 401/403 for recognized API endpoints rather than redirecting to HTML login pages.

Limitations: not a general-purpose OAuth 2.0 / OpenID Connect authorization server for mobile, third-party clients, or multiple independent applications; external SSO requires a separately designed integration; same-origin routing and CSRF protections are mandatory.

### B. ASP.NET Core Identity plus OpenIddict

Use Identity for user accounts and OpenIddict as an OAuth 2.0 / OpenID Connect server.

Advantages: standards-based authorization server under Junction's control; OpenIddict is Apache-2.0 and supports future clients/federation.

Limitations: adds protocol, key management, client registration, redirect validation, token lifecycle, monitoring, and security-test responsibilities immediately. Not justified until a concrete need exists for independent clients, third-party API access, or SSO across multiple apps.

### C. External managed or self-hosted IdP (for example Entra External ID, Keycloak, Auth0)

Advantages: specialist identity lifecycle and federation capabilities; appropriate when enterprise SSO, directory federation, or centralized identity administration is an immediate requirement.

Limitations: adds vendor/service dependency, configuration and operational cost; pricing and availability vary by hosting model; self-hosting adds a separate critical service to patch, back up, monitor, and secure. No current owner requirement or hosting decision establishes this as necessary.

## Approved decision

Use Option A for the initial browser-based LMS: ASP.NET Core Identity for account management with first-party secure HttpOnly cookies for browser sessions. The account store and Identity EF Core migrations remain subject to the focused .NET 10 + MySQL implementation spike and provider licensing/maintenance disposition. Keep authentication behind ASP.NET Core authentication schemes and application abstractions so a standards-based external OIDC provider can be added later without rewriting tenant authorization.

Do not add OpenIddict, Keycloak, Entra External ID, Auth0, or another external IdP unless a verified requirement demands it. Do not treat ASP.NET Core Identity API proprietary bearer tokens as a general-purpose OAuth/OIDC server.

## Security and domain boundaries (mandatory regardless of option)

1. Authentication establishes the global Junction user identity; it does not grant access to any school.
2. Represent tenant membership explicitly and resolve active tenant context from server-validated membership. A client-supplied tenant ID is never proof of membership.
3. Keep platform Super Admin privileges separate from tenant/school roles. School Admin cannot grant platform privileges or self-enable paid modules.
4. Resolve identity before tenant context; resolve tenant context before tenant-scoped authorization and module entitlement checks.
5. Use a fail-closed default authorization policy. Anonymous endpoints must be explicitly marked and reviewed.
6. For cookie sessions: HttpOnly, Secure on HTTPS, appropriately scoped SameSite, CSRF/antiforgery protection on unsafe methods, expiry/revocation, credential-endpoint rate limits, and generic authentication failure responses.
7. Password reset, email verification, MFA, lockout, recovery, audit events, and secure session invalidation require explicit acceptance criteria and tests.
8. Never put passwords, access tokens, refresh tokens, or session identifiers in logs or browser storage.
9. Enforce tenant isolation server-side in every tenant-owned query and write, independently of UI visibility.
10. Architecture selection alone does not establish OWASP ASVS or WCAG conformance.

## Required spike and acceptance evidence before implementation approval

- Verify Identity EF Core schema/migrations against the exact MySQL provider and MySQL 8.4 in disposable CI.
- Verify registration/invitation policy, login, logout, email confirmation, password reset, lockout/rate limits, and session revocation.
- Verify cookie flags and CSRF protections in browser E2E tests; verify API 401/403 behavior.
- Verify tenant membership isolation, cross-tenant denial, platform-vs-tenant role separation, and module-entitlement denial.
- Verify reverse-proxy HTTPS, forwarded headers, cookie behavior, and same-origin routing for local/on-prem, VPS, and Azure profiles.
- Document secret/key storage, rotation, backup/restore, incident response, and account recovery.
- Record package licensing and supported-version review.

## Approval record

Owner approved Option A on 2026-12-02. This authorizes the team to proceed with the approved architecture and its bounded implementation/security spike. It does not authorize production deployment, adoption of an unreviewed database provider license, or introduction of an external IdP. If future requirements establish enterprise SSO, multiple independent clients, mobile clients, or third-party API consumers, record a separate decision before adding an authorization server or external IdP.

## References

- Microsoft: ASP.NET Core Identity overview — https://learn.microsoft.com/aspnet/core/security/authentication/identity?view=aspnetcore-10.0
- Microsoft: ASP.NET Core authentication overview — https://learn.microsoft.com/aspnet/core/security/authentication/?view=aspnetcore-10.0
- Microsoft: Identity API for SPAs — https://learn.microsoft.com/aspnet/core/security/authentication/identity-api-authorization?view=aspnetcore-10.0
- Microsoft: API endpoint cookie-auth behavior in .NET 10 — https://learn.microsoft.com/aspnet/core/security/authentication/api-endpoint-auth?view=aspnetcore-10.0
- Microsoft: OIDC web authentication and BFF guidance — https://learn.microsoft.com/aspnet/core/security/authentication/configure-oidc-web-authentication?view=aspnetcore-10.0
- OpenIddict: project overview and license — https://documentation.openiddict.com/introduction and https://openiddict.com/