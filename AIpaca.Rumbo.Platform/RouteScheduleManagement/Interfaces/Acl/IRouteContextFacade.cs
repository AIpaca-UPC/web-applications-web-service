namespace AIpaca.Rumbo.Platform.RouteScheduleManagement.Interfaces.Acl;

/// <summary>
/// Ordered stop of a published route, as other bounded contexts read it.
/// </summary>
/// <param name="StopId">Identifier of the stop inside the route.</param>
/// <param name="Position">Order of the stop along the route, starting at one.</param>
/// <param name="Address">Street address where the vehicle stops.</param>
/// <param name="StudentId">Student assigned to the stop, when there is one.</param>
public record RouteStopSnapshot(
    int StopId,
    int Position,
    string Address,
    int? StudentId);

/// <summary>
/// Published route reduced to the primitives another bounded context needs.
/// </summary>
/// <remarks>
/// The snapshot carries no domain type of this context on purpose: a consumer that received a
/// <c>Route</c> would end up depending on the rules that govern it, and a trip must be able to
/// run long after the route it came from was reconfigured.
/// </remarks>
/// <param name="RouteId">Identifier of the route the trip comes from.</param>
/// <param name="Name">Name the driver gave the route.</param>
/// <param name="Code">Human-readable code generated for the route.</param>
/// <param name="Shift">Operational shift, as MORNING or AFTERNOON.</param>
/// <param name="DriverProfileId">Profile of the driver responsible for the route.</param>
/// <param name="VehicleId">Vehicle assigned to the route, when there is one.</param>
/// <param name="Stops">Stops of the route, ordered by position.</param>
public record PublishedRouteSnapshot(
    int RouteId,
    string Name,
    string Code,
    string Shift,
    int DriverProfileId,
    int? VehicleId,
    IReadOnlyCollection<RouteStopSnapshot> Stops);

/// <summary>
/// Anti-corruption layer exposing routes to the other bounded contexts.
/// </summary>
/// <remarks>
/// Trip Execution &amp; Monitoring needs to know what a published route looks like in order to
/// generate the run of a day, but it must not reach into this context's repositories. This
/// facade is the only door, and it answers in primitives.
/// </remarks>
public interface IRouteContextFacade
{
    /// <summary>
    /// Reads a published route, with its ordered stops and their assigned students.
    /// </summary>
    /// <param name="routeId">Identifier of the route.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The snapshot, or null when the route does not exist or is not published.</returns>
    Task<PublishedRouteSnapshot?> FetchPublishedRouteByIdAsync(
        int routeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the departure time declared for a route on a given day of the week.
    /// </summary>
    /// <param name="routeId">Identifier of the route.</param>
    /// <param name="dayOfWeek">Day the trip runs on.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The departure time, or null when the route does not operate that day.</returns>
    Task<TimeOnly?> FetchDepartureTimeAsync(
        int routeId,
        DayOfWeek dayOfWeek,
        CancellationToken cancellationToken = default);
}