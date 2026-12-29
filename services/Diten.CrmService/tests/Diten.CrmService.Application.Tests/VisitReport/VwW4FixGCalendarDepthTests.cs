using Diten.CrmService.Application.Features.VisitWorkspace;
using Diten.CrmService.Application.Features.VisitWorkspace.Queries;
using Diten.CrmService.Domain.Entities;
using Xunit;

namespace Diten.CrmService.Application.Tests.VisitReport;

/// <summary>WP-VW-W4-FIX-g (AC-1) — the workspace calendar says each visit's depth (light | full).</summary>
public sealed partial class VisitWorkspaceW2Tests
{
    [Fact]
    public async Task FixG_AC1_the_calendar_reads_light_for_a_quick_visit_and_full_for_the_rest()
    {
        var light = Seed(Today);
        light.VisitDepth = PlannedVisitDepths.Light;
        light.Source = PlannedVisitSource.Unplanned;
        var full = Seed(Today);

        var visits = (await Calendar(RepCaller()).Handle(new GetWorkspaceCalendarQuery("2026-10-12", "2026-10-18"), default)).Data!.Visits;

        Assert.Equal("light", visits.Single(v => v.PlannedVisitId == light.Id).VisitDepth);
        Assert.Equal("full", visits.Single(v => v.PlannedVisitId == full.Id).VisitDepth);
    }
}
