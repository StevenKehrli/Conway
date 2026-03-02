using LinqToDB;
using LinqToDB.Data;

namespace Conway.Repositories;

/// <summary>
/// Extension methods for registering repository services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IBoardRepository"/> using a SQLite database.
    /// Creates the Boards table if it does not already exist.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddSqliteBoardRepository(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // read the connection string from configuration — throws if not configured
        var connectionString = configuration.GetConnectionString("Conway")
            ?? throw new InvalidOperationException("Connection string 'Conway' is not configured.");

        // create the Boards table if it does not already exist
        var dataOptions = new DataOptions()
            .UseConnectionString(ProviderName.SQLiteMS, connectionString);

        using (var db = new DataConnection(dataOptions))
        {
            db.CreateTable<BoardEntity>(tableOptions: TableOptions.CreateIfNotExists);
        }

        // register the repository as a singleton
        var repository = new SqliteBoardRepository(connectionString);

        services.AddSingleton<IBoardRepository>(repository);

        return services;
    }
}
