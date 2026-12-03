using System.Security.Claims;
using JunctionLms.Api.Security;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http;

namespace JunctionLms.Tests;

public sealed class AntiforgeryValidationMiddlewareTests
{
    [Theory]
    [InlineData("GET")]
    [InlineData("HEAD")]
    [InlineData("OPTIONS")]
    [InlineData("TRACE")]
    public async Task Safe_methods_do_not_require_antiforgery_tokens(string method)
    {
        var antiforgery = new RecordingAntiforgery();
        var nextCalled = false;
        var middleware = new AntiforgeryValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = CreateAuthenticatedContext(method);

        await middleware.InvokeAsync(context, antiforgery);

        Assert.True(nextCalled);
        Assert.Equal(0, antiforgery.ValidationCallCount);
    }

    [Fact]
    public async Task Authenticated_unsafe_request_requires_a_valid_antiforgery_token()
    {
        var antiforgery = new RecordingAntiforgery(shouldReject: true);
        var nextCalled = false;
        var middleware = new AntiforgeryValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = CreateAuthenticatedContext("POST");

        await middleware.InvokeAsync(context, antiforgery);

        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.False(nextCalled);
        Assert.Equal(1, antiforgery.ValidationCallCount);
    }

    [Fact]
    public async Task Authenticated_unsafe_request_continues_with_a_valid_antiforgery_token()
    {
        var antiforgery = new RecordingAntiforgery();
        var nextCalled = false;
        var middleware = new AntiforgeryValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = CreateAuthenticatedContext("DELETE");

        await middleware.InvokeAsync(context, antiforgery);

        Assert.True(nextCalled);
        Assert.Equal(1, antiforgery.ValidationCallCount);
    }

    [Fact]
    public async Task Unauthenticated_unsafe_request_reaches_authorization_without_csrf_validation()
    {
        var antiforgery = new RecordingAntiforgery();
        var nextCalled = false;
        var middleware = new AntiforgeryValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = new DefaultHttpContext();
        context.Request.Method = "POST";

        await middleware.InvokeAsync(context, antiforgery);

        Assert.True(nextCalled);
        Assert.Equal(0, antiforgery.ValidationCallCount);
    }

    private static DefaultHttpContext CreateAuthenticatedContext(string method)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "test-user")],
            authenticationType: "test"));
        return context;
    }

    private sealed class RecordingAntiforgery(bool shouldReject = false) : IAntiforgery
    {
        public int ValidationCallCount { get; private set; }

        public AntiforgeryTokenSet GetAndStoreTokens(HttpContext httpContext) =>
            throw new NotSupportedException();

        public AntiforgeryTokenSet GetTokens(HttpContext httpContext) =>
            throw new NotSupportedException();

        public Task<bool> IsRequestValidAsync(HttpContext httpContext) =>
            throw new NotSupportedException();

        public Task ValidateRequestAsync(HttpContext httpContext)
        {
            ValidationCallCount++;
            return shouldReject
                ? Task.FromException(new AntiforgeryValidationException("Invalid test token."))
                : Task.CompletedTask;
        }

        public void SetCookieTokenAndHeader(HttpContext httpContext) =>
            throw new NotSupportedException();
    }
}
