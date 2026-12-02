using Diten.MdmService.Application.Common;
using Diten.MdmService.Application.Contracts;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.Lifecycle;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.Lifecycle.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.Lifecycle.Handlers.CommandHandlers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.StockBehaviour;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.Workflow;
using Diten.MdmService.Application.Tests.Audit;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Domain.ValueObjects;
using Diten.MdmService.Persistence.Repositories;
using Diten.Shared.Core;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0290-FU07 DL-1 (pack AC-6 atomicity, AC-17) — the Finished Good GTIN door and the Finished Good / LSKU draft
/// cancels write the ledger and their record in ONE Mongo transaction, on the test-owned replica set, through the
/// production handlers and stores. The failure hooks are the stores' own (internal, null by default): they throw after
/// the ledger write and before the record's — nothing of either collection may change. GTINs here are 14 digits (the
/// padding rule is measured by Gs1RulesTests / ProductIdentifierHttpTests only).
/// </summary>
[Collection(ProductLegalEntityScopeMongoCollection.Name)]
public sealed class FinishedGoodGtinRegistryTransactionTests : IClassFixture<AuditIntentTemporalMongoFixture>, IAsyncLifetime
{
    private const string GtinA = "04006381333931";
    private const string GtinB = "08680012345003";
    private const string CaseGtin = "14006381333938";
    private const string PalletGtin = "18680012345000";

    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly IMongoDatabase _database;

    public FinishedGoodGtinRegistryTransactionTests(AuditIntentTemporalMongoFixture mongo)
    {
        var settings = MongoClientSettings.FromConnectionString(mongo.ReplicaConnectionString);
#pragma warning disable CS0618
        settings.GuidRepresentation = GuidRepresentation.Standard;
#pragma warning restore CS0618
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        _database = new MongoClient(settings).GetDatabase(ProductLegalEntityScopeMongoCollection.DatabaseName);
    }

    private IMongoCollection<FinishedGood> FinishedGoods => _database.GetCollection<FinishedGood>("mdm_finished_goods");
    private IMongoCollection<Lsku> Lskus => _database.GetCollection<Lsku>("mdm_lskus");
    private IMongoCollection<ProductIdentifier> Rows => _database.GetCollection<ProductIdentifier>(ProductIdentifierRepository.CollectionName);

