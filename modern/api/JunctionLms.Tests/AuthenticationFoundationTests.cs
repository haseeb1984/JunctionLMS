using JunctionLms.Api.Modules;
using JunctionLms.Api.Security;
using JunctionLms.Api.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace JunctionLms.Tests;

public sealed class AuthenticationFoundationTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public AuthenticationFoundationTests(AuthenticatedWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_and_root_are_anonymous_endpoints()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        Assert.Equal(System.Net.HttpStatusCode.OK, (await client.GetAsync("/health")).StatusCode);
        Assert.Equal(System.Net.HttpStatusCode.OK, (await client.GetAsync("/")).StatusCode);
    }

    [Fact]
    public async Task Production_pipeline_redirects_http_requests_to_https()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("http://junctionlms.test"),
            AllowAutoRedirect = false
        });

        using var response = await client.GetAsync("/health");

        Assert.Equal(System.Net.HttpStatusCode.TemporaryRedirect, response.StatusCode);
        Assert.Equal("https://junctionlms.test/health", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Production_pipeline_emits_hsts_for_https_responses()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://junctionlms.test")
        });

        using var response = await client.GetAsync("/health");

        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("max-age=", response.Headers.GetValues("Strict-Transport-Security").Single());
    }

    [Fact]
    public void Forwarded_headers_trust_no_proxy_by_default_and_limit_forwarding()
    {
        var options = _factory.Services.GetRequiredService<IOptions<ForwardedHeadersOptions>>().Value;

        Assert.Equal(
            ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
            options.ForwardedHeaders);
        Assert.Equal(1, options.ForwardLimit);
        Assert.True(options.RequireHeaderSymmetry);
        Assert.Empty(options.KnownProxies);
        Assert.Empty(options.KnownIPNetworks);
    }

    [Fact]
    public void Login_rate_limiter_is_registered_with_expected_rejection_status()
    {
        var options = _factory.Services.GetRequiredService<IOptions<RateLimiterOptions>>().Value;

        Assert.Equal(StatusCodes.Status429TooManyRequests, options.RejectionStatusCode);
        Assert.NotNull(options.OnRejected);
    }

    [Fact]
    public async Task Login_rate_limit_allows_five_requests_and_rejects_the_sixth_for_same_ip()
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("192.0.2.10");
        var partition = LoginRateLimitPolicy.GetPartition(context);
        using var limiter = partition.Factory(partition.PartitionKey);

        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var lease = await limiter.AcquireAsync(1);
            Assert.True(lease.IsAcquired);
        }

        using var rejectedLease = await limiter.AcquireAsync(1);
        Assert.False(rejectedLease.IsAcquired);
        Assert.True(rejectedLease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter));
        Assert.True(retryAfter > TimeSpan.Zero);
        Assert.True(retryAfter <= TimeSpan.FromMinutes(15));
    }

    [Fact]
    public async Task Login_rate_limit_uses_independent_buckets_for_different_remote_ips()
    {
        var firstContext = new DefaultHttpContext();
        firstContext.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("192.0.2.11");
        var firstPartition = LoginRateLimitPolicy.GetPartition(firstContext);
        using var firstLimiter = firstPartition.Factory(firstPartition.PartitionKey);

        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var lease = await firstLimiter.AcquireAsync(1);
            Assert.True(lease.IsAcquired);
        }

        using (var rejected = await firstLimiter.AcquireAsync(1))
        {
            Assert.False(rejected.IsAcquired);
        }

        var secondContext = new DefaultHttpContext();
        secondContext.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("192.0.2.12");
        var secondPartition = LoginRateLimitPolicy.GetPartition(secondContext);
        using var secondLimiter = secondPartition.Factory(secondPartition.PartitionKey);
        using var secondIpLease = await secondLimiter.AcquireAsync(1);

        Assert.True(secondIpLease.IsAcquired);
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
        Assert.Null(options.Cookie.Domain);
        Assert.True(options.Cookie.IsEssential);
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
        Assert.Null(options.Cookie.Domain);
    }

    [Fact]
    public async Task Authenticated_client_can_obtain_antiforgery_request_token_and_secure_cookie()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        var response = await client.GetAsync("/security/antiforgery-token");

        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.True(response.Headers.CacheControl?.NoCache);
        var payload = await response.Content.ReadFromJsonAsync<AntiforgeryTokenResponse>();
        Assert.False(string.IsNullOrWhiteSpace(payload?.RequestToken));

        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.Contains("__Host-JunctionLms.Antiforgery=", cookie, StringComparison.Ordinal);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Anonymous_client_can_obtain_pre_authentication_antiforgery_token()
    {
        using var anonymousFactory = new AnonymousWebApplicationFactory();
        using var client = anonymousFactory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });

        using var response = await client.GetAsync("/security/pre-auth/antiforgery-token");

        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.True(response.Headers.CacheControl?.NoCache);
        var payload = await response.Content.ReadFromJsonAsync<AntiforgeryTokenResponse>();
        Assert.False(string.IsNullOrWhiteSpace(payload?.RequestToken));
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.Contains("__Host-JunctionLms.Antiforgery=", cookie, StringComparison.Ordinal);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Anonymous_unsafe_endpoint_marked_for_pre_auth_csrf_rejects_missing_token()
    {
        var context = new DefaultHttpContext { RequestServices = _factory.Services };
        context.Request.IsHttps = true;
        context.Request.Method = HttpMethods.Post;
        context.SetEndpoint(new Endpoint(
            _ => Task.CompletedTask,
            new EndpointMetadataCollection(new RequirePreAuthenticationAntiforgeryAttribute()),
            "anonymous-login-test"));
        var nextCalled = false;
        var middleware = new AntiforgeryValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context, _factory.Services.GetRequiredService<IAntiforgery>());

        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.False(nextCalled);
    }

    [Fact]
    public async Task Anonymous_unsafe_endpoint_marked_for_pre_auth_csrf_rejects_invalid_request_token()
    {
        using var anonymousFactory = new AnonymousWebApplicationFactory();
        using var client = anonymousFactory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });
        using var tokenResponse = await client.GetAsync("/security/pre-auth/antiforgery-token");
        Assert.Equal(System.Net.HttpStatusCode.OK, tokenResponse.StatusCode);
        var setCookie = Assert.Single(tokenResponse.Headers.GetValues("Set-Cookie"));
        var cookiePair = setCookie.Split(';', 2)[0];

        var context = new DefaultHttpContext { RequestServices = anonymousFactory.Services };
        context.Request.IsHttps = true;
        context.Request.Method = HttpMethods.Post;
        context.Request.Headers.Cookie = cookiePair;
        context.Request.Headers["X-CSRF-TOKEN"] = "invalid-pre-auth-token";
        context.SetEndpoint(new Endpoint(
            _ => Task.CompletedTask,
            new EndpointMetadataCollection(new RequirePreAuthenticationAntiforgeryAttribute()),
            "anonymous-login-test"));
        var nextCalled = false;
        var middleware = new AntiforgeryValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context, anonymousFactory.Services.GetRequiredService<IAntiforgery>());

        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.False(nextCalled);
    }

    [Fact]
    public async Task Anonymous_unsafe_endpoint_marked_for_pre_auth_csrf_accepts_matching_cookie_and_token()
    {
        using var anonymousFactory = new AnonymousWebApplicationFactory();
        using var client = anonymousFactory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });
        using var tokenResponse = await client.GetAsync("/security/pre-auth/antiforgery-token");
        Assert.Equal(System.Net.HttpStatusCode.OK, tokenResponse.StatusCode);
        var payload = await tokenResponse.Content.ReadFromJsonAsync<AntiforgeryTokenResponse>();
        var setCookie = Assert.Single(tokenResponse.Headers.GetValues("Set-Cookie"));
        var cookiePair = setCookie.Split(';', 2)[0];

        var context = new DefaultHttpContext { RequestServices = anonymousFactory.Services };
        context.Request.IsHttps = true;
        context.Request.Method = HttpMethods.Post;
        context.Request.Headers.Cookie = cookiePair;
        context.Request.Headers["X-CSRF-TOKEN"] = payload!.RequestToken;
        context.SetEndpoint(new Endpoint(
            _ => Task.CompletedTask,
            new EndpointMetadataCollection(new RequirePreAuthenticationAntiforgeryAttribute()),
            "anonymous-login-test"));
        var nextCalled = false;
        var middleware = new AntiforgeryValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context, anonymousFactory.Services.GetRequiredService<IAntiforgery>());

        Assert.True(nextCalled);
    }

    [Fact]
    public async Task Anonymous_unsafe_endpoint_without_pre_auth_csrf_metadata_is_not_implicitly_changed()
    {
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Post;
        context.SetEndpoint(new Endpoint(
            _ => Task.CompletedTask,
            EndpointMetadataCollection.Empty,
            "unmarked-anonymous-test"));
        var nextCalled = false;
        var middleware = new AntiforgeryValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context, _factory.Services.GetRequiredService<IAntiforgery>());

        Assert.True(nextCalled);
    }

    [Fact]
    public async Task Authenticated_unsafe_request_without_csrf_token_is_rejected_by_http_pipeline()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });

        using var response = await client.PostAsync(
            "/security/antiforgery-token",
            new StringContent(string.Empty));

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Authenticated_unsafe_request_with_invalid_csrf_token_is_rejected_by_http_pipeline()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });

        var tokenResponse = await client.GetAsync("/security/antiforgery-token");
        Assert.Equal(System.Net.HttpStatusCode.OK, tokenResponse.StatusCode);

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/security/antiforgery-token")
        {
            Content = new StringContent(string.Empty)
        };
        request.Headers.Add("X-CSRF-TOKEN", "definitely-not-a-valid-token");

        using var response = await client.SendAsync(request);

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Authenticated_unsafe_request_with_cookie_and_matching_csrf_token_passes_validation()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });

        var tokenResponse = await client.GetAsync("/security/antiforgery-token");
        Assert.Equal(System.Net.HttpStatusCode.OK, tokenResponse.StatusCode);
        var payload = await tokenResponse.Content.ReadFromJsonAsync<AntiforgeryTokenResponse>();
        Assert.False(string.IsNullOrWhiteSpace(payload?.RequestToken));

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/security/antiforgery-token")
        {
            Content = new StringContent(string.Empty)
        };
        request.Headers.Add("X-CSRF-TOKEN", payload!.RequestToken);

        using var response = await client.SendAsync(request);

        // The mapped endpoint is GET-only. A 405 proves the request passed
        // authentication and antiforgery middleware and reached endpoint routing.
        Assert.Equal(System.Net.HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Fact]
    public async Task Anonymous_login_and_bootstrap_endpoints_reject_missing_pre_authentication_csrf_tokens()
    {
        using var anonymousFactory = new AnonymousWebApplicationFactory();
        using var client = anonymousFactory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });

        using var loginResponse = await client.PostAsJsonAsync("/auth/login", new
        {
            email = "admin@example.test",
            password = "not-a-real-password"
        });
        using var bootstrapResponse = await client.PostAsJsonAsync("/auth/bootstrap", new
        {
            bootstrapToken = "not-a-configured-bootstrap-secret",
            email = "admin@example.test",
            password = "not-a-real-password"
        });

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, loginResponse.StatusCode);
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, bootstrapResponse.StatusCode);
    }

    [Fact]
    public async Task Session_and_logout_endpoints_require_authentication()
    {
        using var anonymousFactory = new AnonymousWebApplicationFactory();
        using var client = anonymousFactory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });

        using var sessionResponse = await client.GetAsync("/auth/session");
        using var logoutResponse = await client.PostAsync("/auth/logout", new StringContent(string.Empty));

        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, sessionResponse.StatusCode);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, logoutResponse.StatusCode);
    }

    [Fact]
    public async Task Authentication_endpoints_report_unconfigured_identity_storage_without_server_errors()
    {
        using var anonymousFactory = new AnonymousWebApplicationFactory();
        using var client = anonymousFactory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });

        using var statusResponse = await client.GetAsync("/auth/bootstrap-status");
        Assert.Equal(System.Net.HttpStatusCode.OK, statusResponse.StatusCode);
        var status = await statusResponse.Content.ReadFromJsonAsync<BootstrapStatusResponse>();
        Assert.False(status!.CanBootstrap);

        using var tokenResponse = await client.GetAsync("/security/pre-auth/antiforgery-token");
        Assert.Equal(System.Net.HttpStatusCode.OK, tokenResponse.StatusCode);
        var token = await tokenResponse.Content.ReadFromJsonAsync<AntiforgeryTokenResponse>();

        using var loginRequest = new HttpRequestMessage(HttpMethod.Post, "/auth/login")
        {
            Content = JsonContent.Create(new { email = "admin@example.test", password = "Strong-Passphrase-123!" })
        };
        loginRequest.Headers.Add("X-CSRF-TOKEN", token!.RequestToken);
        using var loginResponse = await client.SendAsync(loginRequest);

        using var bootstrapRequest = new HttpRequestMessage(HttpMethod.Post, "/auth/bootstrap")
        {
            Content = JsonContent.Create(new
            {
                bootstrapToken = "not-configured",
                email = "admin@example.test",
                password = "Strong-Passphrase-123!"
            })
        };
        bootstrapRequest.Headers.Add("X-CSRF-TOKEN", token.RequestToken);
        using var bootstrapResponse = await client.SendAsync(bootstrapRequest);

        Assert.Equal(System.Net.HttpStatusCode.ServiceUnavailable, loginResponse.StatusCode);
        Assert.Equal(System.Net.HttpStatusCode.ServiceUnavailable, bootstrapResponse.StatusCode);
    }

    [Fact]
    public async Task Change_password_requires_authentication()
    {
        using var anonymousFactory = new AnonymousWebApplicationFactory();
        using var client = anonymousFactory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });

        using var response = await client.PostAsJsonAsync("/auth/change-password", new
        {
            currentPassword = "Current-Passphrase-123!",
            newPassword = "New-Passphrase-456!"
        });

        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Change_password_reports_unconfigured_identity_storage()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true
        });

        using var tokenResponse = await client.GetAsync("/security/antiforgery-token");
        Assert.Equal(System.Net.HttpStatusCode.OK, tokenResponse.StatusCode);
        var token = await tokenResponse.Content.ReadFromJsonAsync<AntiforgeryTokenResponse>();

        using var request = new HttpRequestMessage(HttpMethod.Post, "/auth/change-password")
        {
            Content = JsonContent.Create(new
            {
                currentPassword = "Current-Passphrase-123!",
                newPassword = "New-Passphrase-456!"
            })
        };
        request.Headers.Add("X-CSRF-TOKEN", token!.RequestToken);

        using var response = await client.SendAsync(request);

        Assert.Equal(System.Net.HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Default_tenant_membership_store_fails_closed_until_persistent_store_is_configured()
    {
        var membershipStore = _factory.Services.GetRequiredService<ITenantMembershipStore>();

        var isMember = await membershipStore.IsActiveMemberAsync(
            "bootstrap-user",
            Guid.NewGuid(),
            CancellationToken.None);

        Assert.False(isMember);
    }

    [Fact]
    public async Task Tenant_resolution_rejects_anonymous_and_invalid_tenant_claims()
    {
        var anonymous = await InvokeTenantMiddlewareAsync(new ClaimsPrincipal(new ClaimsIdentity()));
        Assert.Equal(StatusCodes.Status401Unauthorized, anonymous.StatusCode);
        Assert.False(anonymous.NextCalled);

        var invalidPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, "user"), new Claim(ClaimTypes.NameIdentifier, "user-1"),
             new Claim("tenant_id", "not-a-guid")],
            CookieAuthenticationDefaults.AuthenticationScheme));
        var invalid = await InvokeTenantMiddlewareAsync(invalidPrincipal);
        Assert.Equal(StatusCodes.Status403Forbidden, invalid.StatusCode);
        Assert.False(invalid.NextCalled);
    }

    [Fact]
    public async Task Tenant_resolution_requires_active_server_side_membership_and_ignores_spoofed_header()
    {
        var tenantId = Guid.NewGuid();
        var membershipStore = new RecordingTenantMembershipStore(isActiveMember: true);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, "user"), new Claim(ClaimTypes.NameIdentifier, "user-1"),
             new Claim("tenant_id", tenantId.ToString())],
            CookieAuthenticationDefaults.AuthenticationScheme));

        var result = await InvokeTenantMiddlewareAsync(
            principal,
            headerTenantId: Guid.NewGuid().ToString(),
            membershipStore: membershipStore);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.True(result.NextCalled);
        Assert.True(result.TenantContext.IsResolved);
        Assert.Equal(tenantId, result.TenantContext.TenantId);
        Assert.Equal("user-1", membershipStore.LastUserId);
        Assert.Equal(tenantId, membershipStore.LastTenantId);
    }

    [Fact]
    public async Task Tenant_resolution_rejects_inactive_or_nonmember_tenant()
    {
        var tenantId = Guid.NewGuid();
        var membershipStore = new RecordingTenantMembershipStore(isActiveMember: false);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "user-2"), new Claim("tenant_id", tenantId.ToString())],
            CookieAuthenticationDefaults.AuthenticationScheme));

        var result = await InvokeTenantMiddlewareAsync(principal, membershipStore: membershipStore);

        Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
        Assert.False(result.NextCalled);
        Assert.False(result.TenantContext.IsResolved);
        Assert.Equal(1, membershipStore.CallCount);
    }

    [Fact]
    public async Task Tenant_resolution_forwards_request_aborted_token_to_membership_store()
    {
        using var cancellation = new CancellationTokenSource();
        var tenantId = Guid.NewGuid();
        var membershipStore = new RecordingTenantMembershipStore(isActiveMember: true);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "user-cancel"),
             new Claim("tenant_id", tenantId.ToString())],
            CookieAuthenticationDefaults.AuthenticationScheme));

        var result = await InvokeTenantMiddlewareAsync(
            principal,
            membershipStore: membershipStore,
            requestAborted: cancellation.Token);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.True(result.NextCalled);
        Assert.Equal(cancellation.Token, membershipStore.LastCancellationToken);
    }

    [Fact]
    public async Task Tenant_resolution_rejects_principal_without_stable_user_identifier()
    {
        var tenantId = Guid.NewGuid();
        var membershipStore = new RecordingTenantMembershipStore(isActiveMember: true);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("tenant_id", tenantId.ToString())],
            CookieAuthenticationDefaults.AuthenticationScheme));

        var result = await InvokeTenantMiddlewareAsync(principal, membershipStore: membershipStore);

        Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
        Assert.False(result.NextCalled);
        Assert.Equal(0, membershipStore.CallCount);
    }

    [Fact]
    public async Task Tenant_resolution_does_not_continue_when_membership_store_fails()
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "user-store-outage"),
                new Claim("tenant_id", Guid.NewGuid().ToString())
            ],
            CookieAuthenticationDefaults.AuthenticationScheme));
        var tenantContext = new TenantContext();
        var nextCalled = false;
        var context = new DefaultHttpContext { User = principal };
        context.Response.Body = new MemoryStream();
        context.SetEndpoint(new Endpoint(
            _ => Task.CompletedTask,
            new EndpointMetadataCollection(new RequireTenantAttribute()),
            "tenant-store-outage-test"));
        var logger = new RecordingLogger<TenantResolutionMiddleware>();
        var middleware = new TenantResolutionMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        }, logger);

        await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.InvokeAsync(
            context,
            tenantContext,
            new ThrowingTenantMembershipStore()));

        Assert.Contains(logger.EventIds, eventId => eventId.Id == 2199);
        Assert.False(nextCalled);
        Assert.False(tenantContext.IsResolved);
    }

    [Fact]
    public async Task Tenant_resolution_rejects_duplicate_tenant_claims_as_ambiguous()
    {
        var tenantId = Guid.NewGuid();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "user-duplicate-tenant"),
                new Claim("tenant_id", tenantId.ToString()),
                new Claim("tenant_id", Guid.NewGuid().ToString())
            ],
            CookieAuthenticationDefaults.AuthenticationScheme));
        var membershipStore = new RecordingTenantMembershipStore(isActiveMember: true);

        var result = await InvokeTenantMiddlewareAsync(principal, membershipStore: membershipStore);

        Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
        Assert.False(result.NextCalled);
        Assert.False(result.TenantContext.IsResolved);
        Assert.Equal(0, membershipStore.CallCount);
    }

    [Fact]
    public async Task Tenant_resolution_rejects_conflicting_stable_user_identifiers()
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "user-primary"),
                new Claim("sub", "different-user"),
                new Claim("tenant_id", Guid.NewGuid().ToString())
            ],
            CookieAuthenticationDefaults.AuthenticationScheme));
        var membershipStore = new RecordingTenantMembershipStore(isActiveMember: true);

        var result = await InvokeTenantMiddlewareAsync(principal, membershipStore: membershipStore);

        Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
        Assert.False(result.NextCalled);
        Assert.False(result.TenantContext.IsResolved);
        Assert.Equal(0, membershipStore.CallCount);
    }

    private static async Task<TenantMiddlewareResult> InvokeTenantMiddlewareAsync(
        ClaimsPrincipal principal,
        string? headerTenantId = null,
        RecordingTenantMembershipStore? membershipStore = null,
        CancellationToken requestAborted = default)
    {
        var context = new DefaultHttpContext();
        context.User = principal;
        context.RequestAborted = requestAborted;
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

        await middleware.InvokeAsync(
            context,
            tenantContext,
            membershipStore ?? new RecordingTenantMembershipStore(isActiveMember: true));
        return new TenantMiddlewareResult(context.Response.StatusCode, nextCalled, tenantContext);
    }

    private sealed class RecordingLogger<T> : ILogger<T>
    {
        public List<EventId> EventIds { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            EventIds.Add(eventId);
        }
    }

    private sealed class ThrowingTenantMembershipStore : ITenantMembershipStore
    {
        public ValueTask<bool> IsActiveMemberAsync(
            string userId,
            Guid tenantId,
            CancellationToken cancellationToken)
            => ValueTask.FromException<bool>(new InvalidOperationException("Membership store unavailable."));
    }

    private sealed class RecordingTenantMembershipStore(bool isActiveMember) : ITenantMembershipStore
    {
        public int CallCount { get; private set; }
        public string? LastUserId { get; private set; }
        public Guid LastTenantId { get; private set; }
        public CancellationToken LastCancellationToken { get; private set; }

        public ValueTask<bool> IsActiveMemberAsync(
            string userId,
            Guid tenantId,
            CancellationToken cancellationToken)
        {
            CallCount++;
            LastUserId = userId;
            LastTenantId = tenantId;
            LastCancellationToken = cancellationToken;
            return ValueTask.FromResult(isActiveMember);
        }
    }

    private sealed record AntiforgeryTokenResponse(string RequestToken);
    private sealed record BootstrapStatusResponse(bool CanBootstrap);

    private sealed record TenantMiddlewareResult(int StatusCode, bool NextCalled, TenantContext TenantContext);
}
