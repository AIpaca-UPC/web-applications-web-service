using AIpaca.Rumbo.Platform.Shared.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

/// <summary>
/// Represents the unique identifier of an incident.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct IncidentId(int Value) : IEntityId<int>
{
    public static implicit operator int(IncidentId id) => id.Value;
    public static implicit operator IncidentId(int value) => new(value);

    public override string ToString() => Value.ToString();
}