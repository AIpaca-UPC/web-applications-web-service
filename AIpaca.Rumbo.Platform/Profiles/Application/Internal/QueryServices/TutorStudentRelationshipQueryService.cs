using AIpaca.Rumbo.Platform.Profiles.Application.QueryServices;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.Profiles.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.Profiles.Application.Internal.QueryServices;

/// <summary>
///     Tutor-student relationship query service.
/// </summary>
public class TutorStudentRelationshipQueryService(
    ITutorStudentRelationshipRepository relationshipRepository) : ITutorStudentRelationshipQueryService
{
    public async Task<IEnumerable<TutorStudentRelationship>> Handle(
        GetAllTutorStudentRelationshipsQuery query, CancellationToken cancellationToken)
    {
        return await relationshipRepository.ListAsNoTrackingAsync(cancellationToken);
    }

    public async Task<IEnumerable<TutorStudentRelationship>> Handle(
        GetAllTutorStudentRelationshipsByTutorIdQuery query, CancellationToken cancellationToken)
    {
        return await relationshipRepository.ListByTutorIdAsync(query.TutorId, cancellationToken);
    }

    public async Task<IEnumerable<TutorStudentRelationship>> Handle(
        GetAllTutorStudentRelationshipsByStudentIdQuery query, CancellationToken cancellationToken)
    {
        return await relationshipRepository.ListByStudentIdAsync(query.StudentId, cancellationToken);
    }

    public async Task<TutorStudentRelationship?> Handle(
        GetActiveTutorStudentRelationshipByTutorIdAndStudentIdQuery query, CancellationToken cancellationToken)
    {
        return await relationshipRepository.FindActiveAsync(query.TutorId, query.StudentId, cancellationToken);
    }
}