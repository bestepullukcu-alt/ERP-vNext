using System.Collections.Concurrent;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.BuildingBlocks.CentralAudit.Tests;

/// <summary>
/// MOD-0021-FU03 DL-2 (F-8, AC-39) — a regulated command never succeeds without its event committed in its own Mongo
/// transaction. Seven cases, each through the MediatR host AND the MediatR-less runner, on the test-owned replica set.
/// </summary>
[Collection(CentralAuditMongoCollection.Name)]
public sealed class CentralAuditEnlistmentTests(CentralAuditTestMongo mongo)
{
    public static TheoryData<EnlistCase, bool> Cases()
    {
        var data = new TheoryData<EnlistCase, bool>();
        foreach (var @case in Enum.GetValues<EnlistCase>())
        {
            data.Add(@case, true);
            data.Add(@case, false);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Regulated_command_never_succeeds_without_enlisting(EnlistCase @case, bool viaMediatr)
    {
        var database = mongo.CreateDatabase();
        await MongoOutbox.CreateAsync(database);
        await database.CreateCollectionAsync(EnlistmentWork.Widgets);
        var widgets = database.GetCollection<BsonDocument>(EnlistmentWork.Widgets);
        await widgets.InsertOneAsync(new BsonDocument { { "_id", EnlistmentWork.WidgetId }, { "version", 1 } });
        var run = Guid.NewGuid();

        void Configure(IServiceCollection services)
        {
            services.AddSingleton(database);
            services.Replace(ServiceDescriptor.Scoped<ICentralAuditOutboxStore>(_ => @case == EnlistCase.OutboxWriteFailsInTheTransaction
                ? FailingEnlistStoreProxy.Wrap(new MongoCentralAuditOutboxStore(database))
                : new MongoCentralAuditOutboxStore(database)));
            if (@case == EnlistCase.LibraryCodeIsExemptFromTheCatalog)
            {
                // A catalog that does NOT list the library's code.
                services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(failureReasons: ["widget-write-failed"]));
            }
        }

        Task<Result<WidgetView>> Act()
        {
            if (viaMediatr)
            {
                var harness = new Harness(configure: Configure);
                return Disposing(harness, @case == EnlistCase.RegulatedAndOutsideTransaction
                    ? harness.SendAsync(new RegulatedOutsideWidgetCommand(run))
                    : harness.SendAsync(new RegulatedWidgetCommand(@case, run)));
            }

            var host = new CoreHost(Configure);
            ICentralAuditDeclaration declaration = @case == EnlistCase.RegulatedAndOutsideTransaction
                ? new RegulatedOutsideWidgetCommand(run)
                : new RegulatedWidgetCommand(@case, run);
            return Disposing(host, host.RunAsync(
                declaration,
                declaration.GetType().Name,
                ct => EnlistmentWork.RunAsync(@case, run, database, ct),
                r => r.IsSuccessful ? CentralAuditEnding.Succeeded(r.Data?.WidgetId) : CentralAuditEnding.NotSucceeded));
        }

        var rows = new Func<Task<List<CentralAuditOutboxRecord>>>(() => MongoOutbox.RowsAsync(database));
        switch (@case)
        {
            case EnlistCase.SucceedsWithoutATransaction:
            case EnlistCase.LibraryCodeIsExemptFromTheCatalog:
            {
                var thrown = await Assert.ThrowsAsync<CentralAuditNotEnlistedException>(Act);
                Assert.Equal(CentralAuditNotEnlistedException.Code, thrown.ReasonCode);
                Assert.DoesNotContain(Harness.Tenant.ToString(), thrown.Message, StringComparison.OrdinalIgnoreCase);
                var row = Assert.Single(await rows());
                Assert.Equal(CentralAuditFailureClass.FailedOutcome, row.Outcome);
                Assert.Equal(CentralAuditNotEnlistedException.Code, row.FailureReason);
                Assert.Equal(CentralAuditOutboxStatus.PendingV2, row.Status);
                Assert.False(row.WrittenInCommandTransaction);
                break;
            }

            case EnlistCase.RegulatedAndOutsideTransaction:
            {
                var thrown = await Assert.ThrowsAsync<InvalidOperationException>(Act);
                Assert.StartsWith(CentralAuditCommandRunner.DeclarationInvalid, thrown.Message, StringComparison.Ordinal);
                Assert.Equal(0, EnlistmentWork.BodyRuns(run));
                Assert.Empty(await rows());
                break;
            }

            case EnlistCase.DeclaresNoChangeAndEnlists:
            {
                // DL-3, CT decision 1 (ct-karar-01): the success is not returned AND a Failed row is written outside the
                // transaction (new event id, PendingV2, the library's code, no names); the enlisted row stays Abandoned.
                var thrown = await Assert.ThrowsAsync<InvalidOperationException>(Act);
                Assert.StartsWith(CentralAuditCommandRunner.DeclarationInvalid, thrown.Message, StringComparison.Ordinal);
                var all = await rows();
                Assert.Equal(2, all.Count);
                var enlisted = Assert.Single(all, r => r.WrittenInCommandTransaction);
                Assert.Equal(CentralAuditOutboxStatus.Abandoned, enlisted.Status);
                var failed = Assert.Single(all, r => !r.WrittenInCommandTransaction);
                Assert.NotEqual(enlisted.Id, failed.Id);
                Assert.Equal(CentralAuditOutboxStatus.PendingV2, failed.Status);
                Assert.Equal(CentralAuditFailureClass.FailedOutcome, failed.Outcome);
                Assert.Equal(CentralAuditNotEnlistedException.Code, failed.FailureReason);
                Assert.Null(failed.ChangedFields);
                // The business write committed with the enlisted transaction: version 1 → 2 (written to the report).
                var widget = await widgets.Find(new BsonDocument("_id", EnlistmentWork.WidgetId)).SingleAsync();
                Assert.Equal(2, widget["version"].AsInt32);
                break;
            }

            case EnlistCase.DeclaresNoChangeInATransaction:
            {
                var result = await Act();
                Assert.True(result.IsSuccessful);
                Assert.Empty(await rows());
                break;
            }

            case EnlistCase.OutboxWriteFailsInTheTransaction:
            {
                var thrown = await Assert.ThrowsAsync<InvalidOperationException>(Act);
                Assert.Equal("outbox down inside the transaction (test)", thrown.Message);
                var widget = await widgets.Find(new BsonDocument("_id", EnlistmentWork.WidgetId)).SingleAsync();
                Assert.Equal(1, widget["version"].AsInt32);
                Assert.DoesNotContain(await rows(), r => r.Outcome is null);
                break;
            }

            case EnlistCase.DeclaresNoChangeWithoutATransaction:
            {
                var thrown = await Assert.ThrowsAsync<CentralAuditNotEnlistedException>(Act);
                Assert.Equal(CentralAuditNotEnlistedException.Code, thrown.ReasonCode);
                Assert.Empty(await rows());
                break;
            }

            default:
                throw new ArgumentOutOfRangeException(nameof(@case), @case, null);
        }
    }

    private static async Task<T> Disposing<T>(IDisposable host, Task<T> work)
    {
        using (host)
        {
            return await work;
        }
    }
}

public enum EnlistCase
{
    /// <summary>(1) the body writes outside any transaction and succeeds.</summary>
    SucceedsWithoutATransaction,

