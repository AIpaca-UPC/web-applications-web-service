using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.Profiles.Domain.Model.Entities;

/// <summary>
/// Authorization of one tutor over one student.
/// </summary>
/// <remarks>
/// This is the record of who was allowed to see a child and until when, so it is never
/// rewritten: a revoked authorization stays revoked, and restoring access creates a new one.
/// That is why there is no method to reauthorize.
/// </remarks>
public class TutorStudentRelationship
{
    /// <summary>
    /// Constructor required by Entity Framework Core.
    /// </summary>
    private TutorStudentRelationship() {}

    /// <summary>
    /// Authorizes a tutor over a student.
    /// </summary>
    /// <param name="command">Tutor, student, kind of relationship and state it is born in.</param>
    internal TutorStudentRelationship(AuthorizeTutorStudentRelationshipCommand command)
    {
        TutorProfileId = command.TutorProfileId;
        StudentId = command.StudentId;
        RelationshipType = command.RelationshipType;
        AuthorizationStatus = command.AuthorizationStatus;
        AuthorizedAt = DateTimeOffset.UtcNow;
    }

    public TutorStudentRelationshipId Id { get; private set; }

    public ProfileId TutorProfileId { get; private set; }

    public StudentId StudentId { get; private set; }

    public ERelationshipType RelationshipType { get; private set; }

    public EAuthorizationStatus AuthorizationStatus { get; private set; }

    /// <summary>
    /// Moment the tutor was authorized.
    /// </summary>
    public DateTimeOffset AuthorizedAt { get; private set; }

    /// <summary>
    /// Moment the authorization was withdrawn, or null while it stands.
    /// </summary>
    public DateTimeOffset? RevokedAt { get; private set; }

    /// <summary>
    /// Whether this tutor may currently see the student.
    /// </summary>
    public bool IsAuthorized => AuthorizationStatus == EAuthorizationStatus.Authorized;

    /// <summary>
    /// Withdraws the authorization.
    /// </summary>
    /// <remarks>
    /// Revoking twice is not an error and not a second revocation: the moment recorded is the
    /// one when access was actually lost, and a later request does not get to move it.
    /// </remarks>
    /// <returns>True when this call is what withdrew it.</returns>
    public bool Revoke()
    {
        if (!IsAuthorized) return false;

        AuthorizationStatus = EAuthorizationStatus.Revoked;
        RevokedAt = DateTimeOffset.UtcNow;
        return true;
    }
}