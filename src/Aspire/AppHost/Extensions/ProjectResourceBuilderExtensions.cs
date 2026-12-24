namespace AppHost.Extensions;

internal static class DotnetProjectResourceBuilderExtensions
{
    public static DotnetProjectResources AddProjects<TBuilder>(this TBuilder builder,
        PostgresResourceBuilderExtensions.DatabaseResources databases,
        IResourceBuilder<RabbitMQServerResource> rabbitmq) where TBuilder : IDistributedApplicationBuilder
    {
        var users = builder
            .AddDotnetProject("users-api", "../../Services/Users/Users.API/Users.API.csproj")
            .WithConnections([databases.UsersDb, rabbitmq])
            .WithHttpHealthCheck("/health");

        return new DotnetProjectResources(users);
    }

    private static IResourceBuilder<DotnetProjectResource> WithConnections<TBuilder>(this TBuilder builder,
        List<IResourceBuilder<IResourceWithConnectionString>> sources)
        where TBuilder : IResourceBuilder<DotnetProjectResource>
    {
        foreach (var source in sources)
        {
            builder.WithReference(source);
            builder.WaitFor(source);
        }

        return builder;
    }
}

public record DotnetProjectResources(IResourceBuilder<DotnetProjectResource> Users)
{
    public IEnumerable<IResourceBuilder<DotnetProjectResource>> All => [Users];
}