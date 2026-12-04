using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Resources;

/// <summary>
/// A reported delay as it travels to a client.
/// </summary>
public record DelayResource(
    int Id,
    string Cause,
    EAlertPriority Priority,
    EDelayMagnitude Magnitude,
    IEnumerable<int> StudentIds,
    DateTimeOffset? CreatedAt
);