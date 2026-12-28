using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.BuildingBlocks.CentralAudit.Tests;

/// <summary>
/// MOD-0021-FU03 DL-3 (G-d) — changed-field NAMES, never values: the API (AC-10), the refusals before anything is recorded
/// (AC-11), the names written in the command's own transaction (AC-12) and merged across its transactions (AC-34). The
/// Mongo cases run on the test-owned replica set (never skipped). Also the two DL-2 low findings (a classifier that throws
/// never hides the body's exception; a retried transaction callback never leaves a flag of its aborted attempt).
/// </summary>
[Collection(CentralAuditMongoCollection.Name)]
public sealed class CentralAuditChangedFieldsTests(CentralAuditTestMongo mongo)
{
    // ── AC-10 ──────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Changed_fields_api_has_no_value_carrying_overload()
    {
        var type = typeof(CentralAuditChangedFields);
        var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
        Assert.NotEmpty(constructors);
        foreach (var method in constructors.Cast<MethodBase>().Concat(
                     type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                         .Where(m => !m.IsSpecialName)))
        {
            Assert.All(method.GetParameters(), p => Assert.Equal(typeof(IEnumerable<string>), p.ParameterType));
        }

        Assert.All(
            type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static),
            p => Assert.Equal(typeof(IReadOnlyList<string>), p.PropertyType));

