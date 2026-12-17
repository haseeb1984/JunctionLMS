using System.Net;
using System.Net.Http.Json;

namespace JunctionLms.Tests;

public sealed class PlatformReadinessEndpointTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public PlatformReadinessEndpointTests(AuthenticatedWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Liveness_is_successful_while_platform_persistence_is_not_configured()
    {
        using var client = _factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        using var response = await client.GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Readiness_returns_service_unavailable_and_identifies_fail_closed_dependencies()
    {
        using var client = _factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        using var response = await client.GetAsync("/health/ready");
        var payload = await response.Content.ReadFromJsonAsync<ReadinessResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("not-ready", payload?.Status);
        Assert.False(payload?.Checks.StudentPersistence);
        Assert.False(payload?.Checks.TenantMembership);
        Assert.False(payload?.Checks.ModuleEntitlements);
    }

    private sealed record ReadinessResponse(string Status, ReadinessChecks Checks);
    private sealed record ReadinessChecks(bool StudentPersistence, bool TenantMembership, bool ModuleEntitlements);
}
