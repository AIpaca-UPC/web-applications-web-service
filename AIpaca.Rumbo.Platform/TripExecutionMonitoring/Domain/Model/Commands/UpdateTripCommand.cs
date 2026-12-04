using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Commands;

/// <summary>
/// State reported for one stop of a trip.
/// </summary>
/// <param name="StopId">Identifier of the stop.</param>
/// <param name="Status">State reported for it.</param>
public record TripStopStatusUpdate(int StopId, ETripStopStatus Status);

/// <summary>
/// Request to advance a trip after the driver worked on it.
/// </summary>
/// <remarks>
/// Only the state of the trip and of its stops travels here, and it travels as domain values:
/// turning <c>IN_PROGRESS</c> into a status is the job of the REST layer, not of the service
/// that applies it. The route name, the plate and the passengers are copies taken when the
/// trip was generated, so a client that sends them back changed is ignored rather than obeyed.
/// </remarks>
/// <param name="TripId">Trip being advanced.</param>
/// <param name="Status">State reported for the trip, when the client reported one.</param>
/// <param name="Stops">States reported for its stops.</param>
public record UpdateTripCommand(
    int TripId,
    ETripStatus? Status,
    IReadOnlyCollection<TripStopStatusUpdate> Stops);
