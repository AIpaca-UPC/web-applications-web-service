using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Queries;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.QueryServices;

/// <summary>
/// Delay query service.
/// </summary>
public interface IDelayQueryService
{
    Task<IEnumerable<Delay>> Handle(GetAllDelaysQuery query, CancellationToken cancellationToken);

    Task<Delay?> Handle(GetDelayByIdQuery query, CancellationToken cancellationToken);
}