using AIpaca.Rumbo.Platform.Profiles.Application.CommandServices;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Errors;
using AIpaca.Rumbo.Platform.Profiles.Domain.Repositories;
using AIpaca.Rumbo.Platform.Shared.Application.Model;
using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.Profiles.Application.Internal.CommandServices;

/// <summary>
///     Tutor-student relationship command service.
/// </summary>
public class TutorStudentRelationshipCommandService(
    ITutorStudentRelationshipRepository relationshipRepository,
    IProfileRepository profileRepository,
    IStudentRepository studentRepository,
    IUnitOfWork unitOfWork) : ITutorStudentRelationshipCommandService
{
    public async Task<Result<TutorStudentRelationship>> Handle(
        AuthorizeTutorStudentRelationshipCommand command, CancellationToken cancellationToken)
    {
        // Both ends are checked before anything is written. An authorization that points at a
        // tutor or a child who does not exist is not a relationship, it is a dangling row.
        var tutor = await profileRepository.FindByIdAsync(command.TutorProfileId, cancellationToken);
        if (tutor is null)
            return Result<TutorStudentRelationship>.Failure(
                ProfileErrors.ProfileNotFound, EProfileErrors.ProfileNotFound);

        var student = await studentRepository.FindByIdAsync(command.StudentId, cancellationToken);
        if (student is null)
            return Result<TutorStudentRelationship>.Failure(
                ProfileErrors.StudentNotFound, EProfileErrors.StudentNotFound);

        // Granting the same access twice would leave two rows saying the same thing, and
        // revoking one of them would not take the access away.
        var standing = await relationshipRepository.FindActiveAsync(
            command.TutorProfileId, command.StudentId, cancellationToken);
        if (standing is not null) return Result<TutorStudentRelationship>.Success(standing);

        var relationship = new TutorStudentRelationship(command);
        await relationshipRepository.AddAsync(relationship, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<TutorStudentRelationship>.Success(relationship);
    }

    public async Task<Result<TutorStudentRelationship>> Handle(
        RevokeTutorStudentRelationshipCommand command, CancellationToken cancellationToken)
    {
        var relationship = await relationshipRepository.FindActiveAsync(
            command.TutorProfileId, command.StudentId, cancellationToken);

        return await RevokeAsync(relationship, cancellationToken);
    }

    public async Task<Result<TutorStudentRelationship>> Handle(
        RevokeTutorStudentRelationshipByIdCommand command, CancellationToken cancellationToken)
    {
        var relationship = await relationshipRepository.FindByIdAsync(
            command.RelationshipId, cancellationToken);

        return await RevokeAsync(relationship, cancellationToken);
    }

    /// <summary>
    /// Withdraws an authorization that was already located, whichever way it was found.
    /// </summary>
    /// <remarks>
    /// Revoking one that is already revoked is reported as success and writes nothing: the
    /// caller asked for this tutor to lose access, and this tutor has no access. Answering
    /// with an error would make a screen show a failure for a state it wanted.
    /// </remarks>
    private async Task<Result<TutorStudentRelationship>> RevokeAsync(
        TutorStudentRelationship? relationship, CancellationToken cancellationToken)
    {
        if (relationship is null)
            return Result<TutorStudentRelationship>.Failure(
                ProfileErrors.RelationshipNotFound, EProfileErrors.RelationshipNotFound);

        if (!relationship.Revoke()) return Result<TutorStudentRelationship>.Success(relationship);

        relationshipRepository.Update(relationship);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<TutorStudentRelationship>.Success(relationship);
    }
}