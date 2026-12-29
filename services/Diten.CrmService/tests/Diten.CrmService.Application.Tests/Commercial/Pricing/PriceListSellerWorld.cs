using System.Diagnostics;
using System.Reflection;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists.Commands;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists.Queries;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Application.Features.ContentComposition.Claims;
using Diten.CrmService.Application.Tests.CentralAudit;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories;
using Diten.CrmService.Domain.Repositories.Commercial;
using Diten.CrmService.Persistence.Repositories;
using Diten.CrmService.Persistence.Repositories.Commercial;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Xunit;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>MOD-0156-FU04 — ONE test-owned mongod and database for all the seller price list tests (DB-010); the production class
/// maps and indexes. Every test starts from empty collections.</summary>
public sealed class PricingMongo : IDisposable
{
    private readonly DisposableCrmMongod _mongod = new();

    public PricingMongo()
    {
        Diten.CrmService.Persistence.DependencyInjection.EnsureClassMapsForTests();
        Db = new MongoClient(_mongod.ConnectionString).GetDatabase("crm_price_list_sellers");
        RestoreIndexes();
    }

    /// <summary>The production index set (creating an index that exists does nothing).</summary>
    public void RestoreIndexes()
        => typeof(Diten.CrmService.Persistence.DependencyInjection)
            .GetMethod("TryEnsureIndexes", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, [Db]);

    public IMongoDatabase Db { get; }

    public IMongoCollection<BsonDocument> Raw(string name) => Db.GetCollection<BsonDocument>(name);

    public void Clear()
    {
        foreach (var name in new[] { "commercial_price_lists", "commercial_price_list_items", "commercial_price_list_imports",
                     "commercial_price_list_import_rows", "commercial_pricing_change_log", "accounts", "account_relationships" }.SelectMany(n => new[] { n, n + "_fu04_rollback" }))
        {
            Raw(name).DeleteMany(new BsonDocument());
        }
    }

    public void Dispose() => _mongod.Dispose();
}

[CollectionDefinition("pricing-mongo")]
public sealed class PricingMongoCollection : ICollectionFixture<PricingMongo>;

/// <summary>The pricing world on the real Mongo stores, with accounts and relationships.</summary>
internal sealed class SellerWorld : IDisposable
{
    public static readonly Guid Tenant = PricingWorld.Tenant;
    private int _code;

    public SellerWorld(PricingMongo mongo, Action<IServiceCollection>? configure = null)
    {
        Mongo = mongo;
        mongo.Clear();
        Lists = new HookedPriceLists(new PriceListRepository(mongo.Db));
        Items = new PriceListItemRepository(mongo.Db);
        Accounts = new CountingAccounts(new AccountRepository(mongo.Db));
        P = new PricingWorld(services =>
        {
            services.AddSingleton<IPriceListRepository>(Lists);
            services.AddSingleton<IPriceListItemRepository>(Items);
            services.AddSingleton<IAccountRepository>(Accounts);
            services.AddSingleton<IAccountRelationshipRepository>(_ => RelationshipsDown
                ? new PreOrders.PickerRelationships { Down = true }
                : new AccountRelationshipRepository(mongo.Db));
            configure?.Invoke(services);
        });
    }

    public PricingMongo Mongo { get; }
    public PricingWorld P { get; }
    public HookedPriceLists Lists { get; }
    public PriceListItemRepository Items { get; }
    public CountingAccounts Accounts { get; }

    /// <summary>Set before the first call of the world.</summary>
    public bool RelationshipsDown { get; init; }

    public DateOnly Today => P.Today;

    public void Dispose() => P.Dispose();

    public async Task<Guid> Account(string type = "distributor", Guid? parent = null, string? country = "TR", Guid? tenant = null, string? name = null)
    {
        var account = new AccountRow
        {
            TenantId = tenant ?? Tenant, AccountCode = $"ACC-{++_code:D4}", AccountName = name ?? $"Account {_code}", AccountType = type,
            ParentAccountId = parent, CountryRef = country, Status = "active"
        };
        await Mongo.Db.GetCollection<AccountRow>("accounts").InsertOneAsync(account);
        return account.Id;
    }

