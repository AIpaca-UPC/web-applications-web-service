using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Shared.Domain.Model.Aggregates.Internal;
using AIpaca.Rumbo.Platform.Shared.Domain.Model.Entities;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;

/// <summary>
/// Notice that the service is running late.
/// </summary>
/// <remarks>
/// Unlike an incident, a delay is not something to resolve: it is true until the bus
/// arrives, and then it stops mattering. So it can be corrected while it is current, and it
/// has no closed state.
/// </remarks>
public class Delay : AggregateRoot, IAuditableEntity
{
    public const int CauseMaxLength = 500;

    private readonly List<AffectedStudent> _affectedStudents = [];

    /// <summary>
    /// Constructor required by Entity Framework Core.
    /// </summary>
    private Delay()
    {
        Cause = string.Empty;
    }

    /// <summary>
    /// Reports a delay.
    /// </summary>
    /// <param name="command">Cause, priority, magnitude and students concerned.</param>
    public Delay(CreateDelayCommand command) : this()
    {
        Revise(command.Cause, command.Priority, command.Magnitude, command.StudentIds);
    }

    public DelayId Id { get; private set; }

    public string Cause { get; private set; }

    public EAlertPriority Priority { get; private set; }

    public EDelayMagnitude Magnitude { get; private set; }

    public IReadOnlyCollection<AffectedStudent> AffectedStudents => _affectedStudents.AsReadOnly();

    public DateTimeOffset? CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// Whether a cause is acceptable for a delay.
    /// </summary>
    public static bool HasValidCause(string? cause) =>
        !string.IsNullOrWhiteSpace(cause) && cause.Trim().Length <= CauseMaxLength;

    /// <summary>
    /// Corrects what the delay says.
    /// </summary>
    public void Revise(string cause, EAlertPriority priority, EDelayMagnitude magnitude, IEnumerable<StudentId> studentIds)
    {
        if (!HasValidCause(cause))
            throw new ArgumentException("A delay needs a cause within its limit.");

        Cause = cause.Trim();
        Priority = priority;
        Magnitude = magnitude;

        _affectedStudents.Clear();
        _affectedStudents.AddRange(studentIds.Distinct().Select(id => new AffectedStudent(id)));
    }
}