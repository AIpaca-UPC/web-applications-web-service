namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Queries;

/// <summary>Request for the trips a driver is responsible for.</summary>
/// <param name="DriverProfileId">Identifier of the driver profile.</param>
public record GetTripsByDriverProfileIdQuery(int DriverProfileId);
