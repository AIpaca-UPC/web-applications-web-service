using AIpaca.Rumbo.Platform.Shared.Domain.Model.Entities;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;

/// <summary>
/// Audit timestamps kept for the trip aggregate.
/// </summary>
/// <remarks>
/// They are filled by the persistence interceptor and are not part of the API contract: the
/// moments a tutor cares about are <c>StartedAt</c> and <c>CompletedAt</c>, which the domain
/// sets itself.
/// </remarks>
public partial class Trip : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
}
