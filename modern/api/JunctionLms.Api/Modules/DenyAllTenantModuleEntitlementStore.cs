using JunctionLms.Api.Diagnostics;

namespace JunctionLms.Api.Modules;

/// <summary>
/// Safe bootstrap implementation: all modules remain disabled until an authoritative
/// entitlement store is configured. This is not a substitute for a persistent store.
/// </summary>
internal sealed class DenyAllTenantModuleEntitlementStore : ITenantModuleEntitlementStore, IUnconfiguredPlatformDependency
{
    public ValueTask<bool> IsEnabledAsync(
        Guid tenantId,
        string moduleKey,
        CancellationToken cancellationToken)
        => ValueTask.FromResult(false);
}
