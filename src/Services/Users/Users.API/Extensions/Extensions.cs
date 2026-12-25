using System.Text.Json.Serialization;

namespace Users.API.Extensions;

public static class Extensions
{
    public static void AddApiServices<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.AddServiceDefaults();

        builder.WithOpenApi();

        builder.AddAuthentication();

        builder.Services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        builder.AddFirebaseAdmin();

        builder.AddMessageBroker(configure: options =>
        {
            options.PublishIntegrationEvent<UserRegisteredIntegrationEvent>();
        });

        builder.AddDocumentDatabase("usersdb").WithMessageBroker();

        builder.Services.AddExceptionHandler<CustomExceptionHandler>();
    }

    public static void UseApiServices(this WebApplication app)
    {
        app.UseOpenApi();

        app.UseExceptionHandler(options => { });

        app.UseAuthentication();

        app.UseAuthorization();

        app.MapDefaultEndpoints();

        app.MapUsersEndpoints();
    }
}