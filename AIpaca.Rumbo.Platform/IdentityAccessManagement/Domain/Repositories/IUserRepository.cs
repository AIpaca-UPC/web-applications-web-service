using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Repositories;

/// <summary>
/// Defines the persistence contract for the User aggregate.
/// </summary>
public interface IUserRepository : IBaseRepository<User>
{
    /// <summary>Finds an account by the name it signs in with, tracked for modification.</summary>
    /// <param name="username">Name the person signs in with.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The account, or null when nobody signs in with that name.</returns>
    Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default);

    /// <summary>Finds an account by its name without change tracking.</summary>
    /// <param name="username">Name the person signs in with.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The account, or null when nobody signs in with that name.</returns>
    Task<User?> FindByUsernameAsNoTrackingAsync(string username, CancellationToken cancellationToken = default);

    /// <summary>Finds an account by its strongly typed identifier.</summary>
    /// <param name="id">Identifier of the account.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The account, or null when it does not exist.</returns>
    Task<User?> FindByIdAsync(UserId id, CancellationToken cancellationToken = default);

    /// <summary>Finds an account by its identifier without change tracking.</summary>
    /// <param name="id">Identifier of the account.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The account, or null when it does not exist.</returns>
    Task<User?> FindByIdAsNoTrackingAsync(UserId id, CancellationToken cancellationToken = default);

    /// <summary>Answers whether a username is already taken.</summary>
    /// <param name="username">Name to check.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>True when an account already signs in with that name.</returns>
    Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
