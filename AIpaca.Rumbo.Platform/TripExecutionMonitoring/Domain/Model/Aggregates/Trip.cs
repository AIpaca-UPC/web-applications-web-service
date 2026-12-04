using AIpaca.Rumbo.Platform.Shared.Domain.Model.Aggregates.Internal;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;

/// <summary>
/// Aggregate root representing the run of a published route on one service date.
/// </summary>
/// <remarks>
/// A trip is generated from a route and never declared by hand, so the route's name, code,
/// driver and plate are copied into it at generation time. From then on the trip is a record
/// of what happened that day, and it does not follow the route if the route changes.
/// </remarks>
public partial class Trip : AggregateRoot
{
    private readonly List<TripStop> _stops = [];
    private readonly List<TripPassenger> _passengers = [];

    /// <summary>
    /// Constructor required by Entity Framework Core.
    /// </summary>
    private Trip()
    {
    }

    /// <summary>
    /// Generates the run of a published route for a service date.
    /// </summary>
    /// <param name="routeId">Route the trip comes from.</param>
    /// <param name="routeName">Name the route carried when the trip was generated.</param>
    /// <param name="routeCode">Code the route carried when the trip was generated.</param>
    /// <param name="shift">Shift the route operates in.</param>
    /// <param name="serviceDate">Day the trip runs.</param>
    /// <param name="driverProfileId">Driver responsible for the run.</param>
    /// <param name="driverName">Name of that driver, copied for presentation.</param>
    /// <param name="vehicleId">Vehicle serving the run, when the route has one.</param>
    /// <param name="vehiclePlate">Plate of that vehicle, copied for presentation.</param>
    /// <param name="stops">Stops of the route, in order.</param>
    /// <param name="passengers">Students expected along those stops.</param>
    public Trip(
        RouteId routeId,
        string routeName,
        string routeCode,
        ETripShift shift,
        DateOnly serviceDate,
        DriverProfileId driverProfileId,
        string driverName,
        VehicleId? vehicleId,
        string vehiclePlate,
        IEnumerable<TripStop> stops,
        IEnumerable<TripPassenger> passengers)
    {
        ArgumentNullException.ThrowIfNull(stops);
        ArgumentNullException.ThrowIfNull(passengers);

        if (routeId.Value < 1)
            throw new ArgumentOutOfRangeException(nameof(routeId));

        if (driverProfileId.Value < 1)
            throw new ArgumentOutOfRangeException(nameof(driverProfileId));

        if (string.IsNullOrWhiteSpace(routeName))
            throw new ArgumentException(
                "Route name cannot be blank.", nameof(routeName));

        if (!Enum.IsDefined(shift))
            throw new ArgumentOutOfRangeException(nameof(shift));

        var orderedStops = stops.OrderBy(stop => stop.Position).ToList();

        if (orderedStops.Count == 0)
            throw new InvalidOperationException(
                "A trip cannot be generated from a route without stops.");

        var positions = new HashSet<int>();

        foreach (var stop in orderedStops)
        {
            if (stop is null)
                throw new ArgumentException("Stops cannot contain null.", nameof(stops));

            if (!positions.Add(stop.Position))
                throw new InvalidOperationException(
                    $"Duplicate stop position {stop.Position}.");
        }

        var boardings = passengers.ToList();

        foreach (var passenger in boardings)
        {
            if (passenger is null)
                throw new ArgumentException(
                    "Passengers cannot contain null.", nameof(passengers));

            if (!positions.Contains(passenger.StopPosition))
                throw new InvalidOperationException(
                    $"Passenger boards at stop {passenger.StopPosition}, " +
                    "which is not part of this trip.");
        }

        RouteId = routeId;
        RouteName = routeName.Trim();
        RouteCode = routeCode?.Trim() ?? string.Empty;
        Shift = shift;
        ServiceDate = serviceDate;
        DriverProfileId = driverProfileId;
        DriverName = driverName?.Trim() ?? string.Empty;
        VehicleId = vehicleId;
        VehiclePlate = vehiclePlate?.Trim() ?? string.Empty;
        Status = ETripStatus.Scheduled;

        _stops.AddRange(orderedStops);
        _passengers.AddRange(boardings);
    }

    public TripId Id { get; private set; }

    public RouteId RouteId { get; private set; }

    public string RouteName { get; private set; } = string.Empty;

    public string RouteCode { get; private set; } = string.Empty;

    public ETripShift Shift { get; private set; }

    public DateOnly ServiceDate { get; private set; }

    public ETripStatus Status { get; private set; }

    public DriverProfileId DriverProfileId { get; private set; }

    public string DriverName { get; private set; } = string.Empty;

    public VehicleId? VehicleId { get; private set; }

    public string VehiclePlate { get; private set; } = string.Empty;

    public DateTimeOffset? StartedAt { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }

