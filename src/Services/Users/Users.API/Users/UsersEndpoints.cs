using Users.API.Users.RegisterUser;

namespace Users.API.Users;

public static class UsersEndpoints
{
    public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/users")
            .WithTags("Users");

        group.MapRegisterUser();

        return app;
    }
}