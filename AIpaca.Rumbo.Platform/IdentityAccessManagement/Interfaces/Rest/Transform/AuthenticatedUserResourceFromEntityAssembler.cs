using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Model;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Transform;

/// <summary>
/// Transforms the result of a sign-in into the resource returned by the REST API.
/// </summary>
public static class AuthenticatedUserResourceFromEntityAssembler
{
    /// <summary>Converts an authenticated account into its REST representation.</summary>
    /// <param name="account">Account, token and profile produced by the sign-in.</param>
    /// <returns>Resource exposed by the API.</returns>
    public static AuthenticatedUserResource ToResourceFromEntity(AuthenticatedAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);

        return new AuthenticatedUserResource(
            account.User.Id.Value,
            account.User.Username,
            account.Token,
            account.ProfileId,
            account.FullName,
            account.ProfileType);
    }
}
