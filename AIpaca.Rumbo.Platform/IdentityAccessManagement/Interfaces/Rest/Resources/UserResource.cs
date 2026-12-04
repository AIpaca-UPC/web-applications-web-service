namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Resources;

/// <summary>
/// Account as the API returns it.
/// </summary>
/// <remarks>The password hash is never part of this resource.</remarks>
/// <param name="Id">Identifier of the account.</param>
/// <param name="Username">Name the person signs in with.</param>
public record UserResource(int Id, string Username);
