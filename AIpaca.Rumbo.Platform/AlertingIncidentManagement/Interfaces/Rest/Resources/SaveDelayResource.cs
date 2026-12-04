using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Resources;

/// <summary>
/// Body accepted when a delay is reported or corrected.
/// </summary>
/// <remarks>
/// Reporting and correcting take the same fields, so they share one body. The identifier
/// travels in the URL when correcting, never here.
/// </remarks>
public record SaveDelayResource(
    string Cause,
    EAlertPriority Priority,
    EDelayMagnitude Magnitude,
    IReadOnlyCollection<int>? StudentIds
);