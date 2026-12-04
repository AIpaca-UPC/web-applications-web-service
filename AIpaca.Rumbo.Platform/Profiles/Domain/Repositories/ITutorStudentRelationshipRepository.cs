using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.Profiles.Domain.Repositories;

/// <summary>
///   Repository interface for managing tutor-student authorizations.
/// </summary>
public interface ITutorStudentRelationshipRepository : IBaseRepository<TutorStudentRelationship>
{
    /// <summary>
    ///   Find an authorization by its unique identifier.
    /// </summary>
    Task<TutorStudentRelationship?> FindByIdAsync(
        TutorStudentRelationshipId id, CancellationToken cancellationToken);

    /// <summary>
    ///   List every authorization granted to one tutor, standing or withdrawn.
    /// </summary>
    Task<IEnumerable<TutorStudentRelationship>> ListByTutorIdAsync(
        ProfileId tutorId, CancellationToken cancellationToken);

    /// <summary>
    ///   List every authorization held over one student, standing or withdrawn.
    /// </summary>
    Task<IEnumerable<TutorStudentRelationship>> ListByStudentIdAsync(
        StudentId studentId, CancellationToken cancellationToken);

    /// <summary>
    ///   Find the standing authorization of one tutor over one student, if there is one.
    /// </summary>
    Task<TutorStudentRelationship?> FindActiveAsync(
        ProfileId tutorId, StudentId studentId, CancellationToken cancellationToken);
}