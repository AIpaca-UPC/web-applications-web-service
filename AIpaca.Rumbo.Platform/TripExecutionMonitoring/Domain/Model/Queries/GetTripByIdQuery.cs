namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Queries;

/// <summary>Request for one trip.</summary>
/// <param name="TripId">Identifier of the trip.</param>
public record GetTripByIdQuery(int TripId);
