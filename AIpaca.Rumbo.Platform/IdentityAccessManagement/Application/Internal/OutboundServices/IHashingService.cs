namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.OutboundServices;

/// <summary>
/// Turns a password into something that may be stored, and checks one against it.
/// </summary>
/// <remarks>
/// Declared as an outbound service because hashing is a technical concern: the domain states
/// that a password is verified, and the infrastructure decides with which algorithm.
/// </remarks>
public interface IHashingService
{
    /// <summary>Produces the hash to store for a password.</summary>
    /// <param name="password">Password in clear text.</param>
    /// <returns>The hash, salt included.</returns>
    string HashPassword(string password);

    /// <summary>Checks a password against a stored hash.</summary>
    /// <param name="password">Password in clear text.</param>
    /// <param name="hashedPassword">Hash stored for the account.</param>
    /// <returns>True when the password is the one that produced the hash.</returns>
    bool VerifyPassword(string password, string hashedPassword);
}
