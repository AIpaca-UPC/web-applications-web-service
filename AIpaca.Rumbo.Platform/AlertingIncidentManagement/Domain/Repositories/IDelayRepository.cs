using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Repositories;

/// <summary>
///   Repository interface for the Delay aggregate.
/// </summary>
public interface IDelayRepository : IBaseRepository<Delay>
{
    /// <summary>
    ///   Find a delay by its identifier, with the students it concerns.
    /// </summary>
    Task<Delay?> FindByIdAsync(DelayId id, CancellationToken cancellationToken);

    /// <summary>
    ///   List every delay, the most recent first.
    /// </summary>
    Task<IEnumerable<Delay>> ListNewestFirstAsync(CancellationToken cancellationToken);
}