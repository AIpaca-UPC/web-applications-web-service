using AIpaca.Rumbo.Platform.RouteScheduleManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.RouteScheduleManagement.Domain.Model.Queries;
using AIpaca.Rumbo.Platform.RouteScheduleManagement.Interfaces.Acl;
using AIpaca.Rumbo.Platform.RouteScheduleManagement.Interfaces.Rest.Transform;

namespace AIpaca.Rumbo.Platform.RouteScheduleManagement.Application.Acl;

/// <summary>
/// Default implementation of the <see cref="IRouteContextFacade" /> contract.
/// </summary>
/// <param name="routeQueryService">Read operations of this bounded context.</param>
public class RouteContextFacade(IRouteQueryService routeQueryService) : IRouteContextFacade
{
    /// <inheritdoc />
    public async Task<PublishedRouteSnapshot?> FetchPublishedRouteByIdAsync(
        int routeId,
        CancellationToken cancellationToken = default)
    {
        if (routeId < 1) return null;

        var route = await routeQueryService.Handle(
            new GetRouteByIdQuery(routeId), cancellationToken);

        // An unpublished route has no runs: its stops and schedule may still change.
        if (route is null || !route.IsPublished) return null;

        var stops = route.Stops
            .OrderBy(stop => stop.Position)
            .Select(stop => new RouteStopSnapshot(
                stop.Id,
                stop.Position,
                stop.Address,
                route.Assignments
                    .FirstOrDefault(assignment => assignment.StopId == stop.Id)?
                    .StudentId.Value))
            .ToList();

        return new PublishedRouteSnapshot(
            route.Id.Value,
            route.Name,
            route.Code,
            RouteWireFormat.ToLiteral(route.Shift),
            route.DriverProfileId.Value,
            route.VehicleId?.Value,
            stops);
    }

    /// <inheritdoc />
    public async Task<TimeOnly?> FetchDepartureTimeAsync(
        int routeId,
        DayOfWeek dayOfWeek,
        CancellationToken cancellationToken = default)
    {
        if (routeId < 1) return null;

        var route = await routeQueryService.Handle(
            new GetRouteByIdQuery(routeId), cancellationToken);

        if (route is null) return null;

        return route.Schedule
            .FirstOrDefault(row => row.DayOfWeek == dayOfWeek)?
            .DepartureTime;
    }
}