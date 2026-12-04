using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.QueryServices;

/// <summary>
/// Default implementation of the <see cref="IUserQueryService" /> contract.
/// </summary>
/// <param name="userRepository">Repository for accessing account data.</param>
public class UserQueryService(IUserRepository userRepository) : IUserQueryService
{
    /// <inheritdoc />
    public async Task<IEnumerable<User>> Handle(
        GetAllUsersQuery query, CancellationToken cancellationToken)
    {
        return await userRepository.ListAsNoTrackingAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<User?> Handle(
        GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        return await userRepository.FindByIdAsNoTrackingAsync(
            new UserId(query.UserId), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<User?> Handle(
        GetUserByUsernameQuery query, CancellationToken cancellationToken)
    {
        return await userRepository.FindByUsernameAsNoTrackingAsync(
            query.Username, cancellationToken);
    }
}
