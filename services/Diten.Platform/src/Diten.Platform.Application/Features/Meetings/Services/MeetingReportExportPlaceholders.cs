using Diten.Platform.Application.Features.Tasks;

namespace Diten.Platform.Application.Features.Meetings.Services;

/// <summary>
/// S28-6 (pack S28-6, "Export") — the two placeholder codes of the action register as the TEXT a downloaded file
/// carries. An action row whose task the reader cannot read has <see cref="TaskLinks.InaccessibleTitleCode"/> as its
/// title; one whose current meeting the reader cannot view has
/// <see cref="MeetingReportActionRowDto.MeetingNotAccessibleCode"/> as its current-meeting title. The screen renders
/// both from the Report resx; the export (Platform has no localizer, see <see cref="MeetingReportExportDisclaimer"/>)
/// writes them through this one map, chosen by the export's <c>Locale</c>, so a raw code never reaches a CSV or JSON
/// file.
///
/// <para><b>ONE PLACE.</b> The same shape as <see cref="MeetingReportExportDisclaimer"/>: an
/// <see cref="StringComparer.OrdinalIgnoreCase"/> map, the key lower-cased with the invariant culture, English when the
/// locale is missing or unknown. The texts equal the Report resx values <c>ActionTaskNotAccessible</c> and
/// <c>ActionCurrentMeetingNotAccessible</c>; a front-end test reads both files and holds them to one text per language.</para>
/// </summary>
public static class MeetingReportExportPlaceholders
{
    private sealed record Texts(string Task, string Meeting);

    private static readonly IReadOnlyDictionary<string, Texts> ByLocale = new Dictionary<string, Texts>(StringComparer.OrdinalIgnoreCase)
    {
        ["en"] = new("A task you do not have access to", "A meeting you do not have access to"),
        ["tr"] = new("Erişiminiz olmayan bir görev", "Erişiminiz olmayan bir toplantı"),
        ["fr"] = new("Une tâche à laquelle vous n'avez pas accès", "Une réunion à laquelle vous n'avez pas accès"),
        ["es"] = new("Una tarea a la que no tiene acceso", "Una reunión a la que no tiene acceso"),
        ["zh"] = new("您无权访问的任务", "您无权访问的会议"),
        ["ar"] = new("مهمة ليس لديك صلاحية الوصول إليها", "اجتماع ليس لديك صلاحية الوصول إليه"),
        ["ru"] = new("Задача, к которой у вас нет доступа", "Совещание, к которому у вас нет доступа")
    };

    /// <summary>The text for a masked task, in <paramref name="locale"/> (English when missing or unknown).</summary>
    public static string TaskText(string? locale) => TextsFor(locale).Task;

    /// <summary>The text for a current meeting the reader cannot view, in <paramref name="locale"/>.</summary>
    public static string MeetingText(string? locale) => TextsFor(locale).Meeting;

    /// <summary>
    /// The action rows with each placeholder code replaced by its text. Every other cell, including the null
    /// <c>CurrentMeetingId</c>, <c>AssigneeUserId</c> and <c>DueAt</c> of a masked row, is untouched, so the file holds
    /// the rows the screen shows.
    /// </summary>
    public static IReadOnlyList<MeetingReportActionRowDto> Translate(IReadOnlyList<MeetingReportActionRowDto> rows, string? locale)
    {
        var texts = TextsFor(locale);
        return rows
            .Select(row => row with
            {
                Title = row.Title == TaskLinks.InaccessibleTitleCode ? texts.Task : row.Title,
                CurrentMeetingTitle = row.CurrentMeetingTitle == MeetingReportActionRowDto.MeetingNotAccessibleCode
                    ? texts.Meeting
                    : row.CurrentMeetingTitle
            })
            .ToList();
    }

    private static Texts TextsFor(string? locale)
    {
        var key = string.IsNullOrWhiteSpace(locale) ? "en" : locale.Trim().ToLowerInvariant();
        return ByLocale.TryGetValue(key, out var texts) ? texts : ByLocale["en"];
    }
}
