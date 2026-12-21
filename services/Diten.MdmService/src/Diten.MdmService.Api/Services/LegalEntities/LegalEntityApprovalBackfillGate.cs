using System.Diagnostics.Metrics;
using Diten.MdmService.Domain.Repositories;

namespace Diten.MdmService.Api.Services.LegalEntities;

/// <summary>
/// MOD-0220 §22.3.1 B.1 and G (rev 2026-12-02b; owner decisions 04 "Açılsın, yalnız şirket araması beklesin" and 05 "Evet,
/// hepsi beklesin") — the replica's readiness gate for the Legal Entity surface. One in-memory flag per process: it starts
/// closed and opens only (a) with start-up maintenance on, when one backfill run (<see cref="LegalEntityApprovalStatusBackfillRunner"/>)
/// returned without an exception, or (b) with maintenance off, when the read-only check finds no candidate tenant without
/// a completion marker; it never closes again. While it is closed <see cref="LegalEntityApprovalBackfillGateFilter"/>
/// answers 503 LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING on every Legal Entity endpoint (G.1 rows 1–10); nothing else is
/// affected. <see cref="StartAsync"/> never throws and never stops the start: it waits for the first attempt at most
/// <see cref="StartWait"/>, and failed attempts are retried in the background after <see cref="RetryDelay"/> (5 s doubled,
/// capped at 300 s, no attempt limit) until one succeeds or the application stops. A singleton started once from
/// Program.cs. Log lines carry no exception object, no exception text, no connection and no company data (G.4).
/// </summary>
public sealed class LegalEntityApprovalBackfillGate : IDisposable
{
    public const string MeterName = "Diten.MdmService.LegalEntities";

    public static readonly TimeSpan StartWait = TimeSpan.FromSeconds(10);
    private const int FirstRetryDelaySeconds = 5;
    private const int MaxRetryDelaySeconds = 300;

    private readonly IServiceScopeFactory _scopes;
    private readonly LegalEntityApprovalStatusBackfillRunner _runner;
    private readonly ILogger<LegalEntityApprovalBackfillGate> _logger;
    private readonly CancellationTokenSource _disposing = new();
    private readonly Counter<long> _attemptFailed;
    private readonly Counter<long> _completed;
    private readonly Counter<long> _refused;
    private CancellationTokenSource? _stopping;
    private int _open;
    private int _disposed;
    private int _unmarkedTenants;
    private bool _runStartupMaintenance;

    public LegalEntityApprovalBackfillGate(
        IServiceScopeFactory scopes,
        LegalEntityApprovalStatusBackfillRunner runner,
        IMeterFactory meterFactory,
        ILogger<LegalEntityApprovalBackfillGate> logger)
    {
        _scopes = scopes;
        _runner = runner;
        _logger = logger;
        // The meter is the host's own (its IMeterFactory), never a static one: two hosts in one process share no value.
        var meter = meterFactory.Create(new MeterOptions(MeterName));
        meter.CreateObservableGauge("mdm.legal_entity.approval_backfill_pending", () => IsOpen ? 0 : 1);
        _attemptFailed = meter.CreateCounter<long>("mdm.legal_entity.approval_backfill_attempt_failed");
        _completed = meter.CreateCounter<long>("mdm.legal_entity.approval_backfill_completed");
        _refused = meter.CreateCounter<long>("mdm.legal_entity.approval_backfill_refused");
    }

    /// <summary>The delay before the next attempt after <paramref name="consecutiveFailures"/> failed attempts (n ≥ 1).</summary>
    public static TimeSpan RetryDelay(int consecutiveFailures)
    {
        var seconds = Math.Min(MaxRetryDelaySeconds, FirstRetryDelaySeconds * Math.Pow(2, Math.Min(consecutiveFailures - 1, 16)));
        return TimeSpan.FromSeconds(seconds);
    }

    /// <summary>True once the replica's backfill (or, without maintenance, the read-only check) succeeded.</summary>
    public bool IsOpen => Volatile.Read(ref _open) == 1;

