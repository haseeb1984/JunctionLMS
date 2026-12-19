using JunctionLms.IdentityMicrotingCompatibility;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MySqlConnector;

var connectionString = Environment.GetEnvironmentVariable("MYSQL_CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("MYSQL_CONNECTION_STRING is required. Use a fresh disposable MySQL database.");
    return 2;
}

var mysql = new MySqlConnectionStringBuilder(connectionString);
if (mysql.Server is not ("127.0.0.1" or "localhost" or "::1") ||
    mysql.Database != "junction_lms_identity_compat" ||
    mysql.UserID != "junction_lms" ||
    string.IsNullOrWhiteSpace(mysql.Password))
{
    Console.Error.WriteLine("Refusing to run: only the loopback junction_lms_identity_compat database and dedicated CI user are allowed.");
    return 2;
}

var builder = Host.CreateApplicationBuilder();
builder.Services.AddAuthentication();
builder.Services.AddDataProtection();
builder.Services.AddDbContext<IdentityHarnessDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 4, 13))));
builder.Services
    .AddIdentityCore<IdentityUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 3;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<IdentityHarnessDbContext>()
    .AddDefaultTokenProviders()
    .AddSignInManager();

using var host = builder.Build();
await using var scope = host.Services.CreateAsyncScope();
var db = scope.ServiceProvider.GetRequiredService<IdentityHarnessDbContext>();
var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
var signIn = scope.ServiceProvider.GetRequiredService<SignInManager<IdentityUser>>();

