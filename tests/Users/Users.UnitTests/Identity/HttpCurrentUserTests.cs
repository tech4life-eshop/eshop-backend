using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Users.UnitTests.Identity;

public class HttpCurrentUserTests
{
    private static HttpCurrentUser CurrentUser(params Claim[] claims)
    {
        var identity = claims.Length == 0 ? new ClaimsIdentity() : new ClaimsIdentity(claims, "Bearer");

        var context = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };

        return new HttpCurrentUser(new HttpContextAccessor { HttpContext = context });
    }

    [Test]
    public async Task SignedInBeforeRegistering_HasIdentityButNoUserId()
    {
        var user = CurrentUser(new Claim(EShopClaims.Subject, "fb-id"), new Claim(EShopClaims.PhoneNumber, "+14"));

        await Assert.That(user.IsAuthenticated).IsTrue();
        await Assert.That(user.ExternalId).IsEqualTo("fb-id");
        await Assert.That(user.PhoneNumber).IsEqualTo("+14");
        await Assert.That(user.UserId).IsNull();
        await Assert.That(user.Roles).IsEmpty();
    }

    [Test]
    public async Task Registered_ReadsUserIdAndRoles()
    {
        var userId = Guid.NewGuid();
        var user = CurrentUser(
            new Claim(EShopClaims.Subject, "fb-id"),
            new Claim(EShopClaims.AppUserId, userId.ToString()),
            new Claim(EShopClaims.Roles, AppRoles.Customer),
            new Claim(EShopClaims.Roles, AppRoles.Store));

        await Assert.That(user.UserId).IsEqualTo(userId);
        await Assert.That(user.Roles).IsEquivalentTo([AppRoles.Customer, AppRoles.Store]);
    }

    [Test]
    public async Task UserId_WhenNotAGuid_IsNull()
    {
        var user = CurrentUser(new Claim(EShopClaims.Subject, "fb-id"), new Claim(EShopClaims.AppUserId, "not-a-guid"));

        await Assert.That(user.UserId).IsNull();
    }

    [Test]
    public async Task Anonymous_IsNotAuthenticated()
    {
        var user = CurrentUser();

        await Assert.That(user.IsAuthenticated).IsFalse();
        await Assert.That(user.UserId).IsNull();
        await Assert.That(user.Roles).IsEmpty();
    }
}