    public IReadOnlyCollection<TripStop> Stops => _stops.AsReadOnly();

    public IReadOnlyCollection<TripPassenger> Passengers => _passengers.AsReadOnly();

    /// <summary>
    /// Indicates whether the trip accepts no further change.
    /// </summary>
    public bool IsFinished =>
        Status is ETripStatus.Completed or ETripStatus.Cancelled;

    /// <summary>
    /// Determines whether the trip may move from its current state to another one.
    /// </summary>
    /// <param name="target">State being requested.</param>
    /// <returns>True when the transition is accepted.</returns>
    public bool CanTransitionTo(ETripStatus target) => Status switch
    {
        ETripStatus.Scheduled =>
            target is ETripStatus.InProgress or ETripStatus.Cancelled,
        ETripStatus.InProgress =>
            target is ETripStatus.Completed or ETripStatus.Cancelled,
        _ => false
    };

    /// <summary>
    /// Puts the vehicle on the road.
    /// </summary>
    public void Start()
    {
        if (!CanTransitionTo(ETripStatus.InProgress))
            throw new InvalidOperationException(
                $"A trip that is {Status} cannot be started.");

        Status = ETripStatus.InProgress;
        StartedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Closes the run once the driver worked through every stop.
    /// </summary>
    public void Complete()
    {
        if (!CanTransitionTo(ETripStatus.Completed))
            throw new InvalidOperationException(
                $"A trip that is {Status} cannot be completed.");

        if (_stops.Any(stop => stop.IsPending))
            throw new InvalidOperationException(
                "Every stop must be confirmed or skipped before completing the trip.");

        Status = ETripStatus.Completed;
        CompletedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Calls off the run.
    /// </summary>
    public void Cancel()
    {
        if (!CanTransitionTo(ETripStatus.Cancelled))
            throw new InvalidOperationException(
                $"A trip that is {Status} cannot be cancelled.");

        Status = ETripStatus.Cancelled;
        CompletedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Records that the vehicle served a stop.
    /// </summary>
    /// <param name="stopId">Identifier of the stop.</param>
    public void ConfirmStop(int stopId) => RequireRunningStop(stopId).Confirm();

    /// <summary>
    /// Records that the vehicle passed a stop without anyone boarding.
    /// </summary>
    /// <param name="stopId">Identifier of the stop.</param>
    public void SkipStop(int stopId) => RequireRunningStop(stopId).Skip();

    /// <summary>
    /// Applies the state the driver reported for one stop, by identifier.
    /// </summary>
    /// <param name="stopId">Identifier of the stop.</param>
    /// <param name="status">State reported for it.</param>
    public void ApplyStopStatus(int stopId, ETripStopStatus status) =>
        RequireRunningStop(stopId).ApplyStatus(status);

    /// <summary>
    /// Moves the trip to the state the driver reported, through the allowed transitions.
    /// </summary>
    /// <param name="status">State reported for the trip.</param>
    public void ApplyStatus(ETripStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        if (status == Status) return;

        switch (status)
        {
            case ETripStatus.InProgress:
                Start();
                break;
            case ETripStatus.Completed:
                Complete();
                break;
            case ETripStatus.Cancelled:
                Cancel();
                break;
            default:
                throw new InvalidOperationException(
                    $"A trip that is {Status} cannot go back to {status}.");
        }
    }

    /// <summary>
    /// Finds a stop of this trip by its identifier.
    /// </summary>
    /// <param name="stopId">Identifier of the stop.</param>
    /// <returns>The stop, or null when it does not belong to the trip.</returns>
    public TripStop? FindStop(int stopId) =>
        _stops.FirstOrDefault(stop => stop.Id == stopId);

    /// <summary>
    /// Lists the students expected at one stop.
    /// </summary>
    /// <param name="stopPosition">Position of the stop.</param>
    /// <returns>The passengers boarding there.</returns>
    public IEnumerable<TripPassenger> PassengersAt(int stopPosition) =>
        _passengers.Where(passenger => passenger.StopPosition == stopPosition);

    /// <summary>
    /// Determines whether a student travels on this trip.
    /// </summary>
    /// <param name="studentId">Identifier of the student.</param>
    /// <returns>True when the student is expected at one of the stops.</returns>
    public bool Carries(StudentId studentId) =>
        _passengers.Any(passenger => passenger.StudentId == studentId);

    /// <summary>
    /// Returns a stop of a trip that is on the road, or explains why it cannot be touched.
    /// </summary>
    private TripStop RequireRunningStop(int stopId)
    {
        if (Status != ETripStatus.InProgress)
            throw new InvalidOperationException(
                $"Stops can only be reported while the trip is in progress; this one is {Status}.");

        return FindStop(stopId)
               ?? throw new InvalidOperationException(
                   $"Stop {stopId} is not part of this trip.");
    }
}
