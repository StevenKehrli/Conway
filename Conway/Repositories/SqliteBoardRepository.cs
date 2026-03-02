using LinqToDB;
using LinqToDB.Async;
using LinqToDB.Data;

namespace Conway.Repositories;

/// <summary>
/// SQLite implementation of <see cref="IBoardRepository"/>.
/// </summary>
internal class SqliteBoardRepository(
    string connectionString)
    : IBoardRepository
{
    private readonly DataOptions _dataOptions = new DataOptions()
        .UseConnectionString(ProviderName.SQLiteMS, connectionString);

    /// <inheritdoc/>
    public async Task<BoardEntity> CreateAsync(
        BoardEntity entity,
        CancellationToken cancellationToken = default)
    {
        using var db = new DataConnection(_dataOptions);

        var id = await db.InsertWithInt32IdentityAsync(
            obj:   entity,
            token: cancellationToken);

        return entity with { Id = id };
    }

    /// <inheritdoc/>
    public async Task<BoardEntity?> GetAsync(
        int               id,
        CancellationToken cancellationToken = default)
    {
        using var db = new DataConnection(_dataOptions);

        return await db
            .GetTable<BoardEntity>()
            .Where(b => b.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> CountAsync(
        CancellationToken cancellationToken = default)
    {
        using var db = new DataConnection(_dataOptions);

        return await db
            .GetTable<BoardEntity>()
            .CountAsync(cancellationToken);
    }
}
