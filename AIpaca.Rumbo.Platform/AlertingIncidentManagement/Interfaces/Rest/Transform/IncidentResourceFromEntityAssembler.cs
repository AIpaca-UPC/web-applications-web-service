using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Transform;

public static class IncidentResourceFromEntityAssembler
{
    public static IncidentResource ToResourceFromEntity(Incident entity)
    {
        return new IncidentResource(
            entity.Id,
            entity.Title,
            entity.Message,
            entity.Priority,
            entity.AffectedStudents.Select(student => student.StudentId.Value),
            entity.IsResolved,
            entity.ResolvedAt,
            entity.CreatedAt);
    }
}