using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.Leave;
using Diten.Platform.Domain.Enums.Leave;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>
/// MOD-0280-FU02 — the leave type store against a real server: the index, the tenant filter of every method and the
/// conditional write. The write methods are measured here with another tenant's row in hand, because over HTTP the
/// handler's own read would answer 404 first and hide a missing filter.
/// </summary>
[Collection(LeaveMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class LeaveTypeRepositoryMongoTests
{
    private readonly LeaveMongoFixture _fixture;
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _otherTenant = Guid.NewGuid();

    public LeaveTypeRepositoryMongoTests(LeaveMongoFixture fixture) => _fixture = fixture;

    private IMongoCollection<LeaveType> Stored => _fixture.Database.GetCollection<LeaveType>(PlatformCollections.LeaveTypes);

    [Fact]
    public async Task The_only_index_is_the_unique_tenant_and_code_over_live_rows()
    {
        var indexes = await Stored.Indexes.List().ToListAsync();

        var index = Assert.Single(indexes, i => i["name"].AsString != "_id_");
        Assert.Equal(["TenantId", "Code"], index["key"].AsBsonDocument.Names);
        Assert.True(index["unique"].ToBoolean());
        Assert.Equal(new BsonDocument("IsDeleted", false), index["partialFilterExpression"].AsBsonDocument);
    }

    [Fact]
    public async Task A_type_is_read_back_as_it_was_written()
    {
        var type = NewType(_tenant, "ROUND_TRIP", LeaveCategory.Excuse, maxDays: 12.5m, carryOver: 0m);
        Assert.True(await CreateAsync(_tenant, type));

        var read = await Repository(_tenant).GetByIdAsync(type.Id);

        Assert.NotNull(read);
        Assert.Equal(
            (type.TenantId, "ROUND_TRIP", "Label", LeaveCategory.Excuse, LeaveUnit.Day, 12.5m, 0m, 1),
            (read!.TenantId, read.Code, read.LabelText, read.Category, read.Unit, read.MaxDaysPerRequest, read.CarryOverLimitDays, read.Version));
        Assert.True(read.IsActive);
        Assert.False(read.HasEntitlements);
    }

    [Fact]
    public async Task A_code_is_unique_in_the_tenant_and_free_in_another()
    {
        Assert.True(await CreateAsync(_tenant, NewType(_tenant, "SAME")));
        Assert.False(await CreateAsync(_tenant, NewType(_tenant, "SAME")));
        Assert.True(await CreateAsync(_otherTenant, NewType(_otherTenant, "SAME")));

        Assert.Equal(1, await Stored.CountDocumentsAsync(x => x.TenantId == _tenant));
        Assert.Equal(1, await Stored.CountDocumentsAsync(x => x.TenantId == _otherTenant));
    }

    [Fact]
    public async Task An_insert_takes_the_tenant_from_the_context()
    {
        var type = NewType(_otherTenant, "STAMPED");
        Assert.True(await CreateAsync(_tenant, type));

        Assert.Equal(_tenant, (await Stored.Find(x => x.Id == type.Id).SingleAsync()).TenantId);
    }

    [Fact]
    public async Task Reads_never_return_another_tenants_or_a_deleted_type()
    {
        var foreign = NewType(_otherTenant, "FOREIGN");
        var deleted = NewType(_tenant, "DELETED");
        deleted.IsDeleted = true;
        var own = NewType(_tenant, "OWN");
        await Stored.InsertManyAsync([foreign, deleted, own]);
        var repository = Repository(_tenant);

        Assert.Null(await repository.GetByIdAsync(foreign.Id));
        Assert.Null(await repository.GetByIdAsync(deleted.Id));
        Assert.Equal(own.Id, Assert.Single(await repository.ListAsync(includeInactive: true, 1, 100)).Id);
        Assert.Equal(1, await repository.CountAsync(includeInactive: true));
    }

    [Fact]
    public async Task The_list_is_by_code_in_pages_and_hides_inactive_types_unless_asked()
    {
        var inactive = NewType(_tenant, "B_TYPE");
        inactive.IsActive = false;
        await Stored.InsertManyAsync([NewType(_tenant, "C_TYPE"), inactive, NewType(_tenant, "A_TYPE")]);
        var repository = Repository(_tenant);

        Assert.Equal(["A_TYPE", "B_TYPE"], (await repository.ListAsync(true, 1, 2)).Select(x => x.Code));
        Assert.Equal(["C_TYPE"], (await repository.ListAsync(true, 2, 2)).Select(x => x.Code));
        Assert.Equal(["A_TYPE", "C_TYPE"], (await repository.ListAsync(false, 1, 100)).Select(x => x.Code));
        Assert.Equal(3, await repository.CountAsync(true));
        Assert.Equal(2, await repository.CountAsync(false));
    }

    [Fact]
    public async Task An_update_of_another_tenants_row_writes_nothing()
    {
        var foreign = NewType(_otherTenant, "FOREIGN");
        await Stored.InsertOneAsync(foreign);
        foreign.LabelText = "Taken over";

        Assert.False(await UpdateAsync(_tenant, foreign, expectedVersion: 1));

        var stored = await Stored.Find(x => x.Id == foreign.Id).SingleAsync();
        Assert.Equal(("Label", 1, _otherTenant), (stored.LabelText, stored.Version, stored.TenantId));
    }

    [Fact]
    public async Task An_update_is_conditional_on_the_version_read()
    {
        var type = NewType(_tenant, "VERSIONED");
        await Stored.InsertOneAsync(type);
        var first = (await Repository(_tenant).GetByIdAsync(type.Id))!;
        var second = (await Repository(_tenant).GetByIdAsync(type.Id))!;
        first.LabelText = "First";
        second.LabelText = "Second";

        Assert.True(await UpdateAsync(_tenant, first, expectedVersion: 1));
        Assert.False(await UpdateAsync(_tenant, second, expectedVersion: 1));
        Assert.False(await UpdateAsync(_tenant, second, expectedVersion: 2)); // the row in hand was read at 1

        // The other way round: a fresh row in hand does not excuse an old version from the caller.
        var fresh = (await Repository(_tenant).GetByIdAsync(type.Id))!;
        fresh.LabelText = "Third";
        Assert.False(await UpdateAsync(_tenant, fresh, expectedVersion: 1));

        var stored = await Stored.Find(x => x.Id == type.Id).SingleAsync();
        Assert.Equal(("First", 2), (stored.LabelText, stored.Version));
    }

    [Fact]
    public async Task Writes_belong_to_the_callers_transaction()
    {
        var existing = NewType(_tenant, "EXISTING");
        await Stored.InsertOneAsync(existing);
        existing.LabelText = "Changed";
        var repository = Repository(_tenant);

        await Assert.ThrowsAsync<InvalidOperationException>(() => Executor().ExecuteAsync<bool>(async (session, ct) =>
        {
            Assert.True(await repository.TryCreateAsync(session, NewType(_tenant, "ROLLED_BACK"), ct));
            Assert.True(await repository.UpdateAsync(session, existing, 1, ct));
            throw new InvalidOperationException("abort");
        }));

        var stored = Assert.Single(await Stored.Find(x => x.TenantId == _tenant).ToListAsync());
        Assert.Equal(("Label", 1), (stored.LabelText, stored.Version));
    }

    private static LeaveType NewType(
        Guid tenant, string code, LeaveCategory category = LeaveCategory.Annual, decimal? maxDays = null, decimal? carryOver = null)
        => LeaveType.Create(
            Guid.NewGuid(), tenant, code, "Label", category, reducesBalance: true, requiresApproval: true, maxDays, carryOver, "test");

    private LeaveTypeRepository Repository(Guid tenant)
    {
        var context = new TenantContext();
        context.SetTenant(tenant);
        return new LeaveTypeRepository(_fixture.DbContext, context);
    }

    private PlatformTransactionExecutor Executor() => new(_fixture.DbContext);

    /// <summary>As a handler does it: a refused insert aborts the transaction.</summary>
    private async Task<bool> CreateAsync(Guid tenant, LeaveType type)
    {
        try
        {
            return await Executor().ExecuteAsync(async (session, ct) =>
                await Repository(tenant).TryCreateAsync(session, type, ct) ? true : throw new InvalidOperationException("refused"));
        }
        catch (InvalidOperationException exception) when (exception.Message == "refused")
        {
            return false;
        }
    }

    private Task<bool> UpdateAsync(Guid tenant, LeaveType type, int expectedVersion)
        => Executor().ExecuteAsync((session, ct) => Repository(tenant).UpdateAsync(session, type, expectedVersion, ct));
}
