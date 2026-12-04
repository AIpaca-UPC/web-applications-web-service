namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Queries;

/// <summary>Request for the trips that run on one day.</summary>
/// <param name="ServiceDate">Day the trips run.</param>
public record GetTripsByServiceDateQuery(DateOnly ServiceDate);
