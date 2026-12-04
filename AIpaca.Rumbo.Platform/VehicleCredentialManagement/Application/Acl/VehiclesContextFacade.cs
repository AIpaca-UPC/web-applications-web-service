using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Interfaces.Acl;

namespace AIpaca.Rumbo.Platform.VehicleCredentialManagement.Application.Acl;

/// <summary>
/// Default implementation of the <see cref="IVehiclesContextFacade" /> contract.
/// </summary>
/// <param name="vehicleQueryService">Read operations of this bounded context.</param>
public class VehiclesContextFacade(IVehicleQueryService vehicleQueryService) : IVehiclesContextFacade
{
    /// <inheritdoc />
    public async Task<VehicleSnapshot?> FetchVehicleByIdAsync(
        int vehicleId,
        CancellationToken cancellationToken = default)
    {
        if (vehicleId < 1) return null;

        var vehicle = await vehicleQueryService.Handle(
            new GetVehicleByIdQuery(vehicleId), cancellationToken);

        if (vehicle is null) return null;

        return new VehicleSnapshot(
            vehicle.Id.Value,
            vehicle.Plate.Value,
            vehicle.DriverName,
            vehicle.Status.ToString().ToUpperInvariant());
    }
}