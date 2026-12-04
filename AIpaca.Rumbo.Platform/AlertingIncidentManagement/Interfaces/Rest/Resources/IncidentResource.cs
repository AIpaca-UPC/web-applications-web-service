using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Resources;

/// <summary>
/// An incident as it travels to a client.
/// </summary>
public record IncidentResource(
    int Id,
    string Title,
    string Message,
    EAlertPriority Priority,
    IEnumerable<int> StudentIds,
    bool Resolved,
    DateTimeOffset? ResolvedAt,
    DateTimeOffset? CreatedAt
);