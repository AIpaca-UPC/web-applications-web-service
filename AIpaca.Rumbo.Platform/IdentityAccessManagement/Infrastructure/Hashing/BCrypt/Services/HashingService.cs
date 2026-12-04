using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.OutboundServices;
using BCryptNet = BCrypt.Net.BCrypt;
using SaltParseException = BCrypt.Net.SaltParseException;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Hashing.BCrypt.Services;

/// <summary>
/// Hashes and verifies passwords with BCrypt.
/// </summary>
/// <remarks>
/// BCrypt embeds the salt and the work factor in the hash it returns, so a stored value
/// carries everything needed to verify it later.
///
/// Both types of the package are reached through aliases declared above the namespace: this
/// file lives in a namespace whose own last segment is BCrypt, so inside it that name resolves
/// to the folder and not to the library.
/// </remarks>
public class HashingService : IHashingService
{
    /// <inheritdoc />
    public string HashPassword(string password) => BCryptNet.HashPassword(password);

    /// <inheritdoc />
    public bool VerifyPassword(string password, string hashedPassword)
    {
        // A stored hash that is empty or malformed must read as "wrong password",
        // not as an exception that reaches the client as a 500.
        if (string.IsNullOrWhiteSpace(hashedPassword)) return false;

        try
        {
            return BCryptNet.Verify(password, hashedPassword);
        }
        catch (SaltParseException)
        {
            return false;
        }
    }
}