using JunctionLms.MySqlCompatibility;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

var connectionString = Environment.GetEnvironmentVariable("MYSQL_CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("MYSQL_CONNECTION_STRING is required. Use a disposable MySQL database.");
    return 2;
}

var options = new DbContextOptionsBuilder<CompatibilityDbContext>()
    .UseMySQL(connectionString)
    .Options;

try
{
    await using (var db = new CompatibilityDbContext(options))
    {
        await db.Database.MigrateAsync();
        var expectedMigration = "202611270001_InitialCompatibilityProbe";
        var appliedMigrations = await db.Database.GetAppliedMigrationsAsync();
        if (!appliedMigrations.Contains(expectedMigration, StringComparer.Ordinal))
        {
            throw new InvalidOperationException($"Expected migration '{expectedMigration}' was not recorded as applied.");
        }

        await db.Database.MigrateAsync();
        Console.WriteLine("PASS: provider connected, migration recorded, and repeated migrate is idempotent.");

        var name = $"probe-{Guid.NewGuid():N}";
        var probe = new CompatibilityProbe { Name = name, Revision = 1 };
        db.Probes.Add(probe);
        await db.SaveChangesAsync();

        var loaded = await db.Probes.AsNoTracking().SingleAsync(item => item.Id == probe.Id);
        if (loaded.Name != name || loaded.Revision != 1)
        {
            throw new InvalidOperationException("CRUD round-trip returned unexpected values.");
        }

        Console.WriteLine("PASS: insert, generated key, and query round-trip.");

        var rollbackName = $"rollback-{Guid.NewGuid():N}";
        await using (var transaction = await db.Database.BeginTransactionAsync())
        {
            db.Probes.Add(new CompatibilityProbe
            {
                Name = rollbackName,
                Revision = 1
            });
            await db.SaveChangesAsync();
            await transaction.RollbackAsync();
        }

        await using (var rollbackVerification = new CompatibilityDbContext(options))
        {
            if (await rollbackVerification.Probes.AnyAsync(item => item.Name == rollbackName))
            {
                throw new InvalidOperationException("A row written in the rolled-back transaction was persisted.");
            }
        }

        Console.WriteLine("PASS: transaction rollback leaves no persisted row.");

        await using var first = new CompatibilityDbContext(options);
        await using var second = new CompatibilityDbContext(options);
        var firstCopy = await first.Probes.SingleAsync(item => item.Id == probe.Id);
        var secondCopy = await second.Probes.SingleAsync(item => item.Id == probe.Id);

        firstCopy.Revision++;
        await first.SaveChangesAsync();

        secondCopy.Revision++;
        try
        {
            await second.SaveChangesAsync();
            throw new InvalidOperationException("Optimistic concurrency conflict was not detected.");
        }
        catch (DbUpdateConcurrencyException)
        {
            Console.WriteLine("PASS: optimistic concurrency conflict detected.");
        }

        await using var duplicateContext = new CompatibilityDbContext(options);
        duplicateContext.Probes.Add(new CompatibilityProbe { Name = name, Revision = 1 });
        try
        {
            await duplicateContext.SaveChangesAsync();
            throw new InvalidOperationException("Unique index accepted a duplicate value.");
        }
        catch (DbUpdateException exception) when (exception.InnerException is MySqlException { Number: 1062 })
        {
            Console.WriteLine("PASS: MySQL duplicate-entry error confirms the unique index rejected the value.");
        }

        await using (var cleanup = new CompatibilityDbContext(options))
        {
            var persistedProbe = await cleanup.Probes.SingleAsync(item => item.Id == probe.Id);
            cleanup.Probes.Remove(persistedProbe);
            await cleanup.SaveChangesAsync();
        }
    }

    Console.WriteLine("MYSQL EF CORE COMPATIBILITY SMOKE TEST PASSED.");
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception);
    return 1;
}