        // Every way a name reaches a record takes CentralAuditChangedFields, never a value.
        var carriers = typeof(ICentralAuditTransaction).GetMethods()
            .Concat(typeof(CentralAuditTransaction).GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Concat(typeof(CentralAuditRecorder).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Concat(typeof(CentralAuditEnding).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(m => m.Name is "EnlistAsync" or nameof(CentralAuditEnding.Succeeded))
            .ToList();
        Assert.Contains(carriers, m => m.GetParameters().Any(p => p.ParameterType == typeof(CentralAuditChangedFields)));
        Assert.All(carriers, m => Assert.All(m.GetParameters(), p => Assert.False(
            IsValueCarrying(p.ParameterType),
            $"{m.DeclaringType!.Name}.{m.Name} takes a value-carrying {p.ParameterType.Name}")));
        Assert.All(
            typeof(ICentralAuditFieldCatalog).GetProperties(),
            p => Assert.Equal(typeof(IReadOnlyDictionary<string, IReadOnlySet<string>>), p.PropertyType));
    }

    private static bool IsValueCarrying(Type type) =>
        type == typeof(object)
        || typeof(System.Collections.IDictionary).IsAssignableFrom(type)
        || type.GetInterfaces().Append(type).Any(i => i.IsGenericType
            && (i.GetGenericTypeDefinition() == typeof(IDictionary<,>)
                || i.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>)
                || i.GetGenericTypeDefinition() == typeof(KeyValuePair<,>)));

    // ── AC-11 ──────────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// The catalog is checked in EnlistAsync BEFORE the row is written; the refusal aborts the transaction, so the body's
    /// business write never commits (the counter is the committed business writes: expected 0). No catalog registered →
    /// every name refused.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Changed_field_not_in_the_catalog_is_refused_before_the_body_runs(bool catalogRegistered)
    {
        var database = await Widgets.SeedAsync(mongo);
        using var host = new FieldsHost(database, catalogRegistered);
        var names = catalogRegistered ? new[] { "Name", "SecretNote" } : new[] { "Name" };

        var refused = await Assert.ThrowsAsync<ArgumentException>(() => host.RunAsync(
            new FieldsWidgetDeclaration(),
            async ct =>
            {
                await Widgets.InTransactionAsync(database, async s =>
                {
                    await Widgets.BumpAsync(database, s, ct);
                    await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(names), ct);
                }, ct);
                return Widgets.EntityId;
            },
            id => CentralAuditEnding.Succeeded(id)));

        Assert.StartsWith("CentralAuditChangedFieldNotCatalogued", refused.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("SecretNote", refused.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("Name,", refused.Message, StringComparison.Ordinal);
        Assert.Equal(0, await Widgets.CommittedWritesAsync(database));
        Assert.Empty(await MongoOutbox.RowsAsync(database));
    }

    /// <summary>
    /// The outside-transaction path (<see cref="CentralAuditEnding.Succeeded(Guid?, CentralAuditChangedFields)"/>): the catalog
    /// is checked before the row is written; a refused name fails the command and leaves no record (the body has already
    /// written — the guarantee here is "no record, no success"). A catalogued name is written as a V2 row.
    /// </summary>
    [Fact]
    public async Task Changed_names_on_the_ending_are_catalogued_before_the_row_outside_the_transaction()
    {
        var database = await Widgets.SeedAsync(mongo);
        using var host = new FieldsHost(database);

        var refused = await Assert.ThrowsAsync<ArgumentException>(() => host.RunAsync(
            new FieldsWidgetDeclaration(),
            _ => Task.FromResult(Widgets.EntityId),
            id => CentralAuditEnding.Succeeded(id, new CentralAuditChangedFields(["SecretNote"]))));
        Assert.DoesNotContain("SecretNote", refused.Message, StringComparison.Ordinal);
        Assert.Empty(await MongoOutbox.RowsAsync(database));

        await host.RunAsync(
            new FieldsWidgetDeclaration(),
            _ => Task.FromResult(Widgets.EntityId),
            id => CentralAuditEnding.Succeeded(id, new CentralAuditChangedFields(["Status", "Name"])));
        var row = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(new[] { "Name", "Status" }, row.ChangedFields);
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, row.Status);
        Assert.False(row.WrittenInCommandTransaction);
    }

    public enum EndingNameCase
    {
        /// <summary>Enlisted in a committed transaction; the ending names a field outside the catalog.</summary>
        EnlistedAndCommitted,

        /// <summary>Regulated, never enlisted (wrote outside a transaction); the ending names a field outside the catalog.</summary>
        RegulatedNotEnlisted
    }

    /// <summary>
    /// The ending's names are checked only AFTER the enlistment checks and only on the outside-transaction path: an enlisted,
    /// committed event keeps its record (never Abandoned, the ending's names not on it); a regulated command that never enlisted
    /// still leaves its Failed / not-enlisted row (§8).
    /// </summary>
    [Theory]
    [InlineData(EndingNameCase.EnlistedAndCommitted)]
    [InlineData(EndingNameCase.RegulatedNotEnlisted)]
    public async Task Enlisted_command_with_an_uncatalogued_ending_name_keeps_its_committed_record(EndingNameCase @case)
    {
        var database = await Widgets.SeedAsync(mongo);
        using var host = new FieldsHost(database);

        Task<Guid> Act() => host.RunAsync(
            new RegulatedFieldsWidgetDeclaration(),
            async ct =>
            {
                if (@case == EndingNameCase.EnlistedAndCommitted)
                {
                    await Widgets.InTransactionAsync(database, async s =>
                    {
                        await Widgets.BumpAsync(database, s, ct);
                        await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, ct);
                    }, ct);
                }
                else
                {
                    await database.GetCollection<BsonDocument>(Widgets.Collection).UpdateOneAsync(
                        new BsonDocument("_id", Widgets.Id), new BsonDocument("$inc", new BsonDocument("version", 1)), cancellationToken: ct);
                }

                return Widgets.EntityId;
            },
            id => CentralAuditEnding.Succeeded(id, new CentralAuditChangedFields(["SecretNote"])));

        if (@case == EndingNameCase.EnlistedAndCommitted)
        {
            Assert.Equal(Widgets.EntityId, await Act());
            var row = Assert.Single(await MongoOutbox.RowsAsync(database));
            Assert.NotEqual(CentralAuditOutboxStatus.Abandoned, row.Status);
            Assert.Contains(row.Status, new[] { CentralAuditOutboxStatus.Pending, CentralAuditOutboxStatus.PendingV2 });
            Assert.True(row.WrittenInCommandTransaction);
            Assert.DoesNotContain("SecretNote", row.ChangedFields ?? []);
            Assert.Contains(host.Logs.Entries, e => e.Level == LogLevel.Error && e.Message.Contains("ending names are not recorded", StringComparison.Ordinal));
        }
        else
        {
            await Assert.ThrowsAsync<CentralAuditNotEnlistedException>(Act);
            var row = Assert.Single(await MongoOutbox.RowsAsync(database));
            Assert.Equal(CentralAuditFailureClass.FailedOutcome, row.Outcome);
            Assert.Equal(CentralAuditNotEnlistedException.Code, row.FailureReason);
            Assert.Equal(CentralAuditOutboxStatus.PendingV2, row.Status);
            Assert.Null(row.ChangedFields);
        }

        Assert.Equal(1, await Widgets.CommittedWritesAsync(database));
    }

