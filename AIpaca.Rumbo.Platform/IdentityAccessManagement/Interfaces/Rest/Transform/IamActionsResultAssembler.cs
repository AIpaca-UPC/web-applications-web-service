using AIpaca.Rumbo.Platform.Shared.Application.Model;
using AIpaca.Rumbo.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Errors;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Transform;

/// <summary>
/// Converts identity application results into HTTP responses.
/// </summary>
public static class IamActionsResultAssembler
{
    /// <summary>Maps domain errors to HTTP status codes.</summary>
    private static int ToStatusCode(IamError error) => error switch
    {
        IamError.UserNotFound => StatusCodes.Status404NotFound,
        IamError.InvalidCredentials => StatusCodes.Status401Unauthorized,
        IamError.UsernameAlreadyTaken => StatusCodes.Status409Conflict,
        IamError.DatabaseError => StatusCodes.Status500InternalServerError,
        IamError.InternalServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };

    /// <summary>Converts a successful or failed command into an HTTP response.</summary>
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
        if (result.IsSuccess) return successAction(result.Value!);

        var error = result.Error as IamError?;

        var statusCode = error.HasValue
            ? ToStatusCode(error.Value)
            : StatusCodes.Status400BadRequest;

        return problemDetailsFactory.CreateProblemDetails(
            controller, statusCode, result.Error, result.Message);
    }
}
