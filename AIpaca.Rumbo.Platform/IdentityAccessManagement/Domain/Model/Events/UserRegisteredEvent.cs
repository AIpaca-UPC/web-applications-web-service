using AIpaca.Rumbo.Platform.Shared.Domain.Model.Events;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Events;

/// <summary>Records that an account was registered.</summary>
/// <param name="UserId">Identifier assigned to the account.</param>
/// <param name="Username">Name the account signs in with.</param>
public record UserRegisteredEvent(UserId UserId, string Username) : IEvent;
