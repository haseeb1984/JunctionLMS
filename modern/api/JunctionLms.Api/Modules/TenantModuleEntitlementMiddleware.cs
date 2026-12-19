using JunctionLms.Api.Tenancy;

namespace JunctionLms.Api.Modules;

internal sealed class TenantModuleEntitlementMiddleware(RequestDelegate next, ILogger<TenantModuleEntitlementMiddleware>? logger = null)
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
            logger?.LogWarning(new EventId(3101, "TenantContextRequiredForModule"),
                "Module-protected request rejected because tenant metadata or a resolved tenant context is missing.");
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        bool enabled;
        try
        {
            enabled = await entitlementStore.IsEnabledAsync(
                tenantContext.TenantId,
                requirement.ModuleKey,
                httpContext.RequestAborted);
        }
        catch (OperationCanceledException) when (httpContext.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger?.LogError(new EventId(3199, "TenantModuleEntitlementStoreFailure"),
                "Tenant module entitlement store failed; module-protected request stopped. ExceptionType={ExceptionType}",
                exception.GetType().Name);
            throw;
        }

        if (!enabled)
        {
            logger?.LogWarning(new EventId(3102, "TenantModuleNotEnabled"),
                "Module-protected request rejected because the module entitlement is not enabled.");
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await next(httpContext);
    }
}
