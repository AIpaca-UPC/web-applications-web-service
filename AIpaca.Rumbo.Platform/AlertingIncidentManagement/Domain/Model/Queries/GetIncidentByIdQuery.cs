using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Queries;

/// <summary>
/// Get incident by id query.
/// </summary>
public record GetIncidentByIdQuery(IncidentId IncidentId);