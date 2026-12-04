namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Resources;

/// <summary>Body accepted when registering an account.</summary>
/// <param name="Username">Name the person will sign in with.</param>
/// <param name="Password">Password in clear text, at least 8 characters.</param>
public record SignUpResource(string Username, string Password);
