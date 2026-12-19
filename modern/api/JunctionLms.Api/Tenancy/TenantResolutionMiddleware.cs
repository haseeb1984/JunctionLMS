using System.Security.Claims;

namespace JunctionLms.Api.Tenancy;

internal sealed class TenantResolutionMiddleware(RequestDelegate next, ILogger<TenantResolutionMiddleware>? logger = null)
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
            logger?.LogWarning(new EventId(2101, "TenantAuthenticationRequired"),
                "Tenant-scoped request rejected because authentication is missing.");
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
            logger?.LogWarning(new EventId(2102, "InvalidTenantClaim"),
                "Tenant-scoped request rejected because the tenant claim is missing, invalid, or ambiguous.");
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        // NameIdentifier and sub are accepted as stable user identifiers, but
        // conflicting values fail closed instead of choosing one.
        var userIdentifiers = httpContext.User
            .FindAll(ClaimTypes.NameIdentifier)
            .Concat(httpContext.User.FindAll("sub"))
            .Select(claim => claim.Value)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        if (userIdentifiers.Length != 1 || string.IsNullOrWhiteSpace(userIdentifiers[0]))
        {
            logger?.LogWarning(new EventId(2103, "InvalidUserIdentityClaim"),
                "Tenant-scoped request rejected because the stable user identity is missing or ambiguous.");
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        var userId = userIdentifiers[0];

        bool isActiveMember;
        try
        {
            isActiveMember = await membershipStore.IsActiveMemberAsync(
                userId,
                tenantId,
                httpContext.RequestAborted);
        }
        catch (OperationCanceledException) when (httpContext.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger?.LogError(new EventId(2199, "TenantMembershipStoreFailure"),
                "Tenant membership store failed; tenant-scoped request stopped. ExceptionType={ExceptionType}",
                exception.GetType().Name);
            throw;
        }

        if (!isActiveMember)
        {
            logger?.LogWarning(new EventId(2104, "TenantMembershipDenied"),
                "Tenant-scoped request rejected because active membership was not confirmed.");
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        tenantContext.Resolve(tenantId);
        await next(httpContext);
    }
}
