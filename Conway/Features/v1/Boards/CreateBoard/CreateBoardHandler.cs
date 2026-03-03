using Conway.Repositories;
using Conway.Services;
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
        // validate dimensions
        if (request.Width < BoardConstants.MinDimension || request.Width > BoardConstants.MaxDimension)
        {
            throw new ArgumentOutOfRangeException(
                paramName: nameof(request.Width),
                message: $"'Width' must be between {BoardConstants.MinDimension} and {BoardConstants.MaxDimension}.");
        }

        if (request.Height < BoardConstants.MinDimension || request.Height > BoardConstants.MaxDimension)
        {
            throw new ArgumentOutOfRangeException(
                paramName: nameof(request.Height),
                message: $"'Height' must be between {BoardConstants.MinDimension} and {BoardConstants.MaxDimension}.");
        }

        // validate the pattern by decoding it — throws FormatException if invalid
        RleCodec.Decode<BoolArrayGeneration>(
            width: request.Width,
            height: request.Height,
            pattern: request.Pattern);

        var requestEntity = new BoardEntity
        {
            Id = 0,
            Width = request.Width,
            Height = request.Height,
            Pattern = request.Pattern,
            Name = request.Name,
            Origin = request.Origin,
            Comments = request.Comments,
        };

        var responseEntity = await repository.CreateAsync(requestEntity, cancellationToken);

        var response = new BoardResponse
        {
            Id = responseEntity.Id,
            Width = responseEntity.Width,
            Height = responseEntity.Height,
            Pattern = responseEntity.Pattern,
            Name = responseEntity.Name,
            Origin = responseEntity.Origin,
            Comments = responseEntity.Comments,
            StepCount = null,
            Period = null,
            Outcome = null,
        };

        return Results.Created($"/v1/boards/{responseEntity.Id}", response);
    }
}
