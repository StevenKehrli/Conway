using Conway.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Conway.Features.v1.Boards;

/// <summary>
/// Endpoint for creating a new board.
/// </summary>
public static partial class CreateBoard
{
    /// <summary>
    /// Handles the HTTP request to create a new board.
    /// </summary>
    /// <param name="repository">The board repository for persisting the board.</param>
    /// <param name="request">The create board request.</param>
    /// <param name="cancellationToken">Cancellation token for async operations.</param>
    /// <returns>HTTP 201 Created with the board in the response body and Location header set.</returns>
    public static async Task<IResult> HandleAsync(
        [FromServices] IBoardRepository repository,
        [FromBody] CreateBoardRequest request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
