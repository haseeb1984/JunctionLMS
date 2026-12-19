using JunctionLms.Api.Modules;
using JunctionLms.Api.Tenancy;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace JunctionLms.Tests;

public sealed class TenantModuleEntitlementMiddlewareTests
{
    [Fact]
    public async Task Default_module_entitlement_store_fails_closed_until_persistent_store_is_configured()
    {
        var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
        services.AddTenantModuleEntitlements();

        using var provider = services.BuildServiceProvider();
        var store = provider.GetRequiredService<ITenantModuleEntitlementStore>();

        var enabled = await store.IsEnabledAsync(
            Guid.NewGuid(),
            "attendance",
            CancellationToken.None);

        Assert.False(enabled);
    }

    [Fact]
    public async Task Module_endpoint_fails_closed_when_tenant_context_is_missing()
    {
        var store = new RecordingEntitlementStore(enabled: true);
        var nextCalled = false;
        var middleware = new TenantModuleEntitlementMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = CreateContext();
        var tenantContext = new FakeTenantContext(Guid.Empty, isResolved: false);

        await middleware.InvokeAsync(context, tenantContext, store);

        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        Assert.False(nextCalled);
        Assert.Equal(0, store.CallCount);
    }

    [Fact]
    public async Task Module_endpoint_fails_closed_when_tenant_metadata_is_missing()
    {
        var store = new RecordingEntitlementStore(enabled: true);
        var nextCalled = false;
        var middleware = new TenantModuleEntitlementMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        context.SetEndpoint(new Endpoint(
            _ => Task.CompletedTask,
            new EndpointMetadataCollection(new RequireModuleAttribute("attendance")),
            "module-without-tenant-test"));

        await middleware.InvokeAsync(
            context,
            new FakeTenantContext(Guid.NewGuid(), isResolved: true),
            store);

        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        Assert.False(nextCalled);
        Assert.Equal(0, store.CallCount);
    }

    [Fact]
    public async Task Module_endpoint_fails_closed_when_entitlement_is_disabled()
    {
        var tenantId = Guid.NewGuid();
        var store = new RecordingEntitlementStore(enabled: false);
        var nextCalled = false;
        var middleware = new TenantModuleEntitlementMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = CreateContext();
        var tenantContext = new FakeTenantContext(tenantId, isResolved: true);

        await middleware.InvokeAsync(context, tenantContext, store);

        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        Assert.False(nextCalled);
        Assert.Equal(1, store.CallCount);
        Assert.Equal(tenantId, store.LastTenantId);
        Assert.Equal("attendance", store.LastModuleKey);
    }

    [Fact]
    public async Task Module_endpoint_continues_only_when_authoritative_store_enables_it()
    {
        var store = new RecordingEntitlementStore(enabled: true);
        var nextCalled = false;
        var middleware = new TenantModuleEntitlementMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(
            CreateContext(),
            new FakeTenantContext(Guid.NewGuid(), isResolved: true),
            store);

        Assert.True(nextCalled);
        Assert.Equal(1, store.CallCount);
    }

    [Fact]
    public async Task Endpoint_without_module_requirement_continues_without_entitlement_lookup()
    {
        var store = new RecordingEntitlementStore(enabled: true);
        var nextCalled = false;
        var middleware = new TenantModuleEntitlementMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        context.SetEndpoint(new Endpoint(
            _ => Task.CompletedTask,
            new EndpointMetadataCollection(),
            "unrestricted-test"));

        await middleware.InvokeAsync(
            context,
            new FakeTenantContext(Guid.NewGuid(), isResolved: true),
            store);

        Assert.True(nextCalled);
        Assert.Equal(0, store.CallCount);
    }

    [Fact]
    public async Task Module_endpoint_does_not_continue_when_entitlement_store_fails()
    {
        var nextCalled = false;
        var logger = new RecordingLogger<TenantModuleEntitlementMiddleware>();
        var middleware = new TenantModuleEntitlementMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        }, logger);

        await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.InvokeAsync(
            CreateContext(),
            new FakeTenantContext(Guid.NewGuid(), isResolved: true),
            new ThrowingEntitlementStore()));

        Assert.Contains(logger.EventIds, eventId => eventId.Id == 3199);
        Assert.False(nextCalled);
    }

    [Fact]
    public async Task Module_entitlement_lookup_receives_request_aborted_token()
    {
        using var cancellation = new CancellationTokenSource();
        var store = new RecordingEntitlementStore(enabled: true);
        var context = CreateContext();
        context.RequestAborted = cancellation.Token;

        await new TenantModuleEntitlementMiddleware(_ => Task.CompletedTask).InvokeAsync(
            context,
            new FakeTenantContext(Guid.NewGuid(), isResolved: true),
            store);

        Assert.Equal(cancellation.Token, store.LastCancellationToken);
    }

    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        context.SetEndpoint(new Endpoint(
            _ => Task.CompletedTask,
            new EndpointMetadataCollection(
                new RequireTenantAttribute(),
                new RequireModuleAttribute("attendance")),
            "module-test"));
        return context;
    }

    private sealed class FakeTenantContext(Guid tenantId, bool isResolved) : ITenantContext
    {
        public Guid TenantId { get; } = tenantId;
        public bool IsResolved { get; } = isResolved;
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

    private sealed class ThrowingEntitlementStore : ITenantModuleEntitlementStore
    {
        public ValueTask<bool> IsEnabledAsync(
            Guid tenantId,
            string moduleKey,
            CancellationToken cancellationToken)
            => ValueTask.FromException<bool>(new InvalidOperationException("Entitlement store unavailable."));
    }

    private sealed class RecordingEntitlementStore(bool enabled) : ITenantModuleEntitlementStore
    {
        public int CallCount { get; private set; }
        public Guid LastTenantId { get; private set; }
        public string? LastModuleKey { get; private set; }
        public CancellationToken LastCancellationToken { get; private set; }

        public ValueTask<bool> IsEnabledAsync(Guid tenantId, string moduleKey, CancellationToken cancellationToken)
        {
            CallCount++;
            LastTenantId = tenantId;
            LastModuleKey = moduleKey;
            LastCancellationToken = cancellationToken;
            return ValueTask.FromResult(enabled);
        }
    }
}
