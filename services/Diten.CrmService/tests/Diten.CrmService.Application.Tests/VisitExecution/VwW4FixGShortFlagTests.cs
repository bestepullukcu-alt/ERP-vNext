using Diten.CrmService.Application.Features.VisitExecution;
using Diten.CrmService.Domain.Entities;
using Xunit;

namespace Diten.CrmService.Application.Tests.VisitExecution;

/// <summary>WP-VW-W4-FIX-g (AC-9, K-g6 a) — choosing a quick visit does not switch the duration flag off: a quick visit
/// under the tenant's threshold is flagged <c>short_visit</c> exactly like a full one, one over it is not. The start and the
/// finish work without any presentation.</summary>
public sealed partial class VisitExecutionW3Tests
{
    [Theory]
    [InlineData(PlannedVisitDepths.Light, 90, true)]
    [InlineData(PlannedVisitDepths.Light, 121, false)]
    [InlineData(null, 90, true)]
    [InlineData(null, 121, false)]
    public async Task FixG_AC9_a_quick_visit_under_the_threshold_is_flagged_short_as_today(string? depth, int seconds, bool flagged)
    {
        var plan = Seed();
        plan.VisitDepth = depth;
        var started = await StartedAsync(plan);
        _clock.Value = Now.AddSeconds(seconds);

        var finished = (await Capturer().Handle(new FinishVisitExecutionCommand(started.Id, Capture(
            timings: Array.Empty<VisitProductTimingInput>(), slides: Array.Empty<VisitSlideTimingInput>(),
            marks: Array.Empty<VisitMarkInput>(), note: "Kısa uğrama")), default)).Data!;

        Assert.Equal(flagged, finished.ShortVisit);
        Assert.Equal(flagged, finished.Flags.Contains("short_visit"));
        Assert.Equal(seconds, finished.DurationSeconds);
    }
}
