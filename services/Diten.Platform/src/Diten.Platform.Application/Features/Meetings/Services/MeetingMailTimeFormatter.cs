using System.Globalization;

namespace Diten.Platform.Application.Features.Meetings.Services;

/// <summary>
/// MOD-0357 S29 — an instant as the meeting mails write it: the local wall-clock time, the zone's id as it is and
/// that instant's own offset, e.g. <c>2027-01-12 14:00 (Europe/Istanbul, UTC+03:00)</c>. Pure: no I/O, no clock read.
/// </summary>
public static class MeetingMailTimeFormatter
{
    public static string Format(DateTimeOffset instant, TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(zone);

        var local = TimeZoneInfo.ConvertTime(instant, zone);
        var sign = local.Offset < TimeSpan.Zero ? '-' : '+';
        var offset = local.Offset.Duration();

        return string.Create(
            CultureInfo.InvariantCulture,
            $"{local:yyyy-MM-dd HH:mm} ({zone.Id}, UTC{sign}{offset:hh\\:mm})");
    }
}
