using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace AIpaca.Rumbo.Platform.Profiles.Domain.Model.Aggregates;

public partial class Student : AggregateRoot
{
    public Student()
    {
        Name = new PersonName();
    }
    
    public Student(string firstName, string lastName, DateOnly birthdate, string schoolName)
    {
        Name = new PersonName(firstName, lastName);
        BirthDate = birthdate;
        SchoolName = schoolName;
        Status = EStudentStatus.Active;
    }
    
    public Student(RegisterStudentCommand command)
    {
        Name = new PersonName(command.FirstName, command.LastName);
        BirthDate = command.BirthDate;
        SchoolName = command.SchoolName;
        Status = EStudentStatus.Active;
    }

    public StudentId Id { get; private set; }
    
    public PersonName Name { get; private set; }
    public DateOnly BirthDate { get; private set; }
    public string SchoolName { get; private set; }
    public EStudentStatus Status { get; private set; }
    
    public string FullName => Name.FullName;

    /// <summary>
    /// Longest first or last name the student record stores.
    /// </summary>
    public const int NameMaxLength = 40;

    /// <summary>
    /// Whether the details of a student are acceptable.
    /// </summary>
    public static bool HasValidInformation(string? firstName, string? lastName, DateOnly birthDate, string? schoolName) =>
        !string.IsNullOrWhiteSpace(firstName) && firstName.Trim().Length <= NameMaxLength
        && !string.IsNullOrWhiteSpace(lastName) && lastName.Trim().Length <= NameMaxLength
        && !string.IsNullOrWhiteSpace(schoolName)
        && birthDate < DateOnly.FromDateTime(DateTime.UtcNow);

    /// <summary>
    /// Corrects what is known about the student.
    /// </summary>
    /// <remarks>
    /// A student is never deleted through this context: removing a child's data is a request
    /// that a tutor files and that is approved, which is what DataDeletionRequest models.
    /// Marking the student inactive is how the service stops counting on them meanwhile.
    /// </remarks>
    /// <exception cref="ArgumentException">The details are not acceptable.</exception>
    public void UpdateInformation(string firstName, string lastName, DateOnly birthDate, string schoolName, EStudentStatus status)
    {
        if (!HasValidInformation(firstName, lastName, birthDate, schoolName))
            throw new ArgumentException("A student needs a name, a school and a birth date in the past.");

        Name = new PersonName(firstName.Trim(), lastName.Trim());
        BirthDate = birthDate;
        SchoolName = schoolName.Trim();
        Status = status;
    }
}