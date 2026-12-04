using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
/// Body accepted when a student's details are corrected. The status travels as ACTIVE or INACTIVE.
/// </summary>
public record UpdateStudentResource(
    string FirstName,
    string LastName,
    DateOnly BirthDate,
    string SchoolName,
    EStudentStatus Status);