    [Theory]
    [InlineData("Ahmet Yilmaz")]
    [InlineData("Narrative=...")]
    public void Changed_field_name_with_spaces_or_value_shape_is_refused(string name)
    {
        var refused = Assert.Throws<ArgumentException>(() => new CentralAuditChangedFields(["Name", name]));
        Assert.StartsWith("CentralAuditChangedFieldRefused", refused.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(name, refused.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("Ahmet", refused.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("Narrative", refused.Message, StringComparison.Ordinal);

        // The format's own shapes pass.
        Assert.Equal(
            new[] { "Name", "lines[].Quantity", "status.Code" },
            new CentralAuditChangedFields(["status.Code", "lines[].Quantity", "Name"]).Names);
    }

    [Fact]
    public void Changed_fields_are_capped_at_100_names_of_64_chars()
    {
        var hundred = Enumerable.Range(1, 100).Select(i => "F" + new string('x', 60) + i.ToString("D3")).ToList();
        Assert.All(hundred, n => Assert.Equal(64, n.Length));
        Assert.Equal(100, new CentralAuditChangedFields(hundred).Names.Count);

        var tooMany = Assert.Throws<ArgumentException>(() => new CentralAuditChangedFields(hundred.Append("Extra")));
        Assert.StartsWith("CentralAuditChangedFieldsTooMany", tooMany.Message, StringComparison.Ordinal);

        var tooLong = "F" + new string('x', 64);
        var refused = Assert.Throws<ArgumentException>(() => new CentralAuditChangedFields([tooLong]));
        Assert.DoesNotContain(tooLong, refused.Message, StringComparison.Ordinal);

        Assert.Throws<ArgumentException>(() => new CentralAuditChangedFields(["Name", "Name"]));
    }

    // ── AC-12 ──────────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Begin + EnlistAsync(..., changedFields) + commit, and the process "dies": no Complete. The orphan release makes the row
    /// PendingV2, unconfirmed — and the names are on it, because they were written in the same transaction.
    /// </summary>
    [Fact]
    public async Task Changed_names_survive_a_crash_between_commit_and_completion()
    {
        var database = await Widgets.SeedAsync(mongo);
        using var host = new FieldsHost(database);
        using (var scope = host.CreateScope())
        {
            var recorder = scope.ServiceProvider.GetRequiredService<CentralAuditRecorder>();
            Assert.NotNull(recorder.Begin(new FieldsWidgetDeclaration(), nameof(FieldsWidgetDeclaration)));
            await Widgets.InTransactionAsync(database, async s =>
            {
                await Widgets.BumpAsync(database, s, CancellationToken.None);
                await recorder.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(["Status", "Name"]));
            }, CancellationToken.None);
        }

        var committed = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(CentralAuditOutboxStatus.AwaitingCommandV2, committed.Status);

        var store = new MongoCentralAuditOutboxStore(database);
        Assert.Equal(1, await store.ReleaseOrphansAsync(DateTime.UtcNow.AddMinutes(1), CancellationToken.None));
        var released = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, released.Status);
        Assert.False(released.ConfirmedByCommand);
        Assert.Equal(new[] { "Name", "Status" }, released.ChangedFields);
        Assert.Equal(Widgets.EntityId, released.EntityId);
    }

    // ── AC-34 ──────────────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Second_transaction_of_one_command_adds_its_changed_names_to_the_same_row(bool firstHasNames)
    {
        var database = await Widgets.SeedAsync(mongo);
        using var host = new FieldsHost(database);

        await host.RunAsync(
            new FieldsWidgetDeclaration(),
            async ct =>
            {
                await Widgets.InTransactionAsync(database, async s =>
                {
                    await Widgets.BumpAsync(database, s, ct);
                    if (firstHasNames)
                    {
                        await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(["Name"]), ct);
                    }
                    else
                    {
                        await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, ct);
                    }
                }, ct);
                await Widgets.InTransactionAsync(database, async s =>
                {
                    await Widgets.BumpAsync(database, s, ct);
                    await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(["Status"]), ct);
                }, ct);
                return Widgets.EntityId;
            },
            id => CentralAuditEnding.Succeeded(id));

        var row = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(firstHasNames ? new[] { "Name", "Status" } : new[] { "Status" }, row.ChangedFields);
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, row.Status);
        Assert.True(row.WrittenInCommandTransaction);
        Assert.Equal(2, await Widgets.CommittedWritesAsync(database));
    }

    [Fact]
    public async Task Aborted_second_transaction_leaves_only_the_first_names()
    {
        var database = await Widgets.SeedAsync(mongo);
        using var host = new FieldsHost(database);

        await host.RunAsync(
            new FieldsWidgetDeclaration(),
            async ct =>
            {
                await Widgets.InTransactionAsync(database, async s =>
                {
                    await Widgets.BumpAsync(database, s, ct);
                    await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(["Name"]), ct);
                }, ct);
                try
                {
                    await Widgets.InTransactionAsync(database, async s =>
                    {
                        await Widgets.BumpAsync(database, s, ct);
                        await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(["Status"]), ct);
                        throw new InvalidOperationException("second step failed (test)");
                    }, ct);
                }
                catch (InvalidOperationException)
                {
                    // The command tolerates its second step's failure and succeeds with the first step only.
                }

                return Widgets.EntityId;
            },
            id => CentralAuditEnding.Succeeded(id));

        var row = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(new[] { "Name" }, row.ChangedFields);
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, row.Status);
        Assert.Equal(1, await Widgets.CommittedWritesAsync(database));
    }

    [Fact]
    public async Task Merged_changed_names_over_100_fail_the_second_transaction()
    {
        var database = await Widgets.SeedAsync(mongo);
        using var host = new FieldsHost(database);
        var first = Enumerable.Range(1, 60).Select(TestFieldCatalog.Numbered).ToList();
        var second = Enumerable.Range(61, 50).Select(TestFieldCatalog.Numbered).ToList();

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() => host.RunAsync(
            new FieldsWidgetDeclaration(),
            async ct =>
            {
                await Widgets.InTransactionAsync(database, async s =>
                {
                    await Widgets.BumpAsync(database, s, ct);
                    await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(first), ct);
                }, ct);
                await Widgets.InTransactionAsync(database, async s =>
                {
                    await Widgets.BumpAsync(database, s, ct);
                    await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(second), ct);
                }, ct);
                return Widgets.EntityId;
            },
            id => CentralAuditEnding.Succeeded(id)));

        Assert.StartsWith("CentralAuditChangedFieldsTooMany", thrown.Message, StringComparison.Ordinal);
        var row = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(first, row.ChangedFields);
        Assert.Equal(CentralAuditOutboxStatus.Abandoned, row.Status);
        Assert.Equal(1, await Widgets.CommittedWritesAsync(database));
    }

    [Fact]
    public async Task Merged_changed_names_are_unique_and_ordinal_sorted()
    {
        var database = await Widgets.SeedAsync(mongo);
        using var host = new FieldsHost(database);

        await host.RunAsync(
            new FieldsWidgetDeclaration(),
            async ct =>
            {
                await Widgets.InTransactionAsync(database, async s =>
                {
                    await Widgets.BumpAsync(database, s, ct);
                    await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(["Status", "Name", "lines[].Quantity"]), ct);
                }, ct);
                await Widgets.InTransactionAsync(database, async s =>
                {
                    await Widgets.BumpAsync(database, s, ct);
                    await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(["Name", "Batch", "status"]), ct);
                }, ct);
                return Widgets.EntityId;
            },
            id => CentralAuditEnding.Succeeded(id));

        var row = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(new[] { "Batch", "Name", "Status", "lines[].Quantity", "status" }, row.ChangedFields);
    }

    /// <summary>
    /// The first transaction committed; then the row left "awaiting its command" (the command ran past OrphanAfter and the
    /// dispatcher released it, or it was delivered / refused / abandoned). The second transaction's names are never merged
    /// into it: that transaction fails, its business write does not commit, the row is unchanged.
    /// </summary>
    [Theory]
    [InlineData(CentralAuditOutboxStatus.Pending)]
    [InlineData(CentralAuditOutboxStatus.PendingV2)]
    [InlineData(CentralAuditOutboxStatus.Delivered)]
    [InlineData(CentralAuditOutboxStatus.Rejected)]
    [InlineData(CentralAuditOutboxStatus.Abandoned)]
    public async Task Merge_never_reopens_a_released_delivered_or_abandoned_row(CentralAuditOutboxStatus moved)
    {
        var database = await Widgets.SeedAsync(mongo);
        using var host = new FieldsHost(database);
        var store = new MongoCentralAuditOutboxStore(database);
        var v1 = moved == CentralAuditOutboxStatus.Pending; // a V1 row (no names) released by the dispatcher

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() => host.RunAsync(
            new FieldsWidgetDeclaration(),
            async ct =>
            {
                await Widgets.InTransactionAsync(database, async s =>
                {
                    await Widgets.BumpAsync(database, s, ct);
                    if (v1)
                    {
                        await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, ct);
                    }
                    else
                    {
                        await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(["Name"]), ct);
                    }
                }, ct);

                var id = Assert.Single(await MongoOutbox.RowsAsync(database)).Id;
                switch (moved)
                {
                    case CentralAuditOutboxStatus.Pending:
                    case CentralAuditOutboxStatus.PendingV2:
                        Assert.Equal(1, await store.ReleaseOrphansAsync(DateTime.UtcNow.AddMinutes(1), ct));
                        break;
                    case CentralAuditOutboxStatus.Delivered:
                        await store.MarkDeliveredAsync(id, DateTime.UtcNow, ct);
                        break;
                    case CentralAuditOutboxStatus.Rejected:
                        await store.MarkRejectedAsync(id, 1, "refused (test)", ct);
                        break;
                    case CentralAuditOutboxStatus.Abandoned:
                        await store.AbandonAsync(id, ct);
                        break;
                }

                Assert.Equal(moved, Assert.Single(await MongoOutbox.RowsAsync(database)).Status);
                await Widgets.InTransactionAsync(database, async s =>
                {
                    await Widgets.BumpAsync(database, s, ct);
                    await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(["Status"]), ct);
                }, ct);
                return Widgets.EntityId;
            },
            id => CentralAuditEnding.Succeeded(id)));

        Assert.StartsWith("CentralAuditChangedFieldsMergeRefused", thrown.Message, StringComparison.Ordinal);
        var row = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(moved, row.Status);
        Assert.Equal(v1 ? null : new[] { "Name" }, row.ChangedFields);
        Assert.Equal(1, await Widgets.CommittedWritesAsync(database));
    }

    // ── DL-2 low findings (dogrulama-01) ───────────────────────────────────────────────────────────────────────

    /// <summary>
    /// The body threw and the declaration's ClassifyFailure threw too: the BODY's exception reaches the caller, unchanged
    /// (type, message, not wrapped); the classifier's is only logged (its type, never its message).
    /// </summary>
    [Fact]
    public async Task Classifier_failure_never_hides_the_body_exception()
    {
        using var host = new FieldsHost(database: null);

        var thrown = await Assert.ThrowsAsync<KeyNotFoundException>(() => host.RunAsync<Guid>(
            new ClassifierThrowsDeclaration(),
            _ => throw new KeyNotFoundException("body failed (test)"),
            id => CentralAuditEnding.Succeeded(id)));

        Assert.Equal("body failed (test)", thrown.Message);
        Assert.Null(thrown.InnerException);
        Assert.Empty(host.Memory.Rows);
        var logged = Assert.Single(host.Logs.Entries, e => e.Level == LogLevel.Error && e.Message.Contains("ClassifyFailure", StringComparison.Ordinal));
        Assert.Contains(nameof(NotSupportedException), logged.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(host.Logs.Entries, e => e.Message.Contains("classifier failed (test)", StringComparison.Ordinal));
    }

    public enum RetryCase
    {
        /// <summary>Attempt 1 enlists, attempt 2 finds nothing to change.</summary>
        EnlistThenNoChange,

        /// <summary>Attempt 1 declares no change, attempt 2 writes and enlists.</summary>
        NoChangeThenEnlist,

        /// <summary>Both attempts write and enlist the same names.</summary>
        EnlistTwice,

        /// <summary>Attempt 1 enlists, attempt 2 neither enlists nor declares.</summary>
        EnlistThenNothing
    }

    /// <summary>
    /// WithTransactionAsync re-runs the callback after a TransientTransactionError (the first attempt throws one; the
    /// test-owned mongod has no failCommand). Only a committed attempt counts: neither "enlisted" nor "no change" of the
    /// aborted attempt is left behind, and its names are not counted again.
    /// </summary>
    [Theory]
    [InlineData(RetryCase.EnlistThenNoChange)]
    [InlineData(RetryCase.NoChangeThenEnlist)]
    [InlineData(RetryCase.EnlistTwice)]
    [InlineData(RetryCase.EnlistThenNothing)]
    public async Task Retried_transaction_callback_does_not_double_count_enlistment_or_names(RetryCase @case)
    {
        var database = await Widgets.SeedAsync(mongo);
        using var host = new FieldsHost(database);
        var attempts = 0;

        Task<Guid> Act() => host.RunAsync(
            new RegulatedFieldsWidgetDeclaration(),
            async ct =>
            {
                using var session = await database.Client.StartSessionAsync(cancellationToken: ct);
                await session.WithTransactionAsync(async (s, t) =>
                {
                    attempts++;
                    var first = attempts == 1;
                    var write = @case switch
                    {
                        RetryCase.EnlistThenNoChange or RetryCase.EnlistThenNothing => first,
                        RetryCase.NoChangeThenEnlist => !first,
                        _ => true
                    };
                    if (write)
                    {
                        await Widgets.BumpAsync(database, s, t);
                        await CentralAuditTransaction.EnlistAsync(s, Widgets.EntityId, new CentralAuditChangedFields(["Status", "Name"]), t);
                    }
                    else
                    {
                        await Widgets.ReadAsync(database, s, t);
                        if (@case != RetryCase.EnlistThenNothing)
                        {
                            CentralAuditTransaction.DeclareNoChange(s);
                        }
                    }

                    if (first)
                    {
                        var transient = new MongoException("transient conflict (test)");
                        transient.AddErrorLabel("TransientTransactionError");
                        throw transient;
                    }

                    return true;
                }, cancellationToken: ct);
                return Widgets.EntityId;
            },
            id => CentralAuditEnding.Succeeded(id));

        switch (@case)
        {
            case RetryCase.EnlistThenNoChange:
                Assert.Equal(Widgets.EntityId, await Act());
                Assert.Empty(await MongoOutbox.RowsAsync(database));
                Assert.Equal(0, await Widgets.CommittedWritesAsync(database));
                break;

            case RetryCase.NoChangeThenEnlist:
            case RetryCase.EnlistTwice:
            {
                Assert.Equal(Widgets.EntityId, await Act());
                var row = Assert.Single(await MongoOutbox.RowsAsync(database));
                Assert.Equal(new[] { "Name", "Status" }, row.ChangedFields);
                Assert.Equal(CentralAuditOutboxStatus.PendingV2, row.Status);
                Assert.Equal(1, await Widgets.CommittedWritesAsync(database));
                break;
            }

            case RetryCase.EnlistThenNothing:
            {
                await Assert.ThrowsAsync<CentralAuditNotEnlistedException>(Act);
                var row = Assert.Single(await MongoOutbox.RowsAsync(database));
                Assert.Equal(CentralAuditFailureClass.FailedOutcome, row.Outcome);
                Assert.Equal(CentralAuditNotEnlistedException.Code, row.FailureReason);
                Assert.Null(row.ChangedFields);
                Assert.Equal(0, await Widgets.CommittedWritesAsync(database));
                break;
            }
        }

        Assert.Equal(2, attempts);
    }
}

