using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// Repository implementation for the User aggregate, using Entity Framework Core.
/// </summary>
/// <param name="context">The application database context.</param>
public class UserRepository(AppDbContext context)
    : BaseRepository<User>(context), IUserRepository
{
    /// <inheritdoc />
    public async Task<User?> FindByUsernameAsync(
        string username, CancellationToken cancellationToken = default)
    {
        var normalized = Normalize(username);

        return await Context.Set<User>()
            .FirstOrDefaultAsync(user => user.Username == normalized, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<User?> FindByUsernameAsNoTrackingAsync(
        string username, CancellationToken cancellationToken = default)
    {
        var normalized = Normalize(username);

        return await Context.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Username == normalized, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<User?> FindByIdAsync(
        UserId id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<User>()
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<User?> FindByIdAsNoTrackingAsync(
        UserId id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByUsernameAsync(
        string username, CancellationToken cancellationToken = default)
    {
        var normalized = Normalize(username);

        return await Context.Set<User>()
            .AnyAsync(user => user.Username == normalized, cancellationToken);
    }

    /// <summary>
    /// Matches the normalization the aggregate applies, so a lookup finds what a sign-up stored.
    /// </summary>
    private static string Normalize(string username) =>
        (username ?? string.Empty).Trim().ToLowerInvariant();
}
