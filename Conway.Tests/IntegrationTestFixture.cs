using System.Net.Http.Json;
using Conway.Features.v1.Boards;
using Conway.Services;
using LinqToDB;
using LinqToDB.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Conway.IntegrationTests;

/// <summary>
/// Integration test fixture that hosts the full Conway application in-process using
/// <see cref="WebApplicationFactory{TEntryPoint}"/> backed by an in-memory SQLite database.
/// </summary>
/// <remarks>
/// Uses a named shared-memory SQLite database so that the multiple connections opened by
/// the application all target the same in-memory store. A keep-alive connection is held
/// open for the lifetime of the fixture to prevent the in-memory database from being
/// destroyed between requests.
/// </remarks>
public class IntegrationTestFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _connectionString;
    private readonly DataConnection _connection;

    public IntegrationTestFixture()
    {
        var databaseName = $"integration_{Guid.NewGuid():N}";
        _connectionString = $"Data Source={databaseName};Mode=Memory;Cache=Shared";
        var dataOptions = new DataOptions().UseConnectionString(ProviderName.SQLiteMS, _connectionString);

        _connection = new DataConnection(dataOptions);
    }

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration(config =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Conway"] = _connectionString,
                ["Policies:Simulation:PermitLimit"] = "2",
                ["Policies:Simulation:QueueLimit"] = "2",
            });
        });
    }

    /// <summary>
    /// Creates and persists a board with the given dimensions and optional live cells.
    /// </summary>
    internal async Task<BoardResponse> SaveBoardAsync(
        int width,
        int height,
        Cell[]? liveCells = null)
    {
        var generation = BoolArrayGeneration.Create(
            width: width,
            height: height,
            liveCells: liveCells);

        var client = CreateClient();
        var request = new CreateBoardRequest(
            Width: width,
            Height: height,
            Pattern: RleCodec.Encode(generation));

        var response = await client.PostAsJsonAsync("/v1/boards", request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<BoardResponse>()
            ?? throw new InvalidOperationException("Failed to deserialize board response.");
    }

    /// <inheritdoc/>
    public Task InitializeAsync() => Task.CompletedTask;

    /// <inheritdoc/>
    public new async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
        Dispose();
    }
}
