using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Entities;

/// <summary>
/// Student a report concerns.
/// </summary>
/// <remarks>
/// It belongs to the report that names it and has no life of its own: it is created and
/// discarded with that report, which is why it carries no domain identity and only a key
/// for the table it is stored in.
/// </remarks>
public class AffectedStudent
{
    /// <summary>
    /// Constructor required by Entity Framework Core.
    /// </summary>
    private AffectedStudent()
    {
    }

    /// <summary>
    /// Names a student as concerned by a report.
    /// </summary>
    /// <param name="studentId">Identifier of the student in Profiles.</param>
    public AffectedStudent(StudentId studentId)
    {
        if (studentId.Value < 1)
            throw new ArgumentOutOfRangeException(nameof(studentId));

        StudentId = studentId;
    }

    public int Id { get; private set; }

    public StudentId StudentId { get; private set; }
}