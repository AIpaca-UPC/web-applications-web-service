namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Tokens.Jwt.Configuration;

/// <summary>
/// Settings that govern the signing of session tokens.
/// </summary>
/// <remarks>
/// The secret is read from configuration and never lives in the repository: in development it
/// comes from user secrets or from the environment, and in the deployed service from the
/// <c>TokenSettings__Secret</c> environment variable.
/// </remarks>
public class TokenSettings
{
    /// <summary>Key the tokens are signed with. At least 32 characters.</summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>Days a token stays valid for.</summary>
    public int ExpirationDays { get; set; } = 7;
}
