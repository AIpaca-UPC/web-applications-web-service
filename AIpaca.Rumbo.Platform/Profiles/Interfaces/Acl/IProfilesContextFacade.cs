namespace AIpaca.Rumbo.Platform.Profiles.Interfaces.Acl;

/// <summary>
/// Profile reduced to the primitives another bounded context needs.
/// </summary>
/// <param name="ProfileId">Identifier of the profile.</param>
/// <param name="FullName">Name presented on screen.</param>
/// <param name="ProfileType">Role the person holds, as TUTOR or DRIVER.</param>
public record ProfileSnapshot(
    int ProfileId,
    string FullName,
    string ProfileType);

/// <summary>
/// Anti-corruption layer exposing people to the other bounded contexts.
/// </summary>
/// <remarks>
/// A trip names the students expected at each stop, but the identity of a student belongs
/// here. Other contexts therefore ask this facade for a name and keep a copy of it, instead
/// of holding a reference to a <c>Student</c> they do not own.
/// </remarks>
public interface IProfilesContextFacade
{
    /// <summary>
    /// Reads the display name of a student.
    /// </summary>
    /// <param name="studentId">Identifier of the student.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The full name, or null when no student carries that identifier.</returns>
    Task<string?> FetchStudentFullNameByIdAsync(
        int studentId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the display names of several students in one pass.
    /// </summary>
    /// <param name="studentIds">Identifiers of the students to name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A map from identifier to full name, holding only the students that exist.</returns>
    Task<IReadOnlyDictionary<int, string>> FetchStudentFullNamesByIdsAsync(
        IEnumerable<int> studentIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the display name of a profile.
    /// </summary>
    /// <param name="profileId">Identifier of the profile.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The full name, or null when no profile carries that identifier.</returns>
    Task<string?> FetchProfileFullNameByIdAsync(
        int profileId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the profile that belongs to an account.
    /// </summary>
    /// <remarks>
    /// Identity &amp; Access Management authenticates an account and knows nothing about roles.
    /// Whether that account drives a van or is a tutor waiting for one is a question about a
    /// person, and it is answered here.
    /// </remarks>
    /// <param name="accountId">Identifier of the authenticated account.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The profile, or null when the account has none yet.</returns>
    Task<ProfileSnapshot?> FetchProfileByAccountIdAsync(
        int accountId,
        CancellationToken cancellationToken = default);
}