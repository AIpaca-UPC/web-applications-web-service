namespace AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Model.ValueObjects;

/// <summary>
/// How urgently an incident or a delay needs attention.
/// </summary>
/// <remarks>
/// Travels as REGULAR, IMPORTANT or CRITICAL. A client shows these in whatever language it
/// likes, but the platform stores the meaning and not the label, so a report written in
/// Spanish reads correctly in English.
/// </remarks>
public enum EAlertPriority
{
    Regular,
    Important,
    Critical
}