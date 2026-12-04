using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Events;
using AIpaca.Rumbo.Platform.Shared.Application.Internal.EventHandlers;
using Cortex.Mediator.Notifications;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.EventHandlers;

/// <summary>
/// Records that an account was registered.
/// </summary>
/// <remarks>
/// The handler only writes to the log today, and that is the point: the aggregate announces
/// what happened without knowing who listens, so the day a welcome message or a default
/// profile has to be created, it is a new handler here and not a change to the sign-up.
/// </remarks>
/// <param name="logger">Where the event is recorded.</param>
public class UserRegisteredEventHandler(ILogger<UserRegisteredEventHandler> logger)
    : IEventHandler<UserRegisteredEvent>
{
    /// <inheritdoc />
    public Task Handle(
        UserRegisteredEvent notification,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Account registered for username {Username}.",
            notification.Username);

        return Task.CompletedTask;
    }
}
