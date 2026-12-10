using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Diten.BuildingBlocks.CentralAudit.Tests;

/// <summary>
/// MOD-0021-FU03 DL-1 (G-a) — the one core, <see cref="ICentralAuditCommandRunner"/>: a host WITHOUT MediatR
/// (<see cref="CentralAuditCoreServiceCollectionExtensions.AddCentralAuditCore{TScope}"/> only) records a marked command
/// through it, and the MediatR behavior is a thin adapter over the same code (AC-2, AC-3, AC-5).
/// </summary>
public sealed class CentralAuditCommandRunnerTests
{
    /// <summary>AC-2 — the row is written in the body's transaction: invisible before the commit, gone with an abort.</summary>
    [Fact]
    public async Task Runner_body_enlisting_in_a_transaction_writes_the_row_in_that_transaction()
    {
        using var host = new CoreHost();

        var committed = FakeSession.Start();
        var result = await host.RunAsync(
            new CaseIntakeDeclaration(),
            nameof(CaseIntakeDeclaration),
            async ct =>
            {
                await CentralAuditTransaction.EnlistAsync(committed.Handle, CaseIntakeDeclaration.CaseId, ct);
                return CaseIntakeDeclaration.CaseId;
            },
            id => CentralAuditEnding.Succeeded(id));

        Assert.Equal(CaseIntakeDeclaration.CaseId, result);
        Assert.Empty(host.Store.Rows);

        committed.Commit();

        var row = Assert.Single(host.Store.Rows);
        Assert.True(row.WrittenInCommandTransaction);
        Assert.Equal(CaseIntakeDeclaration.CaseId, row.EntityId);
        Assert.Equal(nameof(CaseIntakeDeclaration), row.RequestType);
        Assert.Equal(Harness.Tenant, row.TenantId);
        Assert.Equal("Diten.TestService", row.SourceService);

        // The same flow whose transaction aborts leaves nothing.
        using var aborted = new CoreHost();
        var session = FakeSession.Start();
        await aborted.RunAsync(
            new CaseIntakeDeclaration(),
            nameof(CaseIntakeDeclaration),
            async ct =>
            {
                await CentralAuditTransaction.EnlistAsync(session.Handle, CaseIntakeDeclaration.CaseId, ct);
                return CaseIntakeDeclaration.CaseId;
            },
            id => CentralAuditEnding.Succeeded(id));
        session.Abort();

        Assert.Empty(aborted.Store.Rows);
    }

