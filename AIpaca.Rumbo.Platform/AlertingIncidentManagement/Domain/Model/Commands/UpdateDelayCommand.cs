using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;

/// <summary>
/// Corrects a reported delay.
/// </summary>
public record UpdateDelayCommand(
    DelayId DelayId,
    string Cause,
    EAlertPriority Priority,
    EDelayMagnitude Magnitude,
    IReadOnlyCollection<StudentId> StudentIds);