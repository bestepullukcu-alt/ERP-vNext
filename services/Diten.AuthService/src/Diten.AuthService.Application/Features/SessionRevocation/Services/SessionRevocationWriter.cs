using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Domain.Entities;

namespace Diten.AuthService.Application.Features.SessionRevocation.Services;

/// <summary>
/// MOD-0360-FU02 DL-1 — <see cref="ISessionRevocationWriter"/>: the sequential revocation flow after the command's own attempt
/// row (pack §21 "Deneme satırının yeri (r6)", SQ-22 — no Mongo transaction).
///
/// <para><b>Why this order</b> (pack §19, R2-1, R2-3). The opening record alone cannot stop a sign-in that read the account
/// after it and before the business write; the CLOSING record, written after the business write and the key revocation,
/// is younger than any access token minted in that window, so the Gateway rejects it (<c>iat &lt; ceil(NotBeforeUtc)</c>);
/// the key such a sign-in wrote is ended by the key revocation or, if written after it, by the SECOND scan. A sign-in that
/// writes its key after the second scan meets the closing record in its issued-session guard.</para>
///
/// <para>Every failure is <see cref="SessionRevocationUnavailableException"/>; the caller answers 503. What was written stays
/// (records end more sessions, never fewer); a retry runs the flow again.</para>
/// </summary>
public sealed class SessionRevocationWriter : ISessionRevocationWriter
{
    private readonly ITokenRevocationRepository _revocations;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly ISessionAccessAuditWriter _sessionAudit;
    private readonly ISessionRevocationProbe _probe;
    private readonly TimeProvider _clock;

    public SessionRevocationWriter(
        ITokenRevocationRepository revocations,
        IRefreshTokenRepository refreshTokens,
        ISessionAccessAuditWriter sessionAudit,
        ISessionRevocationProbe probe,
        TimeProvider clock)
    {
        _revocations = revocations;
        _refreshTokens = refreshTokens;
        _sessionAudit = sessionAudit;
        _probe = probe;
        _clock = clock;
    }

    public async Task<SessionRevocationRun> OpenAsync(SessionRevocationStart start, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(start);
        if (start.AttemptId == Guid.Empty) throw new ArgumentException("The attempt row comes first: its id is required.", nameof(start));
        if (!SessionRevocationReasons.Recorded.Contains(start.Reason)) throw new ArgumentException("Unknown revocation reason.", nameof(start));

        var run = new SessionRevocationRun(start);
        await OpenMoreAsync(run, start.UserIds, ct);
        return run;
    }

    public async Task OpenMoreAsync(SessionRevocationRun run, IReadOnlyCollection<Guid> userIds, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(run);
        var opened = new List<Guid>();
        foreach (var userId in userIds.Distinct())
        {
            if (run.Has(userId)) continue;
            await WriteRecordAsync(run, userId, ct);
            run.Opened(userId);
            opened.Add(userId);
        }

        foreach (var userId in opened)
        {
            await _probe.ReachedAsync(SessionRevocationProbePoint.AfterOpeningRecord, run.Start.TenantId, userId, ct);
        }
    }

    public async Task<long> EndSessionsAndCloseAsync(SessionRevocationRun run, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(run);
        var tenantId = run.Start.TenantId;
        foreach (var userId in run.Users)
        {
            await _probe.ReachedAsync(SessionRevocationProbePoint.BeforeKeyRevocation, tenantId, userId, ct);
            long ended;
            try
            {
                ended = await _refreshTokens.RevokeLiveSessionsAsync(userId, tenantId, run.Start.Reason, ct);
            }
            catch (Exception exception) when (IsStepFailure(exception, ct))
            {
                throw new SessionRevocationUnavailableException("The live sessions could not be ended.", exception);
            }

            run.CountEnded(userId, ended);
        }

        return await CloseAsync(run, ct);
    }

    public async Task<long> CloseAsync(SessionRevocationRun run, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(run);
        var tenantId = run.Start.TenantId;

        // Closing record: younger than every access token minted while the business write and the key revocation ran.
        foreach (var userId in run.Users)
        {
            await _probe.ReachedAsync(SessionRevocationProbePoint.BeforeClosingRecord, tenantId, userId, ct);
            await WriteRecordAsync(run, userId, ct);
        }

        // Second scan: a key written after the key revocation and before the closing record ends here.
        foreach (var userId in run.Users)
        {
            await _probe.ReachedAsync(SessionRevocationProbePoint.BeforeSecondScan, tenantId, userId, ct);
            long ended;
            try
            {
                ended = await _refreshTokens.RevokeLiveSessionsAsync(userId, tenantId, run.Start.Reason, ct);
            }
            catch (Exception exception) when (IsStepFailure(exception, ct))
            {
                throw new SessionRevocationUnavailableException("The second key scan could not run.", exception);
            }

            run.CountEnded(userId, ended);
        }

        // Outcome rows: one per account, the reason and how many keys ended. Missing → the attempt reads "Unresolved".
        foreach (var userId in run.Users)
        {
            var outcome = new SessionAccessAuditEntry(
                Guid.NewGuid(),
                run.Start.AttemptId,
                SessionRevocationAuditEvents.SessionsRevoked,
                tenantId,
                run.Start.ActorUserId,
                SessionRevocationAuditEvents.UserEntityType,
                userId,
                [userId],
                new Dictionary<string, object?>
                {
                    ["command"] = run.Start.Command,
                    ["reason"] = run.Start.Reason,
                    ["endedSessions"] = run.Ended[userId]
                });
            try
            {
                await _sessionAudit.WriteOutcomeOnceAsync(outcome, ct);
            }
            catch (SessionAccessAuditUnavailableException exception)
            {
                throw new SessionRevocationUnavailableException("The outcome row could not be written.", exception);
            }
        }

        return run.TotalEnded;
    }

    private async Task WriteRecordAsync(SessionRevocationRun run, Guid userId, CancellationToken ct)
    {
        var record = TokenRevocation.Create(
            run.Start.TenantId,
            userId,
            sessionId: null,
            run.Start.Reason,
            _clock.GetUtcNow().UtcDateTime,
            run.Start.ActorUserId?.ToString("D"),
            SessionRevocationReasons.Recorded);
        try
        {
            await _revocations.CreateAsync(record, ct);
        }
        catch (Exception exception) when (IsStepFailure(exception, ct))
        {
            throw new SessionRevocationUnavailableException("The revocation record could not be written.", exception);
        }
    }

    private static bool IsStepFailure(Exception exception, CancellationToken ct) =>
        exception is not SessionRevocationUnavailableException
        && (exception is not OperationCanceledException || !ct.IsCancellationRequested);
}
