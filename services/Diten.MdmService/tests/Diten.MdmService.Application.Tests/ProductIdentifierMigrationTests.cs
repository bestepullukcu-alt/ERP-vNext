using System.Collections.Concurrent;
using Diten.MdmService.Api.Services.ProductIdentifiers;
using Diten.MdmService.Application.Common;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Handlers.CommandHandlers;
using Diten.MdmService.Application.Features.ProductLegalEntityScopes;
using Diten.MdmService.Application.Tests.Audit;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Persistence.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0290-FU07 DL-1 (pack AC-7; K-11, K-17) — the GTIN migration command sent directly to its production handler
/// (pack §15: the migration tests send the command), on the test-owned replica set: K-11's choice, the report, the
/// idempotent second run, the closed fence, and a start that never stops on a failing migration.
/// </summary>
[Collection(ProductLegalEntityScopeMongoCollection.Name)]
public sealed class ProductIdentifierMigrationTests : IClassFixture<AuditIntentTemporalMongoFixture>
{
    private const string Gtin = "04006381333931";

    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly IMongoDatabase _database;
    private readonly ListLogger _log = new();

    public ProductIdentifierMigrationTests(AuditIntentTemporalMongoFixture mongo)
    {
        var settings = MongoClientSettings.FromConnectionString(mongo.ReplicaConnectionString);
#pragma warning disable CS0618
        settings.GuidRepresentation = GuidRepresentation.Standard;
#pragma warning restore CS0618
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        _database = new MongoClient(settings).GetDatabase(ProductLegalEntityScopeMongoCollection.DatabaseName);
        Assert.All(_database.Client.Settings.Servers, server => Assert.NotEqual(MdmTestMongo.SharedPort, server.Port));
    }

    private IMongoCollection<ProductIdentifier> Rows => _database.GetCollection<ProductIdentifier>(ProductIdentifierRepository.CollectionName);

    [Fact]
    public async Task A_conflict_gives_the_live_finished_good_an_active_row_and_reports_the_retired_ones()
    {
        var retiredOne = await SeedFinishedGoodAsync(Guid.NewGuid(), ProductIdentityLifecycleStatus.Retired, 1, 5);
        var live = await SeedFinishedGoodAsync(Guid.NewGuid(), ProductIdentityLifecycleStatus.IdentityApproved, 2, 6);
        var retiredTwo = await SeedFinishedGoodAsync(Guid.NewGuid(), ProductIdentityLifecycleStatus.Retired, 3, 7);

        var response = await Handler().Handle(new MigrateFinishedGoodGtinsCommand(_tenantId, Gtin), default);

        Assert.True(response.IsSuccessful, string.Join(",", response.Errors ?? []));
        var row = Assert.Single(await Rows.Find(x => x.TenantId == _tenantId).ToListAsync());
        Assert.Equal((live.Id, ProductIdentifierStatus.Active, ProductIdentifierPackagingLevel.SalesBox, Gtin),
            (row.TargetId, row.Status, row.PackagingLevel, row.Gtin));
        Assert.Equal(MigrateFinishedGoodGtinsHandler.LiveNote, row.MigrationNote);
        Assert.Equal(new[] { retiredOne.Id, retiredTwo.Id }.OrderBy(id => id), response.Data!.ReportedFinishedGoodIds);
        // The report is a log line per Finished Good that got no row — not an audit event.
        Assert.Contains(_log.Lines, line => line.Contains(retiredOne.Id.ToString("D")) && line.Contains(Gtin));
        Assert.Contains(_log.Lines, line => line.Contains(retiredTwo.Id.ToString("D")) && line.Contains(Gtin));
    }

