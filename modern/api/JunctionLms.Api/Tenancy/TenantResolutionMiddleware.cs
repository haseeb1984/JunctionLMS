using System.Security.Claims;

namespace JunctionLms.Api.Tenancy;

internal sealed class TenantResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext httpContext,
        TenantContext tenantContext,
        ITenantMembershipStore membershipStore)
    {
        var endpoint = httpContext.GetEndpoint();
        var requiresTenant = endpoint?.Metadata.GetMetadata<RequireTenantAttribute>() is not null;

        if (!requiresTenant)
        {
            await next(httpContext);
            return;
        }

        if (httpContext.User.Identity?.IsAuthenticated != true)
        {
            httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        var tenantClaim = httpContext.User.FindFirst("tenant_id")?.Value;
        if (!Guid.TryParse(tenantClaim, out var tenantId) || tenantId == Guid.Empty)
        {
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        var userId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? httpContext.User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        var isActiveMember = await membershipStore.IsActiveMemberAsync(
            userId,
            tenantId,
            httpContext.RequestAborted);

        if (!isActiveMember)
        {
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        tenantContext.Resolve(tenantId);
        await next(httpContext);
    }
}
