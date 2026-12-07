using JunctionLms.Api.Tenancy;

namespace JunctionLms.Api.Modules;

internal sealed class TenantModuleEntitlementMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext httpContext,
        ITenantContext tenantContext,
        ITenantModuleEntitlementStore entitlementStore)
    {
        var endpoint = httpContext.GetEndpoint();
        var requirement = endpoint?.Metadata.GetMetadata<RequireModuleAttribute>();

        if (requirement is null)
        {
            await next(httpContext);
            return;
        }

        // Module entitlements are always tenant-scoped. Requiring both
        // endpoint markers prevents a future route from accidentally relying
        // on ambient tenant context without declaring tenant authorization.
        if (endpoint?.Metadata.GetMetadata<RequireTenantAttribute>() is null
            || !tenantContext.IsResolved)
        {
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        var enabled = await entitlementStore.IsEnabledAsync(
            tenantContext.TenantId,
            requirement.ModuleKey,
            httpContext.RequestAborted);

        if (!enabled)
        {
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await next(httpContext);
    }
}
