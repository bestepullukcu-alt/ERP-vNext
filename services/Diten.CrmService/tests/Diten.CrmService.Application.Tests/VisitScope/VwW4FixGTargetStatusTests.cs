using Diten.CrmService.Domain.Entities;
using Xunit;

namespace Diten.CrmService.Application.Tests.VisitScope;

/// <summary>WP-VW-W4-FIX-g (AC-8, K-g8) — on the PRODUCTION target-status reader: a quick visit is the doctor's last visit
/// but never one of the visits the frequency asks for (done, planned, remaining); a full unplanned visit still counts.</summary>
public sealed partial class VisitPlanningTargetStatusTests
{
    [Theory]
    [InlineData(PlannedVisitDepths.Light, 0, 3)]
    [InlineData(PlannedVisitDepths.Full, 1, 2)]
    [InlineData(null, 1, 2)]
    public async Task FixG_AC8_a_reported_quick_visit_is_the_last_visit_but_not_a_done_one(string? depth, int done, int remaining)
    {
        var w = new World();
        var doctor = w.Doctor("Ayşe Kaya", required: 3);
        var executed = new DateTimeOffset(2026, 10, 13, 10, 30, 0, TimeSpan.Zero);
        var plan = w.Plan(doctor, new DateOnly(2026, 10, 13));
        w.Plans.Inner.Items.Single(p => p.Id == plan).VisitDepth = depth;
        w.Report(plan, VisitExecutionOutcome.Completed, executed);

        var status = (await w.Reader().ReadAsync(w.Request(doctor), default))[doctor];

        Assert.Equal((done, remaining), (status.Done, status.Remaining));
        Assert.Equal(executed, status.LastVisitDate);
        Assert.False(status.NeverVisited);
    }

    [Fact]
    public async Task FixG_AC8_an_open_quick_visit_does_not_lower_the_remaining_visits()
    {
        var w = new World();
        var doctor = w.Doctor("Ayşe Kaya", required: 2);
        var open = w.Plan(doctor, Today); // opened today, not reported yet
        w.Plans.Inner.Items.Single(p => p.Id == open).VisitDepth = PlannedVisitDepths.Light;
        w.Plan(doctor, new DateOnly(2026, 10, 20));

        var status = (await w.Reader().ReadAsync(w.Request(doctor), default))[doctor];

        Assert.Equal((0, 1, 1), (status.Done, status.Planned, status.Remaining));
    }
}
