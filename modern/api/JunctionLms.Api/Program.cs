using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using System.Globalization;
using System.Threading.RateLimiting;
using System.Net;
using JunctionLms.Api.Modules;
using JunctionLms.Api.Security;
using JunctionLms.Api.Tenancy;

var builder = WebApplication.CreateBuilder(args);

// Forwarded headers are accepted only from explicitly configured reverse proxies.
// An empty list means no proxy is trusted; never trust arbitrary X-Forwarded-* input.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;
    options.RequireHeaderSymmetry = true;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();

    var configuredProxies = builder.Configuration
        .GetSection("ReverseProxy:KnownProxies")
        .Get<string[]>() ?? [];

    foreach (var configuredProxy in configuredProxies)
    {
        if (!IPAddress.TryParse(configuredProxy, out var proxyAddress))
        {
            throw new InvalidOperationException(
                $"ReverseProxy:KnownProxies contains an invalid IP address: '{configuredProxy}'.");
        }

        options.KnownProxies.Add(proxyAddress);
    }
});

builder.Services.AddOpenApi();

// Login endpoints must opt into this named policy with RequireRateLimiting("login").
// The key is the effective remote address after trusted forwarded-header processing;
// missing addresses share a conservative bucket instead of bypassing throttling.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(15),
                QueueLimit = 0,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                AutoReplenishment = true
            }));

    options.OnRejected = (context, _) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter =
                Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
        }

        return ValueTask.CompletedTask;
    };
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "__Host-JunctionLms.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.Path = "/";
        options.Cookie.IsEssential = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "__Host-JunctionLms.Antiforgery";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.Path = "/";
});

builder.Services.AddTenantContext();
builder.Services.AddTenantModuleEntitlements();

var app = builder.Build();

// Process proxy metadata before HTTPS decisions. Untrusted forwarded headers are
// ignored because ForwardedHeadersOptions has no implicit trusted proxy list.
app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Redirect HTTP in every environment. Development launch settings expose a
// local HTTPS endpoint so Secure authentication/antiforgery cookies remain usable.
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Endpoint routing must run before endpoint-specific rate limiting. The login
// policy is attached only to login endpoints, not ordinary authenticated traffic.
app.UseRouting();
app.UseRateLimiter();

// Authentication must run before CSRF and tenant checks. Tenant context must
// be established before authorization policies evaluate tenant-scoped resources.
app.UseAuthentication();
app.UseMiddleware<AntiforgeryValidationMiddleware>();
app.UseTenantResolution();
app.UseAuthorization();
app.UseTenantModuleEntitlements();

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    service = "junction-lms-api"
}))
.AllowAnonymous()
.WithName("HealthCheck")
.WithTags("Operations");

app.MapGet("/", () => Results.Ok(new
{
    name = "Junction LMS API",
    status = "scaffold",
    documentation = "/openapi/v1.json"
}))
.AllowAnonymous()
.WithName("ApiRoot")
.WithTags("Operations");

app.MapGet("/security/antiforgery-token", (IAntiforgery antiforgery, HttpContext context) =>
{
    // Request tokens are user/session-specific and must never be cached by
    // browsers, shared proxies, or intermediary CDNs.
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers.Pragma = "no-cache";

    var tokens = antiforgery.GetAndStoreTokens(context);
    return Results.Ok(new { requestToken = tokens.RequestToken });
})
.RequireAuthorization()
.WithName("GetAntiforgeryToken")
.WithTags("Security");

app.MapGet("/security/pre-auth/antiforgery-token", (IAntiforgery antiforgery, HttpContext context) =>
{
    // This token is intentionally available before login. Only anonymous
    // endpoints explicitly marked RequirePreAuthenticationAntiforgery validate it.
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers.Pragma = "no-cache";

    var tokens = antiforgery.GetAndStoreTokens(context);
    return Results.Ok(new { requestToken = tokens.RequestToken });
})
.AllowAnonymous()
.WithName("GetPreAuthenticationAntiforgeryToken")
.WithTags("Security");

app.Run();

public partial class Program { }
