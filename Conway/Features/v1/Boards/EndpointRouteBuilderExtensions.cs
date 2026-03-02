namespace Conway.Features.v1.Boards;

/// <summary>
/// Extension methods for IEndpointRouteBuilder to register board-related endpoints.
/// </summary>
public static class EndpointRouteBuilderExtensions
{
    /// <summary>
    /// Maps all board-related endpoints to the specified route builder.
    /// </summary>
    /// <param name="erb">The endpoint route builder to register endpoints with.</param>
    public static void MapBoards(this IEndpointRouteBuilder erb)
    {
        CreateBoard.Map(erb);
        GetBoard.Map(erb);
        GetBoardFinal.Map(erb);
    }
}