    public Task SetAccount(Guid id, UpdateDefinition<AccountRow> update)
        => Mongo.Db.GetCollection<AccountRow>("accounts").UpdateOneAsync(a => a.Id == id, update);

    public Task MoveTo(Guid id, Guid? parent) => SetAccount(id, Builders<AccountRow>.Update.Set(a => a.ParentAccountId, parent));
    public Task DeleteAccount(Guid id) => SetAccount(id, Builders<AccountRow>.Update.Set(a => a.IsDeleted, true));

    public async Task<Guid> Link(Guid sub, Guid main, DateTimeOffset? from = null, DateTimeOffset? to = null, string status = "active")
    {
        var link = new AccountRelationship
        {
            TenantId = Tenant, SourceAccountId = sub, TargetAccountId = main, RelationshipType = SellerResolver.SubDistributorRelationship,
            Status = status, ValidFrom = from, ValidTo = to
        };
        await Mongo.Db.GetCollection<AccountRelationship>("account_relationships").InsertOneAsync(link);
        return link.Id;
    }

    /// <summary>A list written straight into the store.</summary>
    public async Task<PriceList> Seed(Guid? seller, Guid? distributor, DateOnly from, DateOnly? to = null, string status = PriceListStatuses.Published,
        string currency = "TRY", string country = "TR", decimal price = 100m, string? origin = PriceListEntryOrigins.OwnTeam, Guid? tenant = null,
        DateTimeOffset? publishedAt = null, Guid? legalEntity = null)
    {
        var list = new PriceList
        {
            TenantId = tenant ?? Tenant, Name = "Seeded", LegalEntityId = legalEntity ?? PricingWorld.LeTr, CountryCode = country, Currency = currency,
            Kind = PriceListKinds.Company, ValidFrom = from, ValidTo = to, Status = status, SellerAccountId = seller, DistributorAccountId = distributor,
            EntryOrigin = seller is null ? null : origin, CreatedBy = "seed", PublishedBy = "seed-approver", ItemCount = 1,
            PublishedAt = publishedAt ?? new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero)
        };
        list.FamilyId = list.Id;
        await Lists.InsertAsync(list, default);
        await Items.InsertAsync(new PriceListItem
        {
            TenantId = list.TenantId, PriceListId = list.Id, SkuId = PricingWorld.Sku("TUT"), SkuCode = "LS-TUT", PharmacistPurchasePrice = price, VatRate = 10m
        }, default);
        return list;
    }

    public static PriceListItemInput Item(string sku, decimal? price = 100m, Guid? id = null, decimal? depot = null)
        => new(id, PricingWorld.Sku(sku), depot, price, null, 10m);

    public static PriceListInput Input(Guid? seller, DateOnly from, params PriceListItemInput[] items)
        => new("Seller list", PricingWorld.LeTr, "TRY", "company", from, null, items.Length == 0 ? new[] { Item("TUT"), Item("ALM", 50m) } : items,
            SellerAccountId: seller);

    public static PriceListInput Edit(IReadOnlyList<PriceListItemInput>? items = null, IReadOnlyList<Guid>? remove = null, string? name = null, Guid? seller = null)
        => new(name, null, null, null, null, null, items, remove, SellerAccountId: seller);

    public async Task<PriceListDto> Draft(Guid? seller, DateOnly from, string actor = PricingWorld.Marketing)
        => Ok(await P.Send(new CreatePriceListCommand(Input(seller, from)), actor));

    public Task<Response<PriceListDto>> Submit(Guid id, string actor = PricingWorld.Marketing) => P.Send(new SubmitPriceListCommand(id, null), actor);

    public Task<Response<PriceListDto>> Decide(Guid id, string decision = "publish", string actor = PricingWorld.SalesOps)
        => P.Send(new DecidePriceListCommand(id, new PriceListDecisionInput(decision, decision == "return" ? "wrong price" : null)), actor);

    public async Task<PriceListDto> InReview(Guid? seller, DateOnly from, string actor = PricingWorld.Marketing)
    {
        var draft = await Draft(seller, from, actor);
        return Ok(await Submit(draft.Id, actor));
    }

    /// <summary>The approval as it arrives from MOD-0023 (Work Center / the event), without the decision endpoint.</summary>
    public async Task<ClaimReviewApplyResult> ApproveByEvent(Guid id, string approver = PricingWorld.SalesOps)
    {
        var list = await Stored(id);
        return await P.Get<PricingApprovalOutcomeApplier>().ApplyAsync(Tenant, PricingApprovalKinds.PriceList.ObjectType, id,
            list.ReviewRounds[^1].WorkflowInstanceId, ClaimReviewOutcomes.Approved, approver, null, P.Clock.GetUtcNow(), default);
    }

    public async Task<PriceList> Stored(Guid id) => (await Lists.Inner.GetByIdAsync(Tenant, id, default))!;

    public async Task<IReadOnlyList<PriceListItem>> StoredItems(Guid listId) => await Items.ListAllAsync(Tenant, listId, default);

    public Task<Response<PriceListDto>> Read(Guid id) => P.Send(new GetPriceListByIdQuery(id));

    public Task<Response<PriceListPageDto>> Page(string? status = null, string? seller = null, int page = 1, int size = 50)
        => P.Send(new GetPriceListListQuery(null, null, null, null, status, null, page, size, seller));

    public static string Code<T>(Response<T> response) => response.Errors?.FirstOrDefault() ?? string.Empty;

    public static (string, int) Answer<T>(Response<T> response) => (Code(response), response.StatusCode);

    public static T Ok<T>(Response<T> response)
    {
        Assert.True(response.IsSuccessful, string.Join(" | ", response.Errors ?? []));
        return response.Data!;
    }
}

