using Diten.CrmService.Application.Tests.VisitContentSequence;
using Diten.CrmService.Domain.Entities;
using Xunit;

namespace Diten.CrmService.Application.Tests.VisitPlanning;

/// <summary>
/// WP-VW-W4-FIX-e (Acceptance 7) — on the PRODUCTION planning engine: a product the doctor was told as an EXTRA item
/// (<c>rep-extra</c>) on an earlier stored visit is not counted as told — the next visit's stage stays where the
/// doctor's progress puts it; the same product told as a PLAN item still moves the projection one stage on (unchanged).
/// Both projections are covered: the doctor's content (pending before the horizon) and the scheduled visit's items.
/// </summary>
public sealed partial class VisitPlanningTests
{
    [Fact]
    public async Task FixE_an_extra_item_on_an_earlier_visit_is_not_told_and_a_plan_item_still_is()
    {
        // extra: the earlier visit told A as an EXTRA item → no projection
        var kitExtra = new VisitContentTestKit();
        var a = kitExtra.AddProduct("A");
        var envExtra = Env.WithTwoDoctors(kitExtra);
        envExtra.SeedPlanWithContent(envExtra.DoctorA, new DateOnly(2026, 8, 25), a, PlannedVisitStatus.Planned)
            .ContentItems.Single().Source = PlannedVisitContentItemSources.RepExtra;

        var extraPreview = (await envExtra.Engine.PreviewAsync(envExtra.Session, envExtra.Options(), default)).Preview!;

        Assert.Equal(0, extraPreview.Content.Single(c => c.ContactId == envExtra.DoctorA).Items!.Single().StageIndex);
        Assert.Equal(0, extraPreview.Scheduled.Single(s => s.ContactId == envExtra.DoctorA).ContentItems!.Single().StageIndex);

        // plan: the same visit told A as a PLAN item → one stage on (the pre-FIX-e rule, unchanged)
        var kitPlan = new VisitContentTestKit();
        var b = kitPlan.AddProduct("A");
        var envPlan = Env.WithTwoDoctors(kitPlan);
        envPlan.SeedPlanWithContent(envPlan.DoctorA, new DateOnly(2026, 8, 25), b, PlannedVisitStatus.Planned)
            .ContentItems.Single().Source = PlannedVisitContentItemSources.Play;

        var planPreview = (await envPlan.Engine.PreviewAsync(envPlan.Session, envPlan.Options(), default)).Preview!;

        Assert.Equal(1, planPreview.Content.Single(c => c.ContactId == envPlan.DoctorA).Items!.Single().StageIndex);
        Assert.Equal(1, planPreview.Scheduled.Single(s => s.ContactId == envPlan.DoctorA).ContentItems!.Single().StageIndex);
    }
}
