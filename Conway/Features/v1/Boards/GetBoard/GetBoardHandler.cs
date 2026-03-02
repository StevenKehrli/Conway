using Conway.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Conway.Features.v1.Boards;

/// <summary>
/// Endpoint for getting a board, optionally advanced by a number of steps.
/// </summary>
public static partial class GetBoard
{
    /// <summary>
    /// Handles the HTTP request to get a board, optionally advanced by a number of steps.
    /// </summary>
    /// <param name="id">The ID of the board.</param>
    /// <param name="steps">The number of steps to advance, or null to return the board as-is.</param>
    /// <param name="repository">The board repository.</param>
    /// <param name="cancellationToken">Cancellation token for async operations.</param>
    /// <returns>HTTP 200 OK with the board in the response body, or 404 if not found.</returns>
    public static async Task<IResult> HandleAsync(
        [FromRoute] int id,
        [FromQuery] int? steps,
        [FromServices] IBoardRepository repository,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
