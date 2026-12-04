using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Repositories;

/// <summary>
/// Defines the persistence contract for the Trip aggregate.
/// </summary>
public interface ITripRepository : IBaseRepository<Trip>
{
    /// <summary>
    /// Finds a trip by its strongly typed identifier, tracked for modification.
    /// </summary>
    /// <param name="id">Identifier of the trip.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The trip with its stops and passengers, or null when it does not exist.</returns>
    Task<Trip?> FindByIdAsync(
        TripId id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a trip without change tracking, for read-only operations.
    /// </summary>
    /// <param name="id">Identifier of the trip.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The trip with its stops and passengers, or null when it does not exist.</returns>
    Task<Trip?> FindByIdAsNoTrackingAsync(
        TripId id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the trips a driver is responsible for.
    /// </summary>
    /// <param name="driverProfileId">Identifier of the driver profile.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The trips of that driver.</returns>
    Task<IEnumerable<Trip>> FindAllByDriverProfileIdAsync(
        DriverProfileId driverProfileId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the trips a student travels on.
    /// </summary>
    /// <param name="studentId">Identifier of the student.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The trips carrying that student.</returns>
    Task<IEnumerable<Trip>> FindAllByStudentIdAsync(
        StudentId studentId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the trips that run on one day.
    /// </summary>
    /// <param name="serviceDate">Day the trips run.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The trips of that day.</returns>
    Task<IEnumerable<Trip>> FindAllByServiceDateAsync(
        DateOnly serviceDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Answers whether a route already has a run generated for a day.
    /// </summary>
    /// <remarks>
    /// A route runs once per shift per day, so this is what keeps a second press of the button
    /// from duplicating the morning service.
    /// </remarks>
    /// <param name="routeId">Identifier of the route.</param>
    /// <param name="serviceDate">Day the trip would run.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>True when that run already exists.</returns>
    Task<bool> ExistsForRouteAndDateAsync(
        RouteId routeId,
        DateOnly serviceDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves every trip, with its stops and passengers, without change tracking.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>All the trips held by the platform.</returns>
    Task<IEnumerable<Trip>> ListAsNoTrackingWithDetailsAsync(
        CancellationToken cancellationToken = default);
}
