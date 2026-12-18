using JunctionLms.MySqlMicrotingCompatibility;
using JunctionLms.Api.Students;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

var connectionString = Environment.GetEnvironmentVariable("MYSQL_CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("MYSQL_CONNECTION_STRING is required. Use a disposable MySQL database.");
    return 2;
}

var mysql = new MySqlConnectionStringBuilder(connectionString);
if (mysql.Server is not ("127.0.0.1" or "localhost" or "::1") ||
    mysql.Database != "junction_lms_microting_compat" ||
    mysql.UserID != "junction_lms" ||
    string.IsNullOrWhiteSpace(mysql.Password))
{
    Console.Error.WriteLine("Refusing to run: only the loopback junction_lms_microting_compat database and dedicated CI user are allowed.");
    return 2;
}

var options = new DbContextOptionsBuilder<CompatibilityDbContext>()
    .UseMySql(connectionString, new MySqlServerVersion(new Version(8, 4, 13)))
    .Options;

try
{
    await using (var db = new CompatibilityDbContext(options))
    {
        await db.Database.MigrateAsync();
        var expectedMigrations = new[]
        {
            "202612040001_InitialCompatibilityProbe",
            "202612050002_AddProviderTranslationProbeFields",
            "202612130003_AddTenantScopedStudents"
        };
        var appliedMigrations = await db.Database.GetAppliedMigrationsAsync();
        foreach (var expectedMigration in expectedMigrations)
        {
            if (!appliedMigrations.Contains(expectedMigration, StringComparer.Ordinal))
            {
                throw new InvalidOperationException($"Expected migration '{expectedMigration}' was not recorded as applied.");
            }
        }

        await db.Database.MigrateAsync();
        Console.WriteLine("PASS: Microting provider connected, migration recorded, and repeated migrate is idempotent.");

        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var student = Student.Create(
            tenantA, " adm-001 ", "Amina", "Khan", today.AddYears(-10),
            "Parent A", "+92-300-0000000", today);
        var duplicateAdmission = Student.Create(
            tenantA, "ADM-001", "Another", "Student", today.AddYears(-9),
            null, null, today);
        var otherTenantStudent = Student.Create(
            tenantB, "ADM-001", "Bilal", "Ahmed", today.AddYears(-11),
            null, null, today);

        await using (var studentContext = new CompatibilityDbContext(options))
        {
            var studentStore = new MySqlStudentStore(studentContext);
            if (!await studentStore.TryAddAsync(student, CancellationToken.None))
                throw new InvalidOperationException("Initial student insert was rejected.");
            if (await studentStore.TryAddAsync(duplicateAdmission, CancellationToken.None))
                throw new InvalidOperationException("Duplicate normalized admission number was accepted in one tenant.");
            if (!await studentStore.TryAddAsync(otherTenantStudent, CancellationToken.None))
                throw new InvalidOperationException("Admission number should be unique per tenant, not globally.");

            var tenantAList = await studentStore.ListAsync(tenantA, null, null, 0, 25, CancellationToken.None);
            if (tenantAList.Count != 1 || tenantAList[0].Id != student.Id)
                throw new InvalidOperationException("Student list leaked or omitted tenant A records.");

            var crossTenantLookup = await studentStore.FindByIdAsync(tenantB, student.Id, CancellationToken.None);
            if (crossTenantLookup is not null)
                throw new InvalidOperationException("Cross-tenant student lookup returned a record.");

            student.UpdatePersonalDetails(
                "Amina", "Khan", today.AddYears(-10), "Updated Guardian", "+92-300-1111111", today);
            student.ChangeStatus(StudentStatus.Active);
            if (!await studentStore.UpdateAsync(tenantA, student, CancellationToken.None))
                throw new InvalidOperationException("Tenant-scoped student update failed.");

            var reloaded = await studentStore.FindByIdAsync(tenantA, student.Id, CancellationToken.None);
            if (reloaded is null ||
                reloaded.Status != StudentStatus.Active ||
                reloaded.GuardianName != "Updated Guardian")
                throw new InvalidOperationException("Student update did not persist.");



            var raceCandidateOne = Student.Create(
                tenantA, " race-001 ", "Race", "One", today.AddYears(-8), null, null, today);
            var raceCandidateTwo = Student.Create(
                tenantA, "RACE-001", "Race", "Two", today.AddYears(-8), null, null, today);
            async Task<bool> AttemptConcurrentRegistration(Student candidate)
            {
                await using var context = new CompatibilityDbContext(options);
                return await new MySqlStudentStore(context).TryAddAsync(candidate, CancellationToken.None);
            }

            var registrationOutcomes = await Task.WhenAll(
                AttemptConcurrentRegistration(raceCandidateOne),
                AttemptConcurrentRegistration(raceCandidateTwo));
            if (registrationOutcomes.Count(accepted => accepted) != 1)
                throw new InvalidOperationException("Concurrent duplicate admission registrations did not produce exactly one winner.");

            var raceWinner = raceCandidateOne;
            if (!registrationOutcomes[0])
                raceWinner = raceCandidateTwo;
            await using var raceWinnerContext = new CompatibilityDbContext(options);
            var raceWinnerReloaded = await new MySqlStudentStore(raceWinnerContext)
                .FindByIdAsync(tenantA, raceWinner.Id, CancellationToken.None);
            if (raceWinnerReloaded is null)
                throw new InvalidOperationException("The winning concurrent registration was not persisted.");
            Console.WriteLine("PASS: concurrent same-tenant admission registration has exactly one winner under the MySQL unique index.");

            await using (var firstWriterContext = new CompatibilityDbContext(options))
            await using (var secondWriterContext = new CompatibilityDbContext(options))
            {
                var firstWriterStore = new MySqlStudentStore(firstWriterContext);
                var secondWriterStore = new MySqlStudentStore(secondWriterContext);
                var studentFirstCopy = await firstWriterStore.FindByIdAsync(tenantA, student.Id, CancellationToken.None)
                    ?? throw new InvalidOperationException("First concurrency read failed.");
                var studentSecondCopy = await secondWriterStore.FindByIdAsync(tenantA, student.Id, CancellationToken.None)
                    ?? throw new InvalidOperationException("Second concurrency read failed.");

                studentFirstCopy.UpdatePersonalDetails(
                    "Amina", "Khan", today.AddYears(-10), "Writer One", "+92-300-1111111", today);
                if (!await firstWriterStore.UpdateAsync(tenantA, studentFirstCopy, CancellationToken.None))
                    throw new InvalidOperationException("First concurrent update failed.");

                studentSecondCopy.ChangeStatus(StudentStatus.Withdrawn);
                try
                {
                    await secondWriterStore.UpdateAsync(tenantA, studentSecondCopy, CancellationToken.None);
                    throw new InvalidOperationException("A stale student update overwrote a newer revision.");
                }
                catch (StudentConcurrencyConflictException)
                {
                    Console.WriteLine("PASS: concurrent student writers detect stale revision and prevent lost updates.");
                }
            }

            await using var verificationContext = new CompatibilityDbContext(options);
            var afterConflict = await new MySqlStudentStore(verificationContext)
                .FindByIdAsync(tenantA, student.Id, CancellationToken.None);
            if (afterConflict is null ||
                afterConflict.PersistenceRevision != 3 ||
                afterConflict.Status != StudentStatus.Active ||
                afterConflict.GuardianName != "Writer One")
                throw new InvalidOperationException("Stale concurrent update changed the persisted student record.");

            Console.WriteLine("PASS: tenant-scoped student insert, case-insensitive per-tenant admission uniqueness, list isolation, cross-tenant read denial, update and rehydration.");

            // The original context still tracks the pre-concurrency revision. Use a
            // fresh context for cleanup so the test itself does not trigger a stale
            // optimistic-concurrency delete after the independent writer contexts.
            await using (var studentCleanupContext = new CompatibilityDbContext(options))
            {
                var cleanupRecords = await studentCleanupContext.Students
                    .Where(item => item.TenantId == tenantA || item.TenantId == tenantB)
                    .ToListAsync();
                studentCleanupContext.Students.RemoveRange(cleanupRecords);
                await studentCleanupContext.SaveChangesAsync();
            }
        }

        var name = $"probe-{Guid.NewGuid():N}";
        var occurredAt = new DateTime(2026, 12, 5, 8, 30, 0, DateTimeKind.Unspecified);
        var probe = new CompatibilityProbe
        {
            Name = name,
            Revision = 1,
            Amount = 1234.56m,
            OccurredAt = occurredAt,
            Status = CompatibilityProbeStatus.Ready,
            Notes = null
        };
        db.Probes.Add(probe);
        await db.SaveChangesAsync();

        var loaded = await db.Probes.AsNoTracking().SingleAsync(item => item.Id == probe.Id);
        if (loaded.Name != name || loaded.Revision != 1)
        {
            throw new InvalidOperationException("CRUD round-trip returned unexpected values.");
        }

        Console.WriteLine("PASS: insert, generated key, and query round-trip.");

        await using (var translationContext = new CompatibilityDbContext(options))
        {
            var translatedQuery = await translationContext.Probes
                .AsNoTracking()
                .Where(item =>
                    item.Name.Contains("probe-") &&
                    item.Amount >= 1000.00m &&
                    item.OccurredAt >= new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Unspecified) &&
                    item.Status == CompatibilityProbeStatus.Ready &&
                    item.Notes == null)
                .OrderByDescending(item => item.OccurredAt)
                .Select(item => new { item.Id, item.Amount, item.Status })
                .SingleAsync();

            if (translatedQuery.Id != probe.Id ||
                translatedQuery.Amount != 1234.56m ||
                translatedQuery.Status != CompatibilityProbeStatus.Ready)
            {
                throw new InvalidOperationException("Common EF Core query translation returned unexpected values.");
            }
        }

        Console.WriteLine("PASS: string Contains, decimal comparison, DateTime comparison/order, enum conversion, null predicate and projection translation.");

        var rollbackName = $"rollback-{Guid.NewGuid():N}";
        await using (var transaction = await db.Database.BeginTransactionAsync())
        {
            db.Probes.Add(new CompatibilityProbe { Name = rollbackName, Revision = 1 });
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

        await using var cleanup = new CompatibilityDbContext(options);
        var persistedProbe = await cleanup.Probes.SingleAsync(item => item.Id == probe.Id);
        cleanup.Probes.Remove(persistedProbe);
        await cleanup.SaveChangesAsync();
    }

    Console.WriteLine("MICROTING MYSQL EF CORE COMPATIBILITY SMOKE TEST PASSED.");
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception);
    return 1;
}
