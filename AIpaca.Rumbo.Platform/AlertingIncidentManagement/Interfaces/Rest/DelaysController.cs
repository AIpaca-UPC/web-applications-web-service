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
[Tags("Delays")]
public class DelaysController(
    IDelayCommandService commandService,
    IDelayQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory)
: ControllerBase
{
    [HttpGet]
    [EndpointSummary("List delays")]
    [ProducesResponseType(typeof(IEnumerable<DelayResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDelays(CancellationToken cancellationToken)
    {
        var delays = await queryService.Handle(new GetAllDelaysQuery(), cancellationToken);
        return Ok(delays.Select(DelayResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{delayId:int}")]
    [EndpointSummary("Get delay by id")]
    [ProducesResponseType(typeof(DelayResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDelayById(int delayId, CancellationToken cancellationToken)
    {
        var delay = await queryService.Handle(new GetDelayByIdQuery(delayId), cancellationToken);
        if (delay is null)
            return problemDetailsFactory.CreateProblemDetails(this, StatusCodes.Status404NotFound,
                AlertingError.DelayNotFound, $"No delay was found with identifier {delayId}.");

        return Ok(DelayResourceFromEntityAssembler.ToResourceFromEntity(delay));
    }

    [HttpPost]
    [EndpointSummary("Create delay")]
    [ProducesResponseType(typeof(DelayResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateDelay(
        [FromBody] SaveDelayResource resource, CancellationToken cancellationToken)
    {
        var command = DelayCommandFromResourceAssembler.ToCreateCommandFromResource(resource);
        var result = await commandService.Handle(command, cancellationToken);

        return Respond(result, created =>
            CreatedAtAction(nameof(GetDelayById), new { delayId = created.Id.Value },
                DelayResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }

    [HttpPut("{delayId:int}")]
    [EndpointSummary("Update delay")]
    [ProducesResponseType(typeof(DelayResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateDelay(
        int delayId, [FromBody] SaveDelayResource resource, CancellationToken cancellationToken)
    {
        var command = DelayCommandFromResourceAssembler.ToUpdateCommandFromResource(delayId, resource);
        var result = await commandService.Handle(command, cancellationToken);

        return Respond(result, updated => Ok(DelayResourceFromEntityAssembler.ToResourceFromEntity(updated)));
    }

    [HttpDelete("{delayId:int}")]
    [EndpointSummary("Delete delay")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteDelay(int delayId, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(new DeleteDelayCommand(delayId), cancellationToken);
        return Respond(result, _ => NoContent());
    }

    /// <summary>
    /// Turns the outcome of a command into the response for it.
    /// </summary>
    private IActionResult Respond(Result<Delay> result, Func<Delay, IActionResult> onSuccess)
    {
        if (result.IsSuccess) return onSuccess(result.Value!);

        var statusCode = result.Error switch
        {
            AlertingError.DelayNotFound => StatusCodes.Status404NotFound,
            AlertingError.InvalidDelayData => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status400BadRequest,
        };

        return problemDetailsFactory.CreateProblemDetails(this, statusCode, result.Error, result.Message);
    }
}