using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace JunctionLms.Api.Persistence;

/// <summary>
/// Validates Identity security stamps for the platform's existing cookie scheme.
/// The SignInManager scheme is aligned before the validator refreshes a principal.
/// </summary>
public sealed class PlatformIdentityCookieEvents(
    SignInManager<IdentityUser> signInManager,
    SecurityStampValidator<IdentityUser> securityStampValidator) : CookieAuthenticationEvents
{
    public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    }

    public override Task RedirectToAccessDenied(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }

    public override Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        signInManager.AuthenticationScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        return securityStampValidator.ValidateAsync(context);
    }
}
