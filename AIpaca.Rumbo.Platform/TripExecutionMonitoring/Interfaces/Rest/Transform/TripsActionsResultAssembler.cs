using AIpaca.Rumbo.Platform.Shared.Application.Model;
using AIpaca.Rumbo.Platform.Shared.Interfaces.Rest.ProblemDetails;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Errors;
using Microsoft.AspNetCore.Mvc;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest.Transform;

/// <summary>
/// Converts trip application results into HTTP responses.
/// </summary>
public static class TripsActionsResultAssembler
{
    /// <summary>
    /// Maps domain errors to HTTP status codes.
    /// </summary>
    private static int ToStatusCode(TripsError error) => error switch
    {
        TripsError.TripNotFound => StatusCodes.Status404NotFound,
        TripsError.TripStopNotFound => StatusCodes.Status404NotFound,
        TripsError.RouteNotFound => StatusCodes.Status404NotFound,

        TripsError.TripAlreadyGenerated => StatusCodes.Status409Conflict,
        TripsError.TripAlreadyFinished => StatusCodes.Status409Conflict,
        TripsError.InvalidTripTransition => StatusCodes.Status409Conflict,
        TripsError.TripStopsStillPending => StatusCodes.Status409Conflict,

        TripsError.DatabaseError => StatusCodes.Status500InternalServerError,
        TripsError.InternalServerError => StatusCodes.Status500InternalServerError,

        _ => StatusCodes.Status400BadRequest
    };

    /// <summary>
    /// Converts a successful or failed command into an HTTP response.
    /// </summary>
    /// <typeparam name="T">Type carried by a successful result.</typeparam>
    /// <param name="controller">Controller answering the request.</param>
    /// <param name="result">Result produced by the application service.</param>
    /// <param name="problemDetailsFactory">Builds the body of a failed response.</param>
    /// <param name="successAction">Response to produce when the command succeeded.</param>
    /// <returns>The HTTP response for the result.</returns>
    public static IActionResult ToActionResultFromCommandResult<T>(
        ControllerBase controller,
        Result<T> result,
        ProblemDetailsFactory problemDetailsFactory,
        Func<T, IActionResult> successAction)
    {
        if (result.IsSuccess)
            return successAction(result.Value!);

        var error = result.Error as TripsError?;

        var statusCode = error.HasValue
            ? ToStatusCode(error.Value)
            : StatusCodes.Status400BadRequest;

        return problemDetailsFactory.CreateProblemDetails(
            controller,
            statusCode,
            result.Error,
            result.Message);
    }

    /// <summary>
    /// Returns a standardized bad request for invalid trip input.
    /// </summary>
    /// <param name="controller">Controller answering the request.</param>
    /// <param name="problemDetailsFactory">Builds the body of the response.</param>
    /// <param name="message">What was wrong with the request.</param>
    /// <returns>The HTTP response for the refused request.</returns>
    public static IActionResult ToInvalidRequest(
        ControllerBase controller,
        ProblemDetailsFactory problemDetailsFactory,
        string message)
    {
        return problemDetailsFactory.CreateProblemDetails(
            controller,
            StatusCodes.Status400BadRequest,
            TripsError.InvalidTripData,
            message);
    }
}
