namespace JunctionLms.Api.Tenancy;

/// <summary>
/// Request-scoped tenant identity established from a trusted authenticated principal.
/// Application code must not take tenant identity from request bodies or query strings.
/// </summary>
public interface ITenantContext
{
    Guid TenantId { get; }
    bool IsResolved { get; }
}
