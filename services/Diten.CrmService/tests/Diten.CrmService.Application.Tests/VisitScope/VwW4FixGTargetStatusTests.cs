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

    [Theory]
    [InlineData(PlannedVisitDepths.Light, false)]
    [InlineData(PlannedVisitDepths.Full, true)]
    [InlineData(null, true)]
    public async Task FixG_F2_a_quick_visit_is_no_planned_visit_of_the_selected_week(string? depth, bool planned)
    {
        var w = new World();
        var doctor = w.Doctor("Ayşe Kaya", required: 2);
        var visit = w.Plan(doctor, new DateOnly(2026, 10, 21));
        w.Plans.Inner.Items.Single(p => p.Id == visit).VisitDepth = depth;

        var status = (await w.Reader().ReadAsync(w.Request(doctor) with { WeekStart = Week43 }, default))[doctor];

        Assert.Equal(planned, status.PlannedThisWeek);
    }

    /// <summary>Twice in the 4-week period = every second week, measured from the last visit that COUNTS: a full one in week 41,
    /// then a quick (or a full) one in week 42.</summary>
    [Theory]
    [InlineData(PlannedVisitDepths.Light, true)]  // two weeks since week 41: due in week 43
    [InlineData(PlannedVisitDepths.Full, false)]  // nothing remains
    public async Task FixG_F2_F8a_due_this_week_is_not_measured_from_a_quick_visit(string depth, bool due)
    {
        var w = new World();
        var doctor = w.Doctor("Ayşe Kaya", required: 2);
        w.Report(w.Plan(doctor, new DateOnly(2026, 10, 6)), VisitExecutionOutcome.Completed, new DateTimeOffset(2026, 10, 6, 10, 0, 0, TimeSpan.Zero));
        var second = w.Plan(doctor, new DateOnly(2026, 10, 13));
        w.Plans.Inner.Items.Single(p => p.Id == second).VisitDepth = depth;
        w.Report(second, VisitExecutionOutcome.Completed, new DateTimeOffset(2026, 10, 13, 10, 0, 0, TimeSpan.Zero));

        var week42 = (await w.Reader().ReadAsync(w.Request(doctor) with { WeekStart = Week42 }, default))[doctor];
        var week43 = (await w.Reader().ReadAsync(w.Request(doctor) with { WeekStart = Week43 }, default))[doctor];

        Assert.False(week42.DueThisWeek); // one week since week 41
        Assert.Equal(due, week43.DueThisWeek);
        Assert.Equal(new DateTimeOffset(2026, 10, 13, 10, 0, 0, TimeSpan.Zero), week43.LastVisitDate);
    }
}
