using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Transform;

public static class DelayResourceFromEntityAssembler
{
    public static DelayResource ToResourceFromEntity(Delay entity)
    {
        return new DelayResource(
            entity.Id,
            entity.Cause,
            entity.Priority,
            entity.Magnitude,
            entity.AffectedStudents.Select(student => student.StudentId.Value),
            entity.CreatedAt);
    }
}