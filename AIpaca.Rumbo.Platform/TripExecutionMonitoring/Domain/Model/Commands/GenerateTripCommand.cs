namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Commands;

/// <summary>
/// Request to generate the run of a published route on a service date.
/// </summary>
/// <param name="RouteId">Route the trip comes from.</param>
/// <param name="ServiceDate">Day the trip runs.</param>
public record GenerateTripCommand(int RouteId, DateOnly ServiceDate);
