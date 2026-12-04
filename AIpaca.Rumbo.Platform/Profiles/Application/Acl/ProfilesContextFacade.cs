using AIpaca.Rumbo.Platform.Profiles.Application.QueryServices;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Profiles.Interfaces.Acl;

namespace AIpaca.Rumbo.Platform.Profiles.Application.Acl;

/// <summary>
/// Default implementation of the <see cref="IProfilesContextFacade" /> contract.
/// </summary>
/// <param name="studentQueryService">Read operations over students.</param>
/// <param name="profileQueryService">Read operations over profiles.</param>
public class ProfilesContextFacade(
    IStudentQueryService studentQueryService,
    IProfileQueryService profileQueryService) : IProfilesContextFacade
{
    /// <inheritdoc />
    public async Task<string?> FetchStudentFullNameByIdAsync(
        int studentId,
        CancellationToken cancellationToken = default)
    {
        if (studentId < 1) return null;

        var student = await studentQueryService.Handle(
            new GetStudentByIdQuery(new StudentId(studentId)), cancellationToken);

        return student?.Name.FullName;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<int, string>> FetchStudentFullNamesByIdsAsync(
        IEnumerable<int> studentIds,
        CancellationToken cancellationToken = default)
    {
        var wanted = studentIds
            .Where(id => id > 0)
            .ToHashSet();

        if (wanted.Count == 0)
            return new Dictionary<int, string>();

        // One read of the catalogue beats one round trip per student: a trip names every
        // passenger of every stop, and that is a question about a set, not about one person.
        var students = await studentQueryService.Handle(
            new GetAllStudentsQuery(), cancellationToken);

        return students
            .Where(student => wanted.Contains(student.Id.Value))
            .ToDictionary(
                student => student.Id.Value,
                student => student.Name.FullName);
    }

    /// <inheritdoc />
    public async Task<string?> FetchProfileFullNameByIdAsync(
        int profileId,
        CancellationToken cancellationToken = default)
    {
        if (profileId < 1) return null;

        var profile = await profileQueryService.Handle(
            new GetProfileByIdQuery(new ProfileId(profileId)), cancellationToken);

        return profile?.Name.FullName;
    }

    /// <inheritdoc />
    public async Task<ProfileSnapshot?> FetchProfileByAccountIdAsync(
        int accountId,
        CancellationToken cancellationToken = default)
    {
        if (accountId < 1) return null;

        var profile = await profileQueryService.Handle(
            new GetProfileByAccountIdQuery(new AccountId(accountId)), cancellationToken);

        if (profile is null) return null;

        return new ProfileSnapshot(
            profile.Id.Value,
            profile.Name.FullName,
            profile.ProfileType.ToString().ToUpperInvariant());
    }
}