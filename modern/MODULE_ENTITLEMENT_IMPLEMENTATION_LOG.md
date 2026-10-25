# Tenant Module Entitlement Foundation — Implementation Log

**Branch:** `work/phase-1-discovery`  
**Status:** Source changes committed; build and automated verification remain pending.

## What was added

- `Modules/RequireModuleAttribute.cs`: stable module key metadata for endpoints that require a tenant's allocation.
- `Modules/ITenantModuleEntitlementStore.cs`: authoritative entitlement lookup contract.
- `Modules/DenyAllTenantModuleEntitlementStore.cs`: safe default that denies every module until a real platform-managed entitlement store is supplied.
- `Modules/TenantModuleEntitlementMiddleware.cs`: rejects a module-protected endpoint unless the request has a resolved tenant context and the entitlement store confirms that module is enabled.
- `Modules/ModuleServiceCollectionExtensions.cs`: dependency injection and middleware registration extensions.
- `Program.cs`: registers the entitlement store and middleware after tenant resolution.

## Security behavior

- Module access is not derived from a client-supplied module toggle, request body, or UI visibility.
- The default store returns disabled for every module (HTTP 403 on endpoints marked with `[RequireModule("stable-key")]`).
- Tenant module entitlement is distinct from user role/permission and from whether the feature is actually implemented.
- Existing endpoints are not automatically protected merely by adding the middleware; each tenant-owned/module-owned endpoint must be explicitly marked and must also apply tenant scoping to its data access.

## Known gaps — do not call this production-ready

1. Authentication scheme and trusted token/cookie validation are not configured. Tenant-protected routes must remain unavailable until that is configured.
2. The entitlement store is intentionally deny-all and in-memory. Implement a persistent platform-controlled entitlement source with audit history and effective-date/state rules before enabling modules.
3. No tenant-owned business endpoints or database persistence exist yet; cross-tenant isolation has not been demonstrated.
4. Endpoint tests are required: absent tenant context, absent entitlement, enabled entitlement, cancelled/disabled entitlement, and attempts to access another tenant's records.
5. Build, tests, runtime, database and deployment checks have not been run in this session.

## Source files

- `modern/api/JunctionLms.Api/Modules/RequireModuleAttribute.cs`
- `modern/api/JunctionLms.Api/Modules/ITenantModuleEntitlementStore.cs`
- `modern/api/JunctionLms.Api/Modules/DenyAllTenantModuleEntitlementStore.cs`
- `modern/api/JunctionLms.Api/Modules/TenantModuleEntitlementMiddleware.cs`
- `modern/api/JunctionLms.Api/Modules/ModuleServiceCollectionExtensions.cs`
- `modern/api/JunctionLms.Api/Program.cs`

No merge to `main`, production deployment, or database change was performed.
