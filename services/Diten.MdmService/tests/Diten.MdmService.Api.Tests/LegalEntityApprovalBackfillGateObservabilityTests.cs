using System.Globalization;
using System.Net;
using Diten.MdmService.Api.Services.LegalEntities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Xunit;
using Gate = Diten.MdmService.Api.Tests.LegalEntityApprovalBackfillGateKit;
using Kit = Diten.MdmService.Api.Tests.LegalEntityApprovalBackfillHttpKit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T14 (b)–(d) (MDM-0220-DL1, rev 2026-12-02b, §22.3.1 G.3–G.4): no attempt limit; log lines of the gate
/// and the store carry no exception object, no exception text and no port; the gate's counters follow it and stop at the
/// dispose. Each test builds its own derived host or variant (the meter belongs to the host: no shared value).
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class LegalEntityApprovalBackfillGateObservabilityTests(MdmHttpHost host)
{
    private static readonly string[] ExceptionTexts =
        ["Document failed validation", "WriteError", "A timeout occurred", "selecting a server", "Exception:"];

    // (b) No attempt limit: the server-side failure stays until at least three failed attempts, then goes → a later attempt opens.
    [Fact]
    public async Task Gate_opens_on_a_later_attempt_after_three_failures()
    {
        var row = Kit.NewRow(Guid.NewGuid(), 4, null);
        var derived = new GateHost([row], rejectReceipts: true);
        try
        {
            await Gate.StartAsync(derived);
            await Gate.WaitUntilAsync(() => Task.FromResult(Gate.GateErrors(derived.Logs).Count >= 3),
                LegalEntityApprovalBackfillGate.RetryDelay(1) + LegalEntityApprovalBackfillGate.RetryDelay(2) + TimeSpan.FromSeconds(20),
                "three failed attempts");
            await Gate.AssertPendingAsync(await Gate.LookupValidationAsync(derived, row));

            await Gate.LiftReceiptValidatorAsync(Gate.OwnDatabase(derived));
            var within = Gate.LastNamedDelay(Gate.GateErrors(derived.Logs)) + TimeSpan.FromSeconds(10);
            await Gate.WaitUntilAsync(async () =>
                (await Gate.LookupValidationAsync(derived, row)).StatusCode == HttpStatusCode.OK, within, "a later attempt opens");

            Assert.True(Gate.GateErrors(derived.Logs).Count >= 3);
            Assert.Single(derived.Logs.Entries, e => e.Level == LogLevel.Information
                && e.Category.EndsWith(Gate.GateCategorySuffix, StringComparison.Ordinal) && e.Message.Contains("completed on attempt"));
        }
        finally
        {
            await derived.DisposeAsync();
        }
    }

    // (c) One Error per failed attempt, exactly the expected text; one Information on success; no exception object and no
    // exception text in any entry of the gate's or the store's category (the store's transfer_failed warning included).
    [Fact]
    public async Task Gate_and_store_logs_carry_no_exception_object_or_text()
    {
        var recorder = new ExceptionRecordingLoggerProvider();
        var row = Kit.NewRow(Guid.NewGuid(), 4, null);
        var derived = new GateHost([row], rejectReceipts: true, recorder: recorder);
        try
        {
            await Gate.StartAsync(derived);
            Assert.NotEmpty(recorder.Of(Gate.GateCategorySuffix).Where(e => e.Level == LogLevel.Error));
            await Gate.LiftReceiptValidatorAsync(Gate.OwnDatabase(derived));
            await Gate.WaitUntilAsync(async () =>
                (await Gate.LookupValidationAsync(derived, row)).StatusCode == HttpStatusCode.OK,
                LegalEntityApprovalBackfillGate.RetryDelay(1) + TimeSpan.FromSeconds(25), "the gate opens");

            var gate = recorder.Of(Gate.GateCategorySuffix);
            var errors = gate.Where(e => e.Level == LogLevel.Error).ToList();
            Assert.NotEmpty(errors);
            for (var n = 1; n <= errors.Count; n++)
            {
                var typeName = System.Text.RegularExpressions.Regex.Match(errors[n - 1].Message, @"failed \((?<t>[^)]*)\)").Groups["t"].Value;
                var expected = string.Format(CultureInfo.CurrentCulture,
                    "Legal entity approval backfill attempt {0} failed ({1}); next attempt in {2} s; the Legal Entity endpoints answer 503 LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING.",
                    n, typeName, LegalEntityApprovalBackfillGate.RetryDelay(n).TotalSeconds);
                Assert.Equal(expected, errors[n - 1].Message);
                Assert.Matches("^[A-Za-z_][A-Za-z0-9_]*$", typeName);
            }

            Assert.Single(gate, e => e.Level == LogLevel.Information && e.Message.Contains("completed on attempt"));
            var store = recorder.Of(Gate.StoreCategorySuffix);
            Assert.Contains(store, e => e.Message.Contains("transfer_failed")); // the receipt failure went through it
            foreach (var entry in gate.Concat(store))
            {
                Assert.Null(entry.Exception);
                foreach (var text in ExceptionTexts) Assert.DoesNotContain(text, entry.Message);
            }
        }
        finally
        {
            await derived.DisposeAsync();
        }
    }

    // (c) Mongo away (the loopback forwarder refuses): no entry of the two categories carries the forwarder's port or an
    // exception text, and none carries an exception object.
    [Fact]
    public async Task Mongo_away_logs_carry_no_port_and_no_exception_text()
    {
        var recorder = new ExceptionRecordingLoggerProvider();
        using var forwarder = new LoopbackForwarder();
        var away = forwarder.Client();
        await using var variant = host.Variant(services =>
        {
            services.RemoveAll<IMongoClient>();
            services.AddSingleton(away);
            services.RemoveAll<IMongoDatabase>();
            services.AddScoped(_ => away.GetDatabase(MdmHttpHost.DatabaseName));
            services.AddSingleton<ILoggerProvider>(recorder);
        });

        var entries = recorder.Of(Gate.GateCategorySuffix).Concat(recorder.Of(Gate.StoreCategorySuffix)).ToList();
        Assert.Contains(entries, e => e.Level == LogLevel.Error);
        var port = forwarder.Port.ToString(CultureInfo.InvariantCulture);
        foreach (var entry in entries)
        {
            Assert.Null(entry.Exception);
            Assert.DoesNotContain(port, entry.Message);
            foreach (var text in ExceptionTexts) Assert.DoesNotContain(text, entry.Message);
        }
    }

    // (d) Counters: attempt_failed +1 per failed attempt (tag error = the type name the Error line names); pending 1 while
    // closed and 0 after; completed 1 after the gate opens; refused +1 per 503 answered. A closed host's gate disposed:
    // no failed attempt and no Error line of the gate's category after the dispose.
    [Fact]
    public async Task Counters_follow_the_gate_and_stop_at_dispose()
    {
        using var reader = new GateMeterReader();
        var row = Kit.NewRow(Guid.NewGuid(), 4, null);
        var derived = new GateHost([row], rejectReceipts: true);
        try
        {
            await Gate.StartAsync(derived);
            var meter = GateMeterReader.MeterOf(derived);
            var errors = Gate.GateErrors(derived.Logs);
            Assert.NotEmpty(errors);
            Assert.True(reader.Sum(meter, "mdm.legal_entity.approval_backfill_attempt_failed") >= 1);
            var named = System.Text.RegularExpressions.Regex.Match(errors[0], @"failed \((?<t>[^)]*)\)").Groups["t"].Value;
            Assert.All(reader.FailedErrors(meter), tag => Assert.Equal(named, tag));
            Assert.Equal(1, reader.Pending(meter));
            Assert.Equal(0, reader.Sum(meter, "mdm.legal_entity.approval_backfill_completed"));

            var refusedBefore = reader.Sum(meter, "mdm.legal_entity.approval_backfill_refused");
            await Gate.AssertPendingAsync(await Gate.LookupValidationAsync(derived, row));
            await Gate.AssertPendingAsync(await Gate.LookupValidationAsync(derived, row));
            Assert.Equal(refusedBefore + 2, reader.Sum(meter, "mdm.legal_entity.approval_backfill_refused"));

            await Gate.LiftReceiptValidatorAsync(Gate.OwnDatabase(derived));
            await Gate.WaitUntilAsync(async () =>
                (await Gate.LookupValidationAsync(derived, row)).StatusCode == HttpStatusCode.OK,
                Gate.LastNamedDelay(Gate.GateErrors(derived.Logs)) + TimeSpan.FromSeconds(10), "the gate opens");
            Assert.Equal(Gate.GateErrors(derived.Logs).Count,
                reader.Sum(meter, "mdm.legal_entity.approval_backfill_attempt_failed"));
            Assert.Equal(0, reader.Pending(meter));
            Assert.Equal(1, reader.Sum(meter, "mdm.legal_entity.approval_backfill_completed"));
        }
        finally
        {
            await derived.DisposeAsync();
        }

        // A host whose gate is closed, disposed: nothing more is counted or logged as an error after the dispose.
        var closed = new GateHost([Kit.NewRow(Guid.NewGuid(), 4, null)], rejectReceipts: true);
        try
        {
            await Gate.StartAsync(closed);
            var meter = GateMeterReader.MeterOf(closed);
            Assert.Equal(1, reader.Pending(meter));
            await closed.DisposeAsync();
            var failedAtDispose = reader.Sum(meter, "mdm.legal_entity.approval_backfill_attempt_failed");
            var errorsAtDispose = Gate.GateErrors(closed.Logs).Count;
            await Task.Delay(LegalEntityApprovalBackfillGate.RetryDelay(1) + TimeSpan.FromSeconds(3));
            Assert.Equal(failedAtDispose, reader.Sum(meter, "mdm.legal_entity.approval_backfill_attempt_failed"));
            Assert.Equal(errorsAtDispose, Gate.GateErrors(closed.Logs).Count);
        }
        finally
        {
            await closed.DisposeAsync();
        }
    }
}
