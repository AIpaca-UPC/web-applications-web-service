using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.CommandServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Acl;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Acl;

/// <summary>
/// Default implementation of the <see cref="IIamContextFacade" /> contract.
/// </summary>
/// <param name="userCommandService">Write operations of this bounded context.</param>
/// <param name="userQueryService">Read operations of this bounded context.</param>
public class IamContextFacade(
    IUserCommandService userCommandService,
    IUserQueryService userQueryService) : IIamContextFacade
{
    /// <inheritdoc />
    public async Task<int> CreateUserAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        var result = await userCommandService.Handle(
            new SignUpCommand(username, password), cancellationToken);

        // Zero, and not an exception: the caller asked whether an account could be created,
        // and "the name is taken" is an answer to that question, not a fault.
        return result.IsFailure ? 0 : result.Value!.Id.Value;
    }

    /// <inheritdoc />
    public async Task<int> FetchUserIdByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        var user = await userQueryService.Handle(
            new GetUserByUsernameQuery(username), cancellationToken);

        return user?.Id.Value ?? 0;
    }

    /// <inheritdoc />
    public async Task<string> FetchUsernameByIdAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId < 1) return string.Empty;

        var user = await userQueryService.Handle(
            new GetUserByIdQuery(userId), cancellationToken);

        return user?.Username ?? string.Empty;
    }
}
