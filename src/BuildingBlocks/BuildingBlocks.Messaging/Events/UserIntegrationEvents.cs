namespace BuildingBlocks.Messaging.Events;

public enum AccountType
{
    Customer = 1,
    Store = 2,
    Driver = 3
}

public record UserRegisteredIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }

    public required string FirstName { get; init; }

    public required string LastName { get; init; }

    public string DisplayName => $"{FirstName} {LastName}";

    public required string PhoneNumber { get; init; }

    public AccountType AccountType { get; init; }

    public IReadOnlyList<string> Roles { get; init; } = [];
}