/// <summary>A MediatR-less host over the real Mongo outbox (or the in-memory one) with the service's field catalog.</summary>
internal sealed class FieldsHost : IDisposable
{
    private readonly ServiceProvider _provider;

    public FieldsHost(IMongoDatabase? database, bool withCatalog = true)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["CentralAudit:DispatcherEnabled"] = "false"
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging(logging => logging.AddProvider(Logs).SetMinimumLevel(LogLevel.Trace));
        services.AddSingleton(new TestScopeState { IsResolved = true });
        services.AddCentralAuditCore<TestScope>(configuration, "Diten.TestService");
        if (database is null)
        {
            services.AddSingleton(Memory);
            services.Replace(ServiceDescriptor.Scoped<ICentralAuditOutboxStore>(sp => sp.GetRequiredService<InMemoryOutboxStore>()));
        }
        else
        {
            services.Replace(ServiceDescriptor.Scoped<ICentralAuditOutboxStore>(_ => new MongoCentralAuditOutboxStore(database)));
        }

        if (withCatalog)
        {
            services.AddSingleton<ICentralAuditFieldCatalog>(new TestFieldCatalog());
        }

        _provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }

    public CapturingLogs Logs { get; } = new();

    public InMemoryOutboxStore Memory { get; } = new();

    public IServiceScope CreateScope() => _provider.CreateScope();

    public async Task<T> RunAsync<T>(ICentralAuditDeclaration declaration, Func<CancellationToken, Task<T>> body, Func<T, CentralAuditEnding> classify)
    {
        using var scope = _provider.CreateScope();
        var runner = scope.ServiceProvider.GetRequiredService<ICentralAuditCommandRunner>();
        return await runner.RunAsync(declaration, declaration.GetType().Name, body, classify, CancellationToken.None);
    }

    public void Dispose() => _provider.Dispose();
}

