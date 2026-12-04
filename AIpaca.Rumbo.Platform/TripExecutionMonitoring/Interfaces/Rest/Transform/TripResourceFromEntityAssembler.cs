using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest.Transform;

/// <summary>
/// Transforms a Trip aggregate into the resource returned by the REST API.
/// </summary>
public static class TripResourceFromEntityAssembler
{
    /// <summary>
    /// Converts a trip into its REST representation, with its ordered stops and the students
    /// expected at each of them.
    /// </summary>
    /// <param name="entity">Trip aggregate to transform.</param>
    /// <returns>Resource exposed by the API.</returns>
    public static TripResource ToResourceFromEntity(Trip entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        // Passengers hang from the trip and name the stop they board at, so they are grouped
        // once here instead of being searched for inside the loop.
        var passengersByStop = entity.Passengers
            .GroupBy(passenger => passenger.StopPosition)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(passenger => new TripPassengerResource(
                        passenger.StudentId.Value,
                        passenger.FullName))
                    .ToList());

        var stops = entity.Stops
            .OrderBy(stop => stop.Position)
            .Select(stop => new TripStopResource(
                stop.Id,
                stop.Position,
                stop.Address,
                TripWireFormat.ToLiteral(stop.ScheduledTime),
                TripWireFormat.ToLiteral(stop.Status),
                stop.ConfirmedAt,
                passengersByStop.TryGetValue(stop.Position, out var students)
                    ? students
                    : []))
            .ToList();

        return new TripResource(
            entity.Id.Value,
            entity.RouteId.Value,
            entity.RouteName,
            entity.RouteCode,
            TripWireFormat.ToLiteral(entity.Shift),
            TripWireFormat.ToLiteral(entity.ServiceDate),
            TripWireFormat.ToLiteral(entity.Status),
            entity.DriverName,
            entity.VehiclePlate,
            entity.StartedAt,
            entity.CompletedAt,
            stops);
    }
}
