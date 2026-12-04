using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.OutboundServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Middleware.Attributes;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Middleware.Components;

/// <summary>
/// Resolves the bearer token of a request and leaves the account it belongs to in the context.
/// </summary>
/// <remarks>
/// It refuses nothing: a request without a valid token simply arrives without an account, and
/// the authorization filter decides whether that is acceptable for the endpoint it reached.
/// </remarks>
/// <param name="next">The next component of the pipeline.</param>
public class RequestAuthorizationMiddleware(RequestDelegate next)
{
    /// <summary>
    /// Reads the token, resolves the account and continues the pipeline.
    /// </summary>
    /// <param name="context">Context of the request being handled.</param>
    /// <param name="userQueryService">Reads accounts.</param>
    /// <param name="tokenService">Verifies the token.</param>
    public async Task InvokeAsync(
        HttpContext context,
        IUserQueryService userQueryService,
        ITokenService tokenService)
    {
        var allowAnonymous = context.GetEndpoint()?.Metadata
            .OfType<AllowAnonymousAttribute>()
            .Any() ?? false;

        if (allowAnonymous)
        {
            await next(context);
            return;
        }

        var token = context.Request.Headers.Authorization
            .FirstOrDefault()?
            .Split(' ')
            .LastOrDefault();

        if (!string.IsNullOrWhiteSpace(token))
        {
            var userId = await tokenService.VerifyToken(token);

            if (userId is not null)
                context.Items["User"] = await userQueryService.Handle(
                    new GetUserByIdQuery(userId.Value), context.RequestAborted);
        }

        await next(context);
    }
}
