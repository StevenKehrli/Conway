using Conway.Policies;
using Microsoft.AspNetCore.Mvc;

namespace Conway.Features.v1.Boards;

/// <summary>
/// Endpoint for getting a board advanced to its final state.
/// </summary>
public static partial class GetBoardFinal
{
    /// <summary>
    /// Maps the endpoint to the specified route builder.
    /// </summary>
    /// <param name="erb">The endpoint route builder to register the endpoint with.</param>
    public static void Map(IEndpointRouteBuilder erb)
    {
        erb.MapGet(
                "/v1/boards/{id}/final",
                HandleAsync)
            .Produces<BoardResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)
            .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError)
            .Produces<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)
            .Produces<ProblemDetails>(StatusCodes.Status504GatewayTimeout)
            .WithName(nameof(GetBoardFinal))
            .WithDescription("Gets a board advanced to its final state")
            .RequireRateLimiting(PolicyNames.Simulation)
            .WithRequestTimeout(PolicyNames.Simulation)
            .WithTags(Tags.Boards);
    }
}
