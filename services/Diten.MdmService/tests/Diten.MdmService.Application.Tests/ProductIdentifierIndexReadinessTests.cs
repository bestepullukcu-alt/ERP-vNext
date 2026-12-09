using Diten.MdmService.Application.Common;
using Diten.MdmService.Application.Contracts;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.Lifecycle;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.Lifecycle.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.Lifecycle.Handlers.CommandHandlers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Handlers.CommandHandlers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.StockBehaviour;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.Workflow;
using Diten.MdmService.Application.Features.ProductLegalEntityScopes;
using Diten.MdmService.Application.Tests.Audit;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Domain.ValueObjects;
using Diten.MdmService.Persistence.Repositories;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0290-FU07 DL-1 (pack AC-20, K-15) — the IndexOnce pattern on the identifier ledger: while the (TenantId, Gtin)
/// unique index cannot be built, every ledger write — the assignment, the Finished Good GTIN door, the Finished Good and
/// LSKU draft cancels — is the named 503 and NO collection changes; the migration skips the tenant. Once the index can be
/// built (after IndexOnce's retry window) the same requests succeed. Each test uses its own FIXED-name database (IndexOnce's
/// key is per database; dropped before and after), on the test-owned replica set; an index of the same name with another
/// key blocks the build.
/// </summary>
[Collection(ProductLegalEntityScopeMongoCollection.Name)]
public sealed class ProductIdentifierIndexReadinessTests : IClassFixture<AuditIntentTemporalMongoFixture>, IAsyncLifetime
{
    private const string ItemGtin = "04006381333931";
    private const string FinishedGoodGtin = "08680012345003";
    private const string HeldGtin = "18680012345000";

    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly IMongoClient _client;
    private IMongoDatabase _database = null!;

    public ProductIdentifierIndexReadinessTests(AuditIntentTemporalMongoFixture mongo)
    {
        var settings = MongoClientSettings.FromConnectionString(mongo.ReplicaConnectionString);
#pragma warning disable CS0618
        settings.GuidRepresentation = GuidRepresentation.Standard;
#pragma warning restore CS0618
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        _client = new MongoClient(settings);
    }

    private IMongoCollection<ProductIdentifier> Rows => _database.GetCollection<ProductIdentifier>(ProductIdentifierRepository.CollectionName);
    private IMongoCollection<FinishedGood> FinishedGoods => _database.GetCollection<FinishedGood>("mdm_finished_goods");
    private IMongoCollection<Lsku> Lskus => _database.GetCollection<Lsku>("mdm_lskus");

    public Task InitializeAsync()
    {
        Assert.All(_client.Settings.Servers, server => Assert.NotEqual(MdmTestMongo.SharedPort, server.Port));
        return Task.CompletedTask;
    }

    private async Task UseDatabaseAsync(string name)
    {
        await _client.DropDatabaseAsync(name);
        _database = _client.GetDatabase(name);
        // The blocker: the ledger's GTIN index name taken by another key — createIndexes refuses the real one.
        await _database.GetCollection<BsonDocument>(ProductIdentifierRepository.CollectionName).Indexes.CreateOneAsync(
            new CreateIndexModel<BsonDocument>(new BsonDocument { { "TenantId", 1 }, { "Gtin", -1 } },
                new CreateIndexOptions { Name = ProductIdentifierRepository.GtinIndexName }));
    }

    public Task DisposeAsync() =>
        _database is null ? Task.CompletedTask : _client.DropDatabaseAsync(_database.DatabaseNamespace.DatabaseName);

