using Conway.Features.v1.Boards;
using Conway.Services;
using Microsoft.AspNetCore.Http;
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

        var problem = Assert.IsType<ProblemHttpResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, problem.StatusCode);
    }

    [Fact]
    public async Task GetBoardFinal_HandleAsync_NonConverging_ReturnsUnprocessableEntity()
    {
        // Random seed 2 produces a 1024x1024 board at ~50% density that does not
        // converge within MaxSteps (10,000) steps. Verified empirically.
        const int width = 1024;
        const int height = 1024;
        const int seed = 2;

        var rng = new Random(seed);
        var liveCells = Enumerable
            .Range(0, width * height)
            .Where(_ => rng.NextDouble() < 0.5)
            .Select(i => new Cell { X = i % width, Y = i / width })
            .ToArray();

        var entity = await fixture.SaveBoardAsync(
            width: width,
            height: height,
            liveCells: liveCells);

        var result = await GetBoardFinal.HandleAsync(
            id: entity.Id,
            repository: fixture.BoardRepository,
            cancellationToken: CancellationToken.None);

        var problem = Assert.IsType<ProblemHttpResult>(result);
        Assert.Equal(StatusCodes.Status422UnprocessableEntity, problem.StatusCode);
    }
}
