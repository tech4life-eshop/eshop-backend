namespace Users.UnitTests.Models;

public class AppUserTests
{
    private static AppUser NewUser(AccountType accountType) => AppUser.Create("fb-uid", "+14", "mo", "kh", accountType);

    [Test]
    public async Task Create_CopiesTheRegistrationDetails()
    {
        var user = AppUser.Create("fb-uid", "+14", "mo", "kh", AccountType.Customer);

        await Assert.That(user.ExternalId).IsEqualTo("fb-uid");
        await Assert.That(user.PhoneNumber).IsEqualTo("+14");
        await Assert.That(user.FirstName).IsEqualTo("mo");
        await Assert.That(user.LastName).IsEqualTo("kh");
        await Assert.That(user.AccountType).IsEqualTo(AccountType.Customer);
    }

    [Test]
    public async Task Create_StampsCreatedAt_ForTheRegistrationReply()
    {
        var before = DateTimeOffset.UtcNow;

        var user = AppUser.Create("fb-uid", "+14", "mo", "kh", AccountType.Customer);

        await Assert.That(user.CreatedAt).IsGreaterThanOrEqualTo(before);
        await Assert.That(user.CreatedAt).IsLessThanOrEqualTo(DateTimeOffset.UtcNow);
    }

    [Test]
    public async Task DisplayName_IsFirstAndLastName()
    {
        var user = NewUser(AccountType.Customer);

        await Assert.That(user.DisplayName).IsEqualTo("mo kh");
    }

    [Test]
    [Arguments(AccountType.Customer, UserStatus.Active)]
    [Arguments(AccountType.Store, UserStatus.PendingApproval)]
    [Arguments(AccountType.Driver, UserStatus.PendingApproval)]
    public async Task Create_SetsTheStartingStatus(AccountType accountType, UserStatus expected)
    {
        var user = NewUser(accountType);

        await Assert.That(user.Status).IsEqualTo(expected);
    }

    [Test]
    [Arguments(AccountType.Customer, AppRoles.Customer)]
    [Arguments(AccountType.Store, AppRoles.Store)]
    [Arguments(AccountType.Driver, AppRoles.Driver)]
    public async Task Roles_WhenActive_IsTheAccountTypesRole(AccountType accountType, string expected)
    {
        var user = NewUser(accountType);

        user.Status = UserStatus.Active;

        await Assert.That(user.Roles).IsEquivalentTo([expected]);
    }

    [Test]
    [Arguments(AccountType.Store)]
    [Arguments(AccountType.Driver)]
    public async Task Roles_RightAfterSignUp_IsEmptyForStoresAndDrivers(AccountType accountType)
    {
        var user = NewUser(accountType);

        await Assert.That(user.Roles).IsEmpty();
    }

    [Test]
    [Arguments(AccountType.Customer)]
    [Arguments(AccountType.Store)]
    [Arguments(AccountType.Driver)]
    public async Task Roles_WhenSuspended_IsEmpty(AccountType accountType)
    {
        var user = NewUser(accountType);

        user.Status = UserStatus.Suspended;

        await Assert.That(user.Roles).IsEmpty();
    }

    [Test]
    public async Task Roles_EveryActiveAccountType_HasExactlyOneKnownRole()
    {
        foreach (var accountType in Enum.GetValues<AccountType>())
        {
            var user = NewUser(accountType);
            
            user.Status = UserStatus.Active;

            await Assert.That(user.Roles).Count().IsEqualTo(1).Because($"{accountType} should map to one role");
            await Assert.That(AppRoles.All).Contains(user.Roles[0]);
        }
    }

    [Test]
    public async Task ToDto_CopiesTheProfileAndComputedFields()
    {
        var user = NewUser(AccountType.Customer);

        user.Id = Guid.NewGuid();
        user.CreatedAt = new DateTimeOffset(2026, 12, 25, 10, 0, 0, TimeSpan.Zero);

        var dto = user.ToDto();

        await Assert.That(dto.Id).IsEqualTo(user.Id);
        await Assert.That(dto.FirstName).IsEqualTo("mo");
        await Assert.That(dto.LastName).IsEqualTo("kh");
        await Assert.That(dto.DisplayName).IsEqualTo("mo kh");
        await Assert.That(dto.PhoneNumber).IsEqualTo("+14");
        await Assert.That(dto.AccountType).IsEqualTo(AccountType.Customer);
        await Assert.That(dto.Status).IsEqualTo(UserStatus.Active);
        await Assert.That(dto.Roles).IsEquivalentTo([AppRoles.Customer]);
        await Assert.That(dto.CreatedAt).IsEqualTo(user.CreatedAt);
    }
}