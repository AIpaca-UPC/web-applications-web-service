using AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Middleware.Components;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Middleware.Extensions;

/// <summary>
/// Registers the authorization middleware in the request pipeline.
/// </summary>
public static class RequestAuthorizationMiddlewareExtensions
{
    /// <summary>
    /// Adds the component that resolves the bearer token of each request.
    /// </summary>
    /// <param name="builder">The application pipeline being built.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IApplicationBuilder UseRequestAuthorization(this IApplicationBuilder builder) =>
        builder.UseMiddleware<RequestAuthorizationMiddleware>();
}
