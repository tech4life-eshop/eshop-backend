using BuildingBlocks.Auth;
using ServiceDefaults;

namespace Mobile.Gateway.Extensions;

public static class Extensions
{
    public static TBuilder AddServices<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.AddServiceDefaults();

        builder.AddAuthentication();

        builder.AddGatewayRateLimiting();

        builder.Services.AddReverseProxy()
            .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
            .AddServiceDiscoveryDestinationResolver();

        return builder;
    }

    public static WebApplication MapServices(this WebApplication app)
    {
        app.UseAuthentication();

        app.UseAuthorization();

        app.UseRateLimiter();

        app.MapReverseProxy();

        app.MapDefaultEndpoints();

        return app;
    }
}