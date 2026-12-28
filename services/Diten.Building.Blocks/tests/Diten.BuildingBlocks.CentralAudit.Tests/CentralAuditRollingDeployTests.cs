using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Core.Events;
using Xunit;
using Xunit.Abstractions;

namespace Diten.BuildingBlocks.CentralAudit.Tests;

/// <summary>
/// MOD-0021-FU03 DL-2 (§8 "Yuvarlanan dağıtım", "Birikim ve sağlık") — a V2 row (a refusal, an event name) is written and
/// moved only with the V2 statuses (PendingV2 / AwaitingCommandV2), never a V1 one; this version reads and counts both. The
/// earlier version's filters are NOT copied into a test (G-c B3): what is measured is the status the rows carry. AC-9,
/// AC-26, AC-27 and the DoR index measurement (explain of the real query).
/// </summary>
[Collection(CentralAuditMongoCollection.Name)]
public sealed class CentralAuditRollingDeployTests(CentralAuditTestMongo mongo, ITestOutputHelper output)
{
    /// <summary>AC-9 — a refusal row (a classified failure, and the not-enlisted refusal) is written as PendingV2.</summary>
    [Fact]
    public async Task Refusal_row_is_written_with_PendingV2_status()
    {
        using var harness = new Harness(configure: services =>
            services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(failureReasons: ["widget-not-found"])));
        Assert.False((await harness.SendAsync(new RefusedWidgetCommand(Refusal.NotFound))).IsSuccessful);
        var refusal = Assert.Single(harness.Store.Rows);
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, refusal.Status);
        Assert.Equal(CentralAuditFailureClass.FailedOutcome, refusal.Outcome);

        using var core = new CoreHost();
        await Assert.ThrowsAsync<CentralAuditNotEnlistedException>(() => core.RunAsync(
            new RegulatedCaseDeclaration(), nameof(RegulatedCaseDeclaration),
            _ => Task.FromResult(RegulatedCaseDeclaration.CaseId), id => CentralAuditEnding.Succeeded(id)));
        var notEnlisted = Assert.Single(core.Store.Rows);
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, notEnlisted.Status);
        Assert.Equal(CentralAuditNotEnlistedException.Code, notEnlisted.FailureReason);
    }

    /// <summary>AC-26 (real Mongo) — an enlisted V2 row is AwaitingCommandV2 in the transaction, PendingV2 after the command.</summary>
    [Fact]
    public async Task Enlisted_v2_row_is_confirmed_to_PendingV2_never_Pending()
    {
        var database = mongo.CreateDatabase();
        var store = await MongoOutbox.CreateAsync(database);
        await database.CreateCollectionAsync("widgets");
        var widgets = database.GetCollection<BsonDocument>("widgets");
        using var host = new CoreHost(services =>
        {
            services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(eventNames: [NamedRegulatedCaseDeclaration.Name]));
            services.Replace(ServiceDescriptor.Scoped<ICentralAuditOutboxStore>(_ => new MongoCentralAuditOutboxStore(database)));
        });

        CentralAuditOutboxStatus? beforeCompletion = null;
        await host.RunAsync(
            new NamedRegulatedCaseDeclaration(), nameof(NamedRegulatedCaseDeclaration),
            async ct =>
            {
                using (var session = await mongo.Client.StartSessionAsync(cancellationToken: ct))
                {
                    await session.WithTransactionAsync(async (s, t) =>
                    {
                        await widgets.InsertOneAsync(s, new BsonDocument { { "_id", "widget-v2" }, { "version", 1 } }, cancellationToken: t);
                        await CentralAuditTransaction.EnlistAsync(s, RegulatedCaseDeclaration.CaseId, t);
                        return true;
                    }, cancellationToken: ct);
                }

                beforeCompletion = Assert.Single(await MongoOutbox.RowsAsync(database)).Status;
                return RegulatedCaseDeclaration.CaseId;
            },
            id => CentralAuditEnding.Succeeded(id));

        Assert.Equal(CentralAuditOutboxStatus.AwaitingCommandV2, beforeCompletion);
        var row = Assert.Single(await MongoOutbox.RowsAsync(database));
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, row.Status);
        Assert.Equal(NamedRegulatedCaseDeclaration.Name, row.EventName);
        Assert.True(row.WrittenInCommandTransaction);
        Assert.True(row.ConfirmedByCommand);

        // The store's own transitions, one row each: V2 stays V2 (confirm, abandon), V1 as today.
        var now = DateTime.UtcNow;
        var v2 = MongoOutbox.Row(CentralAuditOutboxStatus.AwaitingCommandV2, now, NamedRegulatedCaseDeclaration.Name);
        var v2Failed = MongoOutbox.Row(CentralAuditOutboxStatus.AwaitingCommandV2, now, NamedRegulatedCaseDeclaration.Name);
        var v1 = MongoOutbox.Row(CentralAuditOutboxStatus.AwaitingCommand, now);
        foreach (var r in new[] { v2, v2Failed, v1 })
        {
            await store.InsertAsync(r, CancellationToken.None);
        }

        await store.ConfirmAsync(v2.Id, CancellationToken.None);
        await store.AbandonAsync(v2Failed.Id, CancellationToken.None);
        await store.ConfirmAsync(v1.Id, CancellationToken.None);
        var rows = (await MongoOutbox.RowsAsync(database)).ToDictionary(r => r.Id);
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, rows[v2.Id].Status);
        Assert.Equal(CentralAuditOutboxStatus.Abandoned, rows[v2Failed.Id].Status);
        Assert.Equal(CentralAuditOutboxStatus.Pending, rows[v1.Id].Status);
        Assert.DoesNotContain(rows.Values, r => r.EventName is not null && r.Status is CentralAuditOutboxStatus.Pending or CentralAuditOutboxStatus.AwaitingCommand);
    }

    /// <summary>AC-26 (real Mongo) — an orphaned V2 row is released to PendingV2 + ConfirmedByCommand = false; V1 as today.</summary>
    [Fact]
    public async Task Orphaned_v2_row_is_released_to_PendingV2_unconfirmed()
    {
        var database = mongo.CreateDatabase();
        var store = await MongoOutbox.CreateAsync(database);
        var old = DateTime.UtcNow.AddHours(-1);
        var v2 = MongoOutbox.Row(CentralAuditOutboxStatus.AwaitingCommandV2, old, NamedRegulatedCaseDeclaration.Name);
        var v1 = MongoOutbox.Row(CentralAuditOutboxStatus.AwaitingCommand, old);
        var young = MongoOutbox.Row(CentralAuditOutboxStatus.AwaitingCommandV2, DateTime.UtcNow, NamedRegulatedCaseDeclaration.Name);
        foreach (var r in new[] { v2, v1, young })
        {
            await store.InsertAsync(r, CancellationToken.None);
        }

        var released = await store.ReleaseOrphansAsync(DateTime.UtcNow.AddMinutes(-10), CancellationToken.None);

        Assert.Equal(2, released);
        var rows = (await MongoOutbox.RowsAsync(database)).ToDictionary(r => r.Id);
        Assert.Equal(CentralAuditOutboxStatus.PendingV2, rows[v2.Id].Status);
        Assert.False(rows[v2.Id].ConfirmedByCommand);
        Assert.Equal(CentralAuditOutboxStatus.Pending, rows[v1.Id].Status);
        Assert.False(rows[v1.Id].ConfirmedByCommand);
        Assert.Equal(CentralAuditOutboxStatus.AwaitingCommandV2, rows[young.Id].Status);

        // Both are due for THIS version's dispatcher.
        var due = await store.GetDueAsync(DateTime.UtcNow, 10, CancellationToken.None);
        Assert.Equal(new[] { v1.Id, v2.Id }.Order(), due.Select(r => r.Id).Order());
    }

    /// <summary>AC-27 (real Mongo) — the backlog counts Pending + PendingV2 and takes the oldest of both; a waiting V2 row alone degrades health.</summary>
    [Fact]
    public async Task Backlog_counts_PendingV2_and_takes_the_oldest_of_both()
    {
        var database = mongo.CreateDatabase();
        var store = await MongoOutbox.CreateAsync(database);
        var now = DateTime.UtcNow;
        var olderV2 = MongoOutbox.Row(CentralAuditOutboxStatus.PendingV2, now.AddMinutes(-30), NamedRegulatedCaseDeclaration.Name);
        var newerV1 = MongoOutbox.Row(CentralAuditOutboxStatus.Pending, now.AddMinutes(-1));
        await store.InsertAsync(olderV2, CancellationToken.None);
        await store.InsertAsync(newerV1, CancellationToken.None);

        var backlog = await store.GetBacklogAsync(CancellationToken.None);
        Assert.Equal(2, backlog.Pending);
        Assert.Equal(olderV2.CreatedAtUtc, backlog.OldestPendingCreatedAtUtc!.Value, TimeSpan.FromMilliseconds(1));

        // Health, with today's threshold and the check unchanged: only a waiting V2 row, older than StaleAfter.
        var onlyV2 = mongo.CreateDatabase();
        var onlyV2Store = await MongoOutbox.CreateAsync(onlyV2);
        await onlyV2Store.InsertAsync(MongoOutbox.Row(CentralAuditOutboxStatus.PendingV2, now.AddMinutes(-30), NamedRegulatedCaseDeclaration.Name), CancellationToken.None);
        var services = new ServiceCollection();
        services.AddSingleton(TimeProvider.System);
        services.AddOptions<CentralAuditOptions>().Configure(o =>
        {
            o.PlatformBaseUrl = "http://platform.test";
            o.InternalApiKey = Harness.Key;
        });
        services.AddScoped<ICentralAuditOutboxStore>(_ => new MongoCentralAuditOutboxStore(onlyV2));
        using var provider = services.BuildServiceProvider();
        var health = await ActivatorUtilities.CreateInstance<CentralAuditHealthCheck>(provider).CheckHealthAsync(new HealthCheckContext());

        Assert.Equal(HealthStatus.Degraded, health.Status);
        Assert.Equal(1L, health.Data["pending"]);
        Assert.Contains("oldest waiting event", health.Description, StringComparison.Ordinal);
    }

    /// <summary>
    /// DoR (pack :133, §18) — the dispatcher's due query (Status ∈ {Pending, PendingV2}, NextAttemptAtUtc ≤ now, sorted) is
    /// the command the REAL store sends — captured from the driver, not copied — and its winning plan scans
    /// ix_central_audit_outbox_status_next_attempt; no COLLSCAN.
    /// </summary>
    [Fact]
    public async Task Due_query_uses_the_status_next_attempt_index()
    {
        var finds = new ConcurrentQueue<BsonDocument>();
        var client = mongo.CreateClient(settings => settings.ClusterConfigurator = cluster => cluster.Subscribe<CommandStartedEvent>(e =>
        {
            if (e.CommandName == "find" && e.Command.TryGetValue("find", out var collection) && collection == CentralAuditOutboxRecord.CollectionName)
            {
                finds.Enqueue(e.Command.DeepClone().AsBsonDocument);
            }
        }));
        var database = client.GetDatabase(mongo.CreateDatabase().DatabaseNamespace.DatabaseName);
        var store = await MongoOutbox.CreateAsync(database);
        var now = DateTime.UtcNow;
        for (var i = 0; i < 40; i++)
        {
            var status = (i % 4) switch
            {
                0 => CentralAuditOutboxStatus.Pending,
                1 => CentralAuditOutboxStatus.PendingV2,
                2 => CentralAuditOutboxStatus.Delivered,
                _ => CentralAuditOutboxStatus.Abandoned
            };
            await store.InsertAsync(MongoOutbox.Row(status, now.AddMinutes(-i)), CancellationToken.None);
        }

        finds.Clear();
        var due = await store.GetDueAsync(now, 50, CancellationToken.None);

        var find = Assert.Single(finds);
        var explained = new BsonDocument { { "find", CentralAuditOutboxRecord.CollectionName } };
        foreach (var key in new[] { "filter", "sort", "limit" })
        {
            if (find.TryGetValue(key, out var value))
            {
                explained[key] = value;
            }
        }

        var explain = await database.RunCommandAsync<BsonDocument>(new BsonDocument
        {
            { "explain", explained },
            { "verbosity", "executionStats" }
        });
        var winning = explain["queryPlanner"]["winningPlan"].AsBsonDocument;
        var stages = new List<string>();
        var indexes = new List<string>();
        Walk(winning, stages, indexes);
        output.WriteLine($"filter={find.GetValue("filter", new BsonDocument()).ToJson()} sort={find.GetValue("sort", new BsonDocument()).ToJson()}");
        output.WriteLine($"winningPlan stages={string.Join(">", stages)} indexes={string.Join(",", indexes.Distinct())} " +
                         $"totalKeysExamined={explain["executionStats"]["totalKeysExamined"]} totalDocsExamined={explain["executionStats"]["totalDocsExamined"]} nReturned={explain["executionStats"]["nReturned"]}");

        Assert.Contains("IXSCAN", stages);
        Assert.Contains("ix_central_audit_outbox_status_next_attempt", indexes);
        Assert.DoesNotContain("COLLSCAN", stages);
        Assert.Equal(20, due.Count);
    }

    private static void Walk(BsonDocument stage, List<string> stages, List<string> indexes)
    {
        if (stage.TryGetValue("stage", out var name))
        {
            stages.Add(name.AsString);
        }

        if (stage.TryGetValue("indexName", out var index))
        {
            indexes.Add(index.AsString);
        }

        foreach (var key in new[] { "inputStage", "queryPlan" })
        {
            if (stage.TryGetValue(key, out var child) && child.IsBsonDocument)
            {
                Walk(child.AsBsonDocument, stages, indexes);
            }
        }

        if (stage.TryGetValue("inputStages", out var children) && children.IsBsonArray)
        {
            foreach (var child in children.AsBsonArray.Where(c => c.IsBsonDocument))
            {
                Walk(child.AsBsonDocument, stages, indexes);
            }
        }
    }
}

/// <summary>A regulated declaration with a catalogued event name: its enlisted row is a V2 row.</summary>
public sealed record NamedRegulatedCaseDeclaration : ICentralAuditRegulated, ICentralAuditEventName
{
    public const string Name = "case-intake.case.created";

    public string CentralAuditEventName => Name;

    public CentralAuditMetadata CentralAudit => new("MasterData", "Create", "CaseIntake", "case-intake");

    public Guid? CentralAuditEntityId(object? response) => response as Guid?;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => CentralAuditFailureClass.Failed("case-intake-failed");
}
