namespace JunctionLms.Api.Modules;

/// <summary>
/// Marks an endpoint as requiring a module entitlement for the resolved tenant.
/// Use stable module keys, not display labels.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
public sealed class RequireModuleAttribute(string moduleKey) : Attribute
{
    public string ModuleKey { get; } = string.IsNullOrWhiteSpace(moduleKey)
        ? throw new ArgumentException("Module key is required.", nameof(moduleKey))
        : moduleKey.Trim();
}
