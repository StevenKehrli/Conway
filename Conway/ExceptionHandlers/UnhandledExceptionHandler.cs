using System.Net;
using Microsoft.AspNetCore.Diagnostics;

namespace Conway.ExceptionHandlers;

/// <summary>
/// Catch-all exception handler for unexpected exceptions via <see cref="ExceptionResponseWriter"/>.
/// Logs the exception and returns 500 Internal Server Error.
/// </summary>
public class UnhandledExceptionHandler(
    ILogger<UnhandledExceptionHandler> logger)
    : IExceptionHandler
{
    /// <summary>
    /// Logs the exception and returns a 500 Internal Server Error response.
    /// </summary>
    /// <param name="httpContext">The HTTP context for the request.</param>
    /// <param name="exception">The exception that was thrown.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Always returns <see langword="true"/> to indicate the exception was handled.</returns>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(
            exception,
            "An unhandled exception has occurred while executing the request. ExceptionType = '{ExceptionType}', Message = '{Message}'.",
            exception.GetType().FullName,
            exception.Message);

        await ExceptionResponseWriter.WriteResponseAsync(
            httpContext: httpContext,
            httpStatusCode: HttpStatusCode.InternalServerError,
            message: "An unhandled exception has occurred while executing the request.",
            cancellationToken);

        return true;
    }
}
