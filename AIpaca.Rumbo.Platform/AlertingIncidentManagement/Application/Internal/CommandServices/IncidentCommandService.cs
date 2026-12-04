using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.CommandServices;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Commands;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Errors;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Repositories;
using AIpaca.Rumbo.Platform.Shared.Application.Model;
using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.Internal.CommandServices;

/// <summary>
/// Incident command service.
/// </summary>
public class IncidentCommandService(
    IIncidentRepository incidentRepository,
    IUnitOfWork unitOfWork) : IIncidentCommandService
{
    public async Task<Result<Incident>> Handle(CreateIncidentCommand command, CancellationToken cancellationToken)
    {
        if (!Incident.HasValidContent(command.Title, command.Message))
            return Result<Incident>.Failure(AlertingError.InvalidIncidentData,
                $"An incident needs a title of up to {Incident.TitleMaxLength} characters " +
                $"and a message of up to {Incident.MessageMaxLength}.");

        var incident = new Incident(command);
        await incidentRepository.AddAsync(incident, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Incident>.Success(incident);
    }

    public async Task<Result<Incident>> Handle(UpdateIncidentCommand command, CancellationToken cancellationToken)
    {
        var incident = await incidentRepository.FindByIdAsync(command.IncidentId, cancellationToken);
        if (incident is null)
            return Result<Incident>.Failure(AlertingError.IncidentNotFound,
                $"No incident was found with identifier {command.IncidentId}.");

        if (!Incident.HasValidContent(command.Title, command.Message))
            return Result<Incident>.Failure(AlertingError.InvalidIncidentData,
                $"An incident needs a title of up to {Incident.TitleMaxLength} characters " +
                $"and a message of up to {Incident.MessageMaxLength}.");

        // A closed incident accepts only an unchanged copy of itself that still says it is
        // closed. Anything else would rewrite the record of what happened, or reopen it.
        if (incident.IsResolved)
        {
            var unchanged = command.Resolved
                && incident.Says(command.Title, command.Message, command.Priority, command.StudentIds);

            return unchanged
                ? Result<Incident>.Success(incident)
                : Result<Incident>.Failure(AlertingError.IncidentAlreadyResolved,
                    $"Incident {command.IncidentId} is resolved and can no longer be changed.");
        }

        incident.Revise(command.Title, command.Message, command.Priority, command.StudentIds);
        if (command.Resolved) incident.Resolve();

        incidentRepository.Update(incident);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Incident>.Success(incident);
    }

    public async Task<Result<Incident>> Handle(DeleteIncidentCommand command, CancellationToken cancellationToken)
    {
        var incident = await incidentRepository.FindByIdAsync(command.IncidentId, cancellationToken);
        if (incident is null)
            return Result<Incident>.Failure(AlertingError.IncidentNotFound,
                $"No incident was found with identifier {command.IncidentId}.");

        incidentRepository.Remove(incident);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Incident>.Success(incident);
    }
}