namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Commands;

/// <summary>
/// Request to record that the vehicle served a stop.
/// </summary>
/// <param name="TripId">Trip the stop belongs to.</param>
/// <param name="StopId">Stop being reported.</param>
public record ConfirmTripStopCommand(int TripId, int StopId);
