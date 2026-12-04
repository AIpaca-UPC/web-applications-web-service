using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Queries;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.QueryServices;

/// <summary>
/// Defines read operations for the Trip Execution &amp; Monitoring context.
/// </summary>
public interface ITripQueryService
{
    Task<IEnumerable<Trip>> Handle(
        GetAllTripsQuery query, CancellationToken cancellationToken);

    Task<Trip?> Handle(
        GetTripByIdQuery query, CancellationToken cancellationToken);

    Task<IEnumerable<Trip>> Handle(
        GetTripsByDriverProfileIdQuery query, CancellationToken cancellationToken);

    Task<IEnumerable<Trip>> Handle(
        GetTripsByStudentIdQuery query, CancellationToken cancellationToken);

    Task<IEnumerable<Trip>> Handle(
        GetTripsByServiceDateQuery query, CancellationToken cancellationToken);
}
