using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Xunit;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>MOD-0280-FU02 — which driver errors mean "another writer won, nothing was written".</summary>
public sealed class LeaveWriteConflictDetectorTests
{
    private readonly LeaveWriteConflictDetector _detector = new();

    [Fact]
    public void A_write_conflict_that_outlived_every_attempt_is_a_lost_race()
        => Assert.True(_detector.IsLostRace(Unavailable(LeaveFaults.WriteConflict()), CancellationToken.None));

    [Fact]
    public void A_commit_refused_with_the_transient_label_is_a_lost_race()
        => Assert.True(_detector.IsLostRace(LeaveFaults.Error(LeaveFaults.Transient), CancellationToken.None));

    [Fact]
    public void Both_labels_are_not_a_lost_race()
    {
        Assert.False(_detector.IsLostRace(
            LeaveFaults.Error(LeaveFaults.Transient, LeaveFaults.UnknownCommit), CancellationToken.None));
        Assert.False(_detector.IsLostRace(
            Unavailable(LeaveFaults.WriteConflict(LeaveFaults.UnknownCommit)), CancellationToken.None));
    }

    [Fact]
    public void A_transient_body_error_that_is_no_write_conflict_is_not_a_lost_race()
        => Assert.False(_detector.IsLostRace(Unavailable(LeaveFaults.Error(LeaveFaults.Transient)), CancellationToken.None));

    [Fact]
    public void Any_other_error_is_not_a_lost_race()
    {
        Assert.False(_detector.IsLostRace(LeaveFaults.Error(), CancellationToken.None));
        Assert.False(_detector.IsLostRace(Unavailable(null), CancellationToken.None));
        Assert.False(_detector.IsLostRace(new InvalidOperationException("x"), CancellationToken.None));
    }

    [Fact]
    public void A_cancelled_request_is_never_a_lost_race()
        => Assert.False(_detector.IsLostRace(LeaveFaults.Error(LeaveFaults.Transient), new CancellationToken(canceled: true)));

    private static PlatformTransactionUnavailableException Unavailable(Exception? inner) => new("Injected fault.", inner);
}
