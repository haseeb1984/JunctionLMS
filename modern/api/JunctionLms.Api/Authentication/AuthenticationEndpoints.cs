using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Security.Claims;
using JunctionLms.Api.Persistence;
using JunctionLms.Api.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JunctionLms.Api.Authentication;

public static class AuthenticationEndpoints
{
    private const string PlatformSuperAdminRole = "PlatformSuperAdmin";
    private const string BootstrapLockName = "junctionlms_identity_bootstrap";

    public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/auth").WithTags("Authentication");
        group.MapGet("/bootstrap-status", async (
            IConfiguration configuration,
            IServiceProvider services) =>
        {
            var token = configuration["PlatformBootstrap:Token"];
            var configured = !string.IsNullOrWhiteSpace(token)
                && Encoding.UTF8.GetByteCount(token) >= 32;
            var userManager = services.GetService<UserManager<IdentityUser>>();
            var canBootstrap = configured && userManager is not null
                && !await userManager.Users.AnyAsync();
            return Results.Ok(new { canBootstrap });
        })
        .AllowAnonymous()
        .WithName("GetPlatformBootstrapStatus");


        group.MapPost("/bootstrap", BootstrapFirstSuperAdminAsync)
            .AllowAnonymous()
            .RequireRateLimiting("login")
            .WithMetadata(new RequirePreAuthenticationAntiforgeryAttribute())
            .WithName("BootstrapFirstPlatformSuperAdmin");

