namespace Diten.Platform.Application.Features.Leave.Services;

/// <summary>
/// MOD-0280-FU02 — tells the loser of a write race (nothing was written: 409) from a store that did not answer (503).
/// The implementation knows the database driver; this side does not.
/// </summary>
public interface ILeaveWriteConflictDetector
{
    /// <summary>False for a cancelled request, and whenever the commit's result is unknown.</summary>
    bool IsLostRace(Exception exception, CancellationToken cancellationToken);
}
