using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Transform;

public static class IncidentCommandFromResourceAssembler
{
    public static CreateIncidentCommand ToCommandFromResource(CreateIncidentResource resource)
    {
        return new CreateIncidentCommand(
            resource.Title,
            resource.Message,
            resource.Priority,
            ToStudentIds(resource.StudentIds));
    }

    public static UpdateIncidentCommand ToCommandFromResource(int incidentId, UpdateIncidentResource resource)
    {
        return new UpdateIncidentCommand(
            new IncidentId(incidentId),
            resource.Title,
            resource.Message,
            resource.Priority,
            ToStudentIds(resource.StudentIds),
            resource.Resolved);
    }

    /// <summary>
    /// Reads the students a report concerns. A missing list means none, not an error.
    /// </summary>
    private static IReadOnlyCollection<StudentId> ToStudentIds(IReadOnlyCollection<int>? studentIds) =>
        (studentIds ?? []).Select(id => new StudentId(id)).ToList();
}