using Conway.Repositories;
using Conway.Services;
using LinqToDB;
using LinqToDB.Data;

namespace Conway.UnitTests;

/// <summary>
/// Unit test fixture providing common test infrastructure for repository tests.
/// </summary>
/// <remarks>
/// Uses a named shared-memory SQLite database so that the multiple connections
/// opened by <see cref="SqliteBoardRepository"/> all target the same in-memory store.
/// A keep-alive connection is held open for the lifetime of the fixture to prevent
/// the in-memory database from being destroyed between calls.
/// </remarks>
public class UnitTestFixture : IAsyncLifetime
{
    private readonly DataConnection _connection;

    /// <summary>
    /// Gets the board repository backed by an in-memory SQLite database.
    /// </summary>
    public IBoardRepository BoardRepository { get; }

    public UnitTestFixture()
    {
        var databaseName = $"test_{Guid.NewGuid():N}";
        var connectionString = $"Data Source={databaseName};Mode=Memory;Cache=Shared";
        var dataOptions = new DataOptions().UseConnectionString(ProviderName.SQLiteMS, connectionString);

        _connection = new DataConnection(dataOptions);
        BoardRepository = new SqliteBoardRepository(connectionString);
    }

    /// <summary>
    /// Creates and persists a board with the given dimensions and optional live cells.
    /// </summary>
    internal async Task<BoardEntity> SaveBoardAsync(
        int width,
        int height,
        Cell[]? liveCells = null)
    {
        var generation = BoolArrayGeneration.Create(
            width: width,
            height: height,
            liveCells: liveCells);

        return await BoardRepository.CreateAsync(
            new BoardEntity
            {
                Id = 0,
                Width = width,
                Height = height,
                Pattern = RleCodec.Encode(generation),
            },
            CancellationToken.None);
    }

    /// <inheritdoc/>
    public Task InitializeAsync()
    {
        _connection.CreateTable<BoardEntity>();

        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
    }
}
