using System.Net;
using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.CentralAudit;

/// <summary>AC-2 — what the audit record says about a commit is what the database did, also when the answer of the commit is lost.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class CommitResultTests : IAsyncLifetime
{
    private const string Database = "hcm_commit_result";
    private const string Commit = "commitTransaction";

    private readonly HcmReplicaSetFixture _mongo = new() { AcceptsFaults = true };
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();
    private HcmApiFactory _service = null!;

    public static TheoryData<string, int> LostAnswers => new() { { "answer", 1 }, { "answer", 2 }, { "connection", 2 } };

    [Theory]
    [MemberData(nameof(LostAnswers))]
    public async Task A_commit_whose_answer_is_lost_is_sent_again_and_stored_once(string lost, int times)
    {
        var caller = await WarmCallerAsync();
        await _mongo.Client.FailNextAsync(Commit, times, lost == "answer" ? HcmMongoFaults.AnswerIsLost : HcmMongoFaults.ConnectionBreaks);

        var answer = await caller.SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "k" });

        Assert.True(answer.Status == HttpStatusCode.Created, answer.Body);
        await AssertStoredWithOneSuccessAsync();
    }

    [Fact]
    public async Task A_caller_who_leaves_during_the_commit_does_not_make_the_record_a_failure()
    {
        var caller = await WarmCallerAsync();
        var before = await _mongo.Client.FailNextAsync(Commit, 1, HcmMongoFaults.Waits(700));
        using var leaving = new CancellationTokenSource();

        var request = caller.SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "k" }, cancellationToken: leaving.Token);
        await _mongo.Client.WaitUntilHitAsync(before + 1);
        await leaving.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => request);

        await AssertStoredWithOneSuccessAsync();
    }

    public async Task InitializeAsync()
    {
        await _mongo.InitializeAsync();
        _service = new HcmApiFactory(_mongo.ConnectionString, Database);
    }

    public async Task DisposeAsync()
    {
        await _service.DisposeAsync();
        await _mongo.DisposeAsync();
    }

    private IMongoDatabase Db => _mongo.Client.GetDatabase(Database);

    /// <summary>The first request of a service also starts it; the fault is only for the one after.</summary>
    private async Task<HcmCaller> WarmCallerAsync()
    {
        await _service.Caller(Guid.NewGuid(), null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission).OpenAsync();
        return _service.Caller(_tenant, _user, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
    }

    private async Task AssertStoredWithOneSuccessAsync()
    {
        // A caller who left gets no answer to wait for, so the end of the command is read from its record.
        List<BsonDocument> rows = [];
        for (var i = 0; i < 100 && !rows.Any(row => row["Status"] == nameof(CentralAuditOutboxStatus.PendingV2)); i++)
        {
            await Task.Delay(50);
            rows = await Db.AuditRowsAsync(_tenant);
        }

        var row = Assert.Single(rows);
        Assert.True(row.IsSuccess(), row.ToJson());
        Assert.Equal(nameof(CentralAuditOutboxStatus.PendingV2), row["Status"].AsString);
        Assert.Equal(1, await Db.CountAsync(HcmCollections.DraftSessions, _tenant));
        Assert.Equal(1, await Db.CountAsync(HcmCollections.ChangeHistory, _tenant));
    }
}
