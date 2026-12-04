using System.Globalization;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.TripExecutionMonitoring.Interfaces.Rest.Transform;

/// <summary>
/// Converts REST wire values into trip domain types and formats domain values for responses.
/// </summary>
/// <remarks>
/// The wire names are written out one by one instead of being derived from the enum: the
/// client expects <c>IN_PROGRESS</c>, and upper-casing <c>InProgress</c> would quietly produce
/// <c>INPROGRESS</c> and break the screen that reads it.
/// </remarks>
public static class TripWireFormat
{
    /// <summary>
    /// Converts a trip status into its wire representation.
    /// </summary>
    /// <param name="status">Status held by the aggregate.</param>
    /// <returns>The literal the API exposes.</returns>
    public static string ToLiteral(ETripStatus status) => status switch
    {
        ETripStatus.Scheduled => "SCHEDULED",
        ETripStatus.InProgress => "IN_PROGRESS",
        ETripStatus.Completed => "COMPLETED",
        ETripStatus.Cancelled => "CANCELLED",
        _ => throw new ArgumentOutOfRangeException(nameof(status))
    };

    /// <summary>
    /// Converts a stop status into its wire representation.
    /// </summary>
    /// <param name="status">Status held by the stop.</param>
    /// <returns>The literal the API exposes.</returns>
    public static string ToLiteral(ETripStopStatus status) => status switch
    {
        ETripStopStatus.Pending => "PENDING",
        ETripStopStatus.Confirmed => "CONFIRMED",
        ETripStopStatus.Skipped => "SKIPPED",
        _ => throw new ArgumentOutOfRangeException(nameof(status))
    };

    /// <summary>
    /// Converts a trip shift into its wire representation.
    /// </summary>
    /// <param name="shift">Shift held by the aggregate.</param>
    /// <returns>The literal the API exposes.</returns>
    public static string ToLiteral(ETripShift shift) => shift switch
    {
        ETripShift.Morning => "MORNING",
        ETripShift.Afternoon => "AFTERNOON",
        _ => throw new ArgumentOutOfRangeException(nameof(shift))
    };

    /// <summary>
    /// Reads a trip status sent by a client.
    /// </summary>
    /// <param name="value">Literal received in the request.</param>
    /// <returns>The status, as the domain names it.</returns>
    /// <exception cref="ArgumentException">When the literal is not a known status.</exception>
    public static ETripStatus ToTripStatus(string value) =>
        Normalize(value) switch
        {
            "SCHEDULED" => ETripStatus.Scheduled,
            "INPROGRESS" => ETripStatus.InProgress,
            "COMPLETED" => ETripStatus.Completed,
            "CANCELLED" => ETripStatus.Cancelled,
            "CANCELED" => ETripStatus.Cancelled,
            _ => throw new ArgumentException($"'{value}' is not a known trip status.")
        };

    /// <summary>
    /// Reads a stop status sent by a client.
    /// </summary>
    /// <param name="value">Literal received in the request.</param>
    /// <returns>The status, as the domain names it.</returns>
    /// <exception cref="ArgumentException">When the literal is not a known status.</exception>
    public static ETripStopStatus ToStopStatus(string value) =>
        Normalize(value) switch
        {
            "PENDING" => ETripStopStatus.Pending,
            "CONFIRMED" => ETripStopStatus.Confirmed,
            "SKIPPED" => ETripStopStatus.Skipped,
            _ => throw new ArgumentException($"'{value}' is not a known stop status.")
        };

    /// <summary>
    /// Reads a service date written as yyyy-MM-dd.
    /// </summary>
    /// <param name="value">Literal received in the request.</param>
    /// <returns>The calendar date.</returns>
    /// <exception cref="ArgumentException">When the literal is not such a date.</exception>
    public static DateOnly ToServiceDate(string value)
    {
        if (!DateOnly.TryParseExact(
                value,
                ["yyyy-MM-dd"],
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
            throw new ArgumentException("Service date must be written as yyyy-MM-dd.");

        return date;
    }

    /// <summary>
    /// Formats a calendar date for the API.
    /// </summary>
    /// <param name="date">Date held by the aggregate.</param>
    /// <returns>The date as yyyy-MM-dd.</returns>
    public static string ToLiteral(DateOnly date) =>
        date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>
    /// Formats a wall-clock time for the API.
    /// </summary>
    /// <param name="time">Time held by the aggregate, when there is one.</param>
    /// <returns>The time as HH:mm:ss, or null.</returns>
    public static string? ToLiteral(TimeOnly? time) =>
        time?.ToString("HH:mm:ss", CultureInfo.InvariantCulture);

    /// <summary>
    /// Strips the separators a client may use, so MORNING and Morning both read the same.
    /// </summary>
    private static string Normalize(string value) =>
        (value ?? string.Empty)
        .Trim()
        .Replace("_", string.Empty)
        .Replace("-", string.Empty)
        .Replace(" ", string.Empty)
        .ToUpperInvariant();
}
