using AIpaca.Rumbo.Platform.Shared.Interfaces.Rest.ProblemDetails;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.CommandServices;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.QueryServices;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Errors;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest.Resources;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest;

/// <summary>
/// REST API for the daily runs of published routes: their generation, their progress and the
/// stops the driver reports along the way.
/// </summary>
[ApiController]
[Route("api/v1/trips")]
[Produces("application/json")]
[Tags("Trips")]
public class TripsController(
    ITripCommandService commandService,
    ITripQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>
    /// Retrieves trips, optionally filtered by driver, by student or by service date.
    /// </summary>
    /// <param name="driverProfileId">Driver whose runs are wanted.</param>
    /// <param name="studentId">Student whose runs are wanted.</param>
    /// <param name="serviceDate">Day whose runs are wanted, as yyyy-MM-dd.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The matching trips.</returns>
    [HttpGet]
    [EndpointSummary("Get trips")]
    [ProducesResponseType(typeof(IEnumerable<TripResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllTrips(
        [FromQuery] int? driverProfileId,
        [FromQuery] int? studentId,
        [FromQuery] string? serviceDate,
        CancellationToken cancellationToken)
    {
        if (driverProfileId is < 1)
            return Invalid("Driver profile ID must be positive.");

        if (studentId is < 1)
            return Invalid("Student ID must be positive.");

        IEnumerable<Trip> trips;

        try
        {
            trips = driverProfileId.HasValue
                ? await queryService.Handle(
                    new GetTripsByDriverProfileIdQuery(driverProfileId.Value),
                    cancellationToken)
                : studentId.HasValue
                    ? await queryService.Handle(
                        new GetTripsByStudentIdQuery(studentId.Value),
                        cancellationToken)
                    : !string.IsNullOrWhiteSpace(serviceDate)
                        ? await queryService.Handle(
                            new GetTripsByServiceDateQuery(
                                TripWireFormat.ToServiceDate(serviceDate)),
                            cancellationToken)
                        : await queryService.Handle(
                            new GetAllTripsQuery(), cancellationToken);
        }
        catch (ArgumentException ex)
        {
            return Invalid(ex.Message);
        }

        return Ok(trips.Select(TripResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>
    /// Retrieves a trip by its unique identifier.
    /// </summary>
    /// <param name="tripId">Identifier of the trip.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The trip, with its stops and passengers.</returns>
    [HttpGet("{tripId:int}")]
    [EndpointSummary("Get trip by ID")]
    [ProducesResponseType(typeof(TripResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTripById(
        int tripId,
        CancellationToken cancellationToken)
    {
        var trip = await queryService.Handle(
            new GetTripByIdQuery(tripId), cancellationToken);

        if (trip is null)
            return problemDetailsFactory.CreateProblemDetails(
                this,
                StatusCodes.Status404NotFound,
                TripsError.TripNotFound,
                $"Trip {tripId} was not found.");

        return Ok(TripResourceFromEntityAssembler.ToResourceFromEntity(trip));
    }

    /// <summary>
    /// Generates the run of a published route for a service date.
    /// </summary>
    /// <remarks>
    /// A trip is never declared by hand: everything but the route and the day is read from the
    /// route itself, so the run always matches a service the platform actually publishes.
    /// </remarks>
    /// <param name="resource">Route and day the run is generated for.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The generated trip.</returns>
    [HttpPost]
    [EndpointSummary("Generate trip from a published route")]
    [ProducesResponseType(typeof(TripResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GenerateTrip(
        [FromBody] GenerateTripResource resource,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = TripCommandFromResourceAssembler.ToCommandFromResource(resource);

            var result = await commandService.Handle(command, cancellationToken);

            return TripsActionsResultAssembler.ToActionResultFromCommandResult(
                this,
                result,
                problemDetailsFactory,
                created => CreatedAtAction(
                    nameof(GetTripById),
                    new { tripId = created.Id.Value },
                    TripResourceFromEntityAssembler.ToResourceFromEntity(created)));
        }
        catch (ArgumentException ex)
        {
            return Invalid(ex.Message);
        }
    }

    /// <summary>
    /// Advances a trip with the states the driver reported for it and for its stops.
    /// </summary>
    /// <param name="tripId">Identifier of the trip.</param>
    /// <param name="resource">States reported by the driver.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The trip as the platform now holds it.</returns>
    [HttpPut("{tripId:int}")]
    [EndpointSummary("Update trip")]
    [ProducesResponseType(typeof(TripResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateTrip(
        int tripId,
        [FromBody] UpdateTripResource resource,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = TripCommandFromResourceAssembler
                .ToCommandFromResource(tripId, resource);

            var result = await commandService.Handle(command, cancellationToken);

            return Respond(result);
        }
        catch (ArgumentException ex)
        {
            return Invalid(ex.Message);
        }
    }

    /// <summary>
    /// Puts the vehicle on the road.
    /// </summary>
    /// <param name="tripId">Identifier of the trip.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The trip, now in progress.</returns>
    [HttpPost("{tripId:int}/start")]
    [EndpointSummary("Start trip")]
    [ProducesResponseType(typeof(TripResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> StartTrip(
        int tripId,
        CancellationToken cancellationToken) =>
        Respond(await commandService.Handle(
            new StartTripCommand(tripId), cancellationToken));

    /// <summary>
    /// Closes a run once every stop was reported.
    /// </summary>
    /// <param name="tripId">Identifier of the trip.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The trip, now completed.</returns>
    [HttpPost("{tripId:int}/complete")]
    [EndpointSummary("Complete trip")]
    [ProducesResponseType(typeof(TripResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CompleteTrip(
        int tripId,
        CancellationToken cancellationToken) =>
        Respond(await commandService.Handle(
            new CompleteTripCommand(tripId), cancellationToken));

    /// <summary>
    /// Calls off a run.
    /// </summary>
    /// <param name="tripId">Identifier of the trip.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The trip, now cancelled.</returns>
    [HttpPost("{tripId:int}/cancel")]
    [EndpointSummary("Cancel trip")]
    [ProducesResponseType(typeof(TripResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelTrip(
        int tripId,
        CancellationToken cancellationToken) =>
        Respond(await commandService.Handle(
            new CancelTripCommand(tripId), cancellationToken));

    /// <summary>
    /// Records that the vehicle served a stop and someone boarded.
    /// </summary>
    /// <param name="tripId">Identifier of the trip.</param>
    /// <param name="stopId">Identifier of the stop.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The trip, with that stop confirmed.</returns>
    [HttpPatch("{tripId:int}/stops/{stopId:int}/confirm")]
    [EndpointSummary("Confirm trip stop")]
    [ProducesResponseType(typeof(TripResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ConfirmStop(
        int tripId,
        int stopId,
        CancellationToken cancellationToken) =>
        Respond(await commandService.Handle(
            new ConfirmTripStopCommand(tripId, stopId), cancellationToken));

    /// <summary>
    /// Records that the vehicle passed a stop without anyone boarding.
    /// </summary>
    /// <param name="tripId">Identifier of the trip.</param>
    /// <param name="stopId">Identifier of the stop.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The trip, with that stop skipped.</returns>
    [HttpPatch("{tripId:int}/stops/{stopId:int}/skip")]
    [EndpointSummary("Skip trip stop")]
    [ProducesResponseType(typeof(TripResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SkipStop(
        int tripId,
        int stopId,
        CancellationToken cancellationToken) =>
        Respond(await commandService.Handle(
            new SkipTripStopCommand(tripId, stopId), cancellationToken));

    /// <summary>
    /// Returns the trip as the platform now holds it, or the reason the change was refused.
    /// </summary>
    private IActionResult Respond(Shared.Application.Model.Result<Trip> result) =>
        TripsActionsResultAssembler.ToActionResultFromCommandResult(
            this,
            result,
            problemDetailsFactory,
            trip => Ok(TripResourceFromEntityAssembler.ToResourceFromEntity(trip)));

    /// <summary>
    /// Returns a standardized bad request for invalid trip input.
    /// </summary>
    private IActionResult Invalid(string message) =>
        TripsActionsResultAssembler.ToInvalidRequest(
            this, problemDetailsFactory, message);
}
