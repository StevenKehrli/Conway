using Conway.Features.v1.Boards;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Conway.UnitTests.Features.v1.Boards;

public partial class GetBoardTests
{
    [Fact]
    public async Task GetBoard_HandleAsync_NegativeSteps_ThrowsArgumentOutOfRangeException()
    {
        var entity = await fixture.SaveBoardAsync(
            width: 3,
            height: 3);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            GetBoard.HandleAsync(
                id: entity.Id,
                steps: -1,
                repository: fixture.BoardRepository,
                cancellationToken: CancellationToken.None));
    }

    [Fact]
    public async Task GetBoard_HandleAsync_ReturnsNotFound()
    {
        var result = await GetBoard.HandleAsync(
            id: int.MaxValue,
            steps: null,
            repository: fixture.BoardRepository,
            cancellationToken: CancellationToken.None);

        var problem = Assert.IsType<ProblemHttpResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, problem.StatusCode);
    }
}
