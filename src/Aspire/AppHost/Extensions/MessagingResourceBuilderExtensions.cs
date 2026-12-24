namespace AppHost.Extensions;

internal static class MessagingResourceBuilderExtensions
{
    public static IResourceBuilder<RabbitMQServerResource> AddRabbitMq(this IDistributedApplicationBuilder builder)
    {
        var rabbitmq = builder.AddRabbitMQ("messaging")
            .WithManagementPlugin()
            .WithDataVolume(isReadOnly: false);

        return rabbitmq;
    }
}