try
{
    var pendingMigrations = await db.Database.GetPendingMigrationsAsync();
    if (!pendingMigrations.Any())
    {
        throw new InvalidOperationException(
            "Identity harness has no pending migration. Refusing to treat an existing schema as a fresh migration test.");
    }

    await db.Database.MigrateAsync();
    var appliedMigrations = await db.Database.GetAppliedMigrationsAsync();
    Ensure(appliedMigrations.Any(migration => migration.EndsWith("_IdentityInitialCreate", StringComparison.Ordinal)),
        "The generated IdentityInitialCreate migration was not applied.");
    Console.WriteLine("PASS: generated Identity migration applied to the fresh disposable database.");

    var suffix = Guid.NewGuid().ToString("N");
    var userName = $"identity-{suffix}";
    var email = $"{userName}@example.invalid";
    const string password = "Junction-Test-Password-2026!";
    var user = new IdentityUser
    {
        UserName = userName,
        Email = email,
        EmailConfirmed = false,
        LockoutEnabled = true
    };

    var created = await users.CreateAsync(user, password);
    Ensure(created.Succeeded, "Identity user creation failed.");
    Ensure(!string.IsNullOrWhiteSpace(user.Id), "Identity did not generate an opaque user ID.");
    Ensure(!string.IsNullOrWhiteSpace(user.PasswordHash), "Identity did not persist a password hash.");
    Ensure(user.PasswordHash != password, "A plaintext password was stored.");
    Ensure(await users.CheckPasswordAsync(user, password), "Identity password verification failed.");
    Ensure(!await users.CheckPasswordAsync(user, "Incorrect-Password-2026!"), "Incorrect password was accepted.");
    Console.WriteLine("PASS: generated opaque ID, password hashing, and password verification.");

    var duplicate = new IdentityUser
    {
        UserName = userName.ToUpperInvariant(),
        Email = $"different-{suffix}@example.invalid",
        LockoutEnabled = true
    };
    var duplicateResult = await users.CreateAsync(duplicate, password);
    Ensure(!duplicateResult.Succeeded, "Normalized duplicate username was accepted.");
    Ensure(duplicateResult.Errors.Any(error => error.Code == "DuplicateUserName"),
        "Duplicate username did not return the expected Identity validation error.");
    Console.WriteLine("PASS: normalized username uniqueness enforced by Identity store.");

    var duplicateEmail = new IdentityUser
    {
        UserName = $"other-{suffix}",
        Email = email.ToUpperInvariant(),
        LockoutEnabled = true
    };
    var duplicateEmailResult = await users.CreateAsync(duplicateEmail, password);
    Ensure(!duplicateEmailResult.Succeeded, "Normalized duplicate email was accepted.");
    Ensure(duplicateEmailResult.Errors.Any(error => error.Code == "DuplicateEmail"),
        "Duplicate email did not return the expected Identity validation error.");

    var conflictingEmailUser = new IdentityUser
    {
        Id = Guid.NewGuid().ToString(),
        UserName = $"direct-insert-{suffix}",
        NormalizedUserName = $"DIRECT-INSERT-{suffix}".ToUpperInvariant(),
        Email = email,
        NormalizedEmail = email.ToUpperInvariant(),
        SecurityStamp = Guid.NewGuid().ToString(),
        ConcurrencyStamp = Guid.NewGuid().ToString()
    };
    db.Users.Add(conflictingEmailUser);
    var uniqueIndexRejectedDuplicate = false;
    try
    {
        await db.SaveChangesAsync();
    }
    catch (DbUpdateException exception) when (
        exception.InnerException is MySqlException { Number: 1062 })
    {
        uniqueIndexRejectedDuplicate = true;
        db.Entry(conflictingEmailUser).State = EntityState.Detached;
    }

    Ensure(uniqueIndexRejectedDuplicate,
        "Database accepted a second row with the same normalized email.");
    var normalizedEmailCount = await db.Users.CountAsync(candidate =>
        candidate.NormalizedEmail == email.ToUpperInvariant());
    Ensure(normalizedEmailCount == 1, "Normalized email unique index did not preserve exactly one row.");
    var emailIndex = db.Model.FindEntityType(typeof(IdentityUser))!
        .GetIndexes()
        .Single(index => index.Properties.Any(property => property.Name == nameof(IdentityUser.NormalizedEmail)));
    Ensure(emailIndex.IsUnique, "Normalized email index is not unique in the EF model.");
    Console.WriteLine("PASS: database unique index rejects duplicate normalized email inserts.");

    const string resetPassword = "Junction-Reset-Password-2026!";
    var resetToken = await users.GeneratePasswordResetTokenAsync(user);
    Ensure(!string.IsNullOrWhiteSpace(resetToken),
        "Identity did not generate a password-reset token.");
    var resetResult = await users.ResetPasswordAsync(user, resetToken, resetPassword);
    Ensure(resetResult.Succeeded, "Identity rejected a valid password-reset token.");
    Ensure(!await users.CheckPasswordAsync(user, password),
        "The previous password remained valid after password reset.");
    Ensure(await users.CheckPasswordAsync(user, resetPassword),
        "The replacement password was not accepted after password reset.");
    var replayResult = await users.ResetPasswordAsync(
        user, resetToken, "Junction-Replay-Password-2026!");
    Ensure(!replayResult.Succeeded &&
           replayResult.Errors.Any(error => error.Code == "InvalidToken"),
        "A password-reset token was reusable after a successful reset.");
    Console.WriteLine("PASS: password-reset token changes credentials and cannot be replayed.");

    var invalidConfirmationResult = await users.ConfirmEmailAsync(user, "not-a-valid-confirmation-token");
    Ensure(!invalidConfirmationResult.Succeeded &&
           invalidConfirmationResult.Errors.Any(error => error.Code == "InvalidToken"),
        "Identity accepted an invalid email-confirmation token.");
    Ensure(!user.EmailConfirmed,
        "An invalid email-confirmation token changed the email-confirmed state.");
    var confirmationToken = await users.GenerateEmailConfirmationTokenAsync(user);
    Ensure(!string.IsNullOrWhiteSpace(confirmationToken),
        "Identity did not generate an email-confirmation token.");
    var confirmationResult = await users.ConfirmEmailAsync(user, confirmationToken);
    Ensure(confirmationResult.Succeeded,
        "Identity rejected a valid email-confirmation token.");
    Ensure(user.EmailConfirmed,
        "A successful email-confirmation operation did not persist the confirmed state.");
    var confirmedUser = await users.FindByIdAsync(user.Id);
    Ensure(confirmedUser is not null && confirmedUser.EmailConfirmed,
        "Email-confirmed state was not persisted in the Identity store.");
    Console.WriteLine("PASS: email-confirmation token rejects invalid input and persists confirmed email state.");

    var oldStamp = user.SecurityStamp;
    var stampResult = await users.UpdateSecurityStampAsync(user);
    Ensure(stampResult.Succeeded, "Security stamp update failed.");
    var reloaded = await users.FindByIdAsync(user.Id);
    Ensure(reloaded is not null && reloaded.SecurityStamp != oldStamp,
        "Security stamp did not change in persistent storage.");
    Console.WriteLine("PASS: security stamp can be rotated and persisted.");

    var unknownAccountResult = await signIn.PasswordSignInAsync(
        $"missing-{suffix}",
        "Incorrect-Password-2026!",
        isPersistent: false,
        lockoutOnFailure: true);
    var wrongPasswordResult = await signIn.PasswordSignInAsync(
        userName,
        "Incorrect-Password-2026!",
        isPersistent: false,
        lockoutOnFailure: true);
    Ensure(unknownAccountResult == SignInResult.Failed && wrongPasswordResult == SignInResult.Failed,
        "Unknown-account and incorrect-password attempts did not produce the same generic SignInResult.Failed outcome.");

    var secondFailure = await signIn.PasswordSignInAsync(
        userName,
        "Incorrect-Password-2026!",
        isPersistent: false,
        lockoutOnFailure: true);
    Ensure(secondFailure == SignInResult.Failed,
        "The account locked before reaching the configured failed-attempt threshold.");

    var thresholdFailure = await signIn.PasswordSignInAsync(
        userName,
        "Incorrect-Password-2026!",
        isPersistent: false,
        lockoutOnFailure: true);
    Ensure(thresholdFailure.IsLockedOut,
        "SignInManager did not report lockout at the configured failed-attempt threshold.");

    reloaded = await users.FindByIdAsync(user.Id);
    Ensure(reloaded is not null && await users.IsLockedOutAsync(reloaded),
        "Account did not enter lockout after the configured failure threshold.");
    Console.WriteLine("PASS: SignInManager returns the same generic failure for unknown users and wrong passwords, and enforces configured lockout.");

    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var roleName = $"tenant-role-{suffix}";
    var roleResult = await roles.CreateAsync(new IdentityRole(roleName));
    Ensure(roleResult.Succeeded, "Identity role creation failed.");
    var assignRole = await users.AddToRoleAsync(user, roleName);
    Ensure(assignRole.Succeeded, "Identity role assignment failed.");
    Ensure(await users.IsInRoleAsync(user, roleName), "Identity role membership could not be read.");
    Console.WriteLine("PASS: role store create, assign, and read operations.");

    var removeResult = await users.DeleteAsync(user);
    Ensure(removeResult.Succeeded, "Identity user cleanup failed.");
    var deleteRole = await roles.DeleteAsync(await roles.FindByNameAsync(roleName)
        ?? throw new InvalidOperationException("Created role could not be reloaded."));
    Ensure(deleteRole.Succeeded, "Identity role cleanup failed.");

    // Exercise the generated migration's Down and Up paths only in this guarded,
    // disposable loopback database. No production database can pass the guard above.
    var migrator = db.Database.GetService<
        Microsoft.EntityFrameworkCore.Migrations.IMigrator>();
    await migrator.MigrateAsync("0");

    await using (var verificationConnection = new MySqlConnection(connectionString))
    {
        await verificationConnection.OpenAsync();
        await using var command = verificationConnection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*)
            FROM information_schema.tables
            WHERE table_schema = DATABASE()
              AND table_name IN (
                  'AspNetRoles',
                  'AspNetRoleClaims',
                  'AspNetUserClaims',
                  'AspNetUserLogins',
                  'AspNetUserRoles',
                  'AspNetUserTokens',
                  'AspNetUsers'
              );
            """;
        var remainingTables = Convert.ToInt32(await command.ExecuteScalarAsync());
        Ensure(remainingTables == 0,
            "Rolling back IdentityInitialCreate did not remove all seven Identity tables.");
    }

    Console.WriteLine("PASS: generated Identity migration Down path removed all seven Identity tables.");

    await db.Database.MigrateAsync();
    var reappliedMigrations = await db.Database.GetAppliedMigrationsAsync();
    Ensure(reappliedMigrations.Any(migration =>
            migration.EndsWith("_IdentityInitialCreate", StringComparison.Ordinal)),
        "IdentityInitialCreate was not recorded after reapplying the migration.");

    await using (var verificationConnection = new MySqlConnection(connectionString))
    {
        await verificationConnection.OpenAsync();
        await using var command = verificationConnection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*)
            FROM information_schema.tables
            WHERE table_schema = DATABASE()
              AND table_name IN (
                  'AspNetRoles',
                  'AspNetRoleClaims',
                  'AspNetUserClaims',
                  'AspNetUserLogins',
                  'AspNetUserRoles',
                  'AspNetUserTokens',
                  'AspNetUsers'
              );
            """;
        var restoredTables = Convert.ToInt32(await command.ExecuteScalarAsync());
        Ensure(restoredTables == 7,
            "Reapplying IdentityInitialCreate did not recreate all seven Identity tables.");
    }

    Console.WriteLine("PASS: generated Identity migration Up path recreated all seven Identity tables.");
    Console.WriteLine("IDENTITY + MICROTING DISPOSABLE MYSQL PROTOTYPE PASSED.");
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine($"IDENTITY_MICROTING_PROTOTYPE_FAILED: {exception.GetType().Name}: {exception.Message}");
    return 1;
}

static void Ensure(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}