    /// <summary>AC-2 — the core registration adds no MediatR pipeline behavior; AddCentralAudit (core + behavior) does.</summary>
    [Fact]
    public void AddCentralAuditCore_registers_no_pipeline_behavior()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["CentralAudit:DispatcherEnabled"] = "false"
        }).Build();

        var core = new ServiceCollection();
        core.AddCentralAuditCore<TestScope>(configuration, "Diten.TestService");

        Assert.DoesNotContain(core, d => d.ServiceType.Name == "IPipelineBehavior`2");
        Assert.DoesNotContain(core, d => d.ImplementationType?.Name.StartsWith("CentralAuditBehavior", StringComparison.Ordinal) == true);
        Assert.Contains(core, d => d.ServiceType == typeof(ICentralAuditCommandRunner) && d.Lifetime == ServiceLifetime.Scoped);

        // The measurement can see a behavior registration: the MediatR entry point makes exactly one.
        var withBehavior = new ServiceCollection();
        withBehavior.AddCentralAudit<TestScope>(configuration, "Diten.TestService");
        Assert.Single(withBehavior, d => d.ServiceType.Name == "IPipelineBehavior`2");

        // And the core host resolves the runner without MediatR in the container.
        using var host = new CoreHost();
        Assert.IsType<CentralAuditCommandRunner>(host.Runner());
    }

    /// <summary>AC-3 — the behavior depends on the runner only: no recorder, no Begin / Complete / Abandon of its own.</summary>
    [Fact]
    public void Behavior_takes_only_the_runner_and_has_no_recorder_dependency()
    {
        var behavior = typeof(CentralAuditBehavior<,>);

        var constructor = Assert.Single(behavior.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance));
        var parameter = Assert.Single(constructor.GetParameters());
        Assert.Equal(typeof(ICentralAuditCommandRunner), parameter.ParameterType);

        var fields = behavior.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        Assert.DoesNotContain(fields, f => f.FieldType == typeof(CentralAuditRecorder) || f.FieldType == typeof(ICentralAuditTransaction));
        Assert.Contains(fields, f => f.FieldType == typeof(ICentralAuditCommandRunner));
    }

    /// <summary>AC-3 — the MediatR behavior and the MediatR-less runner write the same row for the same declaration.</summary>
    [Fact]
    public async Task Runner_and_behavior_write_identical_rows_for_the_same_declaration()
    {
        using var mediatr = new Harness();
        await mediatr.SendAsync(new CreateWidgetCommand(Ending.Succeeds));
        var viaBehavior = Assert.Single(mediatr.Store.Rows);

        using var core = new CoreHost();
        var declaration = new CreateWidgetCommand(Ending.Succeeds);
        await core.RunAsync(
            declaration,
            nameof(CreateWidgetCommand),
            _ => Task.FromResult(Result<WidgetView>.Ok(new WidgetView(CreateWidgetCommand.CreatedId))),
            response => CentralAuditBehavior<CreateWidgetCommand, Result<WidgetView>>.Succeeded(response)
                ? CentralAuditEnding.Succeeded(declaration.CentralAuditEntityId(response))
                : CentralAuditEnding.NotSucceeded);
        var viaRunner = Assert.Single(core.Store.Rows);

        var ignored = new HashSet<string>(StringComparer.Ordinal)
        {
            nameof(CentralAuditOutboxRecord.Id),
            nameof(CentralAuditOutboxRecord.CorrelationId),
            nameof(CentralAuditOutboxRecord.OccurredAtUtc),
            nameof(CentralAuditOutboxRecord.NextAttemptAtUtc),
            nameof(CentralAuditOutboxRecord.CreatedAtUtc),
            nameof(CentralAuditOutboxRecord.DeliveredAtUtc)
        };
        var compared = typeof(CentralAuditOutboxRecord).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => !ignored.Contains(p.Name))
            .ToList();
        Assert.True(compared.Count >= 15, $"only {compared.Count} fields compared");

        var differences = compared
            .Where(p => !Equals(p.GetValue(viaBehavior), p.GetValue(viaRunner)))
            .Select(p => $"{p.Name}: behavior={p.GetValue(viaBehavior)} runner={p.GetValue(viaRunner)}")
            .ToList();
        Assert.True(differences.Count == 0, string.Join("; ", differences));
        Assert.Equal(nameof(CreateWidgetCommand), viaRunner.RequestType);
    }

    /// <summary>
    /// AC-5 — a body that throws leaves the ambient event restored BEFORE the event is abandoned. Read where it can be
    /// seen: inside the runner, at the moment it abandons (an AsyncLocal set in an async method never flows back to its
    /// caller, so the caller's view would prove nothing).
    /// </summary>
    [Fact]
    public async Task Runner_restores_ambient_when_the_body_throws()
    {
        var probe = new AbandonProbe();
        using var host = new CoreHost(services => services.Replace(ServiceDescriptor.Scoped<ICentralAuditOutboxStore>(
            sp => AmbientProbeProxy.Wrap(sp.GetRequiredService<InMemoryOutboxStore>(), probe))));
        Assert.Null(CentralAuditRecorder.Ambient.Value);

        var session = FakeSession.Start();
        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() => host.RunAsync<Guid>(
            new CaseIntakeDeclaration(),
            nameof(CaseIntakeDeclaration),
            async ct =>
            {
                await CentralAuditTransaction.EnlistAsync(session.Handle, CaseIntakeDeclaration.CaseId, ct);
                session.Commit();
                throw new InvalidOperationException("body failed (test)");
            },
            id => CentralAuditEnding.Succeeded(id)));

        Assert.Equal("body failed (test)", thrown.Message);
        Assert.Equal(1, probe.AbandonCalls);
        Assert.Null(probe.AmbientAtAbandon);
        Assert.Equal(CentralAuditOutboxStatus.Abandoned, Assert.Single(host.Store.Rows).Status);
    }
}

