using AIpaca.Rumbo.Platform.Profiles.Application.CommandServices;
using AIpaca.Rumbo.Platform.Profiles.Application.QueryServices;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Errors;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Resources;
using AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Transform;
using AIpaca.Rumbo.Platform.Resources.Errors;
using AIpaca.Rumbo.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[Tags("Students")]
public class StudentsController(
    IStudentCommandService studentCommandService,
    IStudentQueryService studentQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
: ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    [HttpGet("{studentId:int}")]
    [EndpointSummary("Get a student by Id")]
    [EndpointDescription("Get a student by Id its unique identifier")]
    [ProducesResponseType(typeof(StudentResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStudentById(int studentId, CancellationToken cancellationToken)
    {
        var getStudentByIdQuery = new GetStudentByIdQuery(studentId);
        var student = await studentQueryService.Handle(getStudentByIdQuery, cancellationToken);

        return ProfilesActionsResultAssembler.ToActionResultFromGetStudentByIdResult(
            this, student, _errorLocalizer, _problemDetailsFactory,
            foundStudent => Ok(StudentResourceFromEntityAssembler.ToResourceFromEntity(foundStudent)));
    }
    
    [HttpGet]
    [EndpointSummary("Get all students")]
    [EndpointDescription("Get all students")]
    [ProducesResponseType(typeof(IEnumerable<StudentResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllStudents(CancellationToken cancellationToken)
    {
        var getAllStudentsQuery = new GetAllStudentsQuery();
        var students = await studentQueryService.Handle(getAllStudentsQuery, cancellationToken);
        var studentResources = students.Select(StudentResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(studentResources);
    }
    
    [HttpGet("tutors/{tutorId:int}")]
    [EndpointSummary("Get all students by tutor Id")]
    [EndpointDescription("Get all students for which the tutor has an authorized relationship")]
    [ProducesResponseType(typeof(IEnumerable<StudentResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllStudentsByTutorId(int tutorId, CancellationToken cancellationToken)
    {
        var getAllStudentsByTutorIdQuery = new GetAllStudentsByTutorIdQuery(tutorId);
        var students = await studentQueryService.Handle(getAllStudentsByTutorIdQuery, cancellationToken);
        var studentResources = students.Select(StudentResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(studentResources);
    }
    
    [HttpPost]
    [EndpointSummary("Register student")]
    [EndpointDescription("Register student")]
    [ProducesResponseType(typeof(StudentResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterStudent(RegisterStudentResource resource, CancellationToken cancellationToken)
    {
        var registerStudentCommand = RegisterStudentCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await studentCommandService.Handle(registerStudentCommand, cancellationToken);
        
        return ProfilesActionsResultAssembler.ToActionResultFromRegisterStudentResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            registeredStudent => CreatedAtAction(nameof(GetStudentById), new { studentId = registeredStudent.Id }, 
                StudentResourceFromEntityAssembler.ToResourceFromEntity(registeredStudent)));
    }

    [HttpPut("{studentId:int}")]
    [EndpointSummary("Update a student")]
    [EndpointDescription("Correct the details of a student. A student is not deleted here: removing a child's data goes through a data deletion request.")]
    [ProducesResponseType(typeof(StudentResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStudent(int studentId, UpdateStudentResource resource, CancellationToken cancellationToken)
    {
        var command = UpdateStudentInformationCommandFromResourceAssembler.ToCommandFromResource(studentId, resource);
        var result = await studentCommandService.Handle(command, cancellationToken);

        if (result.IsSuccess)
            return Ok(StudentResourceFromEntityAssembler.ToResourceFromEntity(result.Value!));

        var statusCode = result.Error is EProfileErrors.StudentNotFound
            ? StatusCodes.Status404NotFound
            : StatusCodes.Status400BadRequest;
        return _problemDetailsFactory.CreateProblemDetails(this, statusCode, result.Error,
            statusCode == StatusCodes.Status404NotFound
                ? $"No student was found with identifier {studentId}."
                : "A student needs a first and a last name of up to 40 characters, a school and a birth date in the past.");
    }
}