    [Fact]
    public async Task With_only_retired_holders_the_most_recently_retired_finished_good_gets_a_retired_row()
    {
        // Review B3: three retired holders with explicit ids. Created in the order X, Y, Z; retired in the order X, Z, Y.
        // The one retired most recently (Y) is neither the first nor the last created, and its id is neither the
        // smallest nor the largest — "first / last created" or "smallest / largest id" picks the wrong one.
        // The holder read has no sort, so it may come back in the order of any tenant-prefixed index (code, reservation,
        // creation command, GSKU): those four keys are fixed too, with Y in the middle of every one, so taking the first
        // or the last holder found picks the wrong one on every run.
        var x = await SeedFinishedGoodAsync(Guid.Parse("30000000-0000-0000-0000-000000000003"),
            ProductIdentityLifecycleStatus.Retired, created: 1, retired: 10, orderKey: 1);
        var y = await SeedFinishedGoodAsync(Guid.Parse("20000000-0000-0000-0000-000000000002"),
            ProductIdentityLifecycleStatus.Retired, created: 2, retired: 30, orderKey: 2);
        var z = await SeedFinishedGoodAsync(Guid.Parse("10000000-0000-0000-0000-000000000001"),
            ProductIdentityLifecycleStatus.Retired, created: 3, retired: 20, orderKey: 3);

        var response = await Handler().Handle(new MigrateFinishedGoodGtinsCommand(_tenantId, Gtin), default);

        Assert.True(response.IsSuccessful, string.Join(",", response.Errors ?? []));
        var row = Assert.Single(await Rows.Find(r => r.TenantId == _tenantId).ToListAsync());
        Assert.Equal((y.Id, ProductIdentifierStatus.Retired), (row.TargetId, row.Status));
        Assert.Equal(MigrateFinishedGoodGtinsHandler.RetiredNote, row.MigrationNote);
        Assert.Equal(y.UpdatedAt, row.RetiredAt);
        Assert.Equal(new[] { x.Id, z.Id }.OrderBy(id => id), response.Data!.ReportedFinishedGoodIds);
    }

    [Fact]
    public async Task A_second_run_changes_nothing()
    {
        var live = await SeedFinishedGoodAsync(Guid.NewGuid(), ProductIdentityLifecycleStatus.Draft, 1, 2);
        var first = await Handler().Handle(new MigrateFinishedGoodGtinsCommand(_tenantId, Gtin), default);
        Assert.True(first.IsSuccessful, string.Join(",", first.Errors ?? []));
        var before = await Rows.Find(x => x.TenantId == _tenantId).SingleAsync();
        Assert.Empty(await new ProductIdentifierRepository(_database, Tenant()).GetUnmigratedFinishedGoodGtinsAsync());

        var second = await Handler().Handle(new MigrateFinishedGoodGtinsCommand(_tenantId, Gtin), default);

        Assert.False(second.IsSuccessful);
        Assert.Contains(ProductIdentifierCodes.MigrationNotNeeded, second.Errors!);
        var after = await Rows.Find(x => x.TenantId == _tenantId).SingleAsync();
        Assert.Equal((before.Id, before.Version, before.UpdatedAt, live.Id), (after.Id, after.Version, after.UpdatedAt, after.TargetId));
    }

    [Fact]
    public async Task A_tenant_whose_fence_is_closed_is_skipped_and_reported()
    {
        await SeedFinishedGoodAsync(Guid.NewGuid(), ProductIdentityLifecycleStatus.IdentityApproved, 1, 2);
        var rollout = ProductLegalEntityScopeRolloutState.CreatePreparation(_tenantId, Guid.NewGuid(), Guid.NewGuid(),
            DateTimeOffset.UtcNow.AddMinutes(-1));
        rollout.Mode = ProductLegalEntityScopeRolloutMode.FailClosedSuspended;
        await _database.GetCollection<ProductLegalEntityScopeRolloutState>("mdm_product_legal_entity_scope_rollout_states")
            .InsertOneAsync(rollout);

        var response = await Handler().Handle(new MigrateFinishedGoodGtinsCommand(_tenantId, Gtin), default);

        Assert.Equal(409, response.StatusCode);
        Assert.Contains(ProductIdentifierCodes.MigrationTenantSkipped, response.Errors!);
        Assert.Empty(await Rows.Find(x => x.TenantId == _tenantId).ToListAsync());
        Assert.Contains(_log.Lines, line => line.Contains(_tenantId.ToString("D")) && line.Contains("skipped"));
    }