    [Fact]
    public async Task Without_the_gtin_index_ledger_writes_are_503_and_change_nothing_then_succeed_once_it_is_ready()
    {
        await UseDatabaseAsync("diten_mdm_fu07_index_readiness_writes");
        var item = await SeedItemAsync();
        var finishedGood = await SeedFinishedGoodAsync();
        var cancelled = await SeedFinishedGoodAsync(withGtin: true);
        var lsku = await SeedLskuAsync();
        var assignOperation = Guid.NewGuid();
        var gtinOperation = Guid.NewGuid();
        var lskuCancelOperation = Guid.NewGuid();
        Assert.False(new ProductIdentifierRepository(_database, Tenant()).Ready);

        var assign = await AssignAsync(item.Id, assignOperation);
        var gtin = await AssignFinishedGoodGtinAsync(finishedGood, gtinOperation);
        var finishedGoodCancel = await CancelFinishedGoodHandler().Handle(
            new CancelFinishedGoodDraftCommand(cancelled.Id, cancelled.Version, Guid.NewGuid(), "CREATED_BY_MISTAKE"), default);
        var lskuCancel = await CancelLskuHandler().Handle(
            new CancelLskuDraftCommand(lsku.Id, lsku.Version, lskuCancelOperation, "CREATED_BY_MISTAKE"), default);

        Assert.Equal((503, ProductIdentifierCodes.StoreUnavailable), (assign.StatusCode, assign.Errors!.Single()));
        Assert.Equal((503, ProductIdentifierCodes.StoreUnavailable), (gtin.StatusCode, gtin.Errors!.Single()));
        Assert.Equal((503, ProductIdentifierCodes.StoreUnavailable), (finishedGoodCancel.StatusCode, finishedGoodCancel.Errors!.Single()));
        Assert.Equal((503, ProductIdentifierCodes.StoreUnavailable), (lskuCancel.StatusCode, lskuCancel.Errors!.Single()));
        Assert.Empty(await Rows.Find(FilterDefinition<ProductIdentifier>.Empty).ToListAsync());
        var storedFinishedGood = await FinishedGoods.Find(x => x.Id == finishedGood.Id).SingleAsync();
        Assert.Equal((finishedGood.Version, (string?)null), (storedFinishedGood.Version, storedFinishedGood.Gtin));
        var storedCancelled = await FinishedGoods.Find(x => x.Id == cancelled.Id).SingleAsync();
        Assert.Equal((cancelled.Version, (FinishedGoodDraftCancellation?)null, HeldGtin),
            (storedCancelled.Version, storedCancelled.DraftCancellation, storedCancelled.Gtin));
        var storedLsku = await Lskus.Find(x => x.Id == lsku.Id).SingleAsync();
        Assert.Equal((lsku.Version, false), (storedLsku.Version, storedLsku.IsDeleted));

        // The blocker goes; past IndexOnce's retry window the next store builds the index and the same requests succeed.
        await _database.GetCollection<BsonDocument>(ProductIdentifierRepository.CollectionName).Indexes
            .DropOneAsync(ProductIdentifierRepository.GtinIndexName);
        var clock = IndexOnce.Now;
        try
        {
            IndexOnce.Now = () => clock().Add(IndexOnce.RetryAfter).AddSeconds(5);
            Assert.True(new ProductIdentifierRepository(_database, Tenant()).Ready);

            Assert.Equal(201, (await AssignAsync(item.Id, assignOperation)).StatusCode);
            var gtinAgain = await AssignFinishedGoodGtinAsync(finishedGood, gtinOperation);
            Assert.True(gtinAgain.IsSuccessful, string.Join(",", gtinAgain.Errors ?? []));
            var cancelAgain = await CancelFinishedGoodAsync(cancelled.Id);
            Assert.True(cancelAgain.Succeeded, cancelAgain.ErrorCode);
            var lskuAgain = await CancelLskuHandler().Handle(
                new CancelLskuDraftCommand(lsku.Id, lsku.Version, lskuCancelOperation, "CREATED_BY_MISTAKE"), default);
            Assert.True(lskuAgain.IsSuccessful, string.Join(",", lskuAgain.Errors ?? []));
        }
        finally
        {
            IndexOnce.Now = clock;
        }
        Assert.Equal(2, (await Rows.Find(x => x.TenantId == _tenantId).ToListAsync()).Count);
        Assert.Equal(FinishedGoodGtin, (await FinishedGoods.Find(x => x.Id == finishedGood.Id).SingleAsync()).Gtin);
        Assert.True((await Lskus.Find(x => x.Id == lsku.Id).SingleAsync()).IsDeleted);
    }

