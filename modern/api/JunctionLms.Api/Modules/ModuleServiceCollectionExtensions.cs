namespace JunctionLms.Api.Modules;

public static class ModuleServiceCollectionExtensions
{
    public static IServiceCollection AddTenantModuleEntitlements(this IServiceCollection services)
    {
        services.AddSingleton<ITenantModuleEntitlementStore, DenyAllTenantModuleEntitlementStore>();
        return services;
    }

    public static IApplicationBuilder UseTenantModuleEntitlements(this IApplicationBuilder app)
        => app.UseMiddleware<TenantModuleEntitlementMiddleware>();
}
