using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Transform;

public static class DelayCommandFromResourceAssembler
{
    public static CreateDelayCommand ToCreateCommandFromResource(SaveDelayResource resource)
    {
        return new CreateDelayCommand(
            resource.Cause,
            resource.Priority,
            resource.Magnitude,
            ToStudentIds(resource.StudentIds));
    }

    public static UpdateDelayCommand ToUpdateCommandFromResource(int delayId, SaveDelayResource resource)
    {
        return new UpdateDelayCommand(
            new DelayId(delayId),
            resource.Cause,
            resource.Priority,
            resource.Magnitude,
            ToStudentIds(resource.StudentIds));
    }

    private static IReadOnlyCollection<StudentId> ToStudentIds(IReadOnlyCollection<int>? studentIds) =>
        (studentIds ?? []).Select(id => new StudentId(id)).ToList();
}