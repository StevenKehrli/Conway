using Conway.Repositories;

namespace Conway.UnitTests.Repositories;

public partial class SqliteBoardRepositoryTests
{
    [Fact]
    public async Task SqliteBoardRepository_CreateAsync_AllFields_RoundTrips()
    {
        var created = await fixture.BoardRepository.CreateAsync(
            new BoardEntity
            {
                Id = 0,
                Width = 3,
                Height = 3,
                Pattern = "bob$2bo$3o!",
                Name = "Glider",
                Origin = "Richard K. Guy",
                Comments = "The most common spaceship.",
            });

        var retrieved = await fixture.BoardRepository.GetAsync(created.Id);

        Assert.NotNull(retrieved);
        Assert.Equal(3, retrieved.Width);
        Assert.Equal(3, retrieved.Height);
        Assert.Equal("bob$2bo$3o!", retrieved.Pattern);
        Assert.Equal("Glider", retrieved.Name);
        Assert.Equal("Richard K. Guy", retrieved.Origin);
        Assert.Equal("The most common spaceship.", retrieved.Comments);
    }

    [Fact]
    public async Task SqliteBoardRepository_CreateAsync_AssignsIncrementingIds()
    {
        var first = await fixture.BoardRepository.CreateAsync(
            new BoardEntity
            {
                Id = 0,
                Width = 2,
                Height = 2,
                Pattern = "2o$2o!",
            });

        var second = await fixture.BoardRepository.CreateAsync(
            new BoardEntity
            {
                Id = 0,
                Width = 2,
                Height = 2,
                Pattern = "2o$2o!",
            });

        Assert.True(second.Id > first.Id);
    }

    [Fact]
    public async Task SqliteBoardRepository_CreateAsync_NullPattern_RoundTrips()
    {
        var created = await fixture.BoardRepository.CreateAsync(
            new BoardEntity
            {
                Id = 0,
                Width = 3,
                Height = 3,
                Pattern = null,
            });

        var retrieved = await fixture.BoardRepository.GetAsync(created.Id);

        Assert.NotNull(retrieved);
        Assert.Equal(3, retrieved.Width);
        Assert.Equal(3, retrieved.Height);
        Assert.Null(retrieved.Pattern);
    }

    [Fact]
    public async Task SqliteBoardRepository_CreateAsync_OptionalFieldsDefaultToNull_RoundTrips()
    {
        var created = await fixture.BoardRepository.CreateAsync(
            new BoardEntity
            {
                Id = 0,
                Width = 3,
                Height = 3,
                Pattern = "bob$2bo$3o!",
            });

        var retrieved = await fixture.BoardRepository.GetAsync(created.Id);

        Assert.NotNull(retrieved);
        Assert.Null(retrieved.Name);
        Assert.Null(retrieved.Origin);
        Assert.Null(retrieved.Comments);
    }
}
