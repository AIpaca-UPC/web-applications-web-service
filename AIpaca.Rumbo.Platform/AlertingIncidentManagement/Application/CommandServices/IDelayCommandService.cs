using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.Shared.Application.Model;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.CommandServices;

/// <summary>
/// Delay command service.
/// </summary>
public interface IDelayCommandService
{
    Task<Result<Delay>> Handle(CreateDelayCommand command, CancellationToken cancellationToken);

    Task<Result<Delay>> Handle(UpdateDelayCommand command, CancellationToken cancellationToken);

    Task<Result<Delay>> Handle(DeleteDelayCommand command, CancellationToken cancellationToken);
}