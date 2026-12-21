using Diten.CrmService.Application.Features.PlannedVisit;
using Diten.CrmService.Application.Features.VisitExecution;
using Diten.CrmService.Application.Features.VisitReport.Handlers.QueryHandlers;
using Diten.CrmService.Application.Features.VisitReport.Queries;
using Xunit;

namespace Diten.CrmService.Application.Tests.VisitExecution;

/// <summary>
/// WP-VW-W3-FIX-2 (Acceptance 3–4) — on the PRODUCTION handlers. A product without content is a product card in the
/// presentation: its time, interest, flags, objection and own note are captured like any product's, and an OLDER client
/// that sends a slide time for the card (an empty step id) is not refused — that one entry is dropped and never stored.
/// Every other wrong slide time is still 400. The calendar item carries the item's frozen warnings (the reason).
/// </summary>
public sealed partial class VisitExecutionW3Tests
{
    [Fact]
    public async Task Fix2_an_empty_step_slide_time_on_a_product_without_content_is_accepted_and_dropped()
    {
        var plan = Seed(); // ProductA: one step · ProductB: no step (a product without content)
        var dto = await StartedAsync(plan);
        var capture = Capture(
            timings: new[] { new VisitProductTimingInput(ProductA, 40), new VisitProductTimingInput(ProductB, 25) },
            slides: new[] { new VisitSlideTimingInput(ProductA, StepA1, 40), new VisitSlideTimingInput(ProductB, Guid.Empty, 25) },
            marks: new[] { new VisitMarkInput(ProductB, "interested", new[] { "objection" }, "price") },
            personal: new[] { new VisitPersonalNoteInput(ProductB, "sözlü anlattım") });

        Assert.Null(VisitExecutionRules.ValidateCapture(plan, capture)); // the rule itself accepts it

        var ok = await Capturer().Handle(new CaptureVisitExecutionCommand(dto.Id, capture), default);
        Assert.Equal(200, ok.StatusCode);
        // the card's slide time is NOT stored; the product's time, mark and own note are
        var slide = Assert.Single(ok.Data!.SlideTimings);
        Assert.Equal((ProductA, StepA1), (slide.ProductId, slide.StepId));
        Assert.DoesNotContain(_executions.Items.Single().SlideTimings, s => s.StepId == Guid.Empty);
        Assert.Contains(ok.Data.ProductTimings, t => t.ProductId == ProductB && t.Seconds == 25);
        var mark = Assert.Single(ok.Data.Marks);
        Assert.Equal((ProductB, "interested", "price"), (mark.ProductId, mark.Interest, mark.ObjectionCategory));

        // the finish drops it the same way
        _clock.Value = Now.AddMinutes(5);
        var finished = await Capturer().Handle(new FinishVisitExecutionCommand(dto.Id, capture), default);
        Assert.Equal(200, finished.StatusCode);
        Assert.DoesNotContain(_executions.Items.Single().SlideTimings, s => s.StepId == Guid.Empty);
    }

    [Fact]
    public async Task Fix2_every_other_wrong_slide_time_is_still_400()
    {
        var plan = Seed();
        var dto = await StartedAsync(plan);
        var bad = new[]
        {
            Capture(slides: new[] { new VisitSlideTimingInput(ProductA, Guid.NewGuid(), 5) }),     // an unknown step of a product WITH steps
            Capture(slides: new[] { new VisitSlideTimingInput(ProductA, Guid.Empty, 5) }),         // an empty step on a product WITH steps
            Capture(slides: new[] { new VisitSlideTimingInput(Guid.NewGuid(), Guid.Empty, 5) }),   // a product not in the plan
            Capture(slides: new[] { new VisitSlideTimingInput(ProductB, Guid.NewGuid(), 5) })      // a real-looking step on the step-less product
        };
        foreach (var capture in bad)
        {
            Assert.NotNull(VisitExecutionRules.ValidateCapture(plan, capture));
            AssertCode(await Capturer().Handle(new CaptureVisitExecutionCommand(dto.Id, capture), default),
                400, VisitExecutionErrorCodes.CaptureInvalid);
        }
    }

    [Fact]
    public async Task Fix2_the_calendar_item_carries_the_frozen_warnings_of_a_product_without_content()
    {
        var plan = Seed();
        plan.ContentItems[1].Warnings = new List<string> { "no_approved_content" };
        var calendar = new GetVisitCalendarHandler(
            TenantCtx(), _plans, _reports, RepCaller(), new VisitTargetNameReader(_accounts, _contacts), null, _clock, _executions);

        var item = (await calendar.Handle(new GetVisitCalendarQuery("2026-10-15", "2026-10-15"), default)).Data!.Items.Single();

        var withoutContent = item.PlannedContent!.Single(c => c.ProductId == ProductB);
        Assert.Empty(withoutContent.Steps);
        Assert.Equal(new[] { "no_approved_content" }, withoutContent.Warnings);
        Assert.Empty(item.PlannedContent!.Single(c => c.ProductId == ProductA).Warnings!);
    }
}
