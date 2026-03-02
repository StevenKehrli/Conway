using Microsoft.OpenApi;

namespace Conway.Swagger;

/// <summary>
/// Provides extension methods for configuring Swagger/OpenAPI.
/// </summary>
public static class SwaggerExtensions
{
    /// <summary>
    /// Adds Swagger generator and explorer services to the <see cref="IServiceCollection"/>.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the Swagger services to.</param>
    /// <returns>The <see cref="IServiceCollection"/> for method chaining.</returns>
    public static IServiceCollection AddSwaggerToServices(
        this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Conway's Game of Life",
                Version = "v1",
                Description = "API for uploading and simulating Conway's Game of Life boards.",
            });

            options.OrderActionsBy(apiDescription =>
            {
                var order = apiDescription.HttpMethod switch
                {
                    "GET" => 0,
                    "POST" => 1,
                    "PUT" => 2,
                    "PATCH" => 3,
                    "DELETE" => 4,
                    _ => 5,
                };

                return $"{apiDescription.RelativePath} {order}";
            });
        });

        return services;
    }

    /// <summary>
    /// Configures a <see cref="WebApplication"/> to use Swagger UI and JSON endpoints.
    /// </summary>
    /// <param name="app">The <see cref="WebApplication"/> to configure with Swagger.</param>
    /// <returns>The <see cref="WebApplication"/> for method chaining.</returns>
    public static WebApplication AddSwaggerToWebApplication(
        this WebApplication app)
    {
        app.UseSwagger();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Conway's Game of Life v1");
            options.ConfigObject.AdditionalItems.Add("tagsSorter", "alpha");
        });

        return app;
    }
}
