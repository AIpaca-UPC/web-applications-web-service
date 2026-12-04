using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Queries;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.QueryServices;

/// <summary>
/// Incident query service.
/// </summary>
public interface IIncidentQueryService
{
    Task<IEnumerable<Incident>> Handle(GetAllIncidentsQuery query, CancellationToken cancellationToken);

    Task<Incident?> Handle(GetIncidentByIdQuery query, CancellationToken cancellationToken);
}