        group.MapPost("/login", async (
            LoginRequest request,
            IServiceProvider services) =>
        {
            var signInManager = services.GetService<SignInManager<IdentityUser>>();
            if (signInManager is null)
            {
                return Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "Authentication storage is not configured.");
            }

            if (string.IsNullOrWhiteSpace(request.Email)
                || request.Email.Length > 256
                || string.IsNullOrWhiteSpace(request.Password)
                || request.Password.Length > 1024)
            {
                return Results.BadRequest(new { error = "Email and password are required." });
            }

            signInManager.AuthenticationScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            var result = await signInManager.PasswordSignInAsync(
                request.Email.Trim(), request.Password, isPersistent: false, lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Unable to sign in with those credentials.");
            }

            return Results.NoContent();
        })
        .AllowAnonymous()
        .RequireRateLimiting("login")
        .WithMetadata(new RequirePreAuthenticationAntiforgeryAttribute())
        .WithName("Login");

        group.MapGet("/session", async (
            ClaimsPrincipal principal,
            IServiceProvider services) =>
        {
            var userManager = services.GetService<UserManager<IdentityUser>>();
            if (userManager is null) return Results.Unauthorized();
            var user = await userManager.GetUserAsync(principal);
            if (user is null)
            {
                return Results.Unauthorized();
            }

            var roles = await userManager.GetRolesAsync(user);
            return Results.Ok(new
            {
                userId = user.Id,
                email = user.Email,
                userName = user.UserName,
                roles
            });
        })
        .RequireAuthorization()
        .WithName("CurrentSession");

        group.MapPost("/logout", async (IServiceProvider services) =>
        {
            var signInManager = services.GetService<SignInManager<IdentityUser>>();
            if (signInManager is null) return Results.Unauthorized();
            signInManager.AuthenticationScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            await signInManager.SignOutAsync();
            return Results.NoContent();
        })
        .RequireAuthorization()
        .WithName("Logout");

        group.MapPost("/change-password", async (
            ChangePasswordRequest request,
            ClaimsPrincipal principal,
            IServiceProvider services) =>
        {
            var userManager = services.GetService<UserManager<IdentityUser>>();
            var signInManager = services.GetService<SignInManager<IdentityUser>>();
            if (userManager is null || signInManager is null)
            {
                return Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "Authentication storage is not configured.");
            }

            if (string.IsNullOrWhiteSpace(request.CurrentPassword)
                || request.CurrentPassword.Length > 1024
                || string.IsNullOrWhiteSpace(request.NewPassword)
                || request.NewPassword.Length > 1024)
            {
                return Results.BadRequest(new { error = "A valid current and new password are required." });
            }

            var user = await userManager.GetUserAsync(principal);
            if (user is null) return Results.Unauthorized();

            var result = await userManager.ChangePasswordAsync(
                user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                return Results.BadRequest(new { error = "The current password is invalid or the new password does not meet the account requirements." });
            }

            // Refresh the current cookie immediately after Identity rotates the security stamp.
            signInManager.AuthenticationScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            await signInManager.RefreshSignInAsync(user);
            return Results.NoContent();
        })
        .RequireAuthorization()
        .WithName("ChangePassword");

        return endpoints;
    }

    private static async Task<IResult> BootstrapFirstSuperAdminAsync(
        BootstrapRequest request,
        IConfiguration configuration,
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        var db = services.GetService<JunctionLmsIdentityDbContext>();
        var userManager = services.GetService<UserManager<IdentityUser>>();
        var roleManager = services.GetService<RoleManager<IdentityRole>>();
        if (db is null || userManager is null || roleManager is null)
        {
            return Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Authentication storage is not configured.");
        }

        var configuredToken = configuration["PlatformBootstrap:Token"];
        if (string.IsNullOrWhiteSpace(configuredToken) || Encoding.UTF8.GetByteCount(configuredToken) < 32)
        {
            return Results.NotFound();
        }

        var suppliedToken = request.BootstrapToken ?? string.Empty;
        if (suppliedToken.Length > 512)
        {
            return Results.Unauthorized();
        }

        var expectedBytes = SHA256.HashData(Encoding.UTF8.GetBytes(configuredToken));
        var suppliedBytes = SHA256.HashData(Encoding.UTF8.GetBytes(suppliedToken));
        if (!CryptographicOperations.FixedTimeEquals(expectedBytes, suppliedBytes))
        {
            return Results.Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(request.Email)
            || request.Email.Length > 256
            || string.IsNullOrWhiteSpace(request.Password)
            || request.Password.Length > 1024)
        {
            return Results.BadRequest(new { error = "A valid email and password are required." });
        }

        await db.Database.OpenConnectionAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();
        var lockAcquired = false;

        try
        {
            await using (var lockCommand = connection.CreateCommand())
            {
                lockCommand.CommandText = "SELECT GET_LOCK(@lockName, 5)";
                var lockParameter = lockCommand.CreateParameter();
                lockParameter.ParameterName = "@lockName";
                lockParameter.Value = BootstrapLockName;
                lockCommand.Parameters.Add(lockParameter);
                lockAcquired = Convert.ToInt32(
                    await lockCommand.ExecuteScalarAsync(cancellationToken)) == 1;
            }

            if (!lockAcquired)
            {
                return Results.Conflict(new { error = "Platform bootstrap is currently unavailable." });
            }

            await using var transaction = await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, cancellationToken);

            if (await userManager.Users.AnyAsync(cancellationToken))
            {
                return Results.Conflict(new { error = "Platform bootstrap has already been completed." });
            }

            if (!await roleManager.RoleExistsAsync(PlatformSuperAdminRole))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(PlatformSuperAdminRole));
                if (!roleResult.Succeeded)
                {
                    return Results.Problem(statusCode: StatusCodes.Status500InternalServerError,
                        title: "Platform bootstrap could not create the initial administrator role.");
                }
            }

            var email = request.Email.Trim();
            var user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                LockoutEnabled = true
            };

            var createResult = await userManager.CreateAsync(user, request.Password);
            if (!createResult.Succeeded)
            {
                return Results.BadRequest(new
                {
                    error = "The initial administrator account did not meet the account requirements.",
                    codes = createResult.Errors.Select(error => error.Code)
                });
            }

            var roleAssignment = await userManager.AddToRoleAsync(user, PlatformSuperAdminRole);
            if (!roleAssignment.Succeeded)
            {
                return Results.Problem(statusCode: StatusCodes.Status500InternalServerError,
                    title: "Platform bootstrap could not assign the administrator role.");
            }

            await transaction.CommitAsync(cancellationToken);
            return Results.Created("/auth/session", new
            {
                userId = user.Id,
                email = user.Email,
                role = PlatformSuperAdminRole
            });
        }
        finally
        {
            if (lockAcquired)
            {
                await using var releaseCommand = connection.CreateCommand();
                releaseCommand.CommandText = "SELECT RELEASE_LOCK(@lockName)";
                var releaseParameter = releaseCommand.CreateParameter();
                releaseParameter.ParameterName = "@lockName";
                releaseParameter.Value = BootstrapLockName;
                releaseCommand.Parameters.Add(releaseParameter);
                await releaseCommand.ExecuteScalarAsync(CancellationToken.None);
            }

            await db.Database.CloseConnectionAsync();
        }
    }

    public sealed record BootstrapRequest(string? BootstrapToken, string Email, string Password);
    public sealed record LoginRequest(string Email, string Password);
    public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
}
