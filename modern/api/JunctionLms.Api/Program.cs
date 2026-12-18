using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using System.Globalization;
using System.Threading.RateLimiting;
using System.Net;
using JunctionLms.Api.Authentication;
using JunctionLms.Api.Diagnostics;
using JunctionLms.Api.Modules;
using JunctionLms.Api.Persistence;
using JunctionLms.Api.Security;
using JunctionLms.Api.Students;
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
// Return safe RFC 7807-style error documents without exposing exception details.
// The trace identifier is included so operators can correlate a client report with logs.
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
    };
});
builder.Services.AddStudentApplication();

// Login endpoints must opt into this named policy with RequireRateLimiting("login").
// The key is the effective remote address after trusted forwarded-header processing;
// missing addresses share a conservative bucket instead of bypassing throttling.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", LoginRateLimitPolicy.GetPartition);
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
builder.Services.AddMySqlPlatformPersistence(builder.Configuration);

var app = builder.Build();

// Process proxy metadata before HTTPS decisions. Untrusted forwarded headers are
// ignored because ForwardedHeadersOptions has no implicit trusted proxy list.
app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseMiddleware<SecurityHeadersMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<AntiforgeryValidationMiddleware>();
app.UseTenantResolution();
app.UseAuthorization();
app.UseTenantModuleEntitlements();

app.MapStudentEndpoints();
app.MapAuthenticationEndpoints();

app.MapGet("/health/live", () => Results.Ok(new
{
    status = "alive",
    service = "junction-lms-api"
}))
.AllowAnonymous()
.WithName("LivenessCheck")
.WithTags("Operations");

app.MapGet("/health/ready", (
    IStudentStore studentStore,
    ITenantMembershipStore membershipStore,
    ITenantModuleEntitlementStore entitlementStore) =>
{
    // This is a configuration/wiring gate only. It does not prove that a
    // configured adapter can reach its database or that the host is deployable.
    var checks = new
    {
        studentPersistence = studentStore is not IUnconfiguredPlatformDependency,
        tenantMembership = membershipStore is not IUnconfiguredPlatformDependency,
        moduleEntitlements = entitlementStore is not IUnconfiguredPlatformDependency
    };
    var ready = checks.studentPersistence && checks.tenantMembership && checks.moduleEntitlements;

    return Results.Json(new
    {
        status = ready ? "ready" : "not-ready",
        service = "junction-lms-api",
        checks
    }, statusCode: ready ? StatusCodes.Status200OK : StatusCodes.Status503ServiceUnavailable);
})
.AllowAnonymous()
.WithName("ReadinessCheck")
.WithTags("Operations");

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
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers.Pragma = "no-cache";

    var tokens = antiforgery.GetAndStoreTokens(context);
    return Results.Ok(new { requestToken = tokens.RequestToken });
})
.AllowAnonymous()
.WithName("GetPreAuthenticationAntiforgeryToken")
.WithTags("Security");

if (args.Contains("--migrate-database", StringComparer.Ordinal))
{
    await using var migrationScope = app.Services.CreateAsyncScope();
    await migrationScope.ServiceProvider
        .GetRequiredService<PlatformDbContext>()
        .Database.MigrateAsync();
    await migrationScope.ServiceProvider
        .GetRequiredService<JunctionLmsIdentityDbContext>()
        .Database.MigrateAsync();
}
else
{
    app.Run();
}

public partial class Program { }
