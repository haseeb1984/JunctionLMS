using Microsoft.AspNetCore.Antiforgery;

namespace JunctionLms.Api.Security;

internal sealed class AntiforgeryValidationMiddleware(RequestDelegate next)
{
    private static readonly HashSet<string> SafeMethods =
        new(StringComparer.OrdinalIgnoreCase) { "GET", "HEAD", "OPTIONS", "TRACE" };

    public async Task InvokeAsync(HttpContext httpContext, IAntiforgery antiforgery)
    {
        if (SafeMethods.Contains(httpContext.Request.Method))
        {
            await next(httpContext);
            return;
        }

        var isAuthenticated = httpContext.User.Identity?.IsAuthenticated == true;
        var requiresPreAuthenticationToken =
            httpContext.GetEndpoint()?.Metadata.GetMetadata<RequirePreAuthenticationAntiforgeryAttribute>() is not null;

        // Authenticated unsafe requests are protected globally. Anonymous unsafe
        // requests are protected when an endpoint explicitly opts in (e.g. login).
        if (!isAuthenticated && !requiresPreAuthenticationToken)
        {
            await next(httpContext);
            return;
        }

        try
        {
            await antiforgery.ValidateRequestAsync(httpContext);
        }
        catch (AntiforgeryValidationException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        await next(httpContext);
    }
}
