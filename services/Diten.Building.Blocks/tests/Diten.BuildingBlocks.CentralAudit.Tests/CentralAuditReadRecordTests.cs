using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Diten.BuildingBlocks.CentralAudit.Tests;

/// <summary>
/// MOD-0021-FU03 DL-4 (G-b) — the single-entity read record (<see cref="ICentralAuditReadRecorder"/>): checked before
/// load, no record for a missing / foreign entity, the row is in the outbox before the data is handed over, no data when
/// the row cannot be written, no best-effort mode, no tenant member, no field value. AC-15, AC-16, AC-17, AC-29, AC-31,
/// AC-36; the read cases of AC-37 and AC-42 run from <see cref="CentralAuditRefusalTests"/> and
/// <see cref="CentralAuditCatalogLeakTests"/> through <see cref="ReadCases"/>.
/// </summary>
[Collection(CentralAuditMongoCollection.Name)]
public sealed class CentralAuditReadRecordTests(CentralAuditTestMongo mongo)
{
    /// <summary>AC-15 (real Mongo) — the read task cannot complete while the outbox insert is held.</summary>
    [Fact]
    public async Task Read_record_is_written_before_the_caller_receives_data()
    {
        var database = mongo.CreateDatabase();
        var real = await MongoOutbox.CreateAsync(database);
        var held = HoldingInsertStoreProxy.Wrap(real, out var hold);
        using var host = new ReadHost(services => services.Replace(ServiceDescriptor.Scoped(_ => held)));

        var read = host.ReadAsync(ReadCases.Request(), _ => Task.FromResult<CaseView?>(new CaseView("case-1")));

        await hold.Started.Task.WaitAsync(TimeSpan.FromSeconds(30));
        await Task.Delay(TimeSpan.FromMilliseconds(300));
        Assert.False(read.IsCompleted, "the data was handed over before the read row was written");
        Assert.Empty(await MongoOutbox.RowsAsync(database));

        hold.Release.SetResult();
        Assert.Equal("case-1", (await read)!.Title);
        var row = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(CentralAuditPlatformValues.ReadOperation, row.Operation);
        Assert.Equal(ReadCases.EntityId, row.EntityId);
    }

    /// <summary>AC-15 — not found and another tenant's entity are one answer: null, and no record.</summary>
    [Fact]
    public async Task Read_of_missing_or_foreign_entity_writes_no_record()
    {
        using var host = new ReadHost();
        var loads = 0;

        var data = await host.ReadAsync(ReadCases.Request(), _ => { loads++; return Task.FromResult<CaseView?>(null); });

        Assert.Null(data);
        Assert.Equal(1, loads);
        Assert.Empty(host.Store.Rows);
    }

    /// <summary>AC-29 — an empty request type is refused before load.</summary>
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Read_request_without_request_type_is_refused_before_load(string requestType)
    {
        using var host = new ReadHost();
        var loads = 0;

        await Assert.ThrowsAsync<ArgumentException>(() => host.ReadAsync(
            ReadCases.Request(requestType: requestType), _ => { loads++; return Task.FromResult<CaseView?>(new CaseView("x")); }));

        Assert.Equal(0, loads);
        Assert.Empty(host.Store.Rows);
    }

    /// <summary>AC-29 — a catalogued event name reaches the row and Platform's Metadata["eventName"]; the operation is 17.</summary>
    [Fact]
    public async Task Read_event_name_reaches_the_platform_payload()
    {
        using var host = new ReadHost();

        await host.ReadAsync(ReadCases.Request(eventName: ReadCases.ViewedEvent), _ => Task.FromResult<CaseView?>(new CaseView("x")));

        var row = Assert.Single(host.Store.Rows);
        Assert.Equal(ReadCases.ViewedEvent, row.EventName);
        Assert.Equal(CentralAuditDeliveryOutcome.Accepted, (await host.Get<ICentralAuditPlatformClient>().SendAsync(row, CancellationToken.None)).Outcome);
        var payload = JsonDocument.Parse(Assert.Single(host.Platform.Calls).Body).RootElement;
        Assert.Equal(ReadCases.ViewedEvent, payload.GetProperty("metadata").GetProperty("eventName").GetString());
        Assert.Equal(17, payload.GetProperty("operation").GetInt32());
        Assert.Equal(CentralAuditPlatformValues.OutcomeSucceeded, payload.GetProperty("outcome").GetInt32());
    }

