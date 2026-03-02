using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;

namespace Conway.Features.v1.Boards;

/// <summary>
/// Endpoint for creating a new board.
/// </summary>
public static partial class CreateBoard
{
    /// <summary>
    /// Maps the endpoint to the specified route builder.
    /// </summary>
    /// <param name="erb">The endpoint route builder to register the endpoint with.</param>
    public static void Map(IEndpointRouteBuilder erb)
    {
        erb.MapPost(
                "/v1/boards",
                HandleAsync)
            .Accepts<CreateBoardRequest>(MediaTypeNames.Application.Json)
            .Produces<BoardResponse>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError)
            .WithName(nameof(CreateBoard))
            .WithDescription("Creates a new board")
            .WithTags(Tags.Boards);
    }
}
