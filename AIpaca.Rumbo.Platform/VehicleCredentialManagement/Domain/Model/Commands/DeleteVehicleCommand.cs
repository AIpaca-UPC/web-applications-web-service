namespace AIpaca.Rumbo.Platform.VehicleCredentialManagement.Domain.Model.Commands;

/// <summary>
/// Request to remove a vehicle from the fleet.
/// </summary>
/// <param name="VehicleId">Identifier of the vehicle.</param>
public record DeleteVehicleCommand(int VehicleId);