using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Resources;

/// <summary>
/// One authorization of a tutor over a student, as it travels to a client.
/// </summary>
/// <remarks>
/// The two enumerations travel as they are and not as text built by hand: the platform
/// registers a converter that writes them as MOTHER, LEGAL_GUARDIAN, AUTHORIZED and so on,
/// so the names on the wire stay in step with the names in the domain.
/// </remarks>
public record TutorStudentRelationshipResource(
    int Id,
    int TutorId,
    int StudentId,
    ERelationshipType RelationshipType,
    EAuthorizationStatus AuthorizationStatus,
    DateTimeOffset AuthorizedAt,
    DateTimeOffset? RevokedAt
);