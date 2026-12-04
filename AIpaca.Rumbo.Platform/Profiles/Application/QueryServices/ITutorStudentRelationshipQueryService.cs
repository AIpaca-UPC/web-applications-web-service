using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Queries;

namespace AIpaca.Rumbo.Platform.Profiles.Application.QueryServices;

/// <summary>
///     Tutor-student relationship query service.
/// </summary>
public interface ITutorStudentRelationshipQueryService
{
    Task<IEnumerable<TutorStudentRelationship>> Handle(
        GetAllTutorStudentRelationshipsQuery query, CancellationToken cancellationToken);

    Task<IEnumerable<TutorStudentRelationship>> Handle(
        GetAllTutorStudentRelationshipsByTutorIdQuery query, CancellationToken cancellationToken);

    Task<IEnumerable<TutorStudentRelationship>> Handle(
        GetAllTutorStudentRelationshipsByStudentIdQuery query, CancellationToken cancellationToken);

    Task<TutorStudentRelationship?> Handle(
        GetActiveTutorStudentRelationshipByTutorIdAndStudentIdQuery query, CancellationToken cancellationToken);
}