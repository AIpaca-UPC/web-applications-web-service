namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Commands;

/// <summary>Request to authenticate an account.</summary>
/// <param name="Username">Name the person signs in with.</param>
/// <param name="Password">Password in clear text; it is verified against the stored hash.</param>
public record SignInCommand(string Username, string Password);
