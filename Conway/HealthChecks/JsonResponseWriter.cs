using System.Net.Mime;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Conway.HealthChecks;

/// <summary>
/// Provides JSON formatting for health check responses.
/// </summary>
public static class JsonResponseWriter
{
    private static readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    };

    /// <summary>
    /// Formats and writes a health report as a JSON response.
    /// </summary>
    /// <param name="context">The HTTP context for the health check request.</param>
    /// <param name="report">The aggregated health check results.</param>
    /// <returns>A task representing the asynchronous write operation.</returns>
    public static Task WriteResponse(
        HttpContext context,
        HealthReport report)
    {
        var responseObject = new
        {
            Status = report.Status.ToString(),
            Duration = report.TotalDuration,
            Info = report.Entries.Select(entry => new
            {
                Key = entry.Key,
                Description = entry.Value.Description,
                Duration = entry.Value.Duration,
                Status = Enum.GetName(entry.Value.Status),
                Error = entry.Value.Exception?.Message,
                Data = entry.Value.Data,
            }).ToList(),
        };

        var json = JsonSerializer.Serialize(responseObject, _jsonSerializerOptions);

        context.Response.ContentType = MediaTypeNames.Application.Json;
        return context.Response.WriteAsync(json);
    }
}
