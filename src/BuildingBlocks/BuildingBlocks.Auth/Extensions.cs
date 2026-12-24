namespace BuildingBlocks.Auth;

public static class Extensions
{
    public static void AddAuthentication(this IHostApplicationBuilder builder)
    {
        var authority = builder.Configuration["Auth:Authority"];
        var audience = builder.Configuration["Auth:Audience"];

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = authority,
                    ValidAudience = audience
                };
            });

        var authorizationBuilder = builder.Services.AddAuthorizationBuilder();

        authorizationBuilder.AddPolicy(Policies.Authenticated, p => p.RequireAuthenticatedUser());

        builder.Services.AddHttpContextAccessor();

        builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();
    }
}