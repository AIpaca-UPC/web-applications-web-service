using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Repositories;

/// <summary>
///   Repository interface for the Incident aggregate.
/// </summary>
public interface IIncidentRepository : IBaseRepository<Incident>
{
    /// <summary>
    ///   Find an incident by its identifier, with the students it concerns.
    /// </summary>
    Task<Incident?> FindByIdAsync(IncidentId id, CancellationToken cancellationToken);

    /// <summary>
    ///   List every incident, the most recent first.
    /// </summary>
    Task<IEnumerable<Incident>> ListNewestFirstAsync(CancellationToken cancellationToken);
}