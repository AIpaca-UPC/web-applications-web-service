using AIpaca.Rumbo.Platform.Shared.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.ValueObjects;

/// <summary>
/// Represents the unique identifier of a user account.
/// </summary>
/// <remarks>
/// A profile in Profiles &amp; Relationship Management points back at this value through its
/// account identifier: this context knows who may sign in, and that one knows who they are.
/// </remarks>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct UserId(int Value) : IEntityId<int>
{
    public static implicit operator int(UserId id) => id.Value;

    public static implicit operator UserId(int value) => new(value);

    public override string ToString() => Value.ToString();
}
