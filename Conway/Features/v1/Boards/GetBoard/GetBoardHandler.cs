using Conway.Repositories;
using Conway.Services;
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
        var entity = await repository.GetAsync(id, cancellationToken);

        if (entity is null)
        {
            return Results.Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Board {id} was not found.");
        }

        // if no steps requested (or zero), return the board as stored
        if (steps is null or 0)
        {
            var response = new BoardResponse
            {
                Id = entity.Id,
                Width = entity.Width,
                Height = entity.Height,
                Pattern = entity.Pattern,
                Name = entity.Name,
                Origin = entity.Origin,
                Comments = entity.Comments,
                StepCount = null,
                Period = null,
                Outcome = null,
            };

            return Results.Ok(response);
        }

        // negative steps are not allowed
        ArgumentOutOfRangeException.ThrowIfNegative(steps.Value, nameof(steps));

        // cap the requested steps at the maximum
        var maxSteps = Math.Min(steps.Value, BoardConstants.MaxSteps);

        var generation = RleCodec.Decode<BitboardGeneration>(
            width: entity.Width,
            height: entity.Height,
            pattern: entity.Pattern);

        var result = Simulator.Run(
            generation: generation,
            maxSteps: maxSteps,
            cancellationToken: cancellationToken);

        var outcome = result.ToBoardOutcome();

        var steppedResponse = new BoardResponse
        {
            Id = entity.Id,
            Width = entity.Width,
            Height = entity.Height,
            Pattern = RleCodec.Encode(result.FinalGeneration),
            Name = entity.Name,
            Origin = entity.Origin,
            Comments = entity.Comments,
            StepCount = result.FinalStepCount,
            Period = result.Period,
            Outcome = outcome,
        };

        return Results.Ok(steppedResponse);
    }
}
