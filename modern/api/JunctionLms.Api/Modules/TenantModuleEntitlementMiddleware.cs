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

        if (!tenantContext.IsResolved)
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