    [Fact]
    public async Task A_failing_migration_never_stops_startup()
    {
        // The production start-up service: the migration throws — the start goes on, the failure is logged.
        var failing = new ProductIdentifierIndexInitializer(_ => Task.FromResult(true),
            _ => throw new InvalidOperationException("the migration failed (test)"),
            NullLogger<ProductIdentifierIndexInitializer>.Instance) { StartWait = TimeSpan.FromSeconds(5) };
        await failing.StartAsync(default);
        await failing.Running.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.True(failing.Running.IsCompletedSuccessfully);
        await failing.StopAsync(default);

        // The index build throws too: the start still returns (the build retries in the background).
        var broken = new ProductIdentifierIndexInitializer(_ => throw new MongoException("no index (test)"),
            _ => Task.CompletedTask, NullLogger<ProductIdentifierIndexInitializer>.Instance)
        {
            StartWait = TimeSpan.FromMilliseconds(200), RetryInterval = TimeSpan.FromMinutes(5)
        };
        await broken.StartAsync(default);
        await broken.StopAsync(default);

        // And the runner itself never throws: a tenant it cannot reach is counted, not raised.
        await SeedFinishedGoodAsync(Guid.NewGuid(), ProductIdentityLifecycleStatus.Draft, 1, 2);
        var runner = new ProductIdentifierMigrationRunner(new ThrowingScopes(), NullLogger<ProductIdentifierMigrationRunner>.Instance);
        var report = await runner.RunAsync(default);
        Assert.Equal(1, report.Failed);
    }

    // ---------------------------------------------------------------- plumbing

    private TenantContext Tenant()
    {
        var tenant = new TenantContext();
        tenant.SetTenant(_tenantId);
        return tenant;
    }

    private MigrateFinishedGoodGtinsHandler Handler()
    {
        var tenant = Tenant();
        return new MigrateFinishedGoodGtinsHandler(tenant, new ProductIdentifierRepository(_database, tenant),
            new ProductIdentityBackgroundScope(new ProductLegalEntityScopeRolloutStateRepository(_database, tenant),
                new ProductLegalEntityScopePolicyRepository(_database, tenant), tenant, TimeProvider.System),
            TimeProvider.System, _log);
    }

    /// <param name="orderKey">When given, the code, reservation, creation command and GSKU are fixed and sort in this order.</param>
    private async Task<FinishedGood> SeedFinishedGoodAsync(Guid id, ProductIdentityLifecycleStatus status, int created, int retired,
        int? orderKey = null)
    {
        _ = new FinishedGoodRepository(_database, Tenant());
        var origin = new DateTimeOffset(2026, 11, 1, 8, 0, 0, TimeSpan.Zero);
        var finishedGood = new FinishedGood
        {
            Id = id, TenantId = _tenantId, GskuId = orderKey is { } g ? OrderedGuid(g) : Guid.NewGuid(),
            CanonicalCode = "FG-" + (orderKey is { } c ? $"{c:D12}" : Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()),
            CodeReservationId = orderKey is { } r ? OrderedGuid(r) : Guid.NewGuid(),
            CreationCommandId = orderKey is { } k ? $"{k:D32}" : Guid.NewGuid().ToString("N"), LifecycleStatus = status, Version = 4, Gtin = Gtin,
            CreatedAt = origin.AddHours(created), UpdatedAt = origin.AddDays(retired)
        };
        await _database.GetCollection<FinishedGood>("mdm_finished_goods").InsertOneAsync(finishedGood);
        return finishedGood;
    }

    // Standard GUID representation: the stored bytes sort as the text does.
    private static Guid OrderedGuid(int key) => Guid.Parse($"{key:D8}-0000-0000-0000-000000000000");

    private sealed class ListLogger : ILogger<MigrateFinishedGoodGtinsHandler>
    {
        public ConcurrentQueue<string> Lines { get; } = new();
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Lines.Enqueue(formatter(state, exception));
    }

    private sealed class ThrowingScopes : Microsoft.Extensions.DependencyInjection.IServiceScopeFactory
    {
        public Microsoft.Extensions.DependencyInjection.IServiceScope CreateScope() =>
            throw new InvalidOperationException("no store (test)");
    }
}
