namespace Users.API.Models;

public enum UserStatus
{
    Active = 1,
    PendingApproval = 2,
    Suspended = 3
}

public class AppUser : DocumentMetadata
{
    public Guid Id { get; set; }

    [UniqueIndex(IndexType = UniqueIndexType.DuplicatedField)]
    public required string ExternalId { get; set; }

    [UniqueIndex(IndexType = UniqueIndexType.DuplicatedField)]
    public required string PhoneNumber { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public string DisplayName => $"{FirstName} {LastName}";

    public AccountType AccountType { get; set; }

    public UserStatus Status { get; set; }

    public IReadOnlyList<string> Roles => Status != UserStatus.Active
        ? []
        : AccountType switch
        {
            AccountType.Customer => [AppRoles.Customer],
            AccountType.Store => [AppRoles.Store],
            AccountType.Driver => [AppRoles.Driver],
            _ => []
        };

    public static AppUser Create(string externalId, string phoneNumber, string firstName, string lastName,
        AccountType accountType) => new()
    {
        ExternalId = externalId,
        PhoneNumber = phoneNumber,
        FirstName = firstName,
        LastName = lastName,
        AccountType = accountType,
        Status = accountType is AccountType.Customer ? UserStatus.Active : UserStatus.PendingApproval,
        CreatedAt = DateTimeOffset.UtcNow
    };

    public UserDto ToDto() =>
        new(Id, FirstName, LastName, DisplayName, PhoneNumber, AccountType, Status, Roles, CreatedAt);
}

public record UserDto(
    Guid Id,
    string FirstName,
    string LastName,
    string DisplayName,
    string PhoneNumber,
    AccountType AccountType,
    UserStatus Status,
    IReadOnlyList<string> Roles,
    DateTimeOffset CreatedAt);