    [Fact]
    public async Task Without_the_gtin_index_the_migration_skips_the_tenant()
    {
        await UseDatabaseAsync("diten_mdm_fu07_index_readiness_migration");
        var holder = await SeedFinishedGoodAsync(withGtin: true);
        var tenant = Tenant();
        var handler = new MigrateFinishedGoodGtinsHandler(tenant, new ProductIdentifierRepository(_database, tenant),
            new ProductIdentityBackgroundScope(new ProductLegalEntityScopeRolloutStateRepository(_database, tenant),
                new ProductLegalEntityScopePolicyRepository(_database, tenant), tenant, TimeProvider.System),
            TimeProvider.System, NullLogger<MigrateFinishedGoodGtinsHandler>.Instance);

        var response = await handler.Handle(new MigrateFinishedGoodGtinsCommand(_tenantId, HeldGtin), default);

        Assert.Equal((503, ProductIdentifierCodes.StoreUnavailable), (response.StatusCode, response.Errors!.Single()));
        Assert.Empty(await Rows.Find(FilterDefinition<ProductIdentifier>.Empty).ToListAsync());
        Assert.Equal(HeldGtin, (await FinishedGoods.Find(x => x.Id == holder.Id).SingleAsync()).Gtin);
    }

    // ---------------------------------------------------------------- plumbing

    private TenantContext Tenant()
    {
        var tenant = new TenantContext();
        tenant.SetTenant(_tenantId);
        return tenant;
    }

    private Task<Diten.Shared.Core.Response<ProductIdentifierView>> AssignAsync(Guid itemId, Guid operationId)
    {
        var tenant = Tenant();
        var scope = ProductLegalEntityScopeTestFixture.Preparation(tenant);
        var targets = new ProductIdentifierTargets(tenant, new Maker(ProductIdentifierPermissions.Assign),
            new ItemRepository(_database, tenant), new LskuRepository(_database, tenant), new FinishedGoodRepository(_database, tenant),
            new GskuRepository(_database, tenant), new ProductDefinitionRevisionRepository(_database, tenant),
            new GlobalProductRepository(_database, tenant), scope.Rollouts, scope.Policies, scope.Candidates);
        return new AssignProductIdentifierHandler(targets, new ProductIdentifierRepository(_database, tenant),
                new Gs1CompanyPrefixRepository(_database, tenant), TimeProvider.System)
            .Handle(new AssignProductIdentifierCommand(operationId, ItemGtin, "Item", "Item", itemId, "External"), default);
    }

    private Task<Diten.Shared.Core.Response<StockBehaviourResult>> AssignFinishedGoodGtinAsync(FinishedGood finishedGood, Guid operationId)
    {
        var tenant = Tenant();
        var scope = ProductLegalEntityScopeTestFixture.Preparation(tenant);
        var context = new StockBehaviourContext(tenant, new Maker(StockBehaviourPermissions.EditFinishedGood),
            new GskuRepository(_database, tenant), new ProductDefinitionRevisionRepository(_database, tenant),
            new GlobalProductRepository(_database, tenant), scope.Rollouts, scope.Policies, scope.Candidates, TimeProvider.System);
        return new AssignFinishedGoodGtinHandler(context, new FinishedGoodRepository(_database, tenant),
                new ProductStockBehaviourRepository(_database, tenant))
            .Handle(new AssignFinishedGoodGtinCommand(finishedGood.Id, finishedGood.Version, operationId, FinishedGoodGtin), default);
    }

    private CancelFinishedGoodDraftHandler CancelFinishedGoodHandler()
    {
        var tenant = Tenant();
        var scope = ProductLegalEntityScopeTestFixture.Preparation(tenant);
        return new CancelFinishedGoodDraftHandler(tenant, new Maker(FinishedGoodDraftCancellationPermissions.CancelDraft),
            new FinishedGoodRepository(_database, tenant), new GskuRepository(_database, tenant),
            new ProductDefinitionRevisionRepository(_database, tenant), new GlobalProductRepository(_database, tenant),
            new CodeReservationRepository(_database, tenant), scope.Rollouts, scope.Policies, scope.Candidates, TimeProvider.System);
    }

