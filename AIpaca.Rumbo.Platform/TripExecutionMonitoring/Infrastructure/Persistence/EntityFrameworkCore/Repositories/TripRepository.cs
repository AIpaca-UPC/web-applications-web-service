using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// Repository implementation for the Trip aggregate, using Entity Framework Core.
/// </summary>
/// <remarks>
/// Every read splits the query: a trip owns two collections, and asking for both in one
/// statement multiplies the rows of each by the rows of the other.
/// </remarks>
/// <param name="context">The application database context.</param>
public class TripRepository(AppDbContext context)
    : BaseRepository<Trip>(context), ITripRepository
{
    /// <inheritdoc />
    public async Task<Trip?> FindByIdAsync(
        TripId id,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Trip>()
            .AsSplitQuery()
            .FirstOrDefaultAsync(trip => trip.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Trip?> FindByIdAsNoTrackingAsync(
        TripId id,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Trip>()
            .AsNoTracking()
            .AsSplitQuery()
            .FirstOrDefaultAsync(trip => trip.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Trip>> FindAllByDriverProfileIdAsync(
        DriverProfileId driverProfileId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Trip>()
            .AsNoTracking()
            .AsSplitQuery()
            .Where(trip => trip.DriverProfileId == driverProfileId)
            .OrderByDescending(trip => trip.ServiceDate)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Trip>> FindAllByStudentIdAsync(
        StudentId studentId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Trip>()
            .AsNoTracking()
            .AsSplitQuery()
            .Where(trip => trip.Passengers
                .Any(passenger => passenger.StudentId == studentId))
            .OrderByDescending(trip => trip.ServiceDate)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Trip>> FindAllByServiceDateAsync(
        DateOnly serviceDate,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Trip>()
            .AsNoTracking()
            .AsSplitQuery()
            .Where(trip => trip.ServiceDate == serviceDate)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsForRouteAndDateAsync(
        RouteId routeId,
        DateOnly serviceDate,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Trip>()
            .AnyAsync(
                trip => trip.RouteId == routeId && trip.ServiceDate == serviceDate,
                cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Trip>> ListAsNoTrackingWithDetailsAsync(
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Trip>()
            .AsNoTracking()
            .AsSplitQuery()
            .OrderByDescending(trip => trip.ServiceDate)
            .ToListAsync(cancellationToken);
    }
}
