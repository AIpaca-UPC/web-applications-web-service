using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Transform;

public static class AuthorizeTutorStudentRelationshipCommandFromResourceAssembler
{
    /// <summary>
    /// Builds the command that authorizes a tutor over a student.
    /// </summary>
    /// <remarks>
    /// The state is decided here and not taken from the request, because it is not the
    /// client's to decide: creating this record means access was granted.
    /// </remarks>
    public static AuthorizeTutorStudentRelationshipCommand ToCommandFromResource(
        AuthorizeTutorStudentRelationshipResource resource)
    {
        return new AuthorizeTutorStudentRelationshipCommand(
            new ProfileId(resource.TutorId),
            new StudentId(resource.StudentId),
            resource.RelationshipType,
            EAuthorizationStatus.Authorized);
    }
}