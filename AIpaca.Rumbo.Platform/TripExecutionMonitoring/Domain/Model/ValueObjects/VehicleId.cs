using AIpaca.Rumbo.Platform.Shared.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;

/// <summary>
/// Represents the unique identifier of the vehicle serving a trip in the Trip Execution &amp; Monitoring bounded context.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct VehicleId(int Value) : IEntityId<int>
{
    public static implicit operator int(VehicleId id) => id.Value;

    public static implicit operator VehicleId(int value) => new(value);

    public override string ToString() => Value.ToString();
}