using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;

/// <summary>
/// Reports a delay.
/// </summary>
public record CreateDelayCommand(
    string Cause,
    EAlertPriority Priority,
    EDelayMagnitude Magnitude,
    IReadOnlyCollection<StudentId> StudentIds);