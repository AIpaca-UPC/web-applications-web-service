namespace AIpaca.Rumbo.Platform.VehicleCredentialManagement.Interfaces.Acl;

/// <summary>
/// Vehicle reduced to the primitives another bounded context needs.
/// </summary>
/// <param name="VehicleId">Identifier of the vehicle.</param>
/// <param name="LicensePlate">Plate as it is painted on the vehicle.</param>
/// <param name="DriverName">Name of the driver who operates it.</param>
/// <param name="Status">Operational status, as ACTIVE, INACTIVE or MAINTENANCE.</param>
public record VehicleSnapshot(
    int VehicleId,
    string LicensePlate,
    string DriverName,
    string Status);

/// <summary>
/// Anti-corruption layer exposing vehicles to the other bounded contexts.
/// </summary>
/// <remarks>
/// A trip shows the plate and the driver on the screen the tutor is watching. Those values
/// belong to this context, so a consumer reads them here once, when the trip is generated,
/// and keeps the copy: what the tutor saw that morning must not change because the vehicle
/// was later repainted or retired.
/// </remarks>
public interface IVehiclesContextFacade
{
    /// <summary>
    /// Reads a vehicle by its identifier.
    /// </summary>
    /// <param name="vehicleId">Identifier of the vehicle.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The snapshot, or null when no vehicle carries that identifier.</returns>
    Task<VehicleSnapshot?> FetchVehicleByIdAsync(
        int vehicleId,
        CancellationToken cancellationToken = default);
}