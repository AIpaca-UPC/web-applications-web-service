using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest.Resources;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest.Transform;

/// <summary>
/// Turns the request bodies of this context into the commands the domain understands.
/// </summary>
/// <remarks>
/// Every literal of the protocol is read here. Past this point the application layer works
/// with domain values only, and never has to know that the client writes IN_PROGRESS.
/// </remarks>
public static class TripCommandFromResourceAssembler
{
    /// <summary>
    /// Builds the command that generates a run from a published route.
    /// </summary>
    /// <param name="resource">Body submitted by the client.</param>
    /// <returns>The command carrying the submitted data.</returns>
    /// <exception cref="ArgumentException">When the service date is not a yyyy-MM-dd date.</exception>
    public static GenerateTripCommand ToCommandFromResource(GenerateTripResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);

        return new GenerateTripCommand(
            resource.RouteId,
            TripWireFormat.ToServiceDate(resource.ServiceDate));
    }

    /// <summary>
    /// Builds the command that advances a trip.
    /// </summary>
    /// <param name="tripId">Trip named in the route of the request.</param>
    /// <param name="resource">Body submitted by the client.</param>
    /// <returns>The command carrying the reported states.</returns>
    /// <exception cref="ArgumentException">When a reported state is not a known one.</exception>
    public static UpdateTripCommand ToCommandFromResource(
        int tripId,
        UpdateTripResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);

        var stops = new List<TripStopStatusUpdate>();

        foreach (var stop in resource.Stops ?? [])
        {
            if (stop is null)
                throw new ArgumentException("Stops cannot contain null.");

            if (stop.Id < 1)
                throw new ArgumentException("Stop ID must be positive.");

            stops.Add(new TripStopStatusUpdate(
                stop.Id,
                TripWireFormat.ToStopStatus(stop.Status)));
        }

        var status = string.IsNullOrWhiteSpace(resource.Status)
            ? null
            : (Domain.Model.ValueObjects.ETripStatus?)TripWireFormat.ToTripStatus(resource.Status);

        return new UpdateTripCommand(tripId, status, stops);
    }
}
