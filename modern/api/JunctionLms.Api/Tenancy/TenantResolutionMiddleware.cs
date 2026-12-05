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

        // A tenant selector must be unambiguous. Multiple tenant_id claims can
        // otherwise make authorization depend on claim ordering.
        var tenantClaims = httpContext.User.FindAll("tenant_id").ToArray();
        if (tenantClaims.Length != 1
            || !Guid.TryParse(tenantClaims[0].Value, out var tenantId)
            || tenantId == Guid.Empty)
        {
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        // NameIdentifier and sub are accepted as stable user identifiers, but
        // conflicting or repeated values fail closed instead of choosing one.
        var userIdentifiers = httpContext.User
            .FindAll(ClaimTypes.NameIdentifier)
            .Concat(httpContext.User.FindAll("sub"))
            .Select(claim => claim.Value)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        if (userIdentifiers.Length != 1 || string.IsNullOrWhiteSpace(userIdentifiers[0]))
        {
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        var userId = userIdentifiers[0];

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
