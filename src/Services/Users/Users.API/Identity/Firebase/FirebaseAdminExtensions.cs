namespace Users.API.Identity.Firebase;

public static class FirebaseAdminExtensions
{
    public static IHostApplicationBuilder AddFirebaseAdmin(this IHostApplicationBuilder builder)
    {
        var path = builder.Configuration["Firebase:GOOGLE_APPLICATION_CREDENTIALS"]!;

        var credential = CredentialFactory.FromFile<ServiceAccountCredential>(path).ToGoogleCredential();

        builder.Services.AddSingleton(_ => FirebaseApp.Create(new AppOptions { Credential = credential }, "users-api"));

        builder.Services.AddSingleton(sp => FirebaseAuth.GetAuth(sp.GetRequiredService<FirebaseApp>()));

        builder.Services.AddSingleton<IIdentityClaimsWriter, FirebaseClaimsWriter>();

        return builder;
    }
}