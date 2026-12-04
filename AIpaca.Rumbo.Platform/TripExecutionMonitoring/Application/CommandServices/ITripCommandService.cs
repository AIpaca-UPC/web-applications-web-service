using AIpaca.Rumbo.Platform.Shared.Application.Model;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.Commands;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.CommandServices;

/// <summary>
/// Handles the commands of the Trip Execution &amp; Monitoring bounded context.
/// </summary>
public interface ITripCommandService
{
    Task<Result<Trip>> Handle(GenerateTripCommand command, CancellationToken cancellationToken);

    Task<Result<Trip>> Handle(UpdateTripCommand command, CancellationToken cancellationToken);

    Task<Result<Trip>> Handle(StartTripCommand command, CancellationToken cancellationToken);

    Task<Result<Trip>> Handle(CompleteTripCommand command, CancellationToken cancellationToken);

    Task<Result<Trip>> Handle(CancelTripCommand command, CancellationToken cancellationToken);

    Task<Result<Trip>> Handle(ConfirmTripStopCommand command, CancellationToken cancellationToken);

    Task<Result<Trip>> Handle(SkipTripStopCommand command, CancellationToken cancellationToken);
}
