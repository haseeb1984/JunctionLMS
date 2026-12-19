using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MySqlConnector;

namespace JunctionLms.IdentityMicrotingCompatibility;

public sealed class IdentityHarnessDbContextFactory
    : IDesignTimeDbContextFactory<IdentityHarnessDbContext>
{
    public IdentityHarnessDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("MYSQL_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "MYSQL_CONNECTION_STRING is required. Use only the disposable loopback compatibility database.");
        }

        var mysql = new MySqlConnectionStringBuilder(connectionString);
        if (mysql.Server is not ("127.0.0.1" or "localhost" or "::1") ||
            mysql.Database != "junction_lms_identity_compat" ||
            mysql.UserID != "junction_lms" ||
            string.IsNullOrWhiteSpace(mysql.Password))
        {
            throw new InvalidOperationException(
                "Refusing design-time context creation: only the loopback junction_lms_identity_compat database and dedicated CI user are allowed.");
        }

        var options = new DbContextOptionsBuilder<IdentityHarnessDbContext>()
            .UseMySql(connectionString, new MySqlServerVersion(new Version(8, 4, 13)))
            .Options;

        return new IdentityHarnessDbContext(options);
    }
}