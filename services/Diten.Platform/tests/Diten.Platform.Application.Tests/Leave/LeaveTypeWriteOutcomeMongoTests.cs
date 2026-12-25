using System.Net;
using Diten.Platform.Application.Features.Leave;
using Diten.Platform.Application.Tests.TimeEntry;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>
/// MOD-0280-FU02 — how a write can end when the store does not simply say yes, for each of the four write commands: a lost
/// race is 409, an unconfirmed commit is 503, and anything else keeps the platform's common answer. After each one the row
/// is read again to see what really happened.
/// </summary>
[Collection(LeaveMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class LeaveTypeWriteOutcomeMongoTests(LeaveMongoFixture fixture) : LeaveScenario(fixture)
{
    [Theory]
    [MemberData(nameof(WriteCommands))]
    public async Task A_conflict_through_every_attempt_is_409(string command)
    {
        var send = await PrepareAsync(command);
        ThrowAtTheStore(command, () => LeaveFaults.WriteConflict());

        AssertRefused(await send(), HttpStatusCode.Conflict, LeaveReasonCodes.ConcurrencyConflict);

        Assert.Equal(3, Host.Hook.CallsTo(StoreMethod(command))); // the executor's three attempts, all lost
        await AssertNothingHappenedAsync(command);
    }

    [Theory]
    [MemberData(nameof(WriteCommands))]
    public async Task A_conflict_that_ends_is_written_by_the_next_attempt(string command)
    {
        var send = await PrepareAsync(command);
        Host.Hook.After(StoreMethod(command), _ => true, () => throw LeaveFaults.WriteConflict());

        // The first attempt's write had already moved the version in hand; the second starts from the version read.
        Assert.True((await send()).Status is HttpStatusCode.OK or HttpStatusCode.Created);

        Assert.Equal(2, Host.Hook.CallsTo(StoreMethod(command)));
        Assert.True(await WasWrittenAsync(command));
        Assert.Single(Host.Audit.Requests, r => r.Metadata.ContainsKey(LeaveModule.EventKey));
    }

    [Theory]
    [MemberData(nameof(WriteCommands))]
    public async Task A_labelled_conflict_at_commit_is_409(string command)
    {
        var send = await PrepareAsync(command);
        Host.Probe.Before = () => throw LeaveFaults.Error(LeaveFaults.Transient);

        AssertRefused(await send(), HttpStatusCode.Conflict, LeaveReasonCodes.ConcurrencyConflict);

        await AssertNothingHappenedAsync(command);
    }

    [Theory]
    [MemberData(nameof(WriteCommands))]
    public async Task An_unlabelled_fault_at_commit_keeps_the_common_answer(string command)
    {
        var send = await PrepareAsync(command);
        Host.Probe.Before = () => throw LeaveFaults.Error();

        var answer = await send();

        Assert.Equal(HttpStatusCode.InternalServerError, answer.Status);
        Assert.Null(answer.ReasonCode);
        Assert.DoesNotContain("LEAVE_", answer.Body);
        await AssertNothingHappenedAsync(command);
    }

    [Theory]
    [MemberData(nameof(WriteCommands))]
    public async Task An_unknown_commit_result_is_503(string command)
    {
        var send = await PrepareAsync(command);
        Host.Probe.Before = () => throw LeaveFaults.Error(LeaveFaults.Transient, LeaveFaults.UnknownCommit);

        AssertRefused(await send(), HttpStatusCode.ServiceUnavailable, LeaveReasonCodes.WriteOutcomeUnknown);
        await AssertNothingHappenedAsync(command);
    }

    [Theory]
    [MemberData(nameof(WriteCommands))]
    public async Task A_body_error_that_is_no_write_conflict_is_503(string command)
    {
        var send = await PrepareAsync(command);
        ThrowAtTheStore(command, () => LeaveFaults.Error(LeaveFaults.Transient));

        AssertRefused(await send(), HttpStatusCode.ServiceUnavailable, LeaveReasonCodes.WriteOutcomeUnknown);
        await AssertNothingHappenedAsync(command);
    }

    [Theory]
    [InlineData("create", false)]
    [InlineData("create", true)]
    [InlineData("update", false)]
    [InlineData("update", true)]
    [InlineData("activate", false)]
    [InlineData("activate", true)]
    [InlineData("deactivate", false)]
    [InlineData("deactivate", true)]
    public async Task Unknown_commit_is_503_and_the_row_tells_the_truth(string command, bool committed)
    {
        var send = await PrepareAsync(command);
        Action lost = () => throw LeaveFaults.Error(LeaveFaults.UnknownCommit);
        if (committed)
        {
            Host.Probe.After = lost;
        }
        else
        {
            Host.Probe.Before = lost;
        }

        AssertRefused(await send(), HttpStatusCode.ServiceUnavailable, LeaveReasonCodes.WriteOutcomeUnknown);

        // The answer is the same either way; only reading again tells which it was.
        Assert.Equal(committed, await WasWrittenAsync(command));
    }

    private static string StoreMethod(string command) => command == "create" ? "TryCreateAsync" : "UpdateAsync";

    private void ThrowAtTheStore(string command, Func<MongoException> error)
        => Host.Hook.Before(StoreMethod(command), _ => true, () => throw error(), once: false);

    private async Task AssertNothingHappenedAsync(string command)
    {
        Assert.False(await WasWrittenAsync(command));
        Assert.DoesNotContain(Host.Audit.Requests, r => r.Metadata.ContainsKey(LeaveModule.EventKey));
    }
}
