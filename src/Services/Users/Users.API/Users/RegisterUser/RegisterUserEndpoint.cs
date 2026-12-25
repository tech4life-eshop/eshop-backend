namespace Users.API.Users.RegisterUser;

public record RegisterUserRequest(AccountType AccountType, string FirstName, string LastName);

public static class RegisterUserEndpoint
{
    public static RouteGroupBuilder MapRegisterUser(this RouteGroupBuilder group)
    {
        group.MapPost("/me/register", HandleAsync)
            .RequireAuthorization(Policies.Authenticated)
            .WithName("RegisterUser")
            .WithSummary("Register the signed-in identity as an eShop user");

        return group;
    }

    private static async Task<Results<Created<UserDto>, Ok<UserDto>>> HandleAsync(RegisterUserRequest request,
        ICurrentUser currentUser, IMessageBus bus, CancellationToken ct)
    {
        var command = new RegisterUserCommand(
            currentUser.ExternalId,
            currentUser.PhoneNumber,
            request.FirstName,
            request.LastName,
            request.AccountType
        );

        var result = await bus.InvokeAsync<RegisterUserResult>(command, ct);

        var user = result.User.ToDto();

        return result.Created ? TypedResults.Created("/api/users/me", user) : TypedResults.Ok(user);
    }
}