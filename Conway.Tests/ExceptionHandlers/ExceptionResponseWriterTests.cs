using System.Net;
using System.Net.Mime;
using System.Text.Json;
using Conway.ExceptionHandlers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Conway.UnitTests.ExceptionHandlers;

public class ExceptionResponseWriterTests
{
    [Fact]
    public async Task ExceptionResponseWriter_WriteResponseAsync_BadRequest()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/v1/boards";
        httpContext.Response.Body = new MemoryStream();

        await ExceptionResponseWriter.WriteResponseAsync(
            httpContext: httpContext,
            httpStatusCode: HttpStatusCode.BadRequest,
            message: "Invalid RLE pattern.",
            cancellationToken: CancellationToken.None);

        Assert.Equal(400, httpContext.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, httpContext.Response.ContentType);

        var problemDetails = DeserializeResponseBody(httpContext.Response.Body);

        Assert.NotNull(problemDetails);
        Assert.Equal("Bad Request", problemDetails.Title);
        Assert.Equal(400, problemDetails.Status);
        Assert.Equal("Invalid RLE pattern.", problemDetails.Detail);
        Assert.Equal("/v1/boards", problemDetails.Instance);
    }

    [Fact]
    public async Task ExceptionResponseWriter_WriteResponseAsync_InternalServerError()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/v1/boards";
        httpContext.Response.Body = new MemoryStream();

        await ExceptionResponseWriter.WriteResponseAsync(
            httpContext: httpContext,
            httpStatusCode: HttpStatusCode.InternalServerError,
            message: "An unhandled exception has occurred while executing the request.",
            cancellationToken: CancellationToken.None);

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
