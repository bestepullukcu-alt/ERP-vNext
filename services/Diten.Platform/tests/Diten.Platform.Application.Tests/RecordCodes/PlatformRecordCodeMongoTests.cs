using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Common.Persistence;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.RecordCodes;
using Diten.Platform.Domain.Enums.RecordCodes;
using Diten.Platform.Domain.Features.RecordCodes;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-4 AC-86 (AC-25's "a tenant-scoped read never sees a tenant-less row") — the tenant-less base, measured
/// with the PRODUCTION Platform and tenant stores on a real replica set: the two <see cref="GlobalEntity"/> collections and
/// their named indexes, documents without a tenant field, the tenant ledger and counter blind to a Platform row, and the
/// Platform stores refusing every call from a tenant context without reading or writing anything.
/// </summary>
public sealed class PlatformRecordCodeMongoTests : IClassFixture<ReplicaSetClassFixture>
{
    private static readonly Guid TenantA = Guid.Parse("40fc0006-0000-4000-8000-00000000a0e1");
    private static readonly Guid Admin = Guid.Parse("40fc0006-0000-4000-8000-0000000000a1");
    private static readonly Guid Plan = Guid.Parse("7a000006-0000-4000-8000-0000000000e1");
    private const string Claims = "record_code_platform_claims";
    private const string Counters = "record_code_platform_counters";

    private readonly DisposableMongoReplicaSet _mongo;
    private static int _databases;

    public PlatformRecordCodeMongoTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    [Fact]
    public async Task AC86_the_two_platform_collections_are_tenantless_and_carry_their_named_indexes()
    {
        var world = await World.StartAsync(_mongo);

        foreach (var (name, type) in new[] { (Counters, typeof(RecordCodePlatformCounter)), (Claims, typeof(RecordCodePlatformClaim)) })
        {
            Assert.Contains(PlatformSchemaManifest.All, c => c.Name == name && c.Profile == SchemaProfile.RecordCodes);
            Assert.True(typeof(GlobalEntity).IsAssignableFrom(type), type.Name);
            Assert.Null(type.GetProperty("TenantId"));
        }

        Assert.Equal(new[] { "_id_", "ux_record_code_platform_counters_type" }, await world.IndexNamesAsync(Counters));
        Assert.Equal(
            new[]
            {
                "_id_", "ix_record_code_platform_claims_type_record_time", "ux_record_code_platform_claims_type_code",
                "ux_record_code_platform_claims_type_record_active"
            },
            await world.IndexNamesAsync(Claims));

        await world.WritePlatformClaimAsync("PLN-000001");

        Assert.All(await world.RowsAsync(Claims), row => Assert.False(row.Contains("TenantId")));
        Assert.All(await world.RowsAsync(Counters), row => Assert.False(row.Contains("TenantId")));
    }

    [Fact]
    public async Task AC86_a_tenant_scoped_read_never_sees_a_platform_row()
    {
        var world = await World.StartAsync(_mongo);
        await world.WritePlatformClaimAsync("PLN-000001");
        var tenant = world.TenantContext(TenantA);
        var tenantClaims = new RecordCodeClaimRepository(world.Db, tenant);
        var tenantCounters = new RecordCodeCounterRepository(world.Db, tenant);

        Assert.False(await tenantClaims.CodeExistsAsync(TenantA, "PLN", "PLN-000001"));
        Assert.Empty(await tenantClaims.ListHistoryAsync(TenantA, "PLN", Plan));
        Assert.Null(await tenantClaims.FindActiveAsync(TenantA, "PLN", Plan));
        // The tenant's own counter reads are not moved by the platform counter (which now stands at 1).
        Assert.Equal(0L, await tenantCounters.PeekLastNumberAsync(TenantA, "GMG", "TTY"));
        Assert.Equal(0L, await tenantCounters.PeekLastNumberAsync(TenantA, "GMG", "PLN"));
        Assert.Equal(1L, await new RecordCodePlatformCounterRepository(world.Db, world.PlatformContext()).PeekLastNumberAsync("PLN"));
    }

    [Fact]
    public async Task AC86_every_platform_store_method_refuses_a_tenant_context_and_touches_nothing()
    {
        var world = await World.StartAsync(_mongo);
        await world.WritePlatformClaimAsync("PLN-000001");
        var before = (await world.SnapshotAsync(Claims), await world.SnapshotAsync(Counters));
        var tenant = world.TenantContext(TenantA);
        var claims = new RecordCodePlatformClaimRepository(world.Db, tenant);
        var counters = new RecordCodePlatformCounterRepository(world.Db, tenant);
        var now = DateTime.UtcNow;

        var calls = new (string Name, Func<IPlatformTransactionSession, Task> Call)[]
        {
            ("counter.Next", session => counters.NextAsync(session, "PLN")),
            ("counter.Peek", _ => counters.PeekLastNumberAsync("PLN")),
            ("claims.Insert", session => claims.InsertAsync(session, World.Claim("PLN-000009", Guid.NewGuid()))),
            ("claims.Retire", session => claims.RetireIfActiveAsync(session, "PLN", Plan, "PLN-000001", Admin, "YENI", now)),
            ("claims.Lock", session => claims.LockIfUnlockedAsync(session, "PLN", Plan, "PLN-000001", Admin, now)),
            ("claims.FindActive", _ => claims.FindActiveAsync("PLN", Plan)),
            ("claims.FindActive(session)", session => claims.FindActiveAsync(session, "PLN", Plan)),
            ("claims.CodeExists", _ => claims.CodeExistsAsync("PLN", "PLN-000001")),
            ("claims.CodeExists(session)", session => claims.CodeExistsAsync(session, "PLN", "PLN-000001")),
            ("claims.ListHistory", _ => claims.ListHistoryAsync("PLN", Plan))
        };

        foreach (var (name, call) in calls)
        {
            var refused = false;
            try
            {
                await new PlatformTransactionExecutor(world.Db).ExecuteAsync(async (session, _) =>
                {
                    await call(session);
                    return true;
                });
            }
            catch (RecordCodePlatformScopeViolationException)
            {
                refused = true;
            }

            Assert.True(refused, name);
        }

        // The measure is the collections, not the exception: nothing was written, retired, locked or counted.
        Assert.Equal(before, (await world.SnapshotAsync(Claims), await world.SnapshotAsync(Counters)));
    }

    [Fact]
    public async Task AC86_the_platform_ledger_keeps_the_ledger_rules_of_the_tenant_ledger()
    {
        var world = await World.StartAsync(_mongo);
        var claims = new RecordCodePlatformClaimRepository(world.Db, world.PlatformContext());
        var executor = new PlatformTransactionExecutor(world.Db);
        await world.WritePlatformClaimAsync("PLN-000001");

        // A second active code for the record, and the same code for another record: each names its index.
        var secondActive = await Assert.ThrowsAsync<RecordCodeClaimConflictException>(() =>
            executor.ExecuteAsync(async (session, token) => { await claims.InsertAsync(session, World.Claim("BASKA", Plan), token); return true; }));
        var sameCode = await Assert.ThrowsAsync<RecordCodeClaimConflictException>(() =>
            executor.ExecuteAsync(async (session, token) => { await claims.InsertAsync(session, World.Claim("PLN-000001", Guid.NewGuid()), token); return true; }));
        Assert.Equal(RecordCodePlatformClaim.ActiveRecordIndex, secondActive.IndexName);
        Assert.Equal(RecordCodePlatformClaim.CodeIndex, sameCode.IndexName);

        // Retired: the code stays taken, the record's active slot is free again, the history keeps the row.
        var now = DateTime.UtcNow;
        Assert.False(await executor.ExecuteAsync((session, token) => claims.RetireIfActiveAsync(session, "PLN", Plan, "PLN-000009", Admin, "YENI", now, token)));
        Assert.True(await executor.ExecuteAsync((session, token) => claims.RetireIfActiveAsync(session, "PLN", Plan, "PLN-000001", Admin, "YENI", now, token)));
        Assert.True(await claims.CodeExistsAsync("PLN", "PLN-000001"));
        Assert.Null(await claims.FindActiveAsync("PLN", Plan));
        var row = Assert.Single(await claims.ListHistoryAsync("PLN", Plan));
        Assert.Equal((RecordCodeClaimStatus.Retired, "YENI", Admin), (row.Status, row.ReplacedByCode, row.RetiredBy!.Value));
    }

    private sealed class World
    {
        private World(PlatformDbContext db) => Db = db;

        public PlatformDbContext Db { get; }

        public static async Task<World> StartAsync(DisposableMongoReplicaSet mongo)
        {
            var database = await ReplicaSetClassFixture.FreshDatabaseAsync(mongo, $"diten_record_code_platform_{Interlocked.Increment(ref _databases)}");
            await PlatformSchemaManifest.ApplyAsync(database, new[] { SchemaProfile.RecordCodes });
            return new World(new PlatformDbContext(mongo.Client, database));
        }

        public TenantContext TenantContext(Guid tenant)
        {
            var context = new TenantContext();
            context.SetTenant(tenant);
            return context;
        }

        public TenantContext PlatformContext()
        {
            var context = new TenantContext();
            context.SetPlatformContext(Guid.Empty);
            return context;
        }

        public static RecordCodePlatformClaim Claim(string code, Guid record) => new()
        {
            RecordType = "PLN", RecordId = record, Code = code, Origin = RecordCodeClaimOrigin.System, Status = RecordCodeClaimStatus.Active,
            ClaimedAtUtc = DateTime.UtcNow, ClaimedBy = Admin, CorrelationId = "ac86"
        };

        /// <summary>One platform system code as the engine writes it: the counter step and the claim in one transaction.</summary>
        public Task WritePlatformClaimAsync(string code)
        {
            var context = PlatformContext();
            var counters = new RecordCodePlatformCounterRepository(Db, context);
            var claims = new RecordCodePlatformClaimRepository(Db, context);
            return new PlatformTransactionExecutor(Db).ExecuteAsync(async (session, token) =>
            {
                await counters.NextAsync(session, "PLN", token);
                await claims.InsertAsync(session, Claim(code, Plan), token);
                return true;
            });
        }

        public async Task<string[]> IndexNamesAsync(string collection) =>
            (await (await Db.Database.GetCollection<BsonDocument>(collection).Indexes.ListAsync()).ToListAsync())
            .Select(index => index["name"].AsString).OrderBy(name => name, StringComparer.Ordinal).ToArray();

        public Task<List<BsonDocument>> RowsAsync(string collection) =>
            Db.Database.GetCollection<BsonDocument>(collection).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();

        public async Task<string> SnapshotAsync(string collection) =>
            string.Join("\n", (await RowsAsync(collection)).Select(row => row.ToJson()).OrderBy(json => json, StringComparer.Ordinal));
    }
}