/// <summary>The real list store; the hook runs before a matching write reaches Mongo (what another request does meanwhile).</summary>
internal sealed class HookedPriceLists(PriceListRepository inner) : IPriceListRepository
{
    public PriceListRepository Inner { get; } = inner;

    /// <summary>Runs before a write; returns true when it was its moment (then it is dropped).</summary>
    public Func<PriceList, Task<bool>>? BeforeReplace { get; set; }

    /// <summary>Reverses what the published read returns.</summary>
    public bool ReverseReads { get; set; }

    public Task InsertAsync(PriceList list, CancellationToken cancellationToken) => Inner.InsertAsync(list, cancellationToken);

    public async Task<bool> ReplaceAsync(PriceList list, int expectedVersion, CancellationToken cancellationToken)
    {
        if (BeforeReplace is { } hook)
        {
            BeforeReplace = null;
            if (!await hook(list))
            {
                BeforeReplace = hook;
            }
        }

        return await Inner.ReplaceAsync(list, expectedVersion, cancellationToken);
    }

    /// <summary>Another request writes the list first: only its version moves.</summary>
    public async Task Touch(Guid id)
    {
        var other = (await Inner.GetByIdAsync(PricingWorld.Tenant, id, default))!;
        Assert.True(await Inner.ReplaceAsync(other, other.Version, default));
    }

    public Task<PriceList?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken) => Inner.GetByIdAsync(tenantId, id, cancellationToken);

    public Task<(IReadOnlyList<PriceList> Items, long Total)> ListAsync(Guid tenantId, PriceListFilter filter, int skip, int take, CancellationToken cancellationToken)
        => Inner.ListAsync(tenantId, filter, skip, take, cancellationToken);

    public async Task<IReadOnlyList<PriceList>> ListPublishedAsync(Guid tenantId, Guid legalEntityId, string countryCode, Guid? sellerAccountId, CancellationToken cancellationToken)
        => Ordered(await Inner.ListPublishedAsync(tenantId, legalEntityId, countryCode, sellerAccountId, cancellationToken));

    public async Task<IReadOnlyList<PriceList>> ListPublishedForAsync(Guid tenantId,
        IReadOnlyCollection<(Guid LegalEntityId, string CountryCode, Guid? SellerAccountId)> keys, CancellationToken cancellationToken)
        => Ordered(await Inner.ListPublishedForAsync(tenantId, keys, cancellationToken));

    private IReadOnlyList<PriceList> Ordered(IReadOnlyList<PriceList> lists) => ReverseReads ? lists.Reverse().ToList() : lists;
}

