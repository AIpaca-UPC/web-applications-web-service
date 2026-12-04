using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;

/// <summary>
/// Represents an ordered stop of a trip, as the driver works through it.
/// </summary>
/// <remarks>
/// The address and the position are copied from the route when the trip is generated and never
/// change afterwards: a trip is the record of a run, and reconfiguring the route tomorrow must
/// not rewrite what happened today.
/// </remarks>
public class TripStop
{
    /// <summary>
    /// Constructor required by Entity Framework Core.
    /// </summary>
    private TripStop()
    {
    }

    /// <summary>
    /// Creates a stop that the driver has not reached yet.
    /// </summary>
    /// <param name="position">Order of the stop along the trip, starting at one.</param>
    /// <param name="address">Street address where the vehicle stops.</param>
    /// <param name="scheduledTime">Time the vehicle is expected, when the route declares one.</param>
    public TripStop(int position, string address, TimeOnly? scheduledTime)
    {
        if (position < 1)
            throw new ArgumentOutOfRangeException(nameof(position));

        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException(
                "Stop address cannot be blank.", nameof(address));

        Position = position;
        Address = address.Trim();
        ScheduledTime = scheduledTime;
        Status = ETripStopStatus.Pending;
    }

    public int Id { get; private set; }

    public int Position { get; private set; }

    public string Address { get; private set; } = string.Empty;

    public TimeOnly? ScheduledTime { get; private set; }

    public ETripStopStatus Status { get; private set; }

    public DateTimeOffset? ConfirmedAt { get; private set; }

    /// <summary>
    /// Indicates whether the driver still has to reach this stop.
    /// </summary>
    public bool IsPending => Status == ETripStopStatus.Pending;

    /// <summary>
    /// Records that the vehicle served the stop and someone boarded.
    /// </summary>
    internal void Confirm()
    {
        if (Status == ETripStopStatus.Confirmed)
            throw new InvalidOperationException(
                $"Stop {Position} has already been confirmed.");

        Status = ETripStopStatus.Confirmed;
        ConfirmedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Records that the vehicle passed the stop and nobody boarded.
    /// </summary>
    internal void Skip()
    {
        if (Status == ETripStopStatus.Skipped)
            throw new InvalidOperationException(
                $"Stop {Position} has already been skipped.");

        Status = ETripStopStatus.Skipped;
        ConfirmedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Applies the state the driver reported for this stop.
    /// </summary>
    /// <param name="status">State reported for the stop.</param>
    internal void ApplyStatus(ETripStopStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        if (status == Status) return;

        switch (status)
        {
            case ETripStopStatus.Confirmed:
                Confirm();
                break;
            case ETripStopStatus.Skipped:
                Skip();
                break;
            default:
                // Returning a stop to pending clears the moment it was served.
                Status = ETripStopStatus.Pending;
                ConfirmedAt = null;
                break;
        }
    }
}
