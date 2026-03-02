using System.Net;
using System.Net.Mime;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace Conway.ExceptionHandlers;

/// <summary>
/// Writes exception responses as RFC 7807 Problem Details.
/// </summary>
internal static class ExceptionResponseWriter
{
    /// <summary>
    /// JSON serialization options configured for API responses with camelCase naming and null omission.
    /// </summary>
    private static readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>
    /// Writes an RFC 7807 Problem Details error response.
    /// </summary>
    /// <param name="httpContext">The HTTP context for the current request.</param>
    /// <param name="httpStatusCode">The HTTP status code for the response.</param>
    /// <param name="message">The error message.</param>
    /// <param name="cancellationToken">Cancellation token for async operations.</param>
    public static async Task WriteResponseAsync(
        HttpContext httpContext,
        HttpStatusCode httpStatusCode,
        string message,
        CancellationToken cancellationToken = default)
    {
        httpContext.Response.StatusCode = (int)httpStatusCode;

        var problemDetails = new ProblemDetails
        {
            Title = ReasonPhrases.GetReasonPhrase((int)httpStatusCode),
            Status = (int)httpStatusCode,
            Detail = message,
            Instance = httpContext.Request.Path.ToString(),
        };

        await httpContext.Response.WriteAsJsonAsync(
            value: problemDetails,
            options: _jsonSerializerOptions,
            contentType: MediaTypeNames.Application.ProblemJson,
            cancellationToken: cancellationToken);
    }
}
