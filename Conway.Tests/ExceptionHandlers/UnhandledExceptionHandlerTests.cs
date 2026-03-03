using System.Net.Mime;
using System.Text.Json;
using Conway.ExceptionHandlers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace Conway.UnitTests.ExceptionHandlers;

public class UnhandledExceptionHandlerTests
{
    [Fact]
    public async Task UnhandledExceptionHandler_TryHandleAsync_AlwaysReturnsTrue()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Response.Body = new MemoryStream();

        var handler = new UnhandledExceptionHandler(NullLogger<UnhandledExceptionHandler>.Instance);

        var handled = await handler.TryHandleAsync(
            httpContext: httpContext,
            exception: new FormatException("Invalid RLE pattern."),
            cancellationToken: CancellationToken.None);

        Assert.True(handled);
    }

    [Fact]
    public async Task UnhandledExceptionHandler_TryHandleAsync_ReturnsInternalServerError()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/v1/boards";
        httpContext.Response.Body = new MemoryStream();

        var handler = new UnhandledExceptionHandler(NullLogger<UnhandledExceptionHandler>.Instance);

        var handled = await handler.TryHandleAsync(
            httpContext: httpContext,
            exception: new InvalidOperationException("Something went wrong."),
            cancellationToken: CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(500, httpContext.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, httpContext.Response.ContentType);

        var problemDetails = DeserializeResponseBody(httpContext.Response.Body);

        Assert.NotNull(problemDetails);
        Assert.Equal("Internal Server Error", problemDetails.Title);
        Assert.Equal(500, problemDetails.Status);
        Assert.Equal("An unhandled exception has occurred while executing the request.", problemDetails.Detail);
        Assert.Equal("/v1/boards", problemDetails.Instance);
    }

    private static ProblemDetails? DeserializeResponseBody(Stream stream)
    {
        stream.Position = 0;
        var json = new StreamReader(stream).ReadToEnd();
        return JsonSerializer.Deserialize<ProblemDetails>(json);
    }
}
