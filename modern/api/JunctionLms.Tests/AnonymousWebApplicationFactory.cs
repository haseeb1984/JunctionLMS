using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace JunctionLms.Tests;

/// <summary>
/// Test host that deliberately does not install the authenticated test scheme,
/// allowing coverage of truly anonymous pre-authentication endpoints.
/// </summary>
internal sealed class AnonymousWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.UseSetting("https_port", "443");
        builder.UseSetting("AllowedHosts", "*");
    }
}
