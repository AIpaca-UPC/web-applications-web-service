using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.CommandServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Middleware.Attributes;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Resources;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Transform;
using AIpaca.Rumbo.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest;

/// <summary>
/// REST API for registering an account and for signing in to the platform.
/// </summary>
/// <remarks>
/// These are the only two endpoints that may be called without a session, which is why both
/// carry the anonymous marker explicitly rather than relying on a default.
/// </remarks>
[ApiController]
[Route("api/v1/authentication")]
[Produces("application/json")]
[Tags("Authentication")]
public class AuthenticationController(
    IUserCommandService commandService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>
    /// Registers an account.
    /// </summary>
    /// <param name="resource">Username and password for the new account.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The account that was registered.</returns>
    [AllowAnonymous]
    [HttpPost("sign-up")]
    [EndpointSummary("Sign up")]
    [ProducesResponseType(typeof(UserResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SignUp(
        [FromBody] SignUpResource resource,
        CancellationToken cancellationToken)
    {
        var command = UserCommandFromResourceAssembler.ToCommandFromResource(resource);

        var result = await commandService.Handle(command, cancellationToken);

        return IamActionsResultAssembler.ToActionResultFromCommandResult(
            this,
            result,
            problemDetailsFactory,
            created => StatusCode(
                StatusCodes.Status201Created,
                UserResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }

    /// <summary>
    /// Signs in and issues a session token.
    /// </summary>
    /// <remarks>
    /// The response also carries the profile tied to the account, so the client knows whether
    /// to open the screens of a tutor or those of a driver.
    /// </remarks>
    /// <param name="resource">Credentials submitted by the person.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The account, its token and its profile.</returns>
    [AllowAnonymous]
    [HttpPost("sign-in")]
    [EndpointSummary("Sign in")]
    [ProducesResponseType(typeof(AuthenticatedUserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SignIn(
        [FromBody] SignInResource resource,
        CancellationToken cancellationToken)
    {
        var command = UserCommandFromResourceAssembler.ToCommandFromResource(resource);

        var result = await commandService.Handle(command, cancellationToken);

        return IamActionsResultAssembler.ToActionResultFromCommandResult(
            this,
            result,
            problemDetailsFactory,
            account => Ok(
                AuthenticatedUserResourceFromEntityAssembler.ToResourceFromEntity(account)));
    }
}
