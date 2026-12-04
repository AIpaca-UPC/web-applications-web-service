namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Resources;

/// <summary>Body accepted when signing in.</summary>
/// <param name="Username">Name the person signs in with.</param>
/// <param name="Password">Password in clear text.</param>
public record SignInResource(string Username, string Password);
