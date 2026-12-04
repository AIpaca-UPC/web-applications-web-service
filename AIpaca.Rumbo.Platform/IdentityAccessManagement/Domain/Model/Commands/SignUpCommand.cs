namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Commands;

/// <summary>Request to register an account.</summary>
/// <param name="Username">Name the person signs in with.</param>
/// <param name="Password">Password in clear text; it is hashed before it is stored.</param>
public record SignUpCommand(string Username, string Password);
