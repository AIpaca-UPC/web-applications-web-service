using AIpaca.Rumbo.Platform.Shared.Application.Model;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Model;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Commands;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.CommandServices;

/// <summary>
/// Handles the commands of the Identity &amp; Access Management bounded context.
/// </summary>
public interface IUserCommandService
{
    Task<Result<User>> Handle(SignUpCommand command, CancellationToken cancellationToken);

    Task<Result<AuthenticatedAccount>> Handle(SignInCommand command, CancellationToken cancellationToken);

    Task<Result<User>> Handle(ChangePasswordCommand command, CancellationToken cancellationToken);
}
