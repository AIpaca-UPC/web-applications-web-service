using AIpaca.Rumbo.Platform.Profiles.Interfaces.Acl;
using AIpaca.Rumbo.Platform.RouteScheduleManagement.Interfaces.Acl;
using AIpaca.Rumbo.Platform.Shared.Application.Model;
using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.CommandServices;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Errors;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Repositories;
using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Interfaces.Acl;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.Internal.CommandServices;

/// <summary>
/// Implements the commands of the Trip Execution &amp; Monitoring bounded context.
/// </summary>
/// <remarks>
/// Generating a trip is the one operation that reaches outside this context, and it does so
/// through the anti-corruption layers of Routes, Profiles and Vehicles. What those return is
/// copied into the trip, so the run keeps the picture that was true when it was generated.
/// </remarks>
/// <param name="tripRepository">Repository for trip persistence.</param>
/// <param name="routeContextFacade">Reads published routes.</param>
/// <param name="profilesContextFacade">Reads the names of students and drivers.</param>
/// <param name="vehiclesContextFacade">Reads the plate of the vehicle.</param>
/// <param name="unitOfWork">Coordinates database changes.</param>
public class TripCommandService(
    ITripRepository tripRepository,
    IRouteContextFacade routeContextFacade,
    IProfilesContextFacade profilesContextFacade,
    IVehiclesContextFacade vehiclesContextFacade,
    IUnitOfWork unitOfWork) : ITripCommandService
{
    /// <inheritdoc />
    public async Task<Result<Trip>> Handle(
        GenerateTripCommand command,
        CancellationToken cancellationToken)
    {
        if (command.RouteId < 1)
            return Invalid("Route ID must be positive.");

        // A route runs once a day: the same press twice must not duplicate the service.
        if (await tripRepository.ExistsForRouteAndDateAsync(
                new RouteId(command.RouteId), command.ServiceDate, cancellationToken))
            return Result<Trip>.Failure(
                TripsError.TripAlreadyGenerated,
                $"Route {command.RouteId} already has a trip for {command.ServiceDate:yyyy-MM-dd}.");

        var route = await routeContextFacade.FetchPublishedRouteByIdAsync(
            command.RouteId, cancellationToken);

        if (route is null)
            return Result<Trip>.Failure(
                TripsError.RouteNotPublished,
                $"Route {command.RouteId} was not found or has not been published.");

        var departureTime = await routeContextFacade.FetchDepartureTimeAsync(
            command.RouteId, command.ServiceDate.DayOfWeek, cancellationToken);

        if (departureTime is null)
            return Result<Trip>.Failure(
                TripsError.RouteDoesNotOperateOnDate,
                $"Route {command.RouteId} does not operate on {command.ServiceDate.DayOfWeek}.");

        // The plate and the driver are shown to the tutor, so they are read once and kept.
        var vehicle = route.VehicleId.HasValue
            ? await vehiclesContextFacade.FetchVehicleByIdAsync(
                route.VehicleId.Value, cancellationToken)
            : null;

        var driverName =
            await profilesContextFacade.FetchProfileFullNameByIdAsync(
                route.DriverProfileId, cancellationToken)
            ?? vehicle?.DriverName
            ?? string.Empty;

        var studentIds = route.Stops
            .Where(stop => stop.StudentId.HasValue)
            .Select(stop => stop.StudentId!.Value)
            .ToList();

        var names = await profilesContextFacade.FetchStudentFullNamesByIdsAsync(
            studentIds, cancellationToken);

        // The route declares one departure time for the day, which belongs to the first stop.
        var stops = route.Stops
            .OrderBy(stop => stop.Position)
            .Select(stop => new TripStop(
                stop.Position,
                stop.Address,
                stop.Position == 1 ? departureTime : null))
            .ToList();

        var passengers = route.Stops
            .Where(stop => stop.StudentId.HasValue)
            .Select(stop => new TripPassenger(
                stop.Position,
                new StudentId(stop.StudentId!.Value),
                names.TryGetValue(stop.StudentId!.Value, out var fullName)
                    ? fullName
                    : string.Empty))
            .ToList();

        Trip trip;

        try
        {
            trip = new Trip(
                new RouteId(route.RouteId),
                route.Name,
                route.Code,
                ToShift(route.Shift),
                command.ServiceDate,
                new DriverProfileId(route.DriverProfileId),
                driverName,
                route.VehicleId.HasValue ? new VehicleId(route.VehicleId.Value) : null,
                vehicle?.LicensePlate ?? string.Empty,
                stops,
                passengers);
        }
        catch (Exception ex) when (
            ex is ArgumentException or InvalidOperationException)
        {
            return Invalid(ex.Message);
        }

        await tripRepository.AddAsync(trip, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Trip>.Success(trip);
    }

    /// <inheritdoc />
    public async Task<Result<Trip>> Handle(
        UpdateTripCommand command,
        CancellationToken cancellationToken)
    {
        var trip = await FindTripAsync(command.TripId, cancellationToken);

        if (trip is null) return TripNotFound(command.TripId);

        if (trip.IsFinished)
            return Result<Trip>.Failure(
                TripsError.TripAlreadyFinished,
                $"Trip {command.TripId} is {trip.Status} and accepts no further change.");

        try
        {
            // The stops move first: completing a trip requires every one of them reported.
            foreach (var update in command.Stops ?? [])
            {
                if (update is null)
                    throw new ArgumentException("Stops cannot contain null.");

                if (trip.FindStop(update.StopId) is null)
                    return Result<Trip>.Failure(
                        TripsError.TripStopNotFound,
                        $"Stop {update.StopId} is not part of trip {command.TripId}.");

                // Reporting a stop requires the vehicle to be on the road, so a request that
                // starts the trip and reports its stops at once is applied in that order.
                if (update.Status != ETripStopStatus.Pending &&
                    trip.Status == ETripStatus.Scheduled)
                    trip.Start();

                trip.ApplyStopStatus(update.StopId, update.Status);
            }

            if (command.Status.HasValue)
                trip.ApplyStatus(command.Status.Value);
        }
        catch (ArgumentException ex)
        {
            return Invalid(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Result<Trip>.Failure(TripsError.InvalidTripTransition, ex.Message);
        }

        tripRepository.Update(trip);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Trip>.Success(trip);
    }

    /// <inheritdoc />
    public Task<Result<Trip>> Handle(
        StartTripCommand command,
        CancellationToken cancellationToken) =>
        Advance(command.TripId, trip => trip.Start(), cancellationToken);

    /// <inheritdoc />
    public Task<Result<Trip>> Handle(
        CompleteTripCommand command,
        CancellationToken cancellationToken) =>
        Advance(command.TripId, trip => trip.Complete(), cancellationToken);

    /// <inheritdoc />
    public Task<Result<Trip>> Handle(
        CancelTripCommand command,
        CancellationToken cancellationToken) =>
        Advance(command.TripId, trip => trip.Cancel(), cancellationToken);

    /// <inheritdoc />
    public Task<Result<Trip>> Handle(
        ConfirmTripStopCommand command,
        CancellationToken cancellationToken) =>
        Advance(
            command.TripId,
            trip => trip.ConfirmStop(command.StopId),
            cancellationToken);

    /// <inheritdoc />
    public Task<Result<Trip>> Handle(
        SkipTripStopCommand command,
        CancellationToken cancellationToken) =>
        Advance(
            command.TripId,
            trip => trip.SkipStop(command.StopId),
            cancellationToken);

    /// <summary>
    /// Applies one movement to a stored trip and saves it.
    /// </summary>
    /// <param name="tripId">Identifier of the trip.</param>
    /// <param name="movement">The change the aggregate is asked to make.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The stored trip, or the reason the movement was refused.</returns>
    private async Task<Result<Trip>> Advance(
        int tripId,
        Action<Trip> movement,
        CancellationToken cancellationToken)
    {
        var trip = await FindTripAsync(tripId, cancellationToken);

        if (trip is null) return TripNotFound(tripId);

        try
        {
            movement(trip);
        }
        catch (ArgumentException ex)
        {
            return Invalid(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Result<Trip>.Failure(TripsError.InvalidTripTransition, ex.Message);
        }

        tripRepository.Update(trip);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Trip>.Success(trip);
    }

    /// <summary>
    /// Reads a trip for modification.
    /// </summary>
    private async Task<Trip?> FindTripAsync(int tripId, CancellationToken cancellationToken)
    {
        return tripId < 1
            ? null
            : await tripRepository.FindByIdAsync(new TripId(tripId), cancellationToken);
    }

    /// <summary>
    /// Converts the shift the route context reports into the one this context uses.
    /// </summary>
    private static ETripShift ToShift(string shift)
    {
        if (!Enum.TryParse<ETripShift>(shift, true, out var parsed) ||
            !Enum.IsDefined(parsed))
            throw new ArgumentException($"'{shift}' is not a known trip shift.");

        return parsed;
    }

    private static Result<Trip> TripNotFound(int tripId) =>
        Result<Trip>.Failure(
            TripsError.TripNotFound,
            $"No trip was found with identifier {tripId}.");

    private static Result<Trip> Invalid(string message) =>
        Result<Trip>.Failure(TripsError.InvalidTripData, message);
}
