using AIpaca.Rumbo.Platform.Shared.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;

/// <summary>
/// Represents the unique identifier of the route a trip runs in the Trip Execution &amp; Monitoring bounded context.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct RouteId(int Value) : IEntityId<int>
{
    public static implicit operator int(RouteId id) => id.Value;

    public static implicit operator RouteId(int value) => new(value);

    public override string ToString() => Value.ToString();
}