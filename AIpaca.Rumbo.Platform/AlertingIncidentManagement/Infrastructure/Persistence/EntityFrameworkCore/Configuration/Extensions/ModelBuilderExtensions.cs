using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Entities;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using Microsoft.EntityFrameworkCore;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyAlertingIncidentManagementDefaultConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Notification>().HasKey(n => n.Id);
        builder.Entity<Notification>().Property(n => n.Id)
            .HasConversion(new StronglyTypedIdConverter<NotificationId, int>(
                id => id.Value,
                value => new NotificationId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        
        builder.Entity<Notification>().Property(n => n.Category).IsRequired();
        builder.Entity<Notification>().Property(n => n.Type).IsRequired();
        builder.Entity<Notification>().Property(n => n.Priority).IsRequired();
        builder.Entity<Notification>().Property(n => n.Title).IsRequired().HasMaxLength(120);
        builder.Entity<Notification>().Property(n => n.Message).IsRequired().HasMaxLength(1000);
        builder.Entity<Notification>().Property(n => n.ReadAt);

        builder.Entity<Notification>().Property(n => n.RouteId)
            .HasConversion(new StronglyTypedIdConverter<RouteId, int>(
                id => id.Value,
                value => new RouteId(value)))
            .IsRequired();

        builder.Entity<Notification>().Property(n => n.TripId)
            .HasConversion(new StronglyTypedIdConverter<TripId, int>(
                id => id.Value,
                value => new TripId(value)))
            .IsRequired();

        builder.Entity<Notification>().Property(n => n.StudentId)
            .HasConversion(new StronglyTypedIdConverter<StudentId, int>(
                id => id.Value,
                value => new StudentId(value)))
            .IsRequired();

        builder.Entity<Notification>().Property(n => n.RecipientProfileId)
            .HasConversion(new StronglyTypedIdConverter<ProfileId, int>(
                id => id.Value,
                value => new ProfileId(value)))
            .IsRequired();

        builder.Entity<Notification>().Property(n => n.JourneyEventType)
            .IsRequired(false);

        // Incidents and delays. Each one owns the list of students it concerns, stored in a
        // table of its own and loaded with it on every query.
        var studentIdConverter = new StronglyTypedIdConverter<StudentId, int>(
            id => id.Value,
            value => new StudentId(value));

        builder.Entity<Incident>(incident =>
        {
            incident.ToTable("Incidents");
            incident.HasKey(i => i.Id);
            incident.Property(i => i.Id)
                .HasConversion(new StronglyTypedIdConverter<IncidentId, int>(
                    id => id.Value,
                    value => new IncidentId(value)))
                .IsRequired()
                .ValueGeneratedOnAdd();

            incident.Property(i => i.Title).IsRequired().HasMaxLength(Incident.TitleMaxLength);
            incident.Property(i => i.Message).IsRequired().HasMaxLength(Incident.MessageMaxLength);
            incident.Property(i => i.Priority).HasConversion<string>().IsRequired();
            incident.Property(i => i.ResolvedAt);
            incident.Ignore(i => i.IsResolved);

            incident.OwnsMany(i => i.AffectedStudents, students =>
            {
                students.ToTable("IncidentAffectedStudents");
                students.WithOwner().HasForeignKey("IncidentId");
                students.Property<IncidentId>("IncidentId")
                    .HasConversion(new StronglyTypedIdConverter<IncidentId, int>(
                        id => id.Value,
                        value => new IncidentId(value)));
                students.HasKey(s => s.Id);
                students.Property(s => s.Id).ValueGeneratedOnAdd();
                students.Property(s => s.StudentId).HasConversion(studentIdConverter).IsRequired();
            });
        });

        builder.Entity<Delay>(delay =>
        {
            delay.ToTable("Delays");
            delay.HasKey(d => d.Id);
            delay.Property(d => d.Id)
                .HasConversion(new StronglyTypedIdConverter<DelayId, int>(
                    id => id.Value,
                    value => new DelayId(value)))
                .IsRequired()
                .ValueGeneratedOnAdd();

            delay.Property(d => d.Cause).IsRequired().HasMaxLength(Delay.CauseMaxLength);
            delay.Property(d => d.Priority).HasConversion<string>().IsRequired();
            delay.Property(d => d.Magnitude).HasConversion<string>().IsRequired();

            delay.OwnsMany(d => d.AffectedStudents, students =>
            {
                students.ToTable("DelayAffectedStudents");
                students.WithOwner().HasForeignKey("DelayId");
                students.Property<DelayId>("DelayId")
                    .HasConversion(new StronglyTypedIdConverter<DelayId, int>(
                        id => id.Value,
                        value => new DelayId(value)));
                students.HasKey(s => s.Id);
                students.Property(s => s.Id).ValueGeneratedOnAdd();
                students.Property(s => s.StudentId).HasConversion(studentIdConverter).IsRequired();
            });
        });
    }
}