using Conway.Repositories;
using Conway.Services;
using Microsoft.AspNetCore.Mvc;

namespace Conway.Features.v1.Boards;

/// <summary>
/// Endpoint for getting a board advanced to its final state.
/// </summary>
public static partial class GetBoardFinal
{
    /// <summary>
    /// Handles the HTTP request to get a board advanced to its final state.
    /// </summary>
    /// <param name="id">The ID of the board.</param>
    /// <param name="repository">The board repository.</param>
    /// <param name="cancellationToken">Cancellation token for async operations.</param>
    /// <returns>HTTP 200 OK with the board in the response body, or 404 if not found.</returns>
    public static async Task<IResult> HandleAsync(
        [FromRoute] int id,
        [FromServices] IBoardRepository repository,
        CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsync(id, cancellationToken);

        if (entity is null)
        {
            return Results.NotFound();
        }

        var generation = RleCodec.Decode(
            width: entity.Width,
            height: entity.Height,
            pattern: entity.Pattern);

        var result = GenerationStepper.Run(
            generation: generation,
            maxSteps: BoardConstants.MaxSteps);

        var response = new BoardResponse
        {
            Id = entity.Id,
            Width = entity.Width,
            Height = entity.Height,
            Pattern = RleCodec.Encode(result.FinalGeneration),
            Name = entity.Name,
            Origin = entity.Origin,
            Comments = entity.Comments,
            StepCount = result.StepCount,
            Outcome = result.Outcome,
        };

        return Results.Ok(response);
    }
}
