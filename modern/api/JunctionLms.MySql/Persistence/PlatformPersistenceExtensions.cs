using JunctionLms.Api.Modules;
using JunctionLms.Api.Students;
using JunctionLms.Api.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JunctionLms.Api.Persistence;

public static class PlatformPersistenceExtensions
{
    public static IServiceCollection AddMySqlPlatformPersistence(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("JunctionLms")
            ?? configuration["JUNCTIONLMS_MYSQL_CONNECTION_STRING"];
        if (string.IsNullOrWhiteSpace(connectionString)) return services;

        services.AddDbContext<PlatformDbContext>(options =>
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 4, 13))));
        services.AddPlatformIdentity(configuration);
        services.AddScoped<MySqlPlatformStores>();
        services.AddScoped<IStudentStore>(sp => sp.GetRequiredService<MySqlPlatformStores>());
        services.AddScoped<ITenantMembershipStore>(sp => sp.GetRequiredService<MySqlPlatformStores>());
        services.AddScoped<ITenantModuleEntitlementStore>(sp => sp.GetRequiredService<MySqlPlatformStores>());
        return services;
    }
}
