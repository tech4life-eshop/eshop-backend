namespace BuildingBlocks.Auth;

public interface ICurrentUser
{
    /// <summary>
    /// True if the person has signed in with a valid token; false if the request is anonymous.
    /// </summary>
    bool IsAuthenticated { get; }

    /// <summary>
    /// The external ID of the signed-in identity.
    /// </summary>
    string ExternalId { get; }

    /// <summary>
    /// The phone number of the signed-in identity.
    /// </summary>
    string PhoneNumber { get; }

    /// <summary>
    /// The ID of the eShop user, if the signed-in identity has registered with the Users service; otherwise null.
    /// </summary>
    Guid? UserId { get; }

    /// <summary>
    /// The roles of the signed-in identity.
    /// </summary>
    IReadOnlyList<string> Roles { get; }
}

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal Principal => accessor.HttpContext!.User;

    public bool IsAuthenticated => Principal.Identity?.IsAuthenticated == true;

    public string ExternalId => Principal.FindFirstValue(EShopClaims.Subject)!;

    public string PhoneNumber => Principal.FindFirstValue(EShopClaims.PhoneNumber)!;

    public Guid? UserId => Guid.TryParse(Principal.FindFirstValue(EShopClaims.AppUserId), out var id) ? id : null;

    public IReadOnlyList<string> Roles => [.. Principal.FindAll(EShopClaims.Roles).Select(c => c.Value)];
}