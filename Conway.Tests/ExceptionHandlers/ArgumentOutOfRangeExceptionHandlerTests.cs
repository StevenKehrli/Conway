using System.Net.Mime;
using System.Text.Json;
using Conway.ExceptionHandlers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Conway.UnitTests.ExceptionHandlers;

public class ArgumentOutOfRangeExceptionHandlerTests
{
    [Fact]
    public async Task ArgumentOutOfRangeExceptionHandler_TryHandleAsync_OtherException_ReturnsFalse()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Response.Body = new MemoryStream();

        var handler = new ArgumentOutOfRangeExceptionHandler();

        var handled = await handler.TryHandleAsync(
            httpContext: httpContext,
            exception: new InvalidOperationException("Something went wrong."),
            cancellationToken: CancellationToken.None);

        Assert.False(handled);
    }

    [Fact]
    public async Task ArgumentOutOfRangeExceptionHandler_TryHandleAsync_ReturnsBadRequest()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/v1/boards/1";
        httpContext.Response.Body = new MemoryStream();

        var exception = new ArgumentOutOfRangeException(
            paramName: "steps",
            actualValue: -1,
            message: "'steps' must be a non-negative value.");

        var handler = new ArgumentOutOfRangeExceptionHandler();

        var handled = await handler.TryHandleAsync(
            httpContext: httpContext,
            exception: exception,
            cancellationToken: CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(400, httpContext.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, httpContext.Response.ContentType);

        var problemDetails = DeserializeResponseBody(httpContext.Response.Body);

        Assert.NotNull(problemDetails);
        Assert.Equal("Bad Request", problemDetails.Title);
        Assert.Equal(400, problemDetails.Status);
        Assert.Equal(exception.Message, problemDetails.Detail);
        Assert.Equal("/v1/boards/1", problemDetails.Instance);
    }

    private static ProblemDetails? DeserializeResponseBody(Stream stream)
    {
        stream.Position = 0;
        var json = new StreamReader(stream).ReadToEnd();
        return JsonSerializer.Deserialize<ProblemDetails>(json);
    }
}
