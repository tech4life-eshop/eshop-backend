namespace AppHost.Extensions;

internal static class PostgresResourceBuilderExtensions
{
    public static IResourceBuilder<AzurePostgresFlexibleServerResource> AddPostgres(
        this IDistributedApplicationBuilder builder)
    {
        var postgres = builder
            .AddAzurePostgresFlexibleServer("postgres")
            .RunAsContainer(resourceBuilder =>
            {
                resourceBuilder.WithDataVolume();
                resourceBuilder.WithLifetime(ContainerLifetime.Persistent);
                resourceBuilder.WithPgAdmin();
                resourceBuilder.WithPgWeb();
            });

        return postgres;
    }

    public static DatabaseResources WithDatabases(this IResourceBuilder<AzurePostgresFlexibleServerResource> builder)
    {
        var usersDb = builder.AddDatabase("usersdb");
        return new DatabaseResources(usersDb);
    }

    public record DatabaseResources(IResourceBuilder<AzurePostgresFlexibleServerDatabaseResource> UsersDb);
}