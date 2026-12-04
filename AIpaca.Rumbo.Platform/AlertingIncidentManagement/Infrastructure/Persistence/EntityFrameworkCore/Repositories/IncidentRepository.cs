using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Repositories;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Repository implementation for the Incident aggregate.
/// </summary>
/// <remarks>
///     The students an incident concerns are owned by it, so Entity Framework loads them with
///     the incident on every query; there is no Include to forget.
/// </remarks>
public class IncidentRepository(AppDbContext context) : BaseRepository<Incident>(context), IIncidentRepository
{
    public async Task<Incident?> FindByIdAsync(IncidentId id, CancellationToken cancellationToken)
    {
        return await Context.Set<Incident>()
            .FirstOrDefaultAsync(incident => incident.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Incident>> ListNewestFirstAsync(CancellationToken cancellationToken)
    {
        return await Context.Set<Incident>()
            .AsNoTracking()
            .OrderByDescending(incident => incident.Id)
            .ToListAsync(cancellationToken);
    }
}