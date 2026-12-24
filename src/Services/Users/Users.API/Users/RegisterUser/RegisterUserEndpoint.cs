namespace Users.API.Users.RegisterUser;

public record RegisterUserRequest(AccountType AccountType, string FirstName, string LastName);

public record RegisterUserResponse(Guid Id);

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

    private static async Task<Results<Created<RegisterUserResponse>, Ok<RegisterUserResponse>>> HandleAsync(
        RegisterUserRequest request, ICurrentUser currentUser, IMessageBus bus, CancellationToken ct)
    {
        var command = new RegisterUserCommand(
            currentUser.ExternalId,
            currentUser.PhoneNumber,
            request.FirstName,
            request.LastName,
            request.AccountType
        );

        var result = await bus.InvokeAsync<RegisterUserResult>(command, ct);

        var response = new RegisterUserResponse(result.Id);

        return result.Created ? TypedResults.Created("/users/me", response) : TypedResults.Ok(response);
    }
}