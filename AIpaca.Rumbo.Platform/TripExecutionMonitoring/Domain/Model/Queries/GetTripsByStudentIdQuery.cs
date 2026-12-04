namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Queries;

/// <summary>Request for the trips a student travels on.</summary>
/// <param name="StudentId">Identifier of the student.</param>
public record GetTripsByStudentIdQuery(int StudentId);