/// <summary>The service's field catalog, as a service registers it: the names its Widget records may carry.</summary>
internal sealed class TestFieldCatalog : ICentralAuditFieldCatalog
{
    public static string Numbered(int i) => "F" + i.ToString("D3", System.Globalization.CultureInfo.InvariantCulture);

    public IReadOnlyDictionary<string, IReadOnlySet<string>> ChangedFields { get; } = new Dictionary<string, IReadOnlySet<string>>(StringComparer.Ordinal)
    {
        ["Widget"] = new HashSet<string>(
            new[] { "Name", "Status", "Batch", "status", "lines[].Quantity" }.Concat(Enumerable.Range(1, 120).Select(Numbered)),
            StringComparer.Ordinal),
        ["Gadget"] = new HashSet<string>(["SecretNote"], StringComparer.Ordinal)
    };
}

/// <summary>The business data of the DL-3 cases: one widget document; every committed write bumps its version.</summary>
internal static class Widgets
{
    public const string Collection = "widgets";
    public const string Id = "widget-dl3";
    public static readonly Guid EntityId = Guid.Parse("50150150-0000-4000-8000-0000000000d3");

    public static async Task<IMongoDatabase> SeedAsync(CentralAuditTestMongo mongo)
    {
        var database = mongo.CreateDatabase();
        await MongoOutbox.CreateAsync(database);
        await database.CreateCollectionAsync(Collection);
        await database.GetCollection<BsonDocument>(Collection).InsertOneAsync(new BsonDocument { { "_id", Id }, { "version", 1 } });
        return database;
    }

