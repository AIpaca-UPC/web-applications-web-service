using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.Internal.QueryServices;

/// <summary>
/// Incident query service.
/// </summary>
public class IncidentQueryService(IIncidentRepository incidentRepository) : IIncidentQueryService
{
    public async Task<IEnumerable<Incident>> Handle(GetAllIncidentsQuery query, CancellationToken cancellationToken)
    {
        return await incidentRepository.ListNewestFirstAsync(cancellationToken);
    }

    public async Task<Incident?> Handle(GetIncidentByIdQuery query, CancellationToken cancellationToken)
    {
        return await incidentRepository.FindByIdAsync(query.IncidentId, cancellationToken);
    }
}