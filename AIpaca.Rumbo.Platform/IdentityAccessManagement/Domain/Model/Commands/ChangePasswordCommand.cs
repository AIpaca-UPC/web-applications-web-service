namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Commands;

/// <summary>Request to replace the password of an account.</summary>
/// <param name="UserId">Account whose password changes.</param>
/// <param name="CurrentPassword">Password in force, which must match before the change.</param>
/// <param name="NewPassword">Password to store from now on.</param>
public record ChangePasswordCommand(int UserId, string CurrentPassword, string NewPassword);
