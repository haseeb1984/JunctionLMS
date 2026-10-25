namespace JunctionLms.Api.Tenancy;

internal sealed class TenantContext : ITenantContext
{
    public Guid TenantId { get; private set; }
    public bool IsResolved { get; private set; }

    internal void Resolve(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("Tenant identifier cannot be empty.", nameof(tenantId));
        }

        if (IsResolved && TenantId != tenantId)
        {
            throw new InvalidOperationException("Tenant context cannot be changed during a request.");
        }

        TenantId = tenantId;
        IsResolved = true;
    }
}