    /// <summary>
    /// Called once by Program.cs on every API-serving start. Never throws and never stops the start: it starts attempt 1,
    /// waits for it at most <see cref="StartWait"/> (an attempt that succeeds within it opens the gate before the port
    /// opens), then leaves the retries running in the background and returns with the gate open or closed.
    /// </summary>
    public async Task StartAsync(bool runStartupMaintenance, CancellationToken applicationStopping)
    {
        _runStartupMaintenance = runStartupMaintenance;
        if (Volatile.Read(ref _disposed) == 1) return;
        _stopping = CancellationTokenSource.CreateLinkedTokenSource(applicationStopping, _disposing.Token);
        var stopping = _stopping.Token;

        var first = AttemptAsync(1, stopping);
        try
        {
            var winner = await Task.WhenAny(first, Task.Delay(StartWait, stopping));
            if (winner == first)
            {
                await first;
            }
            else if (!stopping.IsCancellationRequested)
            {
                _logger.LogWarning("Legal entity approval backfill attempt 1 still running after {StartWaitSeconds} s; the start goes on with the Legal Entity endpoints answering 503 LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING.", StartWait.TotalSeconds);
            }
        }
        catch (Exception) when (stopping.IsCancellationRequested)
        {
            return; // stopped while starting: not a failure, nothing logged
        }

        if (!stopping.IsCancellationRequested)
        {
            _ = RetryAsync(first, stopping);
        }
    }

    private async Task<bool> AttemptAsync(int attempt, CancellationToken stopping)
    {
        try
        {
            var done = _runStartupMaintenance ? await RunBackfillAttemptAsync(stopping) : await CheckTransferDoneAsync(stopping);
            if (done)
            {
                Open(attempt);
                return true;
            }

            // Only the no-maintenance check answers "not done" without an exception: an unmarked candidate tenant (G.5).
            _logger.LogWarning("Legal entity approval backfill check {Attempt} found {UnmarkedTenantCount} candidate tenant(s) without a completion marker (start-up maintenance is off, nothing is transferred); next check in {NextDelaySeconds} s; the Legal Entity endpoints answer 503 LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING.", attempt, Volatile.Read(ref _unmarkedTenants), RetryDelay(attempt).TotalSeconds);
            CountFailedAttempt("UnmarkedCandidateTenant");
            return false;
        }
        catch (Exception exception) when (!stopping.IsCancellationRequested)
        {
            CountFailedAttempt(exception.GetType().Name);
            _logger.LogError("Legal entity approval backfill attempt {Attempt} failed ({ErrorType}); next attempt in {NextDelaySeconds} s; the Legal Entity endpoints answer 503 LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING.", attempt, exception.GetType().Name, RetryDelay(attempt).TotalSeconds);
            return false;
        }
    }

    /// <summary>Maintenance on: one full backfill run (it lists the candidate tenants again); returned = done.</summary>
    private async Task<bool> RunBackfillAttemptAsync(CancellationToken stopping)
    {
        await _runner.RunAsync(stopping);
        return true;
    }

    /// <summary>
    /// Maintenance off (G.5): the read-only check — the candidate tenants, then each one's completion marker. Done when no
    /// candidate tenant lacks a marker. Writes nothing.
    /// </summary>
    private async Task<bool> CheckTransferDoneAsync(CancellationToken stopping)
    {
        await using var scope = _scopes.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<ILegalEntityApprovalStatusBackfillStore>();
        var unmarked = 0;
        foreach (var tenantId in await store.GetCandidateTenantsAsync(stopping))
        {
            if (!await store.MarkerExistsAsync(tenantId, stopping)) unmarked++;
        }

        Volatile.Write(ref _unmarkedTenants, unmarked);
        return unmarked == 0;
    }

    /// <summary>The background retries: one attempt at a time, after the back-off, until one succeeds or the stop.</summary>
    private async Task RetryAsync(Task<bool> first, CancellationToken stopping)
    {
        try
        {
            var opened = await first;
            for (var attempt = 2; !opened && !stopping.IsCancellationRequested; attempt++)
            {
                await Task.Delay(RetryDelay(attempt - 1), stopping);
                opened = await AttemptAsync(attempt, stopping);
            }
        }
        catch (Exception) when (stopping.IsCancellationRequested)
        {
            // stopped: not a failure, nothing logged
        }
    }

    private void Open(int attempt)
    {
        if (Interlocked.CompareExchange(ref _open, 1, 0) != 0) return;
        _completed.Add(1);
        _logger.LogInformation("Legal entity approval backfill completed on attempt {Attempt}; the Legal Entity endpoints are open.", attempt);
    }

    private void CountFailedAttempt(string errorType)
    {
        if (Volatile.Read(ref _disposed) == 1) return; // after the dispose no failed attempt is counted
        _attemptFailed.Add(1, new KeyValuePair<string, object?>("error", errorType));
    }

    /// <summary>One refusal by the filter (a 503 LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING answered).</summary>
    public void CountRefused() => _refused.Add(1);

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
        _disposing.Cancel();
    }
}
