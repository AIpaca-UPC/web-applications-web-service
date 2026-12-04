using AIpaca.Rumbo.Platform.Shared.Domain.Model.Errors;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Errors;

/// <summary>
/// The domain errors this context reports, with the classification each one carries.
/// </summary>
/// <remarks>
/// Signing in with an unknown user and signing in with a wrong password report the same
/// error on purpose: telling them apart would tell a stranger which usernames exist.
/// </remarks>
public static class IamErrors
{
    public static readonly Error InvalidCredentials =
        Error.Unauthorized("Iam.InvalidCredentials", "Invalid username or password.");

    public static readonly Error UsernameAlreadyTaken =
        Error.Conflict("Iam.UsernameAlreadyTaken", "That username is already taken.");

    public static readonly Error UserNotFound =
        Error.NotFound("Iam.UserNotFound", "The account was not found.");
}
