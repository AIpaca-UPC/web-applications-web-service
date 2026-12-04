using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;

/// <summary>
/// Student expected at a stop of a trip, as this context knows them.
/// </summary>
/// <remarks>
/// The identity of a student belongs to Profiles &amp; Relationship Management; this context
/// holds a copy of the name taken when the trip was generated, so the list a tutor reads is
/// the one that was true that morning. The passenger hangs from the trip and carries the stop
/// it boards at, which is the same shape the route uses for its assignments.
/// </remarks>
public class TripPassenger
{
    /// <summary>
    /// Constructor required by Entity Framework Core.
    /// </summary>
    private TripPassenger()
    {
    }

    /// <summary>
    /// Records a student as expected at a stop of this trip.
    /// </summary>
    /// <param name="stopPosition">Position of the stop the student boards at.</param>
    /// <param name="studentId">Identifier of the student in Profiles.</param>
    /// <param name="fullName">Name to present on screen.</param>
    public TripPassenger(int stopPosition, StudentId studentId, string fullName)
    {
        if (stopPosition < 1)
            throw new ArgumentOutOfRangeException(nameof(stopPosition));

        if (studentId.Value < 1)
            throw new ArgumentOutOfRangeException(nameof(studentId));

        StopPosition = stopPosition;
        StudentId = studentId;
        FullName = string.IsNullOrWhiteSpace(fullName)
            ? $"Student {studentId.Value}"
            : fullName.Trim();
    }

    public int Id { get; private set; }

    /// <summary>
    /// Position of the stop this student boards at.
    /// </summary>
    /// <remarks>
    /// Stops are referenced by position and not by identifier because both are created in the
    /// same write: the stop has no identifier yet when the passenger is attached to it.
    /// </remarks>
    public int StopPosition { get; private set; }

    public StudentId StudentId { get; private set; }

    public string FullName { get; private set; } = string.Empty;
}
