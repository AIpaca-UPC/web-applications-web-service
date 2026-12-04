using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.Internal.QueryServices;

/// <summary>
/// Delay query service.
/// </summary>
public class DelayQueryService(IDelayRepository delayRepository) : IDelayQueryService
{
    public async Task<IEnumerable<Delay>> Handle(GetAllDelaysQuery query, CancellationToken cancellationToken)
    {
        return await delayRepository.ListNewestFirstAsync(cancellationToken);
    }

    public async Task<Delay?> Handle(GetDelayByIdQuery query, CancellationToken cancellationToken)
    {
        return await delayRepository.FindByIdAsync(query.DelayId, cancellationToken);
    }
}