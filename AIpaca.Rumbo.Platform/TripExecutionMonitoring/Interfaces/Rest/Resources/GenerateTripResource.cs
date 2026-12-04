namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest.Resources;

/// <summary>
/// Body accepted when generating the run of a published route.
/// </summary>
/// <remarks>
/// Nothing else travels here: the name, the stops, the driver and the plate are read from the
/// route itself, so a client cannot invent a trip that no route backs.
/// </remarks>
/// <param name="RouteId">Published route the trip comes from.</param>
/// <param name="ServiceDate">Day the trip runs, as yyyy-MM-dd.</param>
public record GenerateTripResource(
    int RouteId,
    string ServiceDate
);
