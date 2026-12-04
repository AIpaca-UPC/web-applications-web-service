using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Model;

/// <summary>
/// Everything a client needs after a successful sign-in.
/// </summary>
/// <remarks>
/// The account answers who signed in and the profile answers what they are: the screen a
/// tutor sees is not the one a driver sees, and the client decides that from the role carried
/// here rather than by guessing from the username. The profile is optional because an account
/// may exist before anyone filled in its profile.
/// </remarks>
/// <param name="User">Account that signed in.</param>
/// <param name="Token">Session token issued for it.</param>
/// <param name="ProfileId">Profile tied to the account, when there is one.</param>
/// <param name="FullName">Name of the person, when the profile exists.</param>
/// <param name="ProfileType">Role of the person, as TUTOR or DRIVER.</param>
public record AuthenticatedAccount(
    User User,
    string Token,
    int? ProfileId,
    string? FullName,
    string? ProfileType);
