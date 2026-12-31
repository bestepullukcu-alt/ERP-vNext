using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S53 P2 (DL-53, R-3) — while the export is closed, no production code outside its definition and its handler
/// names <c>ExportMeetingReportQuery</c>: there is no second door to the handler. A scan of the Platform sources.
/// </summary>
public sealed class MeetingReportExportSenderTests
{
    [Fact]
    public void Only_the_definition_and_the_handler_name_the_export_query()
    {
        Assert.Equal(
            new[]
            {
                "Diten.Platform.Application/Features/Meetings/Handlers/QueryHandlers/MeetingReportQueryHandlers.cs",
                "Diten.Platform.Application/Features/Meetings/MeetingReportModels.cs"
            },
            FilesContaining("ExportMeetingReportQuery"));
    }

    /// <summary>The positive control: the same scan finds the action that sends the report's own query.</summary>
    [Fact]
    public void The_scan_finds_the_action_that_sends_the_report_query()
    {
        Assert.Contains(
            "Diten.Platform.API/Controllers/MeetingsController.cs", FilesContaining("new GetMeetingReportQuery("));
    }

    private static string[] FilesContaining(string text)
    {
        var root = SourceRoot();
        return Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Select(file => (File: file, Relative: Path.GetRelativePath(root, file).Replace('\\', '/')))
            .Where(f => !f.Relative.Split('/').Any(part => part is "bin" or "obj" or "node_modules" or "tests"))
            .Where(f => File.ReadAllText(f.File).Contains(text, StringComparison.Ordinal))
            .Select(f => f.Relative)
            .Order(StringComparer.Ordinal)
            .ToArray();
    }

    private static string SourceRoot()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            var candidate = Path.Combine(folder.FullName, "services", "Diten.Platform", "src");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException("services/Diten.Platform/src was not found above the test output directory.");
    }
}
