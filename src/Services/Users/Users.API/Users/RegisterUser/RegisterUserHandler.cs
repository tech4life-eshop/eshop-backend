namespace Users.API.Users.RegisterUser;

public record RegisterUserCommand(
    string ExternalId,
    string PhoneNumber,
    string FirstName,
    string LastName,
    AccountType AccountType) : ICommand<RegisterUserResult>;

public record RegisterUserResult(Guid Id, bool Created);

public class RegisterUserCommandHandler(IDocumentSession session, IMessageBus bus, IIdentityClaimsWriter claims)
    : ICommandHandler<RegisterUserCommand, RegisterUserResult>
{
    public async Task<RegisterUserResult> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var existing = await session.Query<AppUser>()
            .FirstOrDefaultAsync(u => u.ExternalId == command.ExternalId, cancellationToken);

        if (existing is not null)
        {
            if (existing.AccountType != command.AccountType)
            {
                throw new BadRequestException(
                    $"This phone number is already registered as a {existing.AccountType} account.");
            }

            await claims.SetAppClaimsAsync(existing.ExternalId, existing.Id, existing.Roles, cancellationToken);

            return new RegisterUserResult(existing.Id, false);
        }

        var user = AppUser.Create(command.ExternalId, command.PhoneNumber, command.FirstName, command.LastName,
            command.AccountType);

        session.Store(user);

        await bus.PublishAsync(new UserRegisteredIntegrationEvent
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            AccountType = user.AccountType,
        });

        await session.SaveChangesAsync(cancellationToken);

        await claims.SetAppClaimsAsync(user.ExternalId, user.Id, user.Roles, cancellationToken);

        return new RegisterUserResult(user.Id, true);
    }
}