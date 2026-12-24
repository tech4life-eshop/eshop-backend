namespace BuildingBlocks.Messaging.Wolverine;

public static partial class Extensions
{
    public static void AddMessageBroker<TBuilder>(this TBuilder builder, Action<WolverineOptions> configure)
        where TBuilder : IHostApplicationBuilder
    {
        builder.UseWolverine(opts =>
        {
            configure.Invoke(opts);

            opts.UseRabbitMqUsingNamedConnection("messaging").AutoProvision();
        });
    }

    public static void PublishIntegrationEvent<TEvent>(this WolverineOptions opts) =>
        opts.PublishMessage<TEvent>().ToRabbitExchange(ExchangeName<TEvent>());

    private static string ExchangeName<TEvent>() => KebabRegex().Replace(typeof(TEvent).Name, "-$1").ToLowerInvariant();

    [GeneratedRegex("(?<!^)([A-Z])")]
    private static partial Regex KebabRegex();
}