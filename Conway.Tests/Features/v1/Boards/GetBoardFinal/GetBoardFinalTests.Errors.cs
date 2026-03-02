using Conway.Features.v1.Boards;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Conway.UnitTests.Features.v1.Boards;

public partial class GetBoardFinalTests
{
    [Fact]
    public async Task GetBoardFinal_HandleAsync_ReturnsNotFound()
    {
        var result = await GetBoardFinal.HandleAsync(
            id: int.MaxValue,
            repository: fixture.BoardRepository,
            cancellationToken: CancellationToken.None);

        Assert.IsType<NotFound>(result);
    }
}
