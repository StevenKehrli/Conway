using System.Net;
using Microsoft.AspNetCore.Diagnostics;

namespace Conway.ExceptionHandlers;

/// <summary>
/// Converts <see cref="FormatException"/> to RFC 7807 Problem Details JSON responses via <see cref="ExceptionResponseWriter"/>.
/// </summary>
public class FormatExceptionHandler : IExceptionHandler
{
    /// <summary>
    /// Attempts to handle the specified exception by converting it to a 400 Bad Request response.
    /// </summary>
    /// <param name="httpContext">The HTTP context for the current request.</param>
    /// <param name="exception">The exception to handle.</param>
    /// <param name="cancellationToken">Cancellation token for async operations.</param>
    /// <returns>
    /// <see langword="true"/> if the exception was a <see cref="FormatException"/> and was handled;
    /// otherwise, <see langword="false"/> to allow other handlers to process the exception.
    /// </returns>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // only handle FormatException instances; let other handlers process different exception types
        if (exception is not FormatException formatException) return false;

        await ExceptionResponseWriter.WriteResponseAsync(
            httpContext: httpContext,
            httpStatusCode: HttpStatusCode.BadRequest,
            message: formatException.Message,
            cancellationToken: cancellationToken);

        return true;
    }
}
