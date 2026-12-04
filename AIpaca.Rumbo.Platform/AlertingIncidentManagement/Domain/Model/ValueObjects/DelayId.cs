using AIpaca.Rumbo.Platform.Shared.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

/// <summary>
/// Represents the unique identifier of a reported delay.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct DelayId(int Value) : IEntityId<int>
{
    public static implicit operator int(DelayId id) => id.Value;
    public static implicit operator DelayId(int value) => new(value);

    public override string ToString() => Value.ToString();
}