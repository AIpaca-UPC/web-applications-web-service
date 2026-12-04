using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Transform;

/// <summary>
/// Turns the request bodies of this context into the commands the domain understands.
/// </summary>
public static class UserCommandFromResourceAssembler
{
    /// <summary>Builds the command that registers an account.</summary>
    /// <param name="resource">Body submitted by the client.</param>
    /// <returns>The command carrying the submitted data.</returns>
    public static SignUpCommand ToCommandFromResource(SignUpResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new SignUpCommand(resource.Username, resource.Password);
    }

    /// <summary>Builds the command that authenticates an account.</summary>
    /// <param name="resource">Body submitted by the client.</param>
    /// <returns>The command carrying the submitted credentials.</returns>
    public static SignInCommand ToCommandFromResource(SignInResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new SignInCommand(resource.Username, resource.Password);
    }

    /// <summary>Builds the command that replaces a password.</summary>
    /// <param name="userId">Account named in the route of the request.</param>
    /// <param name="resource">Body submitted by the client.</param>
    /// <returns>The command carrying the submitted passwords.</returns>
    public static ChangePasswordCommand ToCommandFromResource(
        int userId, ChangePasswordResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new ChangePasswordCommand(
            userId, resource.CurrentPassword, resource.NewPassword);
    }
}
