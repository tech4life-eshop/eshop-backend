namespace Users.API.Identity;

/// <summary>
/// Represents a service that can write identity claims for a user in the identity provider (e.g., Firebase).
/// </summary>
public interface IIdentityClaimsWriter
{
    /// <summary>
    /// Sets custom claims for a user in the identity provider, associating the user's external ID with their internal user ID and roles.
    /// </summary>
    /// <param name="externalId">The external ID of the user in the identity provider.</param>
    /// <param name="userId">The internal user ID.</param>
    /// <param name="roles">The roles to associate with the user.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SetAppClaimsAsync(string externalId, Guid userId, IReadOnlyList<string> roles,
        CancellationToken cancellationToken);
}