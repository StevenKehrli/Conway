namespace Conway.UnitTests.Repositories;

public partial class SqliteBoardRepositoryTests
{
    [Fact]
    public async Task SqliteBoardRepository_GetAsync_ReturnsNull_WhenBoardNotFound()
    {
        var retrieved = await fixture.BoardRepository.GetAsync(-1);

        Assert.Null(retrieved);
    }
}
