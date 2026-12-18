using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using JunctionLms.Api.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace JunctionLms.Api.Authentication;

public static class AuthenticationEndpoints
{
    public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/auth").WithTags("Authentication");

        group.MapPost("/login", async (
            LoginRequest request,
            SignInManager<IdentityUser> signInManager) =>
        {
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
                // Do not reveal whether the account exists, is unconfirmed, or is locked.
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
            UserManager<IdentityUser> userManager) =>
        {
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

        group.MapPost("/logout", async (SignInManager<IdentityUser> signInManager) =>
        {
            signInManager.AuthenticationScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            await signInManager.SignOutAsync();
            return Results.NoContent();
        })
        .RequireAuthorization()
        .WithName("Logout");

        return endpoints;
    }

    public sealed record LoginRequest(string Email, string Password);
}
