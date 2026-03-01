// creates a WebApplicationBuilder, which wires up configuration, logging, and the DI container
var builder = WebApplication.CreateBuilder(args);

// finalizes the builder and produces a runnable WebApplication instance
var app = builder.Build();

// starts the web server and blocks until the application shuts down
app.Run();
