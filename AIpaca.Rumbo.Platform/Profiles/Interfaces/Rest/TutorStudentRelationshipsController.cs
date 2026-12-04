using AIpaca.Rumbo.Platform.Profiles.Application.CommandServices;
using AIpaca.Rumbo.Platform.Profiles.Application.QueryServices;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Errors;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.Profiles.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Resources;
using AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest.Transform;
using AIpaca.Rumbo.Platform.Shared.Application.Model;
using AIpaca.Rumbo.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace AIpaca.Rumbo.Platform.Profiles.Interfaces.Rest;

/// <summary>
/// Who may see which child.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[Tags("Tutor Student Relationships")]
public class TutorStudentRelationshipsController(
    ITutorStudentRelationshipCommandService commandService,
    ITutorStudentRelationshipQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory)
: ControllerBase
{
    /// <summary>
    /// Lists authorizations, optionally narrowed to one tutor or one student.
    /// </summary>
    /// <remarks>
    /// Revoked authorizations are listed too. This is the record of who could see a child and
    /// until when, and a list that hid the withdrawn ones would answer a question nobody asked.
    /// </remarks>
    [HttpGet]
    [EndpointSummary("List tutor-student authorizations")]
    [ProducesResponseType(typeof(IEnumerable<TutorStudentRelationshipResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRelationships(
        [FromQuery] int? tutorId,
        [FromQuery] int? studentId,
        CancellationToken cancellationToken)
    {
        IEnumerable<TutorStudentRelationship> relationships = tutorId.HasValue
            ? await queryService.Handle(
                new GetAllTutorStudentRelationshipsByTutorIdQuery(tutorId.Value), cancellationToken)
            : studentId.HasValue
                ? await queryService.Handle(
                    new GetAllTutorStudentRelationshipsByStudentIdQuery(studentId.Value), cancellationToken)
                : await queryService.Handle(
                    new GetAllTutorStudentRelationshipsQuery(), cancellationToken);

        return Ok(relationships.Select(TutorStudentRelationshipResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>
    /// Authorizes a tutor over a student.
    /// </summary>
    [HttpPost]
    [EndpointSummary("Authorize a tutor over a student")]
    [ProducesResponseType(typeof(TutorStudentRelationshipResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AuthorizeTutor(
        [FromBody] AuthorizeTutorStudentRelationshipResource resource,
        CancellationToken cancellationToken)
    {
        var command = AuthorizeTutorStudentRelationshipCommandFromResourceAssembler
            .ToCommandFromResource(resource);

        var result = await commandService.Handle(command, cancellationToken);

        return Respond(result, created =>
            CreatedAtAction(nameof(GetRelationships), new { },
                TutorStudentRelationshipResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }

    /// <summary>
    /// Withdraws an authorization.
    /// </summary>
    /// <remarks>
    /// The whole record travels in the body, as the screen holds it, and everything in it is
    /// ignored but the intent: a revocation is a state transition, not an edit, and the moment
    /// access was lost is the platform's to record and not the client's to supply.
    /// </remarks>
    [HttpPut("{relationshipId:int}")]
    [EndpointSummary("Revoke a tutor-student authorization")]
    [ProducesResponseType(typeof(TutorStudentRelationshipResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokeTutor(int relationshipId, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(
            new RevokeTutorStudentRelationshipByIdCommand(relationshipId), cancellationToken);

        return Respond(result, revoked =>
            Ok(TutorStudentRelationshipResourceFromEntityAssembler.ToResourceFromEntity(revoked)));
    }

    /// <summary>
    /// Turns the outcome of a command into the response for it.
    /// </summary>
    private IActionResult Respond(
        Result<TutorStudentRelationship> result,
        Func<TutorStudentRelationship, IActionResult> onSuccess)
    {
        if (result.IsSuccess) return onSuccess(result.Value!);

        var statusCode = result.Error switch
        {
            EProfileErrors.ProfileNotFound => StatusCodes.Status404NotFound,
            EProfileErrors.StudentNotFound => StatusCodes.Status404NotFound,
            EProfileErrors.RelationshipNotFound => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status400BadRequest,
        };

        return problemDetailsFactory.CreateProblemDetails(this, statusCode, result.Error, result.Message);
    }
}