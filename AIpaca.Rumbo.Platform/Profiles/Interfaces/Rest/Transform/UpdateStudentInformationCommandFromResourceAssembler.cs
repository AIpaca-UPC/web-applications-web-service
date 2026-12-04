using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Transform;

public static class UpdateStudentInformationCommandFromResourceAssembler
{
    public static UpdateStudentInformationCommand ToCommandFromResource(int studentId, UpdateStudentResource resource)
    {
        return new UpdateStudentInformationCommand(
            new StudentId(studentId),
            resource.FirstName,
            resource.LastName,
            resource.BirthDate,
            resource.SchoolName,
            resource.Status);
    }
}
