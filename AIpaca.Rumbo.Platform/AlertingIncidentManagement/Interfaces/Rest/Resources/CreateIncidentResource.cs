using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Resources;

/// <summary>
/// Body accepted when an incident is opened.
/// </summary>
/// <remarks>
/// The identifier and the moment of creation are not accepted even when a client sends them:
/// both are the platform's to assign.
/// </remarks>
public record CreateIncidentResource(
    string Title,
    string Message,
    EAlertPriority Priority,
    IReadOnlyCollection<int>? StudentIds
);