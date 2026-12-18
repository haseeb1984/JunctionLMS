namespace JunctionLms.Api.Modules;

/// <summary>
/// Resolves module allocation for a tenant. Implementations must read authoritative
/// platform-managed entitlements; tenant admins must not be able to grant themselves access.
/// </summary>
public interface ITenantModuleEntitlementStore
{
    ValueTask<bool> IsEnabledAsync(Guid tenantId, string moduleKey, CancellationToken cancellationToken);
}
