namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Commands;

/// <summary>
/// Request to record that the vehicle passed a stop without anyone boarding.
/// </summary>
/// <param name="TripId">Trip the stop belongs to.</param>
/// <param name="StopId">Stop being reported.</param>
public record SkipTripStopCommand(int TripId, int StopId);
