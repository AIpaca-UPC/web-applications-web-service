using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Resources;

/// <summary>
/// Body accepted when an incident is revised or resolved.
/// </summary>
/// <remarks>
/// A client sends the whole incident back. Resolved is read as an intent: true closes it, and
/// the moment it was closed is recorded by the platform and not taken from the request.
/// </remarks>
public record UpdateIncidentResource(
    string Title,
    string Message,
    EAlertPriority Priority,
    IReadOnlyCollection<int>? StudentIds,
    bool Resolved
);