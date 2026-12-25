namespace Users.API.Users.GetCurrentUser;

public static class GetCurrentUserEndpoint
{
    public static RouteGroupBuilder MapGetCurrentUser(this RouteGroupBuilder group)
    {
        group.MapGet("/me", HandleAsync)
            .RequireAuthorization(Policies.Authenticated)
            .WithName("GetCurrentUser")
            .Produces<UserDto>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithSummary("Get the signed-in user's profile");

        return group;
    }

    private static async Task<Ok<UserDto>> HandleAsync(ICurrentUser currentUser, IMessageBus bus,
        CancellationToken ct)
    {
        var query = new GetCurrentUserQuery(currentUser.ExternalId);
        var result = await bus.InvokeAsync<GetCurrentUserResult>(query, ct);

        return TypedResults.Ok(result.User.ToDto());
    }
}