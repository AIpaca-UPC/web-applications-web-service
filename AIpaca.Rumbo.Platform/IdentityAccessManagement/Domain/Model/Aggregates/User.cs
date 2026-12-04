using System.Text.Json.Serialization;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Events;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;

/// <summary>
/// Aggregate root representing an account that may sign in to the platform.
/// </summary>
/// <remarks>
/// This context answers one question: is this person who they claim to be. What they are
/// allowed to do afterwards depends on their profile, which belongs to Profiles &amp;
/// Relationship Management and points back here through its account identifier.
///
/// The password never lives in the aggregate: only the hash does, and it never leaves it
/// either, because the property is kept out of every serialized response.
/// </remarks>
public partial class User : AggregateRoot
{
    /// <summary>
    /// Constructor required by Entity Framework Core.
    /// </summary>
    private User()
    {
    }

    /// <summary>
    /// Registers an account.
    /// </summary>
    /// <param name="username">Name the person signs in with.</param>
    /// <param name="passwordHash">Hash of the password, produced by the hashing service.</param>
    /// <exception cref="ArgumentException">When the username or the hash is blank.</exception>
    public User(string username, string passwordHash)
    {
        Username = NormalizeUsername(username);

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException(
                "Password hash cannot be blank.", nameof(passwordHash));

        PasswordHash = passwordHash;

        AddDomainEvent(new UserRegisteredEvent(Id, Username));
    }

    public UserId Id { get; private set; }

    public string Username { get; private set; } = string.Empty;

    /// <summary>
    /// Hash of the password in force. It is never exposed by the API.
    /// </summary>
    [JsonIgnore]
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>
    /// Renames the account.
    /// </summary>
    /// <param name="username">New name the person signs in with.</param>
    /// <returns>The same account, renamed.</returns>
    public User UpdateUsername(string username)
    {
        Username = NormalizeUsername(username);
        return this;
    }

    /// <summary>
    /// Replaces the stored hash.
    /// </summary>
    /// <param name="passwordHash">Hash of the new password.</param>
    /// <returns>The same account, with the new hash.</returns>
    /// <exception cref="ArgumentException">When the hash is blank.</exception>
    public User UpdatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException(
                "Password hash cannot be blank.", nameof(passwordHash));

        PasswordHash = passwordHash;
        return this;
    }

    /// <summary>
    /// Trims the username and lowers its case, so that one person is one account.
    /// </summary>
    /// <remarks>
    /// Without this, <c>Tutor.Demo</c> and <c>tutor.demo</c> would be two accounts, and the
    /// uniqueness check would let the second one through.
    /// </remarks>
    private static string NormalizeUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException(
                "Username cannot be blank.", nameof(username));

        var normalized = username.Trim().ToLowerInvariant();

        if (normalized.Length < 3)
            throw new ArgumentException(
                "Username must be at least 3 characters long.", nameof(username));

        return normalized;
    }
}
