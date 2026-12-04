using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Profiles.Domain.Repositories;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AIpaca.Rumbo.Platform.Profiles.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class TutorStudentRelationshipRepository(AppDbContext context)
: BaseRepository<TutorStudentRelationship>(context), ITutorStudentRelationshipRepository
{
    public async Task<TutorStudentRelationship?> FindByIdAsync(
        TutorStudentRelationshipId id, CancellationToken cancellationToken)
    {
        return await Context.Set<TutorStudentRelationship>()
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<TutorStudentRelationship>> ListByTutorIdAsync(
        ProfileId tutorId, CancellationToken cancellationToken)
    {
        return await Context.Set<TutorStudentRelationship>()
            .AsNoTracking()
            .Where(r => r.TutorProfileId == tutorId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TutorStudentRelationship>> ListByStudentIdAsync(
        StudentId studentId, CancellationToken cancellationToken)
    {
        return await Context.Set<TutorStudentRelationship>()
            .AsNoTracking()
            .Where(r => r.StudentId == studentId)
            .ToListAsync(cancellationToken);
    }

    public async Task<TutorStudentRelationship?> FindActiveAsync(
        ProfileId tutorId, StudentId studentId, CancellationToken cancellationToken)
    {
        return await Context.Set<TutorStudentRelationship>()
            .FirstOrDefaultAsync(
                r => r.TutorProfileId == tutorId
                     && r.StudentId == studentId
                     && r.AuthorizationStatus == EAuthorizationStatus.Authorized,
                cancellationToken);
    }
}