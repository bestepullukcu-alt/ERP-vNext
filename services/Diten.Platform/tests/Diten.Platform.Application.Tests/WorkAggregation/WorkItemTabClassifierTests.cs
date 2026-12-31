using System.Text.Json;
using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Features.WorkAggregation.Services;
using Xunit;

namespace Diten.Platform.Application.Tests.WorkAggregation;

/// <summary>
/// MOD-0024-FU01 AC-1 — the tab and segment rule, against the table of cases the SCREEN is tested against too
/// (<c>frontend/Diten.Web/tests/wcn-server-tab-parity.test.js</c> reads the same file). A case changed for one side is a
/// red test on the other.
/// </summary>
public sealed class WorkItemTabClassifierTests
{
    // The six rows of §4.1 (row 1 has two arms, tested apart), the three of §4.2, and every order conflict between them.
    private static readonly string[] RequiredRules =
    [
        "tab-1-status", "tab-1-lifecycle", "tab-2", "tab-3", "tab-4", "tab-5", "tab-6",
        "segment-1", "segment-2", "segment-3",
        "order-1-2", "order-1-3", "order-1-4", "order-1-5", "order-2-3", "order-2-4", "order-2-5",
        "order-3-5", "order-segment-1-2"
    ];

    private static readonly string[] ActedOnDirectly =
        ["approval", "review", "issue", "exception", "meetingInvite", "inquiry"];

    public static TheoryData<string> CaseNames()
    {
        var names = new TheoryData<string>();
        foreach (var tabCase in WorkItemTabCases.Load())
        {
            names.Add(tabCase.Name);
        }

        return names;
    }

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void The_server_puts_every_case_in_the_tab_and_segment_the_table_names(string name)
    {
        var tabCase = WorkItemTabCases.Load().Single(c => c.Name == name);

        var classified = WorkItemTabClassifier.Classify(tabCase.ToItem());

        Assert.Equal((tabCase.Tab, tabCase.Segment), (classified.Tab, classified.Segment));
    }

    [Fact]
    public void The_table_covers_every_rule_and_every_order_conflict()
    {
        var cases = WorkItemTabCases.Load();

        Assert.Empty(RequiredRules.Except(cases.SelectMany(c => c.Rules)));
        Assert.Empty(ActedOnDirectly.Except(
            cases.Where(c => c.Rules.Contains("tab-5")).Select(c => c.Item.WorkIntent)));
        Assert.Empty(WorkItemContract.Tabs.Except(cases.Select(c => c.Tab)));
        Assert.Empty(WorkItemContract.Segments.Except(cases.Select(c => c.Segment).OfType<string>()));
        // The arm that the status alone would miss: a closed lifecycle under a status that still reads Pending.
        Assert.Contains(cases, c => c.Item is { NormalizedStatus: "Pending", TaskLifecycle: "Done" });
    }
}

/// <summary>The shared table, as the server's tests read it.</summary>
internal sealed record WorkItemTabCases(
    string Name, IReadOnlyList<string> Rules, WorkItemTabCases.CaseItem Item, string Tab, string? Segment)
{
    internal sealed record CaseItem(
        string WorkIntent, string NormalizedStatus, string TaskLifecycle, string AdmissionState, string? ViewerRelation);

    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    public static IReadOnlyList<WorkItemTabCases> Load()
        => JsonSerializer.Deserialize<List<WorkItemTabCases>>(File.ReadAllText(FixturePath()), Web)
           ?? throw new InvalidOperationException("The table of tab cases is empty.");

    public WorkItemProjectionDto ToItem() => WorkItemSamples.Item("case") with
    {
        WorkIntent = Item.WorkIntent,
        NormalizedStatus = Item.NormalizedStatus,
        TaskLifecycle = Item.TaskLifecycle,
        AdmissionState = Item.AdmissionState,
        ViewerRelation = Item.ViewerRelation
    };

    // Read from the source tree, where the Web test reads it from, not from a copy in the build output.
    private static string FixturePath()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null
               && !File.Exists(Path.Combine(dir.FullName, ".git"))
               && !Directory.Exists(Path.Combine(dir.FullName, ".git")))
        {
            dir = dir.Parent;
        }

        Assert.NotNull(dir);
        return Path.Combine(dir!.FullName,
            "services", "Diten.Platform", "tests", "Diten.Platform.Application.Tests",
            "WorkAggregation", "Fixtures", "work-item-tab-cases.json");
    }
}