    private async Task<FinishedGoodDraftCancelResult> CancelFinishedGoodAsync(Guid id)
    {
        var repository = new FinishedGoodRepository(_database, Tenant());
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

    private CancelLskuDraftHandler CancelLskuHandler()
    {
        var tenant = Tenant();
        var scope = ProductLegalEntityScopeTestFixture.Preparation(tenant);
        return new CancelLskuDraftHandler(tenant, new Maker(LskuIdentityLifecyclePermissions.CancelDraft),
            new LskuRepository(_database, tenant), new GskuRepository(_database, tenant),
            new ProductDefinitionRevisionRepository(_database, tenant), new GlobalProductRepository(_database, tenant),
            new LskuIdentityWorkflowOperationRepository(_database, tenant), new CodeReservationRepository(_database, tenant), null!,
            new LskuIdentityWorkflowExecutionConfiguration(TimeSpan.FromMinutes(1), TimeSpan.FromSeconds(1)),
            scope.Rollouts, scope.Policies, scope.Candidates, TimeProvider.System,
            new ProductIdentifierRepository(_database, tenant));
    }

    private async Task<Item> SeedItemAsync()
    {
        _ = new ItemRepository(_database, Tenant());
        var item = new Item
        {
            TenantId = _tenantId, CanonicalCode = "IT-" + Random.Shared.NextInt64(100_000_000_000, 999_999_999_999),
            CodeReservationId = Guid.NewGuid(), CreationCommandId = "it-" + Guid.NewGuid().ToString("N"), Name = "Readiness Item",
            NameNormalized = "READINESS ITEM", NameKey = "ACTIVE_INGREDIENT|" + Guid.NewGuid().ToString("N"),
            MaterialType = ItemMaterialType.ActiveIngredient, LifecycleStatus = ItemLifecycleStatus.Draft
        };
        await _database.GetCollection<Item>("mdm_items").InsertOneAsync(item);
        return item;
    }

    private async Task<Gsku> SeedGskuAsync()
    {
        var product = new GlobalProduct
        {
            Id = Guid.NewGuid(), TenantId = _tenantId, CanonicalCode = "GP-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
            GlobalProductName = "Readiness", GlobalProductNameNormalized = "READINESS " + Guid.NewGuid().ToString("N"),
            CodeReservationId = Guid.NewGuid(), LifecycleStatus = ProductIdentityLifecycleStatus.IdentityApproved
        };
        var revision = new ProductDefinitionRevision
        {
            Id = Guid.NewGuid(), TenantId = _tenantId, GlobalProductId = product.Id, RevisionIdentifier = "REV-001",
            CreationCommandId = "REV:" + Guid.NewGuid().ToString("N"), LifecycleStatus = ProductIdentityLifecycleStatus.IdentityApproved
        };
        await _database.GetCollection<GlobalProduct>("mdm_global_products").InsertOneAsync(product);
        await _database.GetCollection<ProductDefinitionRevision>("mdm_product_definition_revisions").InsertOneAsync(revision);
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

    private async Task<FinishedGood> SeedFinishedGoodAsync(bool withGtin = false)
    {
        var gsku = await SeedGskuAsync();
        var finishedGood = new FinishedGood
        {
            Id = Guid.NewGuid(), TenantId = _tenantId, GskuId = gsku.Id,
            CanonicalCode = "FG-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(), CodeReservationId = Guid.NewGuid(),
            CreationCommandId = Guid.NewGuid().ToString("N"), LifecycleStatus = ProductIdentityLifecycleStatus.Draft, Version = 1,
            Gtin = withGtin ? HeldGtin : null
        };
        await FinishedGoods.InsertOneAsync(finishedGood);
        return finishedGood;
    }

    private async Task<Lsku> SeedLskuAsync()
    {
        var gsku = await SeedGskuAsync();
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
