namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Commands;

/// <summary>
/// Request to close a finished run.
/// </summary>
/// <param name="TripId">Trip the command acts on.</param>
public record CompleteTripCommand(int TripId);
