namespace Users.API.Identity.Firebase;

public sealed class FirebaseClaimsWriter(FirebaseAuth auth) : IIdentityClaimsWriter
{
    public Task SetAppClaimsAsync(string externalId, Guid userId, IReadOnlyList<string> roles,
        CancellationToken cancellationToken)
    {
        var claims = new Dictionary<string, object>
        {
            [EShopClaims.AppUserId] = userId.ToString(),

            [EShopClaims.Roles] = roles
        };

        return auth.SetCustomUserClaimsAsync(externalId, claims, cancellationToken);
    }
}