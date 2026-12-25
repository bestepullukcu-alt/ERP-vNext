using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Enums;
using Diten.AuthService.Persistence.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-9 / A-1 — the five conditions of rule AUD-001 §5.c for the trail
/// <c>auth-tedarikci-erisim-gecmisi</c>, measured on the production writer, reader and repository against a real
/// replica set:
/// <list type="number">
/// <item>the record carries who (actor), what (event + entity), when (UTC) and the tenant;</item>
/// <item>the store's interfaces have no update and no delete member;</item>
/// <item>(the tenant-side read endpoint is <c>SupplierBindingHistoryHttpTests</c>);</item>
/// <item>the row is in a real store (<c>authAuditLogs</c>), write-ahead and create-if-absent; the outcome row commits
/// in the SAME transaction as the business write — if it cannot be written, nothing is;</item>
/// <item>(the ledger line is <c>AuditTrailStandardTests</c>).</item>
/// </list>
/// Sabotage: take the outcome row out of the transaction (write it after the commit) → the "rolls back together" cases
/// go red (the binding exists without its outcome row).
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class SupplierAccessAuditWriterTests(SupplierBindingTestHost host)
{
    private SupplierAccessAuditWriter Writer => new(host.Database);
    private SupplierAccessAuditReader Reader => new(host.Database);
    private SupplierActorBindingRepository Repository => new(host.Database, Writer);

    [Fact]
    public async Task The_attempt_row_carries_who_what_when_and_the_tenant_in_authAuditLogs()
    {
        var entry = Entry(Guid.NewGuid(), Guid.NewGuid());
        var before = DateTimeOffset.UtcNow.AddSeconds(-1);

        Assert.True(await Writer.WriteAttemptOnceAsync(entry, CancellationToken.None));

        var row = await host.AuditRows.Find(new BsonDocument("_id", new BsonBinaryData(entry.AuditId, GuidRepresentation.Standard))).SingleAsync();
        Assert.Equal(entry.ActorUserId, row["UserId"].AsGuid);            // who
        Assert.Equal(entry.EventName, row["EventName"].AsString);         // what: the action …
        Assert.Equal("SupplierActorBinding", row["EntityType"].AsString); // … and the object
        Assert.Equal(entry.EntityId, row["EntityId"].AsGuid);
        Assert.Equal(entry.TenantId, row["TenantId"].AsGuid);             // the tenant
        Assert.Equal("attempt", row["Phase"].AsString);
        Assert.Equal("auth-service", row["CreatedBy"].AsString);
        Assert.InRange(new DateTimeOffset(row["OccurredAtTicks"].AsInt64, TimeSpan.Zero), before, DateTimeOffset.UtcNow.AddSeconds(1)); // when (UTC)

        // The row reads back through the reader exactly as written.
        var read = Assert.Single(await Reader.GetHistoryAsync(entry.TenantId, entry.BindingId, CancellationToken.None));
        Assert.Equal((entry.AuditId, entry.AttemptId, entry.ActorUserId, "attempt"), (read.AuditId, read.AttemptId, read.ActorUserId, read.Phase));
        Assert.Equal("LEGACY-9", read.Details["requestedSupplierCode"]);
        Assert.Equal(true, read.Details["opensAccount"]);

        // The collection's other readers (AuthAuditLog) still read the row: the extra elements are ignored.
        var asAuthAuditLog = await host.Database.GetCollection<AuthAuditLog>(SupplierAccessAuditWriter.CollectionName)
            .Find(x => x.Id == entry.AuditId).SingleAsync();
        Assert.Equal((entry.EventName, entry.ActorUserId, entry.TenantId), (asAuthAuditLog.EventName, asAuthAuditLog.UserId, asAuthAuditLog.TenantId));
    }

    [Fact]
    public async Task A_row_of_another_writer_is_unchanged_and_the_entity_index_exists()
    {
        // A row the service's ordinary audit writer writes: AuthAuditLog is unchanged, so it carries no entity fields …
        var tenantId = Guid.NewGuid();
        await new AuthAuditService(host.Database).WriteAsync("user_role_assigned", Guid.NewGuid(), tenantId, "{}", CancellationToken.None);
        var ordinary = await host.AuditRows.Find(new BsonDocument("TenantId", new BsonBinaryData(tenantId, GuidRepresentation.Standard))).SingleAsync();
        Assert.False(ordinary.Contains("EntityType"));
        Assert.False(ordinary.Contains("EntityId"));
        Assert.False(ordinary.Contains("BindingId"));
        // … and such a row is not part of any binding's history.
        Assert.Empty(await Reader.GetHistoryAsync(tenantId, Guid.Empty, CancellationToken.None));

        using var cursor = await host.AuditRows.Indexes.ListAsync();
        var index = (await cursor.ToListAsync()).Single(candidate => candidate["name"].AsString == "ix_auth_audit_tenant_entity");
        Assert.Equal(new[] { "TenantId", "EntityType", "EntityId", "OccurredAt" }, index["key"].AsBsonDocument.Names.ToArray());
    }

    [Fact]
    public async Task The_same_audit_id_is_written_once_and_never_modified()
    {
        var entry = Entry(Guid.NewGuid(), Guid.NewGuid());

        Assert.True(await Writer.WriteAttemptOnceAsync(entry, CancellationToken.None));
        var first = await RawAsync(entry.AuditId);

        // Again — and again with other content under the same id: nothing is written, nothing changes.
        Assert.False(await Writer.WriteAttemptOnceAsync(entry, CancellationToken.None));
        Assert.False(await Writer.WriteAttemptOnceAsync(entry with
        {
            EventName = "auth.supplier-binding.revoked",
            Details = new Dictionary<string, object?> { ["tampered"] = true }
        }, CancellationToken.None));

        Assert.Equal(first, await RawAsync(entry.AuditId));
        Assert.Single(await Reader.GetHistoryAsync(entry.TenantId, entry.BindingId, CancellationToken.None));
    }

    [Fact]
    public async Task A_store_that_cannot_be_reached_is_an_unavailable_audit_not_a_silent_pass()
    {
        // Loopback port 9: nothing listens. The production writer over a database that does not answer.
        var settings = MongoClientSettings.FromConnectionString("mongodb://127.0.0.1:9/?directConnection=true");
        settings.ServerSelectionTimeout = TimeSpan.FromMilliseconds(500);
        settings.ConnectTimeout = TimeSpan.FromMilliseconds(500);
        var dead = new SupplierAccessAuditWriter(new MongoClient(settings).GetDatabase("dead"));

        await Assert.ThrowsAsync<SupplierAccessAuditUnavailableException>(
            () => dead.WriteAttemptOnceAsync(Entry(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public void The_trail_has_no_update_and_no_delete_member()
    {
        // Rule §5.c-2. The names a mutating member would carry, on the two interfaces and the two implementations.
        var forbidden = new[] { "Update", "Delete", "Remove", "Replace", "Purge", "Clear", "Modify", "Set" };
        foreach (var type in new[] { typeof(ISupplierAccessAuditWriter), typeof(ISupplierAccessAuditReader), typeof(SupplierAccessAuditWriter), typeof(SupplierAccessAuditReader) })
        {
            var members = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Select(method => method.Name).ToArray();
            Assert.DoesNotContain(members, name => forbidden.Any(word => name.StartsWith(word, StringComparison.Ordinal)));
        }

        Assert.Equal(new[] { "WriteAttemptOnceAsync", "WriteRefusalAsync" },
            typeof(ISupplierAccessAuditWriter).GetMethods().Select(method => method.Name).OrderBy(name => name, StringComparer.Ordinal).ToArray());
        Assert.Equal(new[] { "GetHistoryAsync", "OutcomeRecordedAsync" },
            typeof(ISupplierAccessAuditReader).GetMethods().Select(method => method.Name).OrderBy(name => name, StringComparer.Ordinal).ToArray());

        // And the binding store has no physical delete either (AC-7).
        Assert.DoesNotContain(typeof(ISupplierActorBindingRepository).GetMethods().Select(method => method.Name),
            name => name.StartsWith("Delete", StringComparison.Ordinal) || name.StartsWith("Remove", StringComparison.Ordinal));
    }

    [Fact]
    public async Task The_outcome_row_commits_with_the_binding_and_the_account_in_one_transaction()
    {
        var tenantId = Guid.NewGuid();
        var actor = Guid.NewGuid();
        var account = Account(tenantId);
        var binding = Binding(tenantId, account.Id, actor);
        var outcome = Entry(tenantId, actor, binding.Id);

        var written = await Repository.CreateAsync(binding, account, [outcome], CancellationToken.None);

        Assert.Equal(SupplierBindingWriteOutcome.Written, written);
        Assert.Equal(1, await host.BindingCountAsync(tenantId));
        Assert.Equal(1, await host.AccountCountAsync(tenantId));
        Assert.True(await Reader.OutcomeRecordedAsync(tenantId, outcome.AuditId, CancellationToken.None));
        Assert.Equal("outcome", (await RawAsync(outcome.AuditId))["Phase"].AsString);

        // The outcome id of another tenant is not this tenant's.
        Assert.False(await Reader.OutcomeRecordedAsync(Guid.NewGuid(), outcome.AuditId, CancellationToken.None));
    }

    [Fact]
    public async Task When_the_outcome_row_cannot_be_written_the_binding_and_the_account_are_not_written_either()
    {
        var tenantId = Guid.NewGuid();
        var actor = Guid.NewGuid();
        var account = Account(tenantId);
        var binding = Binding(tenantId, account.Id, actor);
        var outcome = Entry(tenantId, actor, binding.Id);

        // The outcome row's id is already taken: its insert fails INSIDE the transaction.
        await Writer.WriteAttemptOnceAsync(outcome with { BindingId = Guid.NewGuid() }, CancellationToken.None);

        await Assert.ThrowsAsync<SupplierAccessAuditUnavailableException>(
            () => Repository.CreateAsync(binding, account, [outcome], CancellationToken.None));

        Assert.Equal(0, await host.BindingCountAsync(tenantId));
        Assert.Equal(0, await host.AccountCountAsync(tenantId));
    }

    [Fact]
    public async Task When_the_outcome_row_of_a_change_cannot_be_written_the_binding_is_unchanged()
    {
        var tenantId = Guid.NewGuid();
        var actor = Guid.NewGuid();
        var binding = Binding(tenantId, Guid.NewGuid(), actor);
        Assert.Equal(SupplierBindingWriteOutcome.Written,
            await Repository.CreateAsync(binding, null, [Entry(tenantId, actor, binding.Id)], CancellationToken.None));

        var outcome = Entry(tenantId, actor, binding.Id);
        await Writer.WriteAttemptOnceAsync(outcome with { BindingId = Guid.NewGuid() }, CancellationToken.None);
        binding.Revoke(actor, "audit fault", DateTime.UtcNow);

        await Assert.ThrowsAsync<SupplierAccessAuditUnavailableException>(
            () => Repository.SaveRevisionAsync(binding, expectedRevision: 1, outcome, CancellationToken.None));

        var stored = await host.Bindings.Find(x => x.Id == binding.Id).SingleAsync();
        Assert.Equal((SupplierActorBindingStatus.Active, 1, false), (stored.Status, stored.Revision, stored.IsDeleted));
    }

    [Fact]
    public async Task A_change_is_written_only_at_the_expected_revision_and_never_for_another_tenant()
    {
        var tenantId = Guid.NewGuid();
        var actor = Guid.NewGuid();
        var binding = Binding(tenantId, Guid.NewGuid(), actor);
        await Repository.CreateAsync(binding, null, [Entry(tenantId, actor, binding.Id)], CancellationToken.None);

        var changed = (await Repository.GetByIdAsync(tenantId, binding.Id, CancellationToken.None))!;
        changed.CorrectCode("SUP-60000002", null, actor, DateTime.UtcNow);
        var staleOutcome = Entry(tenantId, actor, binding.Id);

        Assert.Equal(SupplierBindingWriteOutcome.RevisionConflict,
            await Repository.SaveRevisionAsync(changed, expectedRevision: 4, staleOutcome, CancellationToken.None));
        Assert.False(await Reader.OutcomeRecordedAsync(tenantId, staleOutcome.AuditId, CancellationToken.None)); // rolled back with it
        Assert.Equal("SUP-60000001", (await host.Bindings.Find(x => x.Id == binding.Id).SingleAsync()).SupplierCode);

        // Another tenant cannot read it — so it cannot change it.
        Assert.Null(await Repository.GetByIdAsync(Guid.NewGuid(), binding.Id, CancellationToken.None));

        Assert.Equal(SupplierBindingWriteOutcome.Written,
            await Repository.SaveRevisionAsync(changed, expectedRevision: 1, Entry(tenantId, actor, binding.Id), CancellationToken.None));
        var after = await host.Bindings.Find(x => x.Id == binding.Id).SingleAsync();
        Assert.Equal(("SUP-60000002", 2), (after.SupplierCode, after.Revision));
    }

    private static SupplierAccessAuditEntry Entry(Guid tenantId, Guid actor, Guid? bindingId = null)
    {
        var id = Guid.NewGuid();
        var binding = bindingId ?? Guid.NewGuid();
        return new SupplierAccessAuditEntry(
            id, id, SupplierAccessAuditEvents.BindingCreated, tenantId, actor,
            SupplierAccessAuditEvents.BindingEntityType, binding, binding,
            new Dictionary<string, object?> { ["requestedSupplierCode"] = "LEGACY-9", ["opensAccount"] = true });
    }

    private static User Account(Guid tenantId)
    {
        var user = new User($"audit.{Guid.NewGuid():N}@supplier.test", "hash:not-a-real-hash", "Audit", "Case", tenantId);
        user.SetAccountKind(AccountKind.Supplier);
        return user;
    }

    private static SupplierActorBinding Binding(Guid tenantId, Guid userId, Guid actor) =>
        new(Guid.NewGuid(), tenantId, Guid.NewGuid(), userId, "SUP-60000001", null, actor, DateTime.UtcNow);

    private Task<BsonDocument> RawAsync(Guid auditId) =>
        host.AuditRows.Find(new BsonDocument("_id", new BsonBinaryData(auditId, GuidRepresentation.Standard))).SingleAsync();
}
