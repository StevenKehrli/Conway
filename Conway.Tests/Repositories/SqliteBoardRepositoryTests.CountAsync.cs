using Conway.Repositories;

namespace Conway.UnitTests.Repositories;

public partial class SqliteBoardRepositoryTests
{
    [Fact]
    public async Task SqliteBoardRepository_CountAsync_IncrementsByOne_WhenBoardCreated()
    {
        var before = await fixture.BoardRepository.CountAsync();

        await fixture.BoardRepository.CreateAsync(
            new BoardEntity
            {
                Id = 0,
                Width = 2,
                Height = 2,
                Pattern = "2o$2o!",
            });

        var after = await fixture.BoardRepository.CountAsync();

        Assert.Equal(before + 1, after);
    }
}
