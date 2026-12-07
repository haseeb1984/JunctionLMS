namespace JunctionLms.Api.Tenancy;

/// <summary>
/// Marks an endpoint as requiring an authenticated principal with a trusted tenant_id claim.
/// Authentication must be configured by the host before protected endpoints are exposed.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
public sealed class RequireTenantAttribute : Attribute
{
}

