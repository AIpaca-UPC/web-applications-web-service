namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Rest.Resources;

/// <summary>Body accepted when replacing the password of an account.</summary>
/// <param name="CurrentPassword">Password in force.</param>
/// <param name="NewPassword">Password to store from now on, at least 8 characters.</param>
public record ChangePasswordResource(string CurrentPassword, string NewPassword);
