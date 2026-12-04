using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Transform;

public static class TutorStudentRelationshipResourceFromEntityAssembler
{
    public static TutorStudentRelationshipResource ToResourceFromEntity(TutorStudentRelationship entity)
    {
        return new TutorStudentRelationshipResource(
            entity.Id,
            entity.TutorProfileId,
            entity.StudentId,
            entity.RelationshipType,
            entity.AuthorizationStatus,
            entity.AuthorizedAt,
            entity.RevokedAt);
    }
}