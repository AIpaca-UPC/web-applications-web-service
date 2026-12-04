using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Shared.Domain.Model.Aggregates.Internal;
using AIpaca.Rumbo.Platform.Shared.Domain.Model.Entities;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;

/// <summary>
/// Something that went wrong on the service and that someone has to deal with.
/// </summary>
/// <remarks>
/// An incident is open until it is resolved, and resolving it is final: once someone has
/// closed it, what it said is the record of what happened, so it can no longer be edited.
/// Opening a new incident is how a problem that comes back is reported.
/// </remarks>
public class Incident : AggregateRoot, IAuditableEntity
{
    public const int TitleMaxLength = 120;
    public const int MessageMaxLength = 1000;

    private readonly List<AffectedStudent> _affectedStudents = [];

    /// <summary>
    /// Constructor required by Entity Framework Core.
    /// </summary>
    private Incident()
    {
        Title = string.Empty;
        Message = string.Empty;
    }

    /// <summary>
    /// Opens an incident.
    /// </summary>
    /// <param name="command">Title, message, priority and students concerned.</param>
    public Incident(CreateIncidentCommand command) : this()
    {
        Write(command.Title, command.Message, command.Priority, command.StudentIds);
    }

    public IncidentId Id { get; private set; }

    public string Title { get; private set; }

    public string Message { get; private set; }

    public EAlertPriority Priority { get; private set; }

    /// <summary>
    /// Moment the incident was closed, or null while it is open.
    /// </summary>
    public DateTimeOffset? ResolvedAt { get; private set; }

    public bool IsResolved => ResolvedAt.HasValue;

    public IReadOnlyCollection<AffectedStudent> AffectedStudents => _affectedStudents.AsReadOnly();

    public DateTimeOffset? CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// Whether a title and a message are acceptable for an incident.
    /// </summary>
    public static bool HasValidContent(string? title, string? message) =>
        !string.IsNullOrWhiteSpace(title) && title.Trim().Length <= TitleMaxLength
        && !string.IsNullOrWhiteSpace(message) && message.Trim().Length <= MessageMaxLength;

    /// <summary>
    /// Rewrites what the incident says.
    /// </summary>
    /// <exception cref="InvalidOperationException">The incident is already resolved.</exception>
    public void Revise(string title, string message, EAlertPriority priority, IEnumerable<StudentId> studentIds)
    {
        if (IsResolved)
            throw new InvalidOperationException("A resolved incident cannot be edited.");

        Write(title, message, priority, studentIds);
    }

    /// <summary>
    /// Whether the incident already says exactly this.
    /// </summary>
    /// <remarks>
    /// A client sends the whole incident back when it resolves it. Telling an unchanged copy
    /// apart from an edit is what lets the platform accept the first and refuse the second
    /// once the incident is closed.
    /// </remarks>
    public bool Says(string title, string message, EAlertPriority priority, IEnumerable<StudentId> studentIds) =>
        Title == title.Trim()
        && Message == message.Trim()
        && Priority == priority
        && _affectedStudents.Select(student => student.StudentId).ToHashSet().SetEquals(studentIds);

    /// <summary>
    /// Closes the incident.
    /// </summary>
    /// <returns>True when this call is what closed it.</returns>
    public bool Resolve()
    {
        if (IsResolved) return false;

        ResolvedAt = DateTimeOffset.UtcNow;
        return true;
    }

    private void Write(string title, string message, EAlertPriority priority, IEnumerable<StudentId> studentIds)
    {
        if (!HasValidContent(title, message))
            throw new ArgumentException("An incident needs a title and a message within their limits.");

        Title = title.Trim();
        Message = message.Trim();
        Priority = priority;

        _affectedStudents.Clear();
        _affectedStudents.AddRange(studentIds.Distinct().Select(id => new AffectedStudent(id)));
    }
}