    public static Task BumpAsync(IMongoDatabase database, IClientSessionHandle session, CancellationToken ct) =>
        database.GetCollection<BsonDocument>(Collection).UpdateOneAsync(
            session, new BsonDocument("_id", Id), new BsonDocument("$inc", new BsonDocument("version", 1)), cancellationToken: ct);

    public static Task ReadAsync(IMongoDatabase database, IClientSessionHandle session, CancellationToken ct) =>
        database.GetCollection<BsonDocument>(Collection).Find(session, new BsonDocument("_id", Id)).SingleAsync(ct);

    /// <summary>How many business writes committed (the version started at 1).</summary>
    public static async Task<int> CommittedWritesAsync(IMongoDatabase database) =>
        (await database.GetCollection<BsonDocument>(Collection).Find(new BsonDocument("_id", Id)).SingleAsync())["version"].AsInt32 - 1;

    public static async Task InTransactionAsync(IMongoDatabase database, Func<IClientSessionHandle, Task> work, CancellationToken ct)
    {
        using var session = await database.Client.StartSessionAsync(cancellationToken: ct);
        await session.WithTransactionAsync(async (s, _) =>
        {
            await work(s);
            return true;
        }, cancellationToken: ct);
    }
}

/// <summary>An unregulated write declaration on the catalogued entity type.</summary>
public sealed record FieldsWidgetDeclaration : ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => new("MasterData", "Update", "Widget", "widget-catalog");

    public Guid? CentralAuditEntityId(object? response) => response as Guid?;
}

/// <summary>A regulated (K2) write declaration on the catalogued entity type.</summary>
public sealed record RegulatedFieldsWidgetDeclaration : ICentralAuditRegulated
{
    public CentralAuditMetadata CentralAudit => new("MasterData", "Update", "Widget", "widget-catalog");

    public Guid? CentralAuditEntityId(object? response) => response as Guid?;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => CentralAuditFailureClass.Failed("widget-write-failed");
}

/// <summary>A regulated declaration whose ClassifyFailure itself throws.</summary>
public sealed record ClassifierThrowsDeclaration : ICentralAuditRegulated
{
    public CentralAuditMetadata CentralAudit => new("MasterData", "Update", "Widget", "widget-catalog");

    public Guid? CentralAuditEntityId(object? response) => null;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) =>
        throw new NotSupportedException("classifier failed (test)");
}
