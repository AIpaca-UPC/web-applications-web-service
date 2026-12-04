namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;

/// <summary>
/// State of a single stop of a trip.
/// </summary>
/// <remarks>
/// A stop the driver passed without picking anyone up is skipped, which is not the same as a
/// stop that has not been reached yet. Keeping them apart is what lets a tutor tell "the van
/// has not arrived" from "the van came and nobody boarded".
/// </remarks>
public enum ETripStopStatus
{
    Pending = 0,
    Confirmed = 1,
    Skipped = 2
}