    /// <summary>(2) regulated + ICentralAuditOutsideTransaction.</summary>
    RegulatedAndOutsideTransaction,

    /// <summary>(3) DeclareNoChange and EnlistAsync in the same command.</summary>
    DeclaresNoChangeAndEnlists,

    /// <summary>(4) DeclareNoChange alone, in an open transaction.</summary>
    DeclaresNoChangeInATransaction,

    /// <summary>(5) the outbox row cannot be written inside the transaction.</summary>
    OutboxWriteFailsInTheTransaction,

    /// <summary>(6) DeclareNoChange with a session that has no open transaction.</summary>
    DeclaresNoChangeWithoutATransaction,

    /// <summary>(7) as (1), with a service catalog that does not list the library's code.</summary>
    LibraryCodeIsExemptFromTheCatalog
}

/// <summary>The body of the seven cases — the same code for the MediatR handler and the MediatR-less runner.</summary>
internal static class EnlistmentWork
{
    public const string Widgets = "widgets";
    public const string WidgetId = "widget-ac39";
    public static readonly Guid EntityId = Guid.Parse("50150150-0000-4000-8000-0000000000e5");
    private static readonly ConcurrentDictionary<Guid, int> Runs = new();

    public static int BodyRuns(Guid run) => Runs.TryGetValue(run, out var n) ? n : 0;

