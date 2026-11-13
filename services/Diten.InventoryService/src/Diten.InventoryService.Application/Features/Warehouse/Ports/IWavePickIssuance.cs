namespace Diten.InventoryService.Application.Features.Warehouse.Ports;

/// <summary>One planned pick of the outbound — an allocation's planned bin — and its place in the wave's pick route.</summary>
public sealed record WaveIssueItem(int AllocSeq, Guid LocationId, int Sequence);

/// <summary>Open the deferred outbound's pick tasks for a wave. <see cref="Items"/> must be the outbound's whole plan.</summary>
public sealed record WaveIssueRequest(Guid WaveId, string WaveNumber, Guid ActorUserId, Guid OutboundId, IReadOnlyList<WaveIssueItem> Items);

/// <summary>Open the deferred outbound's pick tasks as if there were no wave (wave management was switched off, pack §8.19).</summary>
public sealed record WaveImmediateIssueRequest(Guid OutboundId, Guid ActorUserId, string Reason);

/// <summary>Cancel the outbound's untouched pick tasks of a wave and defer it again (the wave recall, pack §8.9).</summary>
public sealed record WaveWithdrawRequest(Guid WaveId, Guid OutboundId, Guid ActorUserId, string Reason);

/// <summary>Why an outbound's tasks were not opened (pack §8.6) — a business answer, never a failure.</summary>
public enum WaveIssueIneligibleCode
{
    OutboundCancelled,
    NotDeferred,
    IssuedToOtherWave,
    PlanMismatch,
    NotAllocated
}

/// <summary>
/// <c>Issued { TaskIds, TaskNumbers }</c> (also for a replay — <see cref="Replay"/>, nothing written) or <c>Ineligible { Code }</c>
/// (nothing written).
/// </summary>
public sealed record WaveIssueResult(bool Issued, IReadOnlyList<Guid> TaskIds, IReadOnlyList<string> TaskNumbers, WaveIssueIneligibleCode? Code, bool Replay)
{
    public static WaveIssueResult Done(IReadOnlyList<Guid> taskIds, IReadOnlyList<string> taskNumbers, bool replay = false)
        => new(true, taskIds, taskNumbers, null, replay);

    public static WaveIssueResult Ineligible(WaveIssueIneligibleCode code) => new(false, [], [], code, false);
}

public enum WaveWithdrawOutcome
{
    /// <summary>The wave's tasks of the outbound are cancelled and the outbound is deferred again (also the replay of an earlier withdrawal).</summary>
    Withdrawn,

    /// <summary>A task of the wave was started (a posted / pending confirmation, an in-flight lock, or not Open): nothing written.</summary>
    Started,

    /// <summary>The outbound's tasks were not opened by this wave and it was never withdrawn from it: nothing written.</summary>
    NotIssuedByWave
}

public sealed record WaveWithdrawResult(WaveWithdrawOutcome Outcome, IReadOnlyList<string> CancelledTaskNumbers);

/// <summary>
/// MOD-0178's port for MOD-0180 (pack §5.1 X-4, §8.6, §8.19): the ONLY way MOD-0180 opens or withdraws pick tasks — MOD-0178's own code
/// writes MOD-0178's records. Every call is ONE outbound and ONE MOD-0178 transaction, all or nothing; a call that finds its own earlier
/// write answers it again without writing (replay). A technical failure (data store, record counter, cancellation) is thrown — the outcome
/// is then unknown to the caller, and a repeat is safe. The acting user is the caller's scope user (the request's member names the same
/// user); the central record is the calling MOD-0180 command's (the transaction enlists it — no second record).
/// </summary>
public interface IWavePickIssuance
{
    Task<WaveIssueResult> IssueAsync(WaveIssueRequest request, CancellationToken cancellationToken = default);

    Task<WaveIssueResult> IssueImmediateAsync(WaveImmediateIssueRequest request, CancellationToken cancellationToken = default);

    Task<WaveWithdrawResult> WithdrawAsync(WaveWithdrawRequest request, CancellationToken cancellationToken = default);
}
