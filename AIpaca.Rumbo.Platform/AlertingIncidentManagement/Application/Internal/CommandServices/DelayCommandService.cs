using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.CommandServices;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Errors;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Repositories;
using AIpaca.Rumbo.Platform.Shared.Application.Model;
using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.Internal.CommandServices;

/// <summary>
/// Delay command service.
/// </summary>
public class DelayCommandService(
    IDelayRepository delayRepository,
    IUnitOfWork unitOfWork) : IDelayCommandService
{
    public async Task<Result<Delay>> Handle(CreateDelayCommand command, CancellationToken cancellationToken)
    {
        if (!Delay.HasValidCause(command.Cause))
            return Result<Delay>.Failure(AlertingError.InvalidDelayData,
                $"A delay needs a cause of up to {Delay.CauseMaxLength} characters.");

        var delay = new Delay(command);
        await delayRepository.AddAsync(delay, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Delay>.Success(delay);
    }

    public async Task<Result<Delay>> Handle(UpdateDelayCommand command, CancellationToken cancellationToken)
    {
        var delay = await delayRepository.FindByIdAsync(command.DelayId, cancellationToken);
        if (delay is null)
            return Result<Delay>.Failure(AlertingError.DelayNotFound,
                $"No delay was found with identifier {command.DelayId}.");

        if (!Delay.HasValidCause(command.Cause))
            return Result<Delay>.Failure(AlertingError.InvalidDelayData,
                $"A delay needs a cause of up to {Delay.CauseMaxLength} characters.");

        delay.Revise(command.Cause, command.Priority, command.Magnitude, command.StudentIds);

        delayRepository.Update(delay);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Delay>.Success(delay);
    }

    public async Task<Result<Delay>> Handle(DeleteDelayCommand command, CancellationToken cancellationToken)
    {
        var delay = await delayRepository.FindByIdAsync(command.DelayId, cancellationToken);
        if (delay is null)
            return Result<Delay>.Failure(AlertingError.DelayNotFound,
                $"No delay was found with identifier {command.DelayId}.");

        delayRepository.Remove(delay);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Delay>.Success(delay);
    }
}