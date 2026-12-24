using Microsoft.IdentityModel.JsonWebTokens;

namespace BuildingBlocks.Auth;

public static class AppRoles
{
    public const string Customer = "customer";

    public const string Store = "store";

    public const string Driver = "driver";

    public static readonly IReadOnlySet<string> All = new HashSet<string> { Customer, Store, Driver };
}

public static class Policies
{
    public const string Authenticated = "authenticated";
}

public static class EShopClaims
{
    #region Standard OIDC

    public const string Subject = JwtRegisteredClaimNames.Sub;

    public const string PhoneNumber = JwtRegisteredClaimNames.PhoneNumber;

    #endregion

    #region Custom

    public const string AppUserId = "app_user_id";

    public const string Roles = "roles";

    #endregion
}