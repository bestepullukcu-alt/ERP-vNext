using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Kit = Diten.MdmService.Api.Tests.LegalEntityApprovalBackfillHttpKit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T7 / AC-T14 (MDM-0220-DL1, rev 2026-12-02b) — what the readiness-gate tests of this project share:
/// a host derived from MdmHttpHost (unchanged) that, BEFORE it is built, pings its own mongod and prepares it (seed rows,
/// a receipts collection whose validator refuses every insert, a failCommand fail point); a logger provider that keeps
/// each call's exception argument; a loopback TCP forwarder that first refuses and later forwards; and the gate's meter
/// read through a MeterListener. Used only by the DL-1 gate tests.
/// </summary>
internal static class LegalEntityApprovalBackfillGateKit
{
    public const string Pending = "LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING";
    public const string Receipts = "mdm_legal_entity_approval_backfill_receipts";
    public const string Markers = "mdm_maintenance_markers";
    public const string GateCategorySuffix = ".LegalEntityApprovalBackfillGate";
    public const string StoreCategorySuffix = ".LegalEntityApprovalStatusBackfillStore";
    public const string MeterName = "Diten.MdmService.LegalEntities";
    private static readonly Regex NextDelay = new(@"next attempt in (?<s>[0-9]+(?:[.,][0-9]+)?) s", RegexOptions.CultureInvariant);

    public static readonly FilterDefinition<BsonDocument> NoReceiptAccepted =
        Builders<BsonDocument>.Filter.Exists("MDM0220DL1TestRejectsEveryReceipt", true);

    /// <summary>Starts the derived host; a failure before its own mongod answered is the mongod's, named as such.</summary>
    public static async Task StartAsync(GateHost host)
    {
        try
        {
            await host.InitializeAsync();
        }
        catch (Exception exception) when (!host.Pinged)
        {
            throw new InvalidOperationException(
                "OWNED_TEST_MONGO_DERIVED_HOST_UNAVAILABLE: the derived host's own mongod did not start or answer.", exception);
        }
    }

    /// <summary>
    /// AC-T6 row 1, raw (as a pre-DL-1 binary left it): Active (4), no ApprovalStatus element, Version 0, not deleted.
    /// </summary>
    public static void InsertRow1(IMongoDatabase database, Kit.Row row) =>
        database.GetCollection<BsonDocument>(Kit.LegalEntities).InsertOne(new BsonDocument
        {
            ["_id"] = new BsonBinaryData(row.Id, GuidRepresentation.Standard),
            ["TenantId"] = new BsonBinaryData(row.TenantId, GuidRepresentation.Standard),
            ["Code"] = row.Code,
            ["LegalName"] = row.LegalName,
            ["LegalFormCode"] = "CORPORATION",
            ["OrganizationRoleCode"] = "LEGALENTITY",
            ["CountryCode"] = "TR",
            ["BaseCurrencyCode"] = "TRY",
            ["RegisteredAddressJson"] = string.Empty,
            ["OperationalStatus"] = row.Operational,
            ["IsDeleted"] = false,
            ["Version"] = 0
        });

    public static IMongoDatabase OwnDatabase(MdmHttpHost host) =>
        new MongoClient(MongoClientSettings.FromConnectionString(host.MongoConnectionString)).GetDatabase(MdmHttpHost.DatabaseName);

    public static Task LiftReceiptValidatorAsync(IMongoDatabase database) =>
        database.RunCommandAsync<BsonDocument>(new BsonDocument
        {
            { "collMod", Receipts },
            { "validator", new BsonDocument() },
            { "validationLevel", "off" }
        });

    public static async Task<long> CountAsync(IMongoDatabase database, string collection) =>
        await database.GetCollection<BsonDocument>(collection).CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty);

    public static IReadOnlyList<string> GateErrors(LogSink logs, int skip = 0) =>
        logs.Entries.Skip(skip).Where(e => e.Level == LogLevel.Error && e.Category.EndsWith(GateCategorySuffix, StringComparison.Ordinal))
            .Select(e => e.Message).ToList();

    /// <summary>The delay the gate's last Error line names ("next attempt in N s").</summary>
    public static TimeSpan LastNamedDelay(IReadOnlyList<string> gateErrors)
    {
        Assert.NotEmpty(gateErrors);
        var match = NextDelay.Match(gateErrors[^1]);
        Assert.True(match.Success, "no delay in: " + gateErrors[^1]);
        return TimeSpan.FromSeconds(double.Parse(match.Groups["s"].Value.Replace(',', '.'), CultureInfo.InvariantCulture));
    }

    public static async Task WaitUntilAsync(Func<Task<bool>> condition, TimeSpan within, string what)
    {
        var deadline = DateTime.UtcNow + within;
        while (true)
        {
            if (await condition()) return;
            if (DateTime.UtcNow > deadline) Assert.Fail($"not within {within.TotalSeconds:0} s: {what}");
            await Task.Delay(250);
        }
    }

    public static async Task<HttpResponseMessage> LookupValidationAsync(MdmHttpHost host, Kit.Row row,
        Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Diten.MdmService.Api.Controllers.GskusController>? factory = null)
    {
        var client = (factory ?? host.Factory).CreateClient();
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(
            "Bearer", host.Token(row.TenantId, Guid.NewGuid(), Kit.Read));
        return await client.GetAsync($"/api/legal-entities/{row.Id}/lookup-validation");
    }

    public static async Task AssertPendingAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(Pending, Envelope.FirstError(await Envelope.ReadAsync(response)));
    }
}

