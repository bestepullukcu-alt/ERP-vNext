using Diten.MdmService.Api.Services.LegalEntities;
using Xunit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T14 (a) (MDM-0220-DL1, rev 2026-12-02b, §22.3.1 G.4) — the gate's back-off: 5 s after the first failed
/// attempt, doubled each time, capped at 300 s; a very long failure streak neither overflows nor passes the cap.
/// </summary>
public sealed class LegalEntityApprovalBackfillGateRetryDelayTests
{
    [Theory]
    [InlineData("N1")]
    [InlineData("N2")]
    [InlineData("N3")]
    [InlineData("N4")]
    [InlineData("N5")]
    [InlineData("N6")]
    [InlineData("N7")]
    [InlineData("N8")]
    [InlineData("N50")]
    public void Retry_delay_doubles_from_5_s_and_is_capped_at_300_s(string retryCase)
    {
        var (failures, seconds) = retryCase switch
        {
            "N1" => (1, 5),
            "N2" => (2, 10),
            "N3" => (3, 20),
            "N4" => (4, 40),
            "N5" => (5, 80),
            "N6" => (6, 160),
            "N7" => (7, 300),
            "N8" => (8, 300),
            "N50" => (50, 300),
            _ => throw new ArgumentOutOfRangeException(nameof(retryCase))
        };

        Assert.Equal(TimeSpan.FromSeconds(seconds), LegalEntityApprovalBackfillGate.RetryDelay(failures));
    }
}
