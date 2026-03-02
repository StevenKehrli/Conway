using Conway.Features.v1.Boards;
using Conway.Repositories;

// creates a WebApplicationBuilder, which wires up configuration, logging, and the DI container
var builder = WebApplication.CreateBuilder(args);

// register the SQLite board repository and create the Boards table if it does not exist
builder.Services.AddSqliteBoardRepository(builder.Configuration);

// finalizes the builder and produces a runnable WebApplication instance
var app = builder.Build();

// map all board-related endpoints
app.MapBoards();

// starts the web server and blocks until the application shuts down
app.Run();
