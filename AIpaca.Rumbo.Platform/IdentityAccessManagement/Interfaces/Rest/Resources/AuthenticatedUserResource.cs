namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Resources;

/// <summary>
/// Result of a successful sign-in.
/// </summary>
/// <param name="Id">Identifier of the account.</param>
/// <param name="Username">Name the person signs in with.</param>
/// <param name="Token">Session token to send as a bearer on later requests.</param>
/// <param name="ProfileId">Profile tied to the account, when there is one.</param>
/// <param name="FullName">Name of the person, when the profile exists.</param>
/// <param name="ProfileType">Role of the person, as TUTOR or DRIVER.</param>
public record AuthenticatedUserResource(
    int Id,
    string Username,
    string Token,
    int? ProfileId,
    string? FullName,
    string? ProfileType);
