using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.Extensions.DependencyInjection;
using JunctionLms.Api.Modules;
using JunctionLms.Api.Tenancy;

namespace JunctionLms.Tests;

public sealed class TenantModuleRouteConventionTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public TenantModuleRouteConventionTests(AuthenticatedWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void Every_module_endpoint_declares_tenant_and_module_requirements()
    {
        _ = _factory.Server;
        var dataSource = _factory.Services.GetRequiredService<EndpointDataSource>();
        var moduleEndpoints = dataSource.Endpoints
            .OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.Metadata.GetMetadata<RequireModuleAttribute>() is not null)
            .ToArray();

        Assert.NotEmpty(moduleEndpoints);

        foreach (var endpoint in moduleEndpoints)
        {
            Assert.NotNull(endpoint.Metadata.GetMetadata<RequireTenantAttribute>());
            Assert.NotNull(endpoint.Metadata.GetMetadata<RequireModuleAttribute>());
            Assert.NotEmpty(endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>());
        }
    }

    [Fact]
    public void Students_routes_are_registered_under_the_students_module_contract()
    {
        _ = _factory.Server;
        var dataSource = _factory.Services.GetRequiredService<EndpointDataSource>();
        var studentEndpoints = dataSource.Endpoints
            .OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.RoutePattern.RawText?.StartsWith(
                "/api/students", StringComparison.OrdinalIgnoreCase) == true)
            .ToArray();

        Assert.NotEmpty(studentEndpoints);
        Assert.All(studentEndpoints, endpoint =>
        {
            Assert.NotNull(endpoint.Metadata.GetMetadata<RequireTenantAttribute>());
            Assert.Equal("students", endpoint.Metadata.GetMetadata<RequireModuleAttribute>()?.ModuleKey);
            Assert.NotEmpty(endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>());
        });
    }
}
