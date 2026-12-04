using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.OutboundServices;

/// <summary>
/// Issues and verifies the tokens that carry an authenticated session.
/// </summary>
public interface ITokenService
{
    /// <summary>Issues a token for an authenticated account.</summary>
    /// <param name="user">Account that signed in.</param>
    /// <returns>The signed token.</returns>
    string GenerateToken(User user);

    /// <summary>Verifies a token and reads the account it was issued for.</summary>
    /// <param name="token">Token received in the request.</param>
    /// <returns>The account identifier, or null when the token is missing or invalid.</returns>
    Task<int?> VerifyToken(string token);
}
