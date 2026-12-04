using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.CommandServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Errors;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Middleware.Attributes;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Resources;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Transform;
using AIpaca.Rumbo.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest;

/// <summary>
/// REST API for the accounts registered on the platform.
/// </summary>
/// <remarks>
/// Every endpoint here requires a session: the list of who may sign in is not public.
/// </remarks>
[Authorize]
[ApiController]
[Route("api/v1/users")]
[Produces("application/json")]
[Tags("Users")]
public class UsersController(
    IUserQueryService queryService,
    IUserCommandService commandService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>
    /// Retrieves every account.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The accounts held by the platform.</returns>
    [HttpGet]
    [EndpointSummary("Get users")]
    [ProducesResponseType(typeof(IEnumerable<UserResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    {
        var users = await queryService.Handle(new GetAllUsersQuery(), cancellationToken);

        return Ok(users.Select(UserResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>
    /// Retrieves an account by its unique identifier.
    /// </summary>
    /// <param name="userId">Identifier of the account.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The account.</returns>
    [HttpGet("{userId:int}")]
    [EndpointSummary("Get user by ID")]
    [ProducesResponseType(typeof(UserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserById(
        int userId,
        CancellationToken cancellationToken)
    {
        var user = await queryService.Handle(
            new GetUserByIdQuery(userId), cancellationToken);

        if (user is null)
            return problemDetailsFactory.CreateProblemDetails(
                this,
                StatusCodes.Status404NotFound,
                IamError.UserNotFound,
                $"User {userId} was not found.");

        return Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(user));
    }

    /// <summary>
    /// Replaces the password of an account, after checking the one in force.
    /// </summary>
    /// <param name="userId">Identifier of the account.</param>
    /// <param name="resource">Current and new password.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The account whose password changed.</returns>
    [HttpPut("{userId:int}/password")]
    [EndpointSummary("Change password")]
    [ProducesResponseType(typeof(UserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangePassword(
        int userId,
        [FromBody] ChangePasswordResource resource,
        CancellationToken cancellationToken)
    {
        var command = UserCommandFromResourceAssembler
            .ToCommandFromResource(userId, resource);

        var result = await commandService.Handle(command, cancellationToken);

        return IamActionsResultAssembler.ToActionResultFromCommandResult(
            this,
            result,
            problemDetailsFactory,
            updated => Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(updated)));
    }
}
