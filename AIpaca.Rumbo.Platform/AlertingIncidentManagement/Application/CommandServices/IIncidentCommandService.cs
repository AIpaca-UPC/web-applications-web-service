using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.Shared.Application.Model;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.CommandServices;

/// <summary>
/// Incident command service.
/// </summary>
public interface IIncidentCommandService
{
    Task<Result<Incident>> Handle(CreateIncidentCommand command, CancellationToken cancellationToken);

    Task<Result<Incident>> Handle(UpdateIncidentCommand command, CancellationToken cancellationToken);

    Task<Result<Incident>> Handle(DeleteIncidentCommand command, CancellationToken cancellationToken);
}