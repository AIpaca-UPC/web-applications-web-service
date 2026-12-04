namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Errors;

/// <summary>
/// Defines errors reported by the Identity &amp; Access Management context.
/// </summary>
public enum IamError
{
    None,
    UserNotFound,
    UsernameAlreadyTaken,
    InvalidCredentials,
    InvalidUserData,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