/// <summary>The real account store with a switch for "does not answer"; only what the resolver reads.</summary>
internal sealed class CountingAccounts(AccountRepository inner) : IAccountRepository
{
    public bool Down { get; set; }
    public int Reads { get; private set; }

    public Task<IReadOnlyList<AccountRow>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        Reads++;
        return Down ? throw new TimeoutException("The account store does not answer.") : inner.ListByIdsAsync(tenantId, ids, cancellationToken);
    }

    public Task<AccountRow?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct) => throw new NotSupportedException();
    public Task<AccountRow?> GetByCodeAsync(Guid tenantId, string accountCode, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> ExistsByCodeAsync(Guid tenantId, string accountCode, Guid? excludeId, CancellationToken ct) => throw new NotSupportedException();
    public Task<(IReadOnlyList<AccountRow> Items, long Total, long UnfilteredTotal)> ListAsync(Guid tenantId, string? search, int page, int pageSize,
        string? sortBy, string? sortDir, IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, CancellationToken ct) => throw new NotSupportedException();
    public Task<IReadOnlyList<AccountRow>> GetChildrenAsync(Guid tenantId, Guid parentId, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> WouldCreateCycleAsync(Guid tenantId, Guid accountId, Guid candidateParentId, CancellationToken ct) => throw new NotSupportedException();
    public Task InsertAsync(AccountRow account, CancellationToken ct) => throw new NotSupportedException();
    public Task UpdateAsync(AccountRow account, CancellationToken ct) => throw new NotSupportedException();
}

/// <summary>
/// Runs a <c>scripts/golive</c> mongosh script file AS IT IS, under node, against the test database: <c>db</c> is a small stand-in
/// whose every call is answered by the MongoDB driver here (values travel as canonical extended JSON). mongosh itself is not run.
/// </summary>
internal static class MongoScript
{
    private const string Shim = """
        const fs = require('fs');
        const plain = v => {
          if (Array.isArray(v)) return v.map(plain);
          if (v === null || typeof v !== 'object') return v;
          if ('$numberInt' in v) return Number(v.$numberInt);
          if ('$numberDouble' in v) return Number(v.$numberDouble);
          if ('$numberLong' in v) return Number.isSafeInteger(Number(v.$numberLong)) ? Number(v.$numberLong) : { toString: () => v.$numberLong };
          return Object.fromEntries(Object.entries(v).map(([k, x]) => [k, plain(x)]));
        };
        let rest = Buffer.alloc(0);
        const line = () => {
          for (;;) {
            const end = rest.indexOf(10);
            if (end >= 0) { const text = rest.slice(0, end).toString('utf8'); rest = rest.slice(end + 1); return text; }
            const part = Buffer.alloc(65536);
            const n = fs.readSync(0, part, 0, part.length, null);
            if (n === 0) throw new Error('the test host closed');
            rest = Buffer.concat([rest, part.slice(0, n)]);
          }
        };
        const send = m => { let b = Buffer.from(JSON.stringify(m) + '\n', 'utf8'); while (b.length) b = b.slice(fs.writeSync(1, b)); };
        const call = (op, c, ...args) => {
          send({ op, c, args });
          const answer = plain(JSON.parse(line()));
          if (answer.error) { const e = new Error(answer.error); e.code = answer.code; throw e; }
          return answer.value;
        };
        globalThis.print = (...parts) => send({ op: 'print', text: parts.join(' ') });
        globalThis.require = require;
        globalThis.NumberLong = text => ({ $numberLong: String(text) });
        globalThis.db = { getName: () => process.argv[3], getCollection: c => ({
          countDocuments: f => call('count', c, f), deleteMany: f => call('deleteMany', c, f),
          insertOne: d => call('insertOne', c, d), getIndexes: () => call('getIndexes', c, {}),
          updateMany: (f, u) => call('updateMany', c, f, u), updateOne: (f, u) => call('updateOne', c, f, u),
          find: (f, p) => ({ toArray: () => call('find', c, f || {}, p || {}) }), aggregate: p => ({ toArray: () => call('aggregate', c, { p }) })
        }) };
        require('vm').runInThisContext(fs.readFileSync(process.argv[2], 'utf8'), { filename: process.argv[2] });
        """;

    public static (int Exit, string Output, string Error) Run(IMongoDatabase db, string script, params (string Name, string Value)[] environment)
    {
        var shim = Path.Combine(Path.GetTempPath(), $"fu04-shim-{Guid.NewGuid():N}.js");
        File.WriteAllText(shim, Shim);
        try
        {
            var start = new ProcessStartInfo("node")
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = new System.Text.UTF8Encoding(false), StandardInputEncoding = new System.Text.UTF8Encoding(false),
                StandardErrorEncoding = new System.Text.UTF8Encoding(false)
            };
            start.ArgumentList.Add(shim);
            start.ArgumentList.Add(Path.Combine(RepositoryRoot(), "scripts", "golive", script));
            start.ArgumentList.Add(db.DatabaseNamespace.DatabaseName);
            foreach (var name in start.Environment.Keys.Where(k => k.StartsWith("FU04_", StringComparison.OrdinalIgnoreCase)).ToList())
            {
                start.Environment.Remove(name);
            }

            foreach (var (name, value) in environment)
            {
                start.Environment[name] = value;
            }

            using var process = Process.Start(start) ?? throw new InvalidOperationException("node did not start.");
            var error = process.StandardError.ReadToEndAsync();
            var output = new System.Text.StringBuilder();
            while (process.StandardOutput.ReadLine() is { } line)
            {
                var message = BsonDocument.Parse(line);
                if (message["op"] == "print")
                {
                    output.AppendLine(message["text"].AsString);
                    continue;
                }

                process.StandardInput.WriteLine(Reply(db, message).ToJson(new JsonWriterSettings { OutputMode = JsonOutputMode.CanonicalExtendedJson }));
                process.StandardInput.Flush();
            }

            process.WaitForExit();
            return (process.ExitCode, output.ToString(), error.GetAwaiter().GetResult());
        }
        finally
        {
            File.Delete(shim);
        }
    }

    private static BsonDocument Reply(IMongoDatabase db, BsonDocument message)
    {
        var rows = db.GetCollection<BsonDocument>(message["c"].AsString);
        var args = message["args"].AsBsonArray.Select(a => a.AsBsonDocument).ToList();
        try
        {
            return new BsonDocument("value", message["op"].AsString switch
            {
                "count" => (BsonValue)(int)rows.CountDocuments(args[0]),
                "insertOne" => Insert(rows, args[0]),
                "getIndexes" => new BsonArray(rows.Indexes.List().ToList()),
                "deleteMany" => new BsonDocument("deletedCount", (int)rows.DeleteMany(args[0]).DeletedCount),
                "updateMany" => new BsonDocument("modifiedCount", (int)rows.UpdateMany(args[0], args[1]).ModifiedCount),
                "updateOne" => new BsonDocument("modifiedCount", (int)rows.UpdateOne(args[0], args[1]).ModifiedCount),
                "find" => new BsonArray(rows.Find(args[0]).Project<BsonDocument>(args[1]).ToList()),
                "aggregate" => Aggregate(rows, args[0]["p"].AsBsonArray),
                var op => throw new NotSupportedException(op)
            });
        }
        catch (MongoWriteException ex)
        {
            return new BsonDocument { ["error"] = ex.Message, ["code"] = ex.WriteError?.Code ?? 0 };
        }
    }

    private static BsonDocument Insert(IMongoCollection<BsonDocument> rows, BsonDocument row)
    {
        rows.InsertOne(row);
        return new BsonDocument("acknowledged", true);
    }

    private static BsonArray Aggregate(IMongoCollection<BsonDocument> rows, BsonArray stages)
    {
        // a pipeline that ends in $merge returns nothing; the driver would otherwise read the whole target back
        rows.Database.RunCommand<BsonDocument>(new BsonDocument
        {
            ["aggregate"] = rows.CollectionNamespace.CollectionName, ["pipeline"] = stages, ["cursor"] = new BsonDocument()
        });
        return new BsonArray();
    }

    internal static string RepositoryRoot()
    {
        var folder = new DirectoryInfo(CrmSourceTree.ApplicationRoot());
        while (folder is not null && !Directory.Exists(Path.Combine(folder.FullName, "scripts", "golive")))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? throw new InvalidOperationException("scripts/golive was not found.");
    }
}
