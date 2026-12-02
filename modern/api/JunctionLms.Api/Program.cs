using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using JunctionLms.Api.Modules;
using JunctionLms.Api.Tenancy;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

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

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Authentication must run before tenant resolution. Tenant context must be
// established before authorization policies evaluate tenant-scoped resources.
app.UseAuthentication();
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

app.Run();

public partial class Program { }
