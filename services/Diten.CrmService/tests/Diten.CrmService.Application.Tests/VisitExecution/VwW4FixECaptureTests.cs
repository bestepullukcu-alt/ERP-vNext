using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Features.PlannedVisit.Commands;
using Diten.CrmService.Application.Features.PlannedVisit.ExtraProducts;
using Diten.CrmService.Application.Features.PlannedVisit.Handlers.CommandHandlers;
using Diten.CrmService.Application.Features.VisitExecution;
using Diten.CrmService.Application.Tests.VisitContentSequence;
using Diten.CrmService.Domain.Entities;
using Xunit;

namespace Diten.CrmService.Application.Tests.VisitExecution;

/// <summary>
/// WP-VW-W4-FIX-e (Acceptance 5) — on the PRODUCTION handlers: a product added as an EXTRA while the visit is in progress
/// (the extra-products command, append) is a product of the visit from then on, so the capture rule (which reads the
/// visit's CURRENT items) accepts its time and its mark.
/// </summary>
public sealed partial class VisitExecutionW3Tests
{
    [Fact]
    public async Task FixE_an_extra_product_added_in_progress_takes_its_time_and_mark_in_the_capture()
    {
        var plan = Seed();
        var dto = await StartedAsync(plan);
        var extra = Guid.NewGuid();
        var appender = new UpdatePlannedVisitExtraProductsHandler(
            TenantCtx(), new NullActorContext(), _plans, _executions, _reports, RepCaller(),
            new PlannedVisitExtraProductResolver(new VisitContentTestKit().Resolver), _clock);

        var capture = Capture(
            timings: new[] { new VisitProductTimingInput(ProductA, 30), new VisitProductTimingInput(extra, 45) },
            marks: new[] { new VisitMarkInput(extra, "interested", Array.Empty<string>(), null) });
        Assert.NotNull(VisitExecutionRules.ValidateCapture(plan, capture)); // before the add: not a product of the visit

        var added = await appender.Handle(new UpdatePlannedVisitExtraProductsCommand(
            plan.Id, new[] { new PlannedVisitProductInput(extra, null) }, null), default);
        Assert.Equal(200, added.StatusCode);
        var stored = _plans.Items.Single(p => p.Id == plan.Id);
        Assert.Equal(PlannedVisitContentItemSources.RepExtra, stored.ContentItems.Single(i => i.ProductId == extra).Source);

        Assert.Null(VisitExecutionRules.ValidateCapture(stored, capture));
        var ok = await Capturer().Handle(new CaptureVisitExecutionCommand(dto.Id, capture), default);
        Assert.Equal(200, ok.StatusCode);
        Assert.Contains(ok.Data!.ProductTimings, t => t.ProductId == extra && t.Seconds == 45);
        Assert.Equal((extra, "interested"), (ok.Data.Marks.Single().ProductId, ok.Data.Marks.Single().Interest));
    }
}
