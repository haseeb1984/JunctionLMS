using JunctionLms.Api.Diagnostics;

namespace JunctionLms.Api.Tenancy;

/// <summary>
/// Checks current server-side tenant membership. Implementations must use authoritative
/// membership records and must not infer membership from request-controlled values.
/// </summary>
public interface ITenantMembershipStore
{
    ValueTask<bool> IsActiveMemberAsync(
        string userId,
        Guid tenantId,
        CancellationToken cancellationToken);
}

/// <summary>
/// Secure bootstrap implementation. Tenant access remains disabled until an authoritative
/// persistent membership store is configured and verified.
/// </summary>
internal sealed class DenyAllTenantMembershipStore : ITenantMembershipStore, IUnconfiguredPlatformDependency
{
    public ValueTask<bool> IsActiveMemberAsync(
        string userId,
        Guid tenantId,
        CancellationToken cancellationToken) =>
        ValueTask.FromResult(false);
}
