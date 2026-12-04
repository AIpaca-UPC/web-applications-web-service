using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.QueryServices;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.Internal.QueryServices;

/// <summary>
/// Default implementation of the <see cref="ITripQueryService" /> contract.
/// </summary>
/// <param name="tripRepository">Repository for accessing trip data.</param>
public class TripQueryService(ITripRepository tripRepository) : ITripQueryService
{
    /// <inheritdoc />
    public async Task<IEnumerable<Trip>> Handle(
        GetAllTripsQuery query, CancellationToken cancellationToken)
    {
        return await tripRepository.ListAsNoTrackingWithDetailsAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Trip?> Handle(
        GetTripByIdQuery query, CancellationToken cancellationToken)
    {
        return await tripRepository.FindByIdAsNoTrackingAsync(
            new TripId(query.TripId), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Trip>> Handle(
        GetTripsByDriverProfileIdQuery query, CancellationToken cancellationToken)
    {
        return await tripRepository.FindAllByDriverProfileIdAsync(
            new DriverProfileId(query.DriverProfileId), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Trip>> Handle(
        GetTripsByStudentIdQuery query, CancellationToken cancellationToken)
    {
        return await tripRepository.FindAllByStudentIdAsync(
            new StudentId(query.StudentId), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Trip>> Handle(
        GetTripsByServiceDateQuery query, CancellationToken cancellationToken)
    {
        return await tripRepository.FindAllByServiceDateAsync(
            query.ServiceDate, cancellationToken);
    }
}