/// <summary>
/// MdmHttpHost (unchanged) with what a gate test needs written on its OWN mongod before the host is built — the host's
/// ConfigureMoreServices runs while the host is being built, i.e. before Program.cs reaches the gate's start call.
/// </summary>
internal sealed class GateHost : MdmHttpHost
{
    private readonly IReadOnlyList<LegalEntityApprovalBackfillHttpKit.Row> _rows;
    private readonly bool _rejectReceipts;
    private readonly bool _blockFirstDistinct;
    private readonly ILoggerProvider? _recorder;

    public GateHost(IReadOnlyList<LegalEntityApprovalBackfillHttpKit.Row>? rows = null, bool rejectReceipts = false,
        bool blockFirstDistinct = false, ILoggerProvider? recorder = null)
    {
        _rows = rows ?? [];
        _rejectReceipts = rejectReceipts;
        _blockFirstDistinct = blockFirstDistinct;
        _recorder = recorder;
    }

    public bool Pinged { get; private set; }

    /// <summary>When the fail point was set (AC-T7 (e)): the gate's first Distinct is blocked from about here.</summary>
    public DateTime? FailPointSetUtc { get; private set; }

    protected override void ConfigureMoreServices(IServiceCollection services)
    {
        var database = new MongoClient(MongoClientSettings.FromConnectionString(MongoConnectionString)).GetDatabase(DatabaseName);
        database.Client.GetDatabase("admin").RunCommand<BsonDocument>(new BsonDocument("ping", 1));
        Pinged = true;
        if (_recorder is not null) services.AddSingleton(_recorder);
        if (_rejectReceipts)
        {
            database.CreateCollection(LegalEntityApprovalBackfillGateKit.Receipts, new CreateCollectionOptions<BsonDocument>
            {
                Validator = LegalEntityApprovalBackfillGateKit.NoReceiptAccepted,
                ValidationAction = DocumentValidationAction.Error,
                ValidationLevel = DocumentValidationLevel.Strict
            });
        }

        foreach (var row in _rows) LegalEntityApprovalBackfillGateKit.InsertRow1(database, row);
        if (_blockFirstDistinct)
        {
            database.Client.GetDatabase("admin").RunCommand<BsonDocument>(new BsonDocument
            {
                { "configureFailPoint", "failCommand" },
                { "mode", new BsonDocument("times", 1) },
                { "data", new BsonDocument
                    {
                        { "failCommands", new BsonArray { "distinct" } },
                        { "blockConnection", true },
                        { "blockTimeMS", 15000 }
                    }
                }
            });
            FailPointSetUtc = DateTime.UtcNow;
        }
    }

    public void FailPointOff()
    {
        new MongoClient(MongoClientSettings.FromConnectionString(MongoConnectionString)).GetDatabase("admin")
            .RunCommand<BsonDocument>(new BsonDocument { { "configureFailPoint", "failCommand" }, { "mode", "off" } });
    }
}

/// <summary>A logger provider that keeps every call's level, category, rendered text and exception argument (AC-T14 (c)).</summary>
internal sealed class ExceptionRecordingLoggerProvider : ILoggerProvider
{
    public ConcurrentQueue<(LogLevel Level, string Category, string Message, Exception? Exception)> Entries { get; } = new();

    public ILogger CreateLogger(string categoryName) => new Recorder(this, categoryName);

    public void Dispose() { }

    public IReadOnlyList<(LogLevel Level, string Category, string Message, Exception? Exception)> Of(string categorySuffix) =>
        Entries.Where(e => e.Category.EndsWith(categorySuffix, StringComparison.Ordinal)).ToList();

    private sealed class Recorder(ExceptionRecordingLoggerProvider owner, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel)) owner.Entries.Enqueue((logLevel, category, formatter(state, exception), exception));
        }
    }
}

