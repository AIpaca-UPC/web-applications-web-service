namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;

/// <summary>
/// State of a trip along its execution.
/// </summary>
/// <remarks>
/// A completed or cancelled trip is final. Declaring the states here, and the transitions in
/// the aggregate, is what keeps a button on a screen from driving the state of the service.
/// </remarks>
public enum ETripStatus
{
    Scheduled = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}