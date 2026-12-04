namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

/// <summary>
/// How late the service is running.
/// </summary>
/// <remarks>
/// Ranges and not minutes, because a driver reporting from the road picks one of three
/// answers and does not type a number. Travels as FIVE_MINUTES, TEN_MINUTES and
/// FIFTEEN_MINUTES_OR_MORE.
/// </remarks>
public enum EDelayMagnitude
{
    FiveMinutes,
    TenMinutes,
    FifteenMinutesOrMore
}