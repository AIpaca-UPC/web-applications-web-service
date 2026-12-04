namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Middleware.Attributes;

/// <summary>
/// Marks an endpoint that may be called without a session.
/// </summary>
/// <remarks>
/// Signing up and signing in are the two doors that must stay open; everything else is
/// expected to carry a token.
/// </remarks>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AllowAnonymousAttribute : Attribute;
