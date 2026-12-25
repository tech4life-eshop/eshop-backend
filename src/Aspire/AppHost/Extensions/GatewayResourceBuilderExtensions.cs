namespace AppHost.Extensions;

internal static class GatewayResourceBuilderExtensions
{
    public static IResourceBuilder<DotnetProjectResource> AddGateway<TBuilder>(this TBuilder builder)
        where TBuilder : IDistributedApplicationBuilder
    {
        var gateway = builder.AddDotnetProject("api-gateway-mobile",
            "../../ApiGateways/Mobile/Mobile.Gateway/Mobile.Gateway.csproj");

        return gateway;
    }
}