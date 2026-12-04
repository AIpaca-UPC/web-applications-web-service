using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.Profiles.Domain.Model.Commands;

/// <summary>
/// Corrects what is known about a student.
/// </summary>
public record UpdateStudentInformationCommand(
    StudentId StudentId,
    string FirstName,
    string LastName,
    DateOnly BirthDate,
    string SchoolName,
    EStudentStatus Status);
