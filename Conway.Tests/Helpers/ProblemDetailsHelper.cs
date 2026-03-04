using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Conway.UnitTests.Helpers;

internal static class ProblemDetailsHelper
{
    internal static ProblemDetails? DeserializeResponseBody(Stream stream)
    {
        stream.Position = 0;
        var json = new StreamReader(stream).ReadToEnd();
        return JsonSerializer.Deserialize<ProblemDetails>(json);
    }
}
