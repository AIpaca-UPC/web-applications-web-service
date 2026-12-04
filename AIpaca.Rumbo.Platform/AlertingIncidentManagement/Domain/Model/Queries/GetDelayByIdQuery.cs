using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Queries;

/// <summary>
/// Get delay by id query.
/// </summary>
public record GetDelayByIdQuery(DelayId DelayId);