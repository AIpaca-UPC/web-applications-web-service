using System.Security.Claims;
using System.Text;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.OutboundServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Tokens.Jwt.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Tokens.Jwt.Services;

/// <summary>
/// Issues and verifies JSON Web Tokens signed with a symmetric key.
/// </summary>
/// <param name="tokenSettings">Signing settings read from configuration.</param>
/// <param name="logger">Records why a token was refused, without echoing the token.</param>
public class TokenService(
    IOptions<TokenSettings> tokenSettings,
    ILogger<TokenService> logger) : ITokenService
{
    private readonly TokenSettings _tokenSettings = tokenSettings.Value;

    /// <inheritdoc />
    public string GenerateToken(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var key = Encoding.UTF8.GetBytes(RequireSecret());

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(ClaimTypes.Sid, user.Id.Value.ToString()),
                new Claim(ClaimTypes.Name, user.Username)
            ]),
            Expires = DateTime.UtcNow.AddDays(
                _tokenSettings.ExpirationDays > 0 ? _tokenSettings.ExpirationDays : 7),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    /// <inheritdoc />
    public async Task<int?> VerifyToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;

        try
        {
            var key = Encoding.UTF8.GetBytes(RequireSecret());

            var result = await new JsonWebTokenHandler().ValidateTokenAsync(
                token,
                new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                });

            if (!result.IsValid) return null;

            var jwt = (JsonWebToken)result.SecurityToken;

            var subject = jwt.Claims
                .FirstOrDefault(claim => claim.Type == ClaimTypes.Sid)?.Value;

            return int.TryParse(subject, out var userId) ? userId : null;
        }
        catch (Exception exception)
        {
            // A bad token is an ordinary event, not a fault of the service: it is logged and
            // read as "not authenticated" rather than allowed to reach the client as a 500.
            logger.LogDebug(exception, "A session token was refused.");
            return null;
        }
    }

    /// <summary>
    /// Returns the signing key, or explains that the service was started without one.
    /// </summary>
    private string RequireSecret()
    {
        if (string.IsNullOrWhiteSpace(_tokenSettings.Secret))
            throw new InvalidOperationException(
                "TokenSettings:Secret is not configured. Set it through user secrets in " +
                "development or through the TokenSettings__Secret environment variable.");

        return _tokenSettings.Secret;
    }
}
