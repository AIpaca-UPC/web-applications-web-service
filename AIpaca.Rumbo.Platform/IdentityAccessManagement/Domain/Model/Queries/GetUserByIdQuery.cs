namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Queries;

/// <summary>Request for one account by its identifier.</summary>
/// <param name="UserId">Identifier of the account.</param>
public record GetUserByIdQuery(int UserId);
