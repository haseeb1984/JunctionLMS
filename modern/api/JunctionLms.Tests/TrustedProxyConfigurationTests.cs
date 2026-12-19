using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace JunctionLms.Tests;

public sealed class TrustedProxyConfigurationTests : IClassFixture<ConfiguredProxyWebApplicationFactory>
{
    private readonly ConfiguredProxyWebApplicationFactory _factory;

    public TrustedProxyConfigurationTests(ConfiguredProxyWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void Only_explicitly_configured_proxy_addresses_are_trusted()
    {
        var options = _factory.Services
            .GetRequiredService<IOptions<ForwardedHeadersOptions>>()
            .Value;

        var proxy = Assert.Single(options.KnownProxies);
        Assert.Equal(System.Net.IPAddress.Parse("10.20.0.10"), proxy);
        Assert.Empty(options.KnownIPNetworks);
    }
}

public sealed class ConfiguredProxyWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ReverseProxy:KnownProxies:0"] = "10.20.0.10"
            });
        });
    }
}
