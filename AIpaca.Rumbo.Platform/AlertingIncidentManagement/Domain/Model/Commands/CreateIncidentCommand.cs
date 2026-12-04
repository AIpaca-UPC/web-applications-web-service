using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;

/// <summary>
/// Opens an incident.
/// </summary>
public record CreateIncidentCommand(
    string Title,
    string Message,
    EAlertPriority Priority,
    IReadOnlyCollection<StudentId> StudentIds);