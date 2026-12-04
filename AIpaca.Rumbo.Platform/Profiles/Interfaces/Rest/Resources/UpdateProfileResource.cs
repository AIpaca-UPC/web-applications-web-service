namespace AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
/// Body accepted when a profile's details are corrected.
/// </summary>
/// <remarks>
/// A client may send the whole profile back; only these three fields are read. The account and
/// the role are not editable here.
/// </remarks>
public record UpdateProfileResource(string FirstName, string LastName, string PhoneNumber);
