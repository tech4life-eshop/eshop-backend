namespace BuildingBlocks.Common.Extensions;

public static class OpenApiExtensions
{
    public static TBuilder WithOpenApi<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddOpenApi();

        return builder;
    }

    public static WebApplication UseOpenApi(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return app;
        }

        app.MapOpenApi();

        app.MapScalarApiReference();

        return app;
    }
}