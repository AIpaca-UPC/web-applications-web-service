using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using Microsoft.EntityFrameworkCore;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
/// Entity Framework Core configuration for the
/// Identity &amp; Access Management bounded context.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    /// Registers the User aggregate in the application database model.
    /// </summary>
    /// <param name="builder">The model builder of the database context.</param>
    public static void ApplyIdentityAccessManagementConfiguration(this ModelBuilder builder)
    {
        builder.Entity<User>(user =>
        {
            user.ToTable("Users");

            user.HasKey(u => u.Id);

            user.Property(u => u.Id)
                .HasConversion(new StronglyTypedIdConverter<UserId, int>(
                    id => id.Value,
                    value => new UserId(value)))
                .IsRequired()
                .ValueGeneratedOnAdd();

            user.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(60);

            // One person is one account: the lookup at sign-up relies on this.
            user.HasIndex(u => u.Username).IsUnique();

            user.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(120);

            user.Property(u => u.CreatedAt);

            user.Property(u => u.UpdatedAt);
        });
    }
}