/// <summary>A MediatR-less command's declaration (what a service like PVG marks its own commands with).</summary>
public sealed record CaseIntakeDeclaration : ICentralAuditDeclaration
{
    public static readonly Guid CaseId = Guid.Parse("50150150-0000-4000-8000-0000000000e3");

    public CentralAuditMetadata CentralAudit => new("MasterData", "Create", "CaseIntake", "case-intake");

    public Guid? CentralAuditEntityId(object? response) => response as Guid?;
}

/// <summary>
/// A host WITHOUT MediatR: only <see cref="CentralAuditCoreServiceCollectionExtensions.AddCentralAuditCore{TScope}"/>, the
/// in-memory store of <see cref="Harness"/> and its caller scope.
/// </summary>
internal sealed class CoreHost : IDisposable
{
    private readonly ServiceProvider _provider;

    public CoreHost(Action<IServiceCollection>? configure = null)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["CentralAudit:DispatcherEnabled"] = "false"
        }).Build();

        var services = new ServiceCollection();
        services.AddLogging(logging => logging.SetMinimumLevel(LogLevel.Trace));
        services.AddSingleton(new TestScopeState { IsResolved = true });

        services.AddCentralAuditCore<TestScope>(configuration, "Diten.TestService");

        services.AddSingleton(Store);
        services.Replace(ServiceDescriptor.Scoped<ICentralAuditOutboxStore>(sp => sp.GetRequiredService<InMemoryOutboxStore>()));
        services.Replace(ServiceDescriptor.Singleton<TimeProvider>(Clock));
        configure?.Invoke(services);
        _provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }

    public InMemoryOutboxStore Store { get; } = new();

    public ManualClock Clock { get; } = new(new DateTimeOffset(2026, 10, 14, 9, 0, 0, TimeSpan.Zero));

    public ICentralAuditCommandRunner Runner()
    {
        using var scope = _provider.CreateScope();
        return scope.ServiceProvider.GetRequiredService<ICentralAuditCommandRunner>();
    }

    public async Task<T> RunAsync<T>(
        ICentralAuditDeclaration declaration,
        string requestType,
        Func<CancellationToken, Task<T>> body,
        Func<T, CentralAuditEnding> classify)
    {
        using var scope = _provider.CreateScope();
        var runner = scope.ServiceProvider.GetRequiredService<ICentralAuditCommandRunner>();
        return await runner.RunAsync(declaration, requestType, body, classify, CancellationToken.None);
    }

    public void Dispose() => _provider.Dispose();
}

internal sealed class AbandonProbe
{
    public int AbandonCalls { get; set; }

    public CentralAuditRecorder? AmbientAtAbandon { get; set; }
}

/// <summary>Wraps the store (TestKit unchanged) and reads the ambient event at the moment the runner abandons.</summary>
public class AmbientProbeProxy : DispatchProxy
{
    private ICentralAuditOutboxStore _target = null!;
    private AbandonProbe _probe = null!;

    internal static ICentralAuditOutboxStore Wrap(ICentralAuditOutboxStore target, AbandonProbe probe)
    {
        var proxy = Create<ICentralAuditOutboxStore, AmbientProbeProxy>();
        var self = (AmbientProbeProxy)(object)proxy;
        self._target = target;
        self._probe = probe;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.Name == nameof(ICentralAuditOutboxStore.AbandonAsync))
        {
            _probe.AbandonCalls++;
            _probe.AmbientAtAbandon = CentralAuditRecorder.Ambient.Value;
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
}
