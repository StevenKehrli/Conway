using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Timeouts;

namespace Conway.ExceptionHandlers;

/// <summary>
/// Handles <see cref="OperationCanceledException"/> by returning a 504 Gateway Timeout response
/// if the request timed out, or silently swallowing the exception if the client disconnected.
/// </summary>
public class OperationCanceledExceptionHandler : IExceptionHandler
{
    /// <summary>
    /// Attempts to handle the specified exception.
    /// </summary>
    /// <param name="httpContext">The HTTP context for the current request.</param>
    /// <param name="exception">The exception to handle.</param>
    /// <param name="cancellationToken">Cancellation token for async operations.</param>
    /// <returns>
    /// <see langword="true"/> if the exception was an <see cref="OperationCanceledException"/> and was handled;
    /// otherwise, <see langword="false"/> to allow other handlers to process the exception.
    /// </returns>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not OperationCanceledException) return false;

        var timeoutFeature = httpContext.Features.Get<IHttpRequestTimeoutFeature>();

        if (timeoutFeature?.RequestTimeoutToken.IsCancellationRequested is true)
        {
            await ExceptionResponseWriter.WriteResponseAsync(
                httpContext: httpContext,
                httpStatusCode: HttpStatusCode.GatewayTimeout,
                message: "The request timed out.",
                cancellationToken: cancellationToken);
        }

        // client disconnected — no response needed
        return true;
    }
}