    /// <summary>AC-16, AC-31 — the row cannot be written → CentralAuditUnavailableException, no data, nothing in the message.</summary>
    [Fact]
    public async Task Sensitive_read_returns_no_data_when_its_record_cannot_be_written()
    {
        using var host = new ReadHost();
        host.Store.FailInserts = true;
        CaseView? handedOver = null;

        var thrown = await Assert.ThrowsAsync<CentralAuditUnavailableException>(async () =>
            handedOver = await host.ReadAsync(ReadCases.Request(), _ => Task.FromResult<CaseView?>(new CaseView(ReadCases.Secret))));

        Assert.Null(handedOver);
        Assert.Empty(host.Store.Rows);
        Assert.StartsWith(CentralAuditUnavailableException.Code, thrown.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(Harness.Tenant.ToString(), thrown.Message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(ReadCases.EntityId.ToString(), thrown.Message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(ReadCases.Secret, thrown.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(host.Logs.Entries, e => e.Level == LogLevel.Error);
    }

    /// <summary>AC-16 (reflection) — one way to read, with no policy, mode or overload.</summary>
    [Fact]
    public void Read_recorder_has_no_best_effort_mode()
    {
        var method = Assert.Single(typeof(ICentralAuditReadRecorder).GetMembers());
        var read = Assert.IsAssignableFrom<MethodInfo>(method);
        Assert.Equal(nameof(ICentralAuditReadRecorder.RecordReadAsync), read.Name);
        Assert.Equal(
            ["CentralAuditReadRequest", "Func`2", "CancellationToken"],
            read.GetParameters().Select(p => p.ParameterType.Name).ToArray());

        var recorderMembers = typeof(CentralAuditReadRecorder)
            .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(m => m is not ConstructorInfo)
            .Select(m => m.Name)
            .ToArray();
        Assert.Equal([nameof(ICentralAuditReadRecorder.RecordReadAsync)], recorderMembers);
        Assert.Single(typeof(CentralAuditReadRecorder).GetConstructors());
    }

    /// <summary>AC-36 (real Mongo) — the read row is a V2 row: PendingV2, outside any transaction, outcome Succeeded.</summary>
    [Fact]
    public async Task Read_row_is_written_with_PendingV2_status()
    {
        var database = mongo.CreateDatabase();
        var real = await MongoOutbox.CreateAsync(database);
        using var host = new ReadHost(services => services.Replace(ServiceDescriptor.Scoped<ICentralAuditOutboxStore>(_ => real)));

        await host.ReadAsync(ReadCases.Request(), _ => Task.FromResult<CaseView?>(new CaseView("x")));

        var row = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, row.Status);
        Assert.Equal(CentralAuditPlatformValues.ReadOperation, row.Operation);
        Assert.Equal(CentralAuditOutboxRecord.SucceededOutcome, row.Outcome);
        Assert.False(row.WrittenInCommandTransaction);
        Assert.True(row.ConfirmedByCommand);
        Assert.Equal(ReadCases.ReadType, row.RequestType);
    }

    /// <summary>AC-17 — what load returned reaches neither the row, the log nor Platform.</summary>
    [Fact]
    public async Task Read_record_carries_no_field_value()
    {
        using var host = new ReadHost();

        var data = await host.ReadAsync(ReadCases.Request(eventName: ReadCases.ViewedEvent), _ => Task.FromResult<CaseView?>(new CaseView(ReadCases.Secret)));
        Assert.Equal(ReadCases.Secret, data!.Title);

        var row = Assert.Single(host.Store.Rows);
        await host.Get<ICentralAuditPlatformClient>().SendAsync(row, CancellationToken.None);
        var everything = string.Join("\n", new[]
        {
            string.Join("|", typeof(CentralAuditOutboxRecord).GetProperties().Select(p => p.GetValue(row)?.ToString())),
            string.Join("\n", host.Logs.Entries.Select(e => e.Message)),
            string.Join("\n", host.Platform.Calls.Select(c => c.Body))
        });
        Assert.DoesNotContain(ReadCases.Secret, everything, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ahmet", everything, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>AC-17 (reflection) — the request has no tenant member (and no policy member).</summary>
    [Fact]
    public void Read_request_has_no_tenant_member()
    {
        var members = typeof(CentralAuditReadRequest)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name)
            .Order(StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(["EntityId", "EventName", "Metadata", "RequestType"], members);
        Assert.DoesNotContain(
            typeof(CentralAuditReadRequest).GetConstructors().SelectMany(c => c.GetParameters()),
            p => p.Name!.Contains("tenant", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>AC-17 — the row's tenant (and company, actor) is the resolved scope's.</summary>
    [Fact]
    public async Task Read_record_tenant_is_the_scope_tenant()
    {
        using var host = new ReadHost();

        await host.ReadAsync(ReadCases.Request(), _ => Task.FromResult<CaseView?>(new CaseView("x")));

        var row = Assert.Single(host.Store.Rows);
        Assert.Equal(Harness.Tenant, row.TenantId);
        Assert.Equal(Harness.Company, row.CompanyId);
        Assert.Equal(Harness.User, row.ActorId);
        Assert.Equal(Harness.Correlation, row.CorrelationId);
        Assert.Equal("Diten.TestService", row.SourceService);
    }

    /// <summary>Pack :377 — no resolved scope (no tenant): refused, load is not called, no data, no row, an error logged.</summary>
    [Fact]
    public async Task Read_without_a_resolved_scope_is_refused_before_load()
    {
        using var host = new ReadHost(resolvedScope: false);
        var loads = 0;

        await Assert.ThrowsAsync<CentralAuditUnavailableException>(() => host.ReadAsync(
            ReadCases.Request(), _ => { loads++; return Task.FromResult<CaseView?>(new CaseView("x")); }));

        Assert.Equal(0, loads);
        Assert.Empty(host.Store.Rows);
        Assert.Contains(host.Logs.Entries, e => e.Level == LogLevel.Error);
    }
}

/// <summary>What a read returns in these tests.</summary>
public sealed record CaseView(string Title);

/// <summary>The read cases' shared values and the read cases the AC-37 / AC-42 theories run (DL-4).</summary>
internal static class ReadCases
{
    public const string ReadType = "GetCaseIntakeByIdQuery";
    public const string ViewedEvent = "pvg.case-intake.viewed";
    public const string Secret = "hasta-ahmet-yilmaz-tani";
    public const string UncataloguedRequestType = "GetCase-12345678901";
    public static readonly Guid EntityId = Guid.Parse("50150150-0000-4000-8000-0000000000d4");

    public static CentralAuditReadRequest Request(string requestType = ReadType, string? eventName = null) =>
        new(new CentralAuditMetadata("MasterData", "Read", "CaseIntake", "case-intake"), requestType, eventName, EntityId);

    /// <summary>
    /// AC-37 read cases — (3) a catalog whose read request types pass, an event name outside it; (4) no catalog at all.
    /// Refused before load, nothing written, the message names no value.
    /// </summary>
    public static async Task EventNameOutsideTheCatalogIsRefusedAsync(int @case)
    {
        const string outside = "pvg.case-intake.ahmet-yilmaz";
        using var host = @case == 3
            ? new ReadHost(catalog: new ReadTestCatalog(eventNames: [ViewedEvent], readRequestTypes: [ReadType]))
            : new ReadHost(noCatalog: true);
        var loads = 0;

        var refused = await Assert.ThrowsAsync<ArgumentException>(() => host.ReadAsync(
            Request(eventName: @case == 3 ? outside : ViewedEvent), _ => { loads++; return Task.FromResult<CaseView?>(new CaseView("x")); }));

        Assert.Equal(0, loads);
        Assert.Empty(host.Store.Rows);
        Assert.DoesNotContain("ahmet", refused.Message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("case-intake", refused.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// AC-42 read case — a request type outside <see cref="ICentralAuditEventCatalog.ReadRequestTypes"/> is refused before load;
    /// the raw value reaches neither the message, a row, the log nor Platform.
    /// </summary>
    public static async Task RequestTypeOutsideTheCatalogNeverReachesTheRecordAsync(string requestType)
    {
        using var host = new ReadHost();
        var loads = 0;

        var refused = await Assert.ThrowsAsync<ArgumentException>(() => host.ReadAsync(
            Request(requestType: requestType), _ => { loads++; return Task.FromResult<CaseView?>(new CaseView("x")); }));

        Assert.Equal(0, loads);
        foreach (var row in host.Store.Rows)
        {
            await host.Get<ICentralAuditPlatformClient>().SendAsync(row, CancellationToken.None);
        }

        var everything = string.Join("\n", new[]
        {
            refused.Message,
            string.Join("\n", host.Store.Rows.Select(row =>
                string.Join("|", typeof(CentralAuditOutboxRecord).GetProperties().Select(p => p.GetValue(row)?.ToString())))),
            string.Join("\n", host.Logs.Entries.Select(e => e.Message)),
            string.Join("\n", host.Platform.Calls.Select(c => c.Body))
        });
        Assert.DoesNotContain(requestType, everything, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("12345678901", everything, StringComparison.Ordinal);
        Assert.Empty(host.Store.Rows);
    }
}

/// <summary>A service catalog whose read request types are filled (the shared TestCatalog has none).</summary>
internal sealed class ReadTestCatalog(IEnumerable<string>? eventNames = null, IEnumerable<string>? readRequestTypes = null) : ICentralAuditEventCatalog
{
    public IReadOnlySet<string> EventNames { get; } = new HashSet<string>(eventNames ?? [], StringComparer.Ordinal);

    public IReadOnlySet<string> FailureReasons { get; } = new HashSet<string>(StringComparer.Ordinal);

    public IReadOnlySet<string> ReadRequestTypes { get; } = new HashSet<string>(readRequestTypes ?? [], StringComparer.Ordinal);
}

/// <summary>
/// The production core registration (<c>AddCentralAuditCore</c>, no MediatR) that gives the read recorder; the outbox is in
/// memory unless a test replaces it, Platform is scripted. By default the service catalog lists <see cref="ReadCases.ReadType"/>
/// and <see cref="ReadCases.ViewedEvent"/>.
/// </summary>
internal sealed class ReadHost : IDisposable
{
    private readonly ServiceProvider _provider;

    public ReadHost(Action<IServiceCollection>? configure = null, bool resolvedScope = true, ICentralAuditEventCatalog? catalog = null, bool noCatalog = false)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["CentralAudit:DispatcherEnabled"] = "false",
            ["PlatformRegistration:BaseUrl"] = "http://platform.test",
            ["PlatformRegistration:InternalApiKey"] = Harness.Key
        }).Build();

        var services = new ServiceCollection();
        services.AddLogging(logging => logging.AddProvider(Logs).SetMinimumLevel(LogLevel.Trace));
        services.AddSingleton(new TestScopeState { IsResolved = resolvedScope });
        services.AddCentralAuditCore<TestScope>(configuration, "Diten.TestService");

        services.AddSingleton(Store);
        services.Replace(ServiceDescriptor.Scoped<ICentralAuditOutboxStore>(sp => sp.GetRequiredService<InMemoryOutboxStore>()));
        services.Replace(ServiceDescriptor.Singleton<TimeProvider>(Clock));
        services.AddHttpClient(PlatformCentralAuditClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => Platform);
        if (!noCatalog)
        {
            services.AddSingleton<ICentralAuditEventCatalog>(catalog ?? new ReadTestCatalog(eventNames: [ReadCases.ViewedEvent], readRequestTypes: [ReadCases.ReadType]));
        }

        configure?.Invoke(services);
        _provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }

    public InMemoryOutboxStore Store { get; } = new();
    public ScriptedPlatform Platform { get; } = new();
    public ManualClock Clock { get; } = new(new DateTimeOffset(2026, 12, 21, 9, 0, 0, TimeSpan.Zero));
    public CapturingLogs Logs { get; } = new();

    public async Task<T?> ReadAsync<T>(CentralAuditReadRequest request, Func<CancellationToken, Task<T?>> load)
    {
        using var scope = _provider.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ICentralAuditReadRecorder>().RecordReadAsync(request, load, CancellationToken.None);
    }

    public T Get<T>() where T : notnull => _provider.GetRequiredService<T>();

    public void Dispose() => _provider.Dispose();
}

/// <summary>The "fake store" of AC-15: the real Mongo outbox whose out-of-transaction insert waits until the test releases it.</summary>
public class HoldingInsertStoreProxy : DispatchProxy
{
    private ICentralAuditOutboxStore _target = null!;
    private Hold _hold = null!;

    internal static ICentralAuditOutboxStore Wrap(ICentralAuditOutboxStore target, out Hold hold)
    {
        var proxy = Create<ICentralAuditOutboxStore, HoldingInsertStoreProxy>();
        var self = (HoldingInsertStoreProxy)(object)proxy;
        self._target = target;
        self._hold = hold = new Hold();
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.Name == nameof(ICentralAuditOutboxStore.InsertAsync))
        {
            return HeldInsertAsync(args!);
        }

        try
        {
            return targetMethod!.Invoke(_target, args);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }

    private async Task HeldInsertAsync(object?[] args)
    {
        _hold.Started.TrySetResult();
        await _hold.Release.Task;
        await _target.InsertAsync((CentralAuditOutboxRecord)args[0]!, (CancellationToken)args[1]!);
    }

    internal sealed class Hold
    {
        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
