using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.Aggregates;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;
using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;

namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Repositories;

public interface INotificationRepository : IBaseRepository<Notification>
{
    /// <summary>
    ///   Find a notification by its identifier. The key is a NotificationId, so the base
    ///   FindByIdAsync(int) cannot be used: Entity Framework rejects an int for that key.
    /// </summary>
    Task<Notification?> FindByIdAsync(NotificationId id, CancellationToken cancellationToken);

    Task<IEnumerable<Notification>> FindByProfileIdAsync(ProfileId profileId, CancellationToken cancellationToken = default);

    Task<IEnumerable<Notification>> FindByStudentIdAsync(StudentId studentId, CancellationToken cancellationToken = default);
}