    public static async Task<Result<WidgetView>> RunAsync(EnlistCase @case, Guid run, IMongoDatabase database, CancellationToken ct)
    {
        Runs.AddOrUpdate(run, 1, (_, n) => n + 1);
        var widgets = database.GetCollection<BsonDocument>(Widgets);
        var byId = new BsonDocument("_id", WidgetId);
        var bump = new BsonDocument("$inc", new BsonDocument("version", 1));
        switch (@case)
        {
            case EnlistCase.SucceedsWithoutATransaction:
            case EnlistCase.LibraryCodeIsExemptFromTheCatalog:
            case EnlistCase.RegulatedAndOutsideTransaction:
                await widgets.UpdateOneAsync(byId, bump, cancellationToken: ct);
                break;

            case EnlistCase.DeclaresNoChangeAndEnlists:
                await InTransactionAsync(database, async s =>
                {
                    await widgets.UpdateOneAsync(s, byId, bump, cancellationToken: ct);
                    await CentralAuditTransaction.EnlistAsync(s, EntityId, ct);
                    CentralAuditTransaction.DeclareNoChange(s);
                }, ct);
                break;

            case EnlistCase.DeclaresNoChangeInATransaction:
                await InTransactionAsync(database, async s =>
                {
                    await widgets.Find(s, byId).SingleAsync(ct);
                    CentralAuditTransaction.DeclareNoChange(s);
                }, ct);
                break;

            case EnlistCase.OutboxWriteFailsInTheTransaction:
                await InTransactionAsync(database, async s =>
                {
                    await widgets.UpdateOneAsync(s, byId, bump, cancellationToken: ct);
                    await CentralAuditTransaction.EnlistAsync(s, EntityId, ct);
                }, ct);
                break;

            case EnlistCase.DeclaresNoChangeWithoutATransaction:
            {
                using var session = await database.Client.StartSessionAsync(cancellationToken: ct);
                await widgets.Find(session, byId).SingleAsync(ct);
                CentralAuditTransaction.DeclareNoChange(session);
                break;
            }
        }

        return Result<WidgetView>.Ok(new WidgetView(EntityId));
    }

    private static async Task InTransactionAsync(IMongoDatabase database, Func<IClientSessionHandle, Task> work, CancellationToken ct)
    {
        using var session = await database.Client.StartSessionAsync(cancellationToken: ct);
        await session.WithTransactionAsync(async (s, _) =>
        {
            await work(s);
            return true;
        }, cancellationToken: ct);
    }
}

/// <summary>The regulated MediatR command of the seven cases; its handler runs <see cref="EnlistmentWork"/>.</summary>
public sealed record RegulatedWidgetCommand(EnlistCase Case, Guid Run) : IRequest<Result<WidgetView>>, ICentralAuditRegulated
{
    public CentralAuditMetadata CentralAudit => new("MasterData", "Update", "Widget", "widget-catalog");

    public Guid? CentralAuditEntityId(object? response) => (response as Result<WidgetView>)?.Data?.WidgetId;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => CentralAuditFailureClass.Failed("widget-write-failed");
}

internal sealed class RegulatedWidgetHandler(IMongoDatabase database) : IRequestHandler<RegulatedWidgetCommand, Result<WidgetView>>
{
    public Task<Result<WidgetView>> Handle(RegulatedWidgetCommand request, CancellationToken ct) =>
        EnlistmentWork.RunAsync(request.Case, request.Run, database, ct);
}

/// <summary>Regulated AND outside the transaction: a contradiction, refused before the body.</summary>
public sealed record RegulatedOutsideWidgetCommand(Guid Run) : IRequest<Result<WidgetView>>, ICentralAuditRegulated, ICentralAuditOutsideTransaction
{
    public CentralAuditMetadata CentralAudit => new("MasterData", "Update", "Widget", "widget-catalog");

    public Guid? CentralAuditEntityId(object? response) => null;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => CentralAuditFailureClass.Failed("widget-write-failed");
}

internal sealed class RegulatedOutsideWidgetHandler(IMongoDatabase database) : IRequestHandler<RegulatedOutsideWidgetCommand, Result<WidgetView>>
{
    public Task<Result<WidgetView>> Handle(RegulatedOutsideWidgetCommand request, CancellationToken ct) =>
        EnlistmentWork.RunAsync(EnlistCase.RegulatedAndOutsideTransaction, request.Run, database, ct);
}
