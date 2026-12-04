namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Errors;

/// <summary>
/// Defines errors reported by the Trip Execution &amp; Monitoring context.
/// </summary>
public enum TripsError
{
    None,
    TripNotFound,
    TripStopNotFound,
    RouteNotFound,
    RouteNotPublished,
    RouteDoesNotOperateOnDate,
    TripAlreadyGenerated,
    InvalidTripData,
    InvalidTripTransition,
    TripAlreadyFinished,
    TripStopsStillPending,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
