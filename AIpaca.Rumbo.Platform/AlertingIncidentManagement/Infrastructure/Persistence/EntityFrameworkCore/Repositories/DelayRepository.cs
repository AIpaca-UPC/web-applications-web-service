using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Repositories;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Repository implementation for the Delay aggregate.
/// </summary>
/// <remarks>
///     The students a delay concerns are owned by it, so Entity Framework loads them with the
///     delay on every query; there is no Include to forget.
/// </remarks>
public class DelayRepository(AppDbContext context) : BaseRepository<Delay>(context), IDelayRepository
{
    public async Task<Delay?> FindByIdAsync(DelayId id, CancellationToken cancellationToken)
    {
        return await Context.Set<Delay>()
            .FirstOrDefaultAsync(delay => delay.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Delay>> ListNewestFirstAsync(CancellationToken cancellationToken)
    {
        return await Context.Set<Delay>()
            .AsNoTracking()
            .OrderByDescending(delay => delay.Id)
            .ToListAsync(cancellationToken);
    }
}