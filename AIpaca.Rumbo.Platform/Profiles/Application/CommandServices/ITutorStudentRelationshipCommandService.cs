using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.Shared.Application.Model;

namespace AIpaca.Rumbo.Platform.Profiles.Application.CommandServices;

/// <summary>
///     Tutor-student relationship command service.
/// </summary>
public interface ITutorStudentRelationshipCommandService
{
    Task<Result<TutorStudentRelationship>> Handle(
        AuthorizeTutorStudentRelationshipCommand command, CancellationToken cancellationToken);

    Task<Result<TutorStudentRelationship>> Handle(
        RevokeTutorStudentRelationshipCommand command, CancellationToken cancellationToken);

    Task<Result<TutorStudentRelationship>> Handle(
        RevokeTutorStudentRelationshipByIdCommand command, CancellationToken cancellationToken);
}