    public async Task InitializeAsync()
    {
        Assert.All(_database.Client.Settings.Servers, server => Assert.NotEqual(MdmTestMongo.SharedPort, server.Port));
        await ProductStockBehaviourRepository.EnsureGtinIndexAsync(_database);
        Assert.True(new ProductIdentifierRepository(_database, Tenant()).Ready);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task A_draft_change_from_a_to_b_withdraws_a_and_writes_b_active()
    {
        var finishedGood = await SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft);
        var first = await AssignGtin(finishedGood, finishedGood.Version, GtinA);
        Assert.True(first.IsSuccessful, string.Join(",", first.Errors ?? []));

        var second = await AssignGtin(finishedGood, first.Data!.Version, GtinB);

        Assert.True(second.IsSuccessful, string.Join(",", second.Errors ?? []));
        Assert.Equal(GtinB, (await FinishedGoods.Find(x => x.Id == finishedGood.Id).SingleAsync()).Gtin);
        var rows = await RowsOf(finishedGood.Id);
        var a = Assert.Single(rows, row => row.Gtin == GtinA);
        Assert.True(a.IsDeleted);
        Assert.Equal(ProductIdentifierCodes.WithdrawnFinishedGoodGtinReplaced, a.WithdrawalReasonCode);
        var b = Assert.Single(rows, row => row.Gtin == GtinB);
        Assert.False(b.IsDeleted);
        Assert.Equal((ProductIdentifierStatus.Active, ProductIdentifierPackagingLevel.SalesBox), (b.Status, b.PackagingLevel));
        // A is free again: another Finished Good takes it.
        var other = await SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft);
        Assert.True((await AssignGtin(other, other.Version, GtinA)).IsSuccessful);
    }

    [Fact]
    public async Task A_failure_inside_the_finished_good_gtin_transaction_changes_neither_collection()
    {
        var finishedGood = await SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft);
        var store = new ProductStockBehaviourRepository(_database, Tenant())
        {
            BeforeSecondWriteForTests = () => throw new InvalidOperationException("failure inside the transaction (test)")
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => AssignGtin(finishedGood, finishedGood.Version, GtinA, store));

        var stored = await FinishedGoods.Find(x => x.Id == finishedGood.Id).SingleAsync();
        Assert.Equal((finishedGood.Version, (string?)null), (stored.Version, stored.Gtin));
        Assert.Empty(await Rows.Find(x => x.TenantId == _tenantId).ToListAsync());
    }

    [Fact]
    public async Task The_same_idempotency_key_and_body_answers_the_same_result_without_a_second_write()
    {
        var finishedGood = await SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft);
        var operationId = Guid.NewGuid();

        var first = await AssignGtin(finishedGood, finishedGood.Version, GtinA, operationId: operationId);
        var again = await AssignGtin(finishedGood, finishedGood.Version, GtinA, operationId: operationId);
        var other = await AssignGtin(finishedGood, finishedGood.Version, GtinB, operationId: operationId);

        Assert.True(first.IsSuccessful, string.Join(",", first.Errors ?? []));
        Assert.True(again.IsSuccessful);
        Assert.True(again.Data!.IsReplay);
        Assert.Equal(first.Data!.Version, again.Data.Version);
        Assert.Equal(409, other.StatusCode);
        Assert.Contains(StockBehaviourStoreCodes.IdempotencyConflict, other.Errors!);
        Assert.Equal(finishedGood.Version + 1, (await FinishedGoods.Find(x => x.Id == finishedGood.Id).SingleAsync()).Version);
        var row = Assert.Single(await RowsOf(finishedGood.Id));
        Assert.Equal((GtinA, 0), (row.Gtin, row.Version));
    }

    [Fact]
    public async Task Cancelling_a_finished_good_draft_withdraws_its_sales_box_case_and_pallet_rows()
    {
        var finishedGood = await SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft);
        var assigned = await AssignGtin(finishedGood, finishedGood.Version, GtinA);
        Assert.True(assigned.IsSuccessful, string.Join(",", assigned.Errors ?? []));
        await InsertRowAsync(ProductIdentifierPackagingLevel.Case, ProductIdentifierTargetKind.FinishedGood, finishedGood.Id, CaseGtin);
        await InsertRowAsync(ProductIdentifierPackagingLevel.Pallet, ProductIdentifierTargetKind.FinishedGood, finishedGood.Id, PalletGtin);

        var cancelled = await CancelFinishedGoodAsync(new FinishedGoodRepository(_database, Tenant()), finishedGood.Id);

        Assert.True(cancelled.Succeeded, cancelled.ErrorCode);
        var rows = await RowsOf(finishedGood.Id);
        Assert.Equal(3, rows.Count);
        Assert.All(rows, row =>
        {
            Assert.True(row.IsDeleted, row.PackagingLevel.ToString());
            Assert.Equal(ProductIdentifierCodes.WithdrawnFinishedGoodDraftCancelled, row.WithdrawalReasonCode);
        });
        Assert.NotNull((await FinishedGoods.Find(x => x.Id == finishedGood.Id).SingleAsync()).DraftCancellation);
    }

    [Fact]
    public async Task Cancelling_an_lsku_draft_withdraws_its_row()
    {
        var lsku = await SeedLskuAsync();
        await InsertRowAsync(ProductIdentifierPackagingLevel.Lsku, ProductIdentifierTargetKind.Lsku, lsku.Id, GtinB);

        var response = await CancelLskuHandler(new LskuRepository(_database, Tenant()))
            .Handle(new CancelLskuDraftCommand(lsku.Id, lsku.Version, Guid.NewGuid(), "CREATED_BY_MISTAKE"), default);

        Assert.True(response.IsSuccessful, string.Join(",", response.Errors ?? []));
        Assert.True((await Lskus.Find(x => x.Id == lsku.Id).SingleAsync()).IsDeleted);
        var row = Assert.Single(await RowsOf(lsku.Id));
        Assert.True(row.IsDeleted);
        Assert.Equal(ProductIdentifierCodes.WithdrawnLskuDraftCancelled, row.WithdrawalReasonCode);
    }

    [Fact]
    public async Task A_failure_inside_the_finished_good_draft_cancel_transaction_changes_nothing()
    {
        var finishedGood = await SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft);
        var assigned = await AssignGtin(finishedGood, finishedGood.Version, GtinA);
        Assert.True(assigned.IsSuccessful, string.Join(",", assigned.Errors ?? []));
        await InsertRowAsync(ProductIdentifierPackagingLevel.Case, ProductIdentifierTargetKind.FinishedGood, finishedGood.Id, CaseGtin);
        var repository = new FinishedGoodRepository(_database, Tenant())
        {
            BeforeSecondWriteForTests = () => throw new InvalidOperationException("failure inside the transaction (test)")
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => CancelFinishedGoodAsync(repository, finishedGood.Id));

        var stored = await FinishedGoods.Find(x => x.Id == finishedGood.Id).SingleAsync();
        Assert.Null(stored.DraftCancellation);
        Assert.Equal((assigned.Data!.Version, GtinA), (stored.Version, stored.Gtin));
        var rows = await RowsOf(finishedGood.Id);
        Assert.Equal(2, rows.Count);
        Assert.All(rows, row => Assert.False(row.IsDeleted));
    }

    [Fact]
    public async Task A_failure_inside_the_lsku_draft_cancel_transaction_changes_neither_the_lsku_nor_its_row()
    {
        var lsku = await SeedLskuAsync();
        await InsertRowAsync(ProductIdentifierPackagingLevel.Lsku, ProductIdentifierTargetKind.Lsku, lsku.Id, GtinB);
        var repository = new LskuRepository(_database, Tenant())
        {
            BeforeSecondWriteForTests = () => throw new InvalidOperationException("failure inside the transaction (test)")
        };

        // Through the production handler: the withdrawal belongs to the store's cancel transaction, never to the handler.
        await Assert.ThrowsAsync<InvalidOperationException>(() => CancelLskuHandler(repository)
            .Handle(new CancelLskuDraftCommand(lsku.Id, lsku.Version, Guid.NewGuid(), "CREATED_BY_MISTAKE"), default));

        var stored = await Lskus.Find(x => x.Id == lsku.Id).SingleAsync();
        Assert.Equal((false, lsku.Version), (stored.IsDeleted, stored.Version));
        var row = Assert.Single(await RowsOf(lsku.Id));
        Assert.False(row.IsDeleted);
        Assert.Equal(ProductIdentifierStatus.Active, row.Status);
    }

    // ---------------------------------------------------------------- plumbing

    private TenantContext Tenant()
    {
        var tenant = new TenantContext();
        tenant.SetTenant(_tenantId);
        return tenant;
    }

    private Task<List<ProductIdentifier>> RowsOf(Guid targetId) =>
        Rows.Find(x => x.TenantId == _tenantId && x.TargetId == targetId).ToListAsync();

    private async Task InsertRowAsync(ProductIdentifierPackagingLevel level, ProductIdentifierTargetKind kind, Guid targetId, string gtin)
    {
        var written = await new ProductIdentifierRepository(_database, Tenant()).InsertAsync(new ProductIdentifier
        {
            Gtin = gtin, PackagingLevel = level, TargetKind = kind, TargetId = targetId, TargetCode = "CODE-" + targetId.ToString("N")[..8],
            Origin = ProductIdentifierOrigin.External, Status = ProductIdentifierStatus.Active, AssignedAt = DateTimeOffset.UtcNow
        });
        Assert.Equal(ProductIdentifierWriteOutcome.Written, written.Outcome);
    }

    private StockBehaviourContext Context()
    {
        var tenant = Tenant();
        var scope = ProductLegalEntityScopeTestFixture.Preparation(tenant);
        return new StockBehaviourContext(tenant, new Maker(StockBehaviourPermissions.EditFinishedGood),
            new GskuRepository(_database, tenant), new ProductDefinitionRevisionRepository(_database, tenant),
            new GlobalProductRepository(_database, tenant), scope.Rollouts, scope.Policies, scope.Candidates, TimeProvider.System);
    }

    private Task<Response<StockBehaviourResult>> AssignGtin(FinishedGood finishedGood, int version, string gtin,
        IProductStockBehaviourRepository? store = null, Guid? operationId = null) =>
        new AssignFinishedGoodGtinHandler(Context(), new FinishedGoodRepository(_database, Tenant()),
                store ?? new ProductStockBehaviourRepository(_database, Tenant()))
            .Handle(new AssignFinishedGoodGtinCommand(finishedGood.Id, version, operationId ?? Guid.NewGuid(), gtin), default);

    private static async Task<FinishedGoodDraftCancelResult> CancelFinishedGoodAsync(FinishedGoodRepository repository, Guid id)
    {
        var current = (await repository.GetByIdAsync(id))!;
        var actor = Guid.NewGuid();
        var operationId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var intent = FinishedGoodDraftCancellationAuditIntentFactory.Create(current, current.Version, operationId, actor,
            "CREATED_BY_MISTAKE", now);
        return await repository.CancelDraftAsync(current.Id, current.Version, new FinishedGoodDraftCancellation
        {
            OperationId = operationId,
            Fingerprint = FinishedGoodDraftCancellationAuditIntentFactory.Fingerprint(current.TenantId, current.Id,
                current.Version, "CREATED_BY_MISTAKE", actor),
            IntentId = intent.IntentId, IdempotencyKey = intent.IdempotencyKey, EvidenceHash = intent.EvidenceHash,
            ReasonCode = "CREATED_BY_MISTAKE", RequesterSubjectId = actor, BaseVersion = current.Version, RequestedAtUtc = now
        }, intent);
    }

    private CancelLskuDraftHandler CancelLskuHandler(LskuRepository lskus)
    {
        var tenant = Tenant();
        var scope = ProductLegalEntityScopeTestFixture.Preparation(tenant);
        return new CancelLskuDraftHandler(tenant, new Maker(LskuIdentityLifecyclePermissions.CancelDraft), lskus,
            new GskuRepository(_database, tenant), new ProductDefinitionRevisionRepository(_database, tenant),
            new GlobalProductRepository(_database, tenant), new LskuIdentityWorkflowOperationRepository(_database, tenant),
            new CodeReservationRepository(_database, tenant), null!,
            new LskuIdentityWorkflowExecutionConfiguration(TimeSpan.FromMinutes(1), TimeSpan.FromSeconds(1)),
            scope.Rollouts, scope.Policies, scope.Candidates, TimeProvider.System,
            new ProductIdentifierRepository(_database, tenant));
    }

    private async Task<Gsku> SeedGskuAsync()
    {
        var product = new GlobalProduct
        {
            Id = Guid.NewGuid(), TenantId = _tenantId, CanonicalCode = "GP-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
            GlobalProductName = "Ledger Parent", GlobalProductNameNormalized = "LEDGER PARENT " + Guid.NewGuid().ToString("N"),
            CodeReservationId = Guid.NewGuid(), LifecycleStatus = ProductIdentityLifecycleStatus.IdentityApproved
        };
        var revision = new ProductDefinitionRevision
        {
            Id = Guid.NewGuid(), TenantId = _tenantId, GlobalProductId = product.Id, RevisionIdentifier = "REV-001",
            CreationCommandId = "REV:" + Guid.NewGuid().ToString("N"), LifecycleStatus = ProductIdentityLifecycleStatus.IdentityApproved
        };
        await _database.GetCollection<GlobalProduct>("mdm_global_products").InsertOneAsync(product);
        await _database.GetCollection<ProductDefinitionRevision>("mdm_product_definition_revisions").InsertOneAsync(revision);
        _ = new GskuRepository(_database, Tenant());
        var gsku = new Gsku
        {
            Id = Guid.NewGuid(), TenantId = _tenantId, ProductDefinitionRevisionId = revision.Id,
            CanonicalCode = "GS-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(), CodeReservationId = Guid.NewGuid(),
            CreationCommandId = Guid.NewGuid().ToString("N"), PackApplicabilityCode = "SCALAR_QUANTITY_APPLIES",
            PackQuantity = 1m, PackUomCode = "C62", LifecycleStatus = ProductIdentityLifecycleStatus.IdentityApproved, Version = 3
        };
        await _database.GetCollection<Gsku>("mdm_gskus").InsertOneAsync(gsku);
        return gsku;
    }

    private async Task<FinishedGood> SeedFinishedGoodAsync(ProductIdentityLifecycleStatus status)
    {
        var gsku = await SeedGskuAsync();
        _ = new FinishedGoodRepository(_database, Tenant());
        var finishedGood = new FinishedGood
        {
            Id = Guid.NewGuid(), TenantId = _tenantId, GskuId = gsku.Id,
            CanonicalCode = "FG-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(), CodeReservationId = Guid.NewGuid(),
            CreationCommandId = Guid.NewGuid().ToString("N"), LifecycleStatus = status, Version = 1
        };
        await FinishedGoods.InsertOneAsync(finishedGood);
        return finishedGood;
    }

    private async Task<Lsku> SeedLskuAsync()
    {
        var gsku = await SeedGskuAsync();
        _ = new LskuRepository(_database, Tenant());
        var lsku = new Lsku
        {
            Id = Guid.NewGuid(), TenantId = _tenantId, GskuId = gsku.Id,
            CanonicalCode = "LS-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(), CodeReservationId = Guid.NewGuid(),
            CreationCommandId = Guid.NewGuid().ToString("N"), MarketCode = "M" + Guid.NewGuid().ToString("N")[..6],
            LifecycleStatus = ProductIdentityLifecycleStatus.Draft, Version = 2
        };
        await Lskus.InsertOneAsync(lsku);
        return lsku;
    }

    private sealed class Maker(params string[] keys) : IProductIdentityLifecycleActorContext
    {
        private readonly Guid _subject = Guid.NewGuid();
        public bool TryResolveCanonicalHumanSubject(out Guid subjectId) { subjectId = _subject; return true; }
        public bool HasPermission(string permission) => keys.Contains(permission, StringComparer.Ordinal);
    }
}
