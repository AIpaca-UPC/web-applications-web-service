using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
/// Entity Framework Core configuration for the
/// Trip Execution &amp; Monitoring bounded context.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    /// Registers the Trip aggregate and its owned collections in the database model.
    /// </summary>
    /// <param name="builder">The model builder of the database context.</param>
    public static void ApplyTripExecutionMonitoringConfiguration(this ModelBuilder builder)
    {
        // Strongly typed identifiers are stored as integers.
        var tripIdConverter = new StronglyTypedIdConverter<TripId, int>(
            id => id.Value,
            value => new TripId(value));

        var routeIdConverter = new StronglyTypedIdConverter<RouteId, int>(
            id => id.Value,
            value => new RouteId(value));

        var driverIdConverter = new StronglyTypedIdConverter<DriverProfileId, int>(
            id => id.Value,
            value => new DriverProfileId(value));

        var vehicleIdConverter = new StronglyTypedIdConverter<VehicleId, int>(
            id => id.Value,
            value => new VehicleId(value));

        var studentIdConverter = new StronglyTypedIdConverter<StudentId, int>(
            id => id.Value,
            value => new StudentId(value));

        builder.Entity<Trip>(trip =>
        {
            trip.ToTable("Trips");

            // Aggregate primary key.
            trip.HasKey(t => t.Id);

            trip.Property(t => t.Id)
                .HasConversion(tripIdConverter)
                .ValueGeneratedOnAdd();

            // References to the contexts a trip is generated from.
            trip.Property(t => t.RouteId)
                .HasConversion(routeIdConverter)
                .IsRequired();

            trip.Property(t => t.DriverProfileId)
                .HasConversion(driverIdConverter)
                .IsRequired();

            trip.Property(t => t.VehicleId)
                .HasConversion(vehicleIdConverter);

            // Values copied from those contexts when the trip was generated.
            trip.Property(t => t.RouteName)
                .IsRequired()
                .HasMaxLength(120);

            trip.Property(t => t.RouteCode)
                .IsRequired()
                .HasMaxLength(20);

            trip.Property(t => t.DriverName)
                .IsRequired()
                .HasMaxLength(120);

            trip.Property(t => t.VehiclePlate)
                .IsRequired()
                .HasMaxLength(10);

            // Execution of the run.
            trip.Property(t => t.Shift).IsRequired();

            trip.Property(t => t.Status).IsRequired();

            trip.Property(t => t.ServiceDate).IsRequired();

            trip.Property(t => t.StartedAt);

            trip.Property(t => t.CompletedAt);

            trip.Property(t => t.CreatedAt);

            trip.Property(t => t.UpdatedAt);

            // IsFinished is calculated from Status.
            trip.Ignore(t => t.IsFinished);

            // A route runs once per day: the pair is what keeps a second
            // generation from duplicating the service.
            trip.HasIndex(t => new { t.RouteId, t.ServiceDate }).IsUnique();

            // Stops belong exclusively to a trip.
            trip.OwnsMany(t => t.Stops, stops =>
            {
                stops.ToTable("TripStops");

                stops.WithOwner().HasForeignKey("TripId");

                stops.Property<TripId>("TripId")
                    .HasConversion(tripIdConverter);

                stops.HasKey(s => s.Id);

                stops.Property(s => s.Id).ValueGeneratedOnAdd();

                stops.Property(s => s.Position).IsRequired();

                stops.Property(s => s.Address)
                    .IsRequired()
                    .HasMaxLength(250);

                stops.Property(s => s.ScheduledTime);

                stops.Property(s => s.Status).IsRequired();

                stops.Property(s => s.ConfirmedAt);

                stops.Ignore(s => s.IsPending);
            });

            // Expected students belong to the trip and name the stop they board at.
            trip.OwnsMany(t => t.Passengers, passengers =>
            {
                passengers.ToTable("TripPassengers");

                passengers.WithOwner().HasForeignKey("TripId");

                passengers.Property<TripId>("TripId")
                    .HasConversion(tripIdConverter);

                passengers.HasKey(p => p.Id);

                passengers.Property(p => p.Id).ValueGeneratedOnAdd();

                passengers.Property(p => p.StopPosition).IsRequired();

                passengers.Property(p => p.StudentId)
                    .HasConversion(studentIdConverter)
                    .IsRequired();

                passengers.Property(p => p.FullName)
                    .IsRequired()
                    .HasMaxLength(160);
            });

            // Access the actual lists, not their read-only wrappers.
            trip.Navigation(t => t.Stops)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            trip.Navigation(t => t.Passengers)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });
    }
}
