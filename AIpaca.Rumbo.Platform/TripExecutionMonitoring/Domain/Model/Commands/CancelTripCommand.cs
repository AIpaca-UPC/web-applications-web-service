namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Commands;

/// <summary>
/// Request to call off a run.
/// </summary>
/// <param name="TripId">Trip the command acts on.</param>
public record CancelTripCommand(int TripId);
