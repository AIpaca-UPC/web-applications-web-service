using AIpaca.Rumbo.Platform.Shared.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;

/// <summary>
/// Represents the unique identifier of a student expected on a trip in the Trip Execution &amp; Monitoring bounded context.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct StudentId(int Value) : IEntityId<int>
{
    public static implicit operator int(StudentId id) => id.Value;

    public static implicit operator StudentId(int value) => new(value);

    public override string ToString() => Value.ToString();
}