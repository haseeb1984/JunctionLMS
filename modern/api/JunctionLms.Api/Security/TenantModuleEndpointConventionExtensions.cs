using JunctionLms.Api.Modules;
using JunctionLms.Api.Tenancy;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Builder;

namespace JunctionLms.Api.Security;

/// <summary>
/// Applies the mandatory tenant and module metadata together so a module route
/// cannot accidentally be registered with only one half of the authorization contract.
/// </summary>
public static class TenantModuleEndpointConventionExtensions
{
    public static RouteGroupBuilder RequireTenantModule(
        this RouteGroupBuilder group,
        string moduleKey)
    {
        ArgumentNullException.ThrowIfNull(group);
        var module = new RequireModuleAttribute(moduleKey);

        group.RequireAuthorization();
        group.WithMetadata(new RequireTenantAttribute(), module);
        return group;
    }
}
