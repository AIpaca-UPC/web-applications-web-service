using AIpaca.Rumbo.Platform.Shared.Domain.Model.Entities;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;

/// <summary>
/// Audit timestamps kept for the user aggregate.
/// </summary>
public partial class User : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
}
