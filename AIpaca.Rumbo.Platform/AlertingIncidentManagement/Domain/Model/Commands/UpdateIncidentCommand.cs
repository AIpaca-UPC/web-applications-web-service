using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;

/// <summary>
/// Revises an incident, and resolves it when asked to.
/// </summary>
public record UpdateIncidentCommand(
    IncidentId IncidentId,
    string Title,
    string Message,
    EAlertPriority Priority,
    IReadOnlyCollection<StudentId> StudentIds,
    bool Resolved);