using JunctionLms.Api.Modules;
using JunctionLms.Api.Tenancy;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace JunctionLms.Tests;

public sealed class AuthenticationFoundationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AuthenticationFoundationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_and_root_are_anonymous_endpoints()
    {
        using var client = _factory.CreateClient();

        Assert.Equal(System.Net.HttpStatusCode.OK, (await client.GetAsync("/health")).StatusCode);
        Assert.Equal(System.Net.HttpStatusCode.OK, (await client.GetAsync("/")).StatusCode);
    }

    [Fact]
    public async Task Fallback_policy_requires_an_authenticated_user()
    {
        var provider = _factory.Services.GetRequiredService<IAuthorizationPolicyProvider>();
        var policy = await provider.GetFallbackPolicyAsync();

        Assert.NotNull(policy);
        Assert.Contains(policy!.Requirements, requirement => requirement is DenyAnonymousAuthorizationRequirement);
    }

    [Fact]
    public void Authentication_cookie_has_required_security_flags()
    {
        var options = _factory.Services
            .GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(CookieAuthenticationDefaults.AuthenticationScheme);

        Assert.Equal("__Host-JunctionLms.Auth", options.Cookie.Name);
        Assert.True(options.Cookie.HttpOnly);
        Assert.Equal(CookieSecurePolicy.Always, options.Cookie.SecurePolicy);
        Assert.Equal(SameSiteMode.Lax, options.Cookie.SameSite);
        Assert.Equal("/", options.Cookie.Path);
        Assert.Equal(TimeSpan.FromHours(8), options.ExpireTimeSpan);
        Assert.True(options.SlidingExpiration);
    }

    [Fact]
    public async Task Cookie_challenges_and_forbids_return_status_codes_without_redirects()
    {
        var options = _factory.Services
            .GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(CookieAuthenticationDefaults.AuthenticationScheme);

        var scheme = new AuthenticationScheme(
            CookieAuthenticationDefaults.AuthenticationScheme,
            CookieAuthenticationDefaults.AuthenticationScheme,
            typeof(CookieAuthenticationHandler));

        var loginContext = new DefaultHttpContext();
        await options.Events.OnRedirectToLogin(new RedirectContext<CookieAuthenticationOptions>(
            loginContext, scheme, options, new AuthenticationProperties(), "/login"));
        Assert.Equal(StatusCodes.Status401Unauthorized, loginContext.Response.StatusCode);
        Assert.False(loginContext.Response.Headers.ContainsKey("Location"));

        var deniedContext = new DefaultHttpContext();
        await options.Events.OnRedirectToAccessDenied(new RedirectContext<CookieAuthenticationOptions>(
            deniedContext, scheme, options, new AuthenticationProperties(), "/forbidden"));
        Assert.Equal(StatusCodes.Status403Forbidden, deniedContext.Response.StatusCode);
        Assert.False(deniedContext.Response.Headers.ContainsKey("Location"));
    }

    [Fact]
    public void Antiforgery_uses_the_expected_header_and_secure_cookie()
    {
        var options = _factory.Services.GetRequiredService<IOptions<AntiforgeryOptions>>().Value;

        Assert.Equal("X-CSRF-TOKEN", options.HeaderName);
        Assert.Equal("__Host-JunctionLms.Antiforgery", options.Cookie.Name);
        Assert.True(options.Cookie.HttpOnly);
        Assert.Equal(CookieSecurePolicy.Always, options.Cookie.SecurePolicy);
        Assert.Equal(SameSiteMode.Strict, options.Cookie.SameSite);
        Assert.Equal("/", options.Cookie.Path);
    }

    [Fact]
    public async Task Tenant_resolution_rejects_anonymous_and_invalid_tenant_claims()
    {
        var anonymous = await InvokeTenantMiddlewareAsync(new ClaimsPrincipal(new ClaimsIdentity()));
        Assert.Equal(StatusCodes.Status401Unauthorized, anonymous.StatusCode);
        Assert.False(anonymous.NextCalled);

        var invalidPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, "user"), new Claim("tenant_id", "not-a-guid")],
            CookieAuthenticationDefaults.AuthenticationScheme));
        var invalid = await InvokeTenantMiddlewareAsync(invalidPrincipal);
        Assert.Equal(StatusCodes.Status403Forbidden, invalid.StatusCode);
        Assert.False(invalid.NextCalled);
    }

    [Fact]
    public async Task Tenant_resolution_uses_only_the_authenticated_tenant_claim()
    {
        var tenantId = Guid.NewGuid();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, "user"), new Claim("tenant_id", tenantId.ToString())],
            CookieAuthenticationDefaults.AuthenticationScheme));

        var result = await InvokeTenantMiddlewareAsync(principal, headerTenantId: Guid.NewGuid().ToString());

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.True(result.NextCalled);
        Assert.True(result.TenantContext.IsResolved);
        Assert.Equal(tenantId, result.TenantContext.TenantId);
    }

    private static async Task<TenantMiddlewareResult> InvokeTenantMiddlewareAsync(
        ClaimsPrincipal principal,
        string? headerTenantId = null)
    {
        var context = new DefaultHttpContext();
        context.User = principal;
        context.Response.Body = new MemoryStream();
        if (headerTenantId is not null)
        {
            context.Request.Headers["X-Tenant-ID"] = headerTenantId;
        }

        context.SetEndpoint(new Endpoint(
            _ => Task.CompletedTask,
            new EndpointMetadataCollection(new RequireTenantAttribute()),
            "tenant-test"));

        var tenantContext = new TenantContext();
        var nextCalled = false;
        var middleware = new TenantResolutionMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context, tenantContext);
        return new TenantMiddlewareResult(context.Response.StatusCode, nextCalled, tenantContext);
    }

    private sealed record TenantMiddlewareResult(int StatusCode, bool NextCalled, TenantContext TenantContext);
}
