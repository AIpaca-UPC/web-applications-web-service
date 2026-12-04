namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Acl;

/// <summary>
/// Anti-corruption layer exposing accounts to the other bounded contexts.
/// </summary>
/// <remarks>
/// Profiles &amp; Relationship Management ties a person to an account, so it needs to create
/// one and to look one up. It does so here, in primitives, and never through this context's
/// repositories.
/// </remarks>
public interface IIamContextFacade
{
    /// <summary>Registers an account and returns its identifier.</summary>
    /// <param name="username">Name the person will sign in with.</param>
    /// <param name="password">Password in clear text; it is hashed before it is stored.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The identifier of the new account, or zero when the name was taken.</returns>
    Task<int> CreateUserAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default);

    /// <summary>Reads the identifier of the account that signs in with a name.</summary>
    /// <param name="username">Name the person signs in with.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The identifier, or zero when nobody signs in with that name.</returns>
    Task<int> FetchUserIdByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default);

    /// <summary>Reads the name an account signs in with.</summary>
    /// <param name="userId">Identifier of the account.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The username, or an empty string when the account does not exist.</returns>
    Task<string> FetchUsernameByIdAsync(
        int userId,
        CancellationToken cancellationToken = default);
}
