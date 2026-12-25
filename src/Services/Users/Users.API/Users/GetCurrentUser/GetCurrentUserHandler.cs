namespace Users.API.Users.GetCurrentUser;

public record GetCurrentUserQuery(string ExternalId) : IQuery<GetCurrentUserResult>;

public record GetCurrentUserResult(AppUser User);

public class GetCurrentUserQueryHandler(IQuerySession session)
    : IQueryHandler<GetCurrentUserQuery, GetCurrentUserResult>
{
    public async Task<GetCurrentUserResult> Handle(GetCurrentUserQuery query, CancellationToken ct)
    {
        var user = await session.Query<AppUser>().FirstOrDefaultAsync(u => u.ExternalId == query.ExternalId, ct);

        return user is null
            ? throw new NotFoundException("You haven't registered yet.")
            : new GetCurrentUserResult(user);
    }
}