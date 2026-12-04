using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.Profiles.Domain.Model.Commands;

/// <summary>
/// Corrects how a person is named and reached.
/// </summary>
/// <remarks>
/// The account a profile belongs to and the role it plays are not part of this command: an
/// account keeps the profile it was registered with, and changing role would change what the
/// person is allowed to see, which is not a correction of their details.
/// </remarks>
public record UpdateProfileContactCommand(
    ProfileId ProfileId,
    string FirstName,
    string LastName,
    string PhoneNumber);
