namespace AppHost.Extensions;

internal static class YarpResourceBuilderExtensions
{
    public static IResourceBuilder<YarpResource> WithSettings(this IResourceBuilder<YarpResource> builder,
        DotnetProjectResources services)
    {
        var settings = BuildSettings(services);

        builder.WithConfiguration(yarp =>
        {
            foreach (var (name, endpoint) in settings)
            {
                var cluster = yarp.AddCluster(endpoint);

                yarp.AddRoute($"/{name}/{{**catch-all}}", cluster)
                    .WithTransformPathRouteValues("/{**catch-all}")
                    .WithTransformForwarded(true, true, NodeFormat.IpAndPort, NodeFormat.Random,
                        ForwardedTransformActions.Append)
                    .WithTransformResponseHeader("X-Powered-By", "YARP");
            }
        });

        return builder;
    }

    private static Dictionary<string, IResourceBuilder<IResourceWithServiceDiscovery>> BuildSettings(
        DotnetProjectResources services)
    {
        var settings = new Dictionary<string, IResourceBuilder<IResourceWithServiceDiscovery>>
        {
            { services.Users.Resource.Name, services.Users },
        };

        return settings;
    }
}