namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Commands;

/// <summary>
/// Request to put the vehicle on the road.
/// </summary>
/// <param name="TripId">Trip the command acts on.</param>
public record StartTripCommand(int TripId);