/// <summary>
/// AC-T7 (c) / (d), AC-T14 (c): a loopback TCP forwarder inside the test process (127.0.0.1, random port). While
/// <see cref="Target"/> is null it accepts and closes at once (a refused server); once set it pipes each connection to
/// the target (the host's own throwaway mongod). Never connects anywhere else.
/// </summary>
internal sealed class LoopbackForwarder : IDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _stop = new();
    private readonly ConcurrentBag<TcpClient> _open = new();

    public LoopbackForwarder()
    {
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
        _ = AcceptLoopAsync();
    }

    public int Port { get; }

    public volatile DnsEndPoint? Target;

    public IMongoClient Client()
    {
        var settings = MongoClientSettings.FromConnectionString($"mongodb://127.0.0.1:{Port}/?directConnection=true");
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(2);
        settings.ConnectTimeout = TimeSpan.FromSeconds(2);
#pragma warning disable CS0618 // the host's own Guid representation
        settings.GuidRepresentation = GuidRepresentation.Standard;
#pragma warning restore CS0618
        return new MongoClient(settings);
    }

    private async Task AcceptLoopAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            TcpClient incoming;
            try { incoming = await _listener.AcceptTcpClientAsync(_stop.Token); }
            catch { return; }
            _open.Add(incoming);
            var target = Target;
            if (target is null)
            {
                incoming.Client.LingerState = new LingerOption(true, 0);
                incoming.Close();
                continue;
            }

            _ = PipeAsync(incoming, target);
        }
    }

    private async Task PipeAsync(TcpClient incoming, DnsEndPoint target)
    {
        var outgoing = new TcpClient();
        _open.Add(outgoing);
        try
        {
            await outgoing.ConnectAsync(target.Host, target.Port, _stop.Token);
            using var a = incoming.GetStream();
            using var b = outgoing.GetStream();
            await Task.WhenAny(a.CopyToAsync(b, _stop.Token), b.CopyToAsync(a, _stop.Token));
        }
        catch
        {
            // a closed side ends the pipe
        }
        finally
        {
            incoming.Close();
            outgoing.Close();
        }
    }

    public void Dispose()
    {
        _stop.Cancel();
        _listener.Stop();
        foreach (var client in _open) { try { client.Close(); } catch { /* closing */ } }
    }
}

/// <summary>The gate's instruments of ONE host's meter (the meter instance the host's IMeterFactory gives), via MeterListener.</summary>
internal sealed class GateMeterReader : IDisposable
{
    private readonly MeterListener _listener = new();
    private readonly ConcurrentQueue<(Meter Meter, string Instrument, long Value, string? Error)> _measurements = new();
    private readonly ConcurrentDictionary<(Meter, string), long> _gauges = new();

    public GateMeterReader()
    {
        _listener.InstrumentPublished = (instrument, listener) =>
        {
            if (instrument.Meter.Name == LegalEntityApprovalBackfillGateKit.MeterName) listener.EnableMeasurementEvents(instrument);
        };
        _listener.SetMeasurementEventCallback<long>(OnLong);
        _listener.SetMeasurementEventCallback<int>((instrument, value, tags, state) => OnLong(instrument, value, tags, state));
        _listener.Start();
    }

    private void OnLong(Instrument instrument, long value, ReadOnlySpan<KeyValuePair<string, object?>> tags, object? state)
    {
        if (instrument.Name == "mdm.legal_entity.approval_backfill_pending")
        {
            _gauges[(instrument.Meter, instrument.Name)] = value;
            return;
        }

        string? error = null;
        foreach (var tag in tags) if (tag.Key == "error") error = tag.Value?.ToString();
        _measurements.Enqueue((instrument.Meter, instrument.Name, value, error));
    }

    public static Meter MeterOf(MdmHttpHost host) =>
        host.Factory.Services.GetRequiredService<IMeterFactory>().Create(new MeterOptions(LegalEntityApprovalBackfillGateKit.MeterName));

    public long Sum(Meter meter, string instrument) =>
        _measurements.Where(m => ReferenceEquals(m.Meter, meter) && m.Instrument == instrument).Sum(m => m.Value);

    public IReadOnlyList<string?> FailedErrors(Meter meter) =>
        _measurements.Where(m => ReferenceEquals(m.Meter, meter) && m.Instrument == "mdm.legal_entity.approval_backfill_attempt_failed")
            .Select(m => m.Error).ToList();

    public long Pending(Meter meter)
    {
        _listener.RecordObservableInstruments();
        return _gauges.TryGetValue((meter, "mdm.legal_entity.approval_backfill_pending"), out var value) ? value : -1;
    }

    public void Dispose() => _listener.Dispose();
}
