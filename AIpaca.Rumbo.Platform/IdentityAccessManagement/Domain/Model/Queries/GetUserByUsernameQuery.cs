namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Queries;

/// <summary>Request for one account by the name it signs in with.</summary>
/// <param name="Username">Name the person signs in with.</param>
public record GetUserByUsernameQuery(string Username);
