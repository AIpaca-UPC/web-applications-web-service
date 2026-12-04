namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest.Resources;

/// <summary>
/// Represents a student expected at a stop of a trip.
/// </summary>
/// <param name="Id">Identifier of the student in Profiles.</param>
/// <param name="FullName">Name presented on screen.</param>
public record TripPassengerResource(
    int Id,
    string FullName
);

/// <summary>
/// Represents an ordered stop of a trip in the API.
/// </summary>
/// <param name="Id">Identifier of the stop inside the trip.</param>
/// <param name="Position">Order of the stop along the trip, starting at one.</param>
/// <param name="Address">Street address where the vehicle stops.</param>
/// <param name="ScheduledTime">Time the vehicle is expected, when the route declares one.</param>
/// <param name="Status">State of the stop, as PENDING, CONFIRMED or SKIPPED.</param>
/// <param name="ConfirmedAt">Moment the stop was served or skipped.</param>
/// <param name="Students">Students expected to board there.</param>
public record TripStopResource(
    int Id,
    int Position,
    string Address,
    string? ScheduledTime,
    string Status,
    DateTimeOffset? ConfirmedAt,
    IReadOnlyCollection<TripPassengerResource> Students
);

/// <summary>
/// Represents a trip returned by the REST API.
/// </summary>
/// <param name="Id">Identifier of the trip.</param>
/// <param name="RouteId">Route the trip was generated from.</param>
/// <param name="RouteName">Name the route carried at generation time.</param>
/// <param name="RouteCode">Code the route carried at generation time.</param>
/// <param name="Shift">Shift of the run, as MORNING or AFTERNOON.</param>
/// <param name="ServiceDate">Day the trip runs, as yyyy-MM-dd.</param>
/// <param name="Status">State of the run, as SCHEDULED, IN_PROGRESS, COMPLETED or CANCELLED.</param>
/// <param name="DriverName">Driver responsible for the run.</param>
/// <param name="VehiclePlate">Plate of the vehicle serving the run.</param>
/// <param name="StartedAt">Moment the vehicle took the road.</param>
/// <param name="CompletedAt">Moment the run was closed.</param>
/// <param name="Stops">Stops of the trip, ordered by position.</param>
public record TripResource(
    int Id,
    int RouteId,
    string RouteName,
    string RouteCode,
    string Shift,
    string ServiceDate,
    string Status,
    string DriverName,
    string VehiclePlate,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    IReadOnlyCollection<TripStopResource> Stops
);
