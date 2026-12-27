using Diten.CrmService.Application.Features.VisitReport.Commands;
using Diten.CrmService.Application.Features.VisitReport.V2;
using Diten.CrmService.Domain.Entities;
using Xunit;

namespace Diten.CrmService.Application.Tests.VisitWorkspace;

/// <summary>
/// WP-VW-W4-FIX-e (Acceptance 6) — on the PRODUCTION report v2 service: a visit with a plan product and an EXTRA product
/// (<c>rep-extra</c>) on the same journey. The report's pre-fill and its submit mark the extra section
/// <c>unplanned = true, extra = true</c>; on submit only the plan product's journey moves.
/// </summary>
public sealed partial class VwW4ReportV2Tests
{
    [Fact]
    public async Task FixE_only_the_plan_product_moves_its_journey_and_the_extra_section_is_unplanned_and_extra()
    {
        var w = new World();
        var plan = w.DoctorPlan();
        var journeyId = plan.ContentItems[0].JourneyId;
        plan.ContentItems.Add(new PlannedVisitContentItem
        {
            ProductId = ProductB, JourneyId = journeyId, StageIndex = 0, Order = 2, Role = StrategyProductLineRoles.NonPromo,
            Source = PlannedVisitContentItemSources.RepExtra, Steps = { new PlannedVisitContentStep { StepId = Guid.NewGuid() } }
        });
        w.Journey((null, 0), (null, 1), (null, 2));

        // the pre-fill: the extra item is a section of its own, flagged for the "extra product" label
        var prefill = (await w.Queries().Handle(new GetVisitReportV2PrefillQuery(plan.Id), default)).Data!;
        var prefillExtra = prefill.Body.ProductSections!.Single(s => s.ProductId == ProductB);
        Assert.True(prefillExtra.Extra);
        Assert.True(prefillExtra.Unplanned);
        var prefillPlan = prefill.Body.ProductSections!.Single(s => s.ProductId == ProductA);
        Assert.False(prefillPlan.Extra);
        Assert.False(prefillPlan.Unplanned);

        var body = w.Complete(plan);
        body = body with { ProductSections = body.ProductSections!.Append(Section(ProductB)).ToList() }; // the client says nothing
        Assert.True((await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, body, null), default)).IsSuccessful);

        var progress = Assert.Single(w.Progress.Items);                       // the extra product moved no journey
        Assert.Equal((ProductA, 1), (progress.ProductId, progress.CurrentStageIndex));
        var stored = w.Reports.Items.Single().ProductSections;
        var extra = stored.Single(s => s.ProductId == ProductB);
        Assert.Equal((true, true), (extra.Unplanned, extra.Extra));
        var planned = stored.Single(s => s.ProductId == ProductA);
        Assert.Equal((false, false), (planned.Unplanned, planned.Extra));
    }

    [Fact]
    public void FixE_a_section_added_by_the_rep_is_unplanned_but_not_extra()
    {
        var w = new World();
        var plan = w.DoctorPlan();
        var added = Section(Guid.NewGuid());

        VisitReportV2Rules.ApplyServerFields(added, plan, null);

        Assert.Equal((true, false), (added.Unplanned, added.Extra));
    }
}
