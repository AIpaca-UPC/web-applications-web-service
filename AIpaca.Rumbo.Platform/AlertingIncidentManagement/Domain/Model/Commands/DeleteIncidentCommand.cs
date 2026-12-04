using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;

/// <summary>
/// Removes an incident.
/// </summary>
public record DeleteIncidentCommand(
    IncidentId IncidentId);