using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
/// Body accepted when a tutor is authorized over a student.
/// </summary>
/// <remarks>
/// The state is not accepted here. A relationship is born authorized — that is the whole
/// point of creating it — so letting a client declare it revoked on arrival would record an
/// access that never existed.
/// </remarks>
public record AuthorizeTutorStudentRelationshipResource(
    int TutorId,
    int StudentId,
    ERelationshipType RelationshipType
);