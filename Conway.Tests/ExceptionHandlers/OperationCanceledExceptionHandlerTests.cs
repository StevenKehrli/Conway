using System.Net.Mime;
using System.Text.Json;
using Conway.ExceptionHandlers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;

namespace Conway.UnitTests.ExceptionHandlers;

public class OperationCanceledExceptionHandlerTests
{
    [Fact]
    public async Task OperationCanceledExceptionHandler_TryHandleAsync_ClientDisconnected_ReturnsTrueWithoutResponse()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Response.Body = new MemoryStream();

        // no timeout feature registered — client disconnected, not a timeout
        var handler = new OperationCanceledExceptionHandler();

        var handled = await handler.TryHandleAsync(
            httpContext: httpContext,
            exception: new OperationCanceledException(),
            cancellationToken: CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(0, httpContext.Response.Body.Length);
    }

    [Fact]
    public async Task OperationCanceledExceptionHandler_TryHandleAsync_OtherException_ReturnsFalse()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Response.Body = new MemoryStream();

        var handler = new OperationCanceledExceptionHandler();

        var handled = await handler.TryHandleAsync(
            httpContext: httpContext,
            exception: new InvalidOperationException("Something went wrong."),
            cancellationToken: CancellationToken.None);

        Assert.False(handled);
    }

    [Fact]
    public async Task OperationCanceledExceptionHandler_TryHandleAsync_TimedOut_ReturnsGatewayTimeout()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/v1/boards/1/final";
        httpContext.Response.Body = new MemoryStream();

        using var cts = new CancellationTokenSource();
        cts.Cancel();
        httpContext.Features.Set<IHttpRequestTimeoutFeature>(new FakeTimeoutFeature(cts.Token));

        var handler = new OperationCanceledExceptionHandler();

        var handled = await handler.TryHandleAsync(
            httpContext: httpContext,
            exception: new OperationCanceledException(),
            cancellationToken: CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(504, httpContext.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, httpContext.Response.ContentType);

        var problemDetails = DeserializeResponseBody(httpContext.Response.Body);

        Assert.NotNull(problemDetails);
        Assert.Equal("Gateway Timeout", problemDetails.Title);
        Assert.Equal(504, problemDetails.Status);
        Assert.Equal("/v1/boards/1/final", problemDetails.Instance);
    }

    private static ProblemDetails? DeserializeResponseBody(Stream stream)
    {
        stream.Position = 0;
        var json = new StreamReader(stream).ReadToEnd();
        return JsonSerializer.Deserialize<ProblemDetails>(json);
    }

    private sealed class FakeTimeoutFeature(CancellationToken token) : IHttpRequestTimeoutFeature
    {
        public CancellationToken RequestTimeoutToken => token;
        public void DisableTimeout() { }
    }
}
