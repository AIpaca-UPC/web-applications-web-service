using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Transform;

/// <summary>
/// Transforms a User aggregate into the resource returned by the REST API.
/// </summary>
public static class UserResourceFromEntityAssembler
{
    /// <summary>Converts an account into its REST representation.</summary>
    /// <param name="entity">Account to transform.</param>
    /// <returns>Resource exposed by the API, without the password hash.</returns>
    public static UserResource ToResourceFromEntity(User entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new UserResource(entity.Id.Value, entity.Username);
    }
}
