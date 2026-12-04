namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest.Resources;

/// <summary>
/// State reported for one stop when the driver saves a trip.
/// </summary>
/// <param name="Id">Identifier of the stop.</param>
/// <param name="Status">State reported for it, as PENDING, CONFIRMED or SKIPPED.</param>
public record UpdateTripStopResource(
    int Id,
    string Status
);

/// <summary>
/// Body accepted when the driver advances a trip.
/// </summary>
/// <remarks>
/// A client may send the whole trip back, as the driver screen does; everything beyond the
/// state of the run and of its stops is ignored. The route name, the plate and the passengers
/// are copies taken when the trip was generated, and a record of what happened is not
/// something a later request gets to rewrite.
/// </remarks>
/// <param name="Status">State reported for the trip.</param>
/// <param name="Stops">States reported for its stops.</param>
public record UpdateTripResource(
    string? Status,
    IReadOnlyCollection<UpdateTripStopResource>? Stops
);
