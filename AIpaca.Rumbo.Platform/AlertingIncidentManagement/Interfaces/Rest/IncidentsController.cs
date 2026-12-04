using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.CommandServices;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Errors;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Resources;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest.Transform;
using AIpaca.Rumbo.Platform.Shared.Application.Model;
using AIpaca.Rumbo.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Interfaces.Rest;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[Tags("Incidents")]
public class IncidentsController(
    IIncidentCommandService commandService,
    IIncidentQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory)
: ControllerBase
{
    [HttpGet]
    [EndpointSummary("List incidents")]
    [ProducesResponseType(typeof(IEnumerable<IncidentResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetIncidents(CancellationToken cancellationToken)
    {
        var incidents = await queryService.Handle(new GetAllIncidentsQuery(), cancellationToken);
        return Ok(incidents.Select(IncidentResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{incidentId:int}")]
    [EndpointSummary("Get incident by id")]
    [ProducesResponseType(typeof(IncidentResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetIncidentById(int incidentId, CancellationToken cancellationToken)
    {
        var incident = await queryService.Handle(new GetIncidentByIdQuery(incidentId), cancellationToken);
        if (incident is null)
            return problemDetailsFactory.CreateProblemDetails(this, StatusCodes.Status404NotFound,
                AlertingError.IncidentNotFound, $"No incident was found with identifier {incidentId}.");

        return Ok(IncidentResourceFromEntityAssembler.ToResourceFromEntity(incident));
    }

    [HttpPost]
    [EndpointSummary("Create incident")]
    [ProducesResponseType(typeof(IncidentResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateIncident(
        [FromBody] CreateIncidentResource resource, CancellationToken cancellationToken)
    {
        var command = IncidentCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await commandService.Handle(command, cancellationToken);

        return Respond(result, created =>
            CreatedAtAction(nameof(GetIncidentById), new { incidentId = created.Id.Value },
                IncidentResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }

    [HttpPut("{incidentId:int}")]
    [EndpointSummary("Update incident")]
    [ProducesResponseType(typeof(IncidentResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateIncident(
        int incidentId, [FromBody] UpdateIncidentResource resource, CancellationToken cancellationToken)
    {
        var command = IncidentCommandFromResourceAssembler.ToCommandFromResource(incidentId, resource);
        var result = await commandService.Handle(command, cancellationToken);

        return Respond(result, updated => Ok(IncidentResourceFromEntityAssembler.ToResourceFromEntity(updated)));
    }

    [HttpDelete("{incidentId:int}")]
    [EndpointSummary("Delete incident")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteIncident(int incidentId, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(new DeleteIncidentCommand(incidentId), cancellationToken);
        return Respond(result, _ => NoContent());
    }

    /// <summary>
    /// Turns the outcome of a command into the response for it.
    /// </summary>
    private IActionResult Respond(Result<Incident> result, Func<Incident, IActionResult> onSuccess)
    {
        if (result.IsSuccess) return onSuccess(result.Value!);

        var statusCode = result.Error switch
        {
            AlertingError.IncidentNotFound => StatusCodes.Status404NotFound,
            AlertingError.InvalidIncidentData => StatusCodes.Status400BadRequest,
            AlertingError.IncidentAlreadyResolved => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest,
        };

        return problemDetailsFactory.CreateProblemDetails(this, statusCode, result.Error, result.Message);
    }
}