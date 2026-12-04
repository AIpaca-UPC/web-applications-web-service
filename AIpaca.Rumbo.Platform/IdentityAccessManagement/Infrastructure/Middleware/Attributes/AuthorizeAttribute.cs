using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Middleware.Attributes;

/// <summary>
/// Refuses a request that reached the endpoint without an authenticated account.
/// </summary>
/// <remarks>
/// The middleware resolves the token and leaves the account in the request; this filter only
/// checks that it is there. Keeping the two apart is what lets an endpoint read the account
/// without forcing every endpoint to be authenticated.
/// </remarks>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeAttribute : Attribute, IAuthorizationFilter
{
    /// <inheritdoc />
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var allowAnonymous = context.ActionDescriptor.EndpointMetadata
            .OfType<AllowAnonymousAttribute>()
            .Any();

        if (allowAnonymous) return;

        if (context.HttpContext.Items["User"] is not User)
            context.Result = new UnauthorizedResult();
    }
}
