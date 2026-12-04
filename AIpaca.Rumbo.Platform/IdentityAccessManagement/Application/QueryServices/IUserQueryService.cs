using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Queries;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.QueryServices;

/// <summary>
/// Defines read operations for the Identity &amp; Access Management context.
/// </summary>
public interface IUserQueryService
{
    Task<IEnumerable<User>> Handle(GetAllUsersQuery query, CancellationToken cancellationToken);

    Task<User?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken);

    Task<User?> Handle(GetUserByUsernameQuery query, CancellationToken cancellationToken);
}
