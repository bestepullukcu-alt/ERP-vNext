using System.Net;
using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.CentralAudit;

/// <summary>AC-77 and the audit rows of the three draft commands: which request leaves a row, and what the row says.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftAuditTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private const string Database = "hcm_draft_audit";

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, Database);
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();

    [Fact]
    public async Task Each_change_leaves_one_row_and_a_repeated_request_none()
    {
        var caller = Caller(_user);
        var (id, etag) = await caller.OpenAsync();
        await caller.SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "open" });
        for (var i = 0; i < 2; i++)
        {
            Assert.Equal(HttpStatusCode.OK, (await caller.PatchAsync(id, etag, new { idempotencyKey = "p", legalFirstName = "Yapay" })).Status);
        }

        var rows = await Db.AuditRowsAsync(_tenant);
        Assert.Equal(["hcm.employee-draft.created", "hcm.employee-draft.updated"], rows.Select(row => row["EventName"].AsString));
        Assert.Equal(["Create", "Update"], rows.Select(row => row["Operation"].AsString));
        Assert.All(rows, row =>
        {
            Assert.True(row.IsSuccess());
            Assert.Equal(nameof(CentralAuditOutboxStatus.PendingV2), row["Status"].AsString);
            Assert.True(row["WrittenInCommandTransaction"].AsBoolean);
            Assert.Equal("Diten.HcmService", row["SourceService"].AsString);
            Assert.Equal("HCM-EMPLOYEE-MASTER", row["SourceModule"].AsString);
            Assert.Equal("MasterData", row["Category"].AsString);
            Assert.Equal("EmployeeDraftSession", row["EntityType"].AsString);
            Assert.Equal(id.ToString("D"), row["EntityId"].AsString);
            Assert.Equal(_user.ToString("D"), row["ActorId"].AsString);
            Assert.Equal("TenantUser", row["ActorType"].AsString);
        });
    }

    [Fact]
    public async Task A_valid_submission_leaves_one_failed_row_with_its_own_reason()
    {
        var caller = Caller(_user);
        var (id, etag) = await caller.OpenAsync();

        var answer = await caller.SendAsync(HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/submit", new { idempotencyKey = "s" }, etag);

        Assert.Equal(HttpStatusCode.Conflict, answer.Status);
        var row = Assert.Single(await Db.AuditRowsAsync(_tenant), row => !row.IsSuccess());
        row.AssertRefusal("hcm.employee-draft.submission-requested", "Failed", "HCM_SUBMIT_NOT_ENABLED");
        Assert.Equal("LifecycleTransition", row["Operation"].AsString);
    }

    [Fact]
    public async Task An_edit_by_another_user_is_404_and_leaves_a_denied_row()
    {
        var (id, etag) = await Caller(_user).OpenAsync();
        var other = Guid.NewGuid();

        var answer = await Caller(other).PatchAsync(id, etag, new { idempotencyKey = "p", legalFirstName = "Yapay" });

        Assert.Equal(HttpStatusCode.NotFound, answer.Status);
        var row = Assert.Single(await Db.AuditRowsAsync(_tenant), row => !row.IsSuccess());
        row.AssertRefusal("hcm.employee-draft.updated", "Denied", "HCM_ACCESS_REFUSED");
        Assert.Equal(other.ToString("D"), row["ActorId"].AsString);
    }

    [Fact]
    public async Task A_stale_edit_leaves_a_failed_row()
    {
        var caller = Caller(_user);
        var (id, _) = await caller.OpenAsync();

        Assert.Equal(HttpStatusCode.Conflict, (await caller.PatchAsync(id, "\"9\"", new { idempotencyKey = "p", legalFirstName = "Yapay" })).Status);

        Assert.Single(await Db.AuditRowsAsync(_tenant), row => !row.IsSuccess())
            .AssertRefusal("hcm.employee-draft.updated", "Failed", "HCM_CONFLICT");
    }

    [Fact]
    public async Task Reading_leaves_no_row()
    {
        var caller = Caller(_user);
        var (id, _) = await caller.OpenAsync();
        await caller.GetAsync(HcmDrafts.PathOf(id));
        await Caller(Guid.NewGuid()).GetAsync(HcmDrafts.PathOf(id));

        Assert.Single(await Db.AuditRowsAsync(_tenant));
    }

    [Fact]
    public async Task While_delivery_is_not_configured_the_health_endpoint_says_so()
    {
        var answer = await Caller(_user).GetAsync("/health/central-audit");

        Assert.Equal(HttpStatusCode.OK, answer.Status);
        Assert.Equal("Degraded", answer.Body);
    }

    [Fact]
    public void A_job_that_tries_again_by_itself_leaves_no_row_for_a_failure_that_passes()
    {
        Exception[] passing = [new HcmWriteConflictException(), new HcmStoreUnavailableException("TimeoutException"), new HcmCommitResultUnknownException("TimeoutException"), new OperationCanceledException()];

        Assert.All(passing, error => Assert.False(HcmAudit.Classify(null, error, isSystemCommand: true).IsRecorded));
        Assert.All(new[] { 409, 503 }, code => Assert.False(HcmAudit.Classify(Response<object>.Fail("x", code), null, isSystemCommand: true).IsRecorded));
        Assert.Equal("HCM_CONFLICT", HcmAudit.Classify(null, passing[0]).ReasonCode);
        Assert.Equal("HCM_DEPENDENCY_UNAVAILABLE", HcmAudit.Classify(Response<object>.Fail("x", 503), null).ReasonCode);
        Assert.Equal("HCM_UNEXPECTED", HcmAudit.Classify(null, new InvalidOperationException(), isSystemCommand: true).ReasonCode);
        Assert.False(HcmAudit.Classify(Response<object>.Fail("x"), null).IsRecorded);
    }

    /// <summary>Every command declares names the shared library and this service's own lists know; it refuses others at run time.</summary>
    [Fact]
    public void Every_command_of_the_service_is_regulated_and_named()
    {
        var commands = typeof(CreateEmployeeDraftCommand).Assembly.GetTypes()
            .Where(type => type.IsClass && type.Name.EndsWith("Command", StringComparison.Ordinal)).ToArray();

        Assert.NotEmpty(commands);
        Assert.All(commands, type =>
        {
            Assert.True(typeof(ICentralAuditRegulated).IsAssignableFrom(type), type.Name);
            Assert.True(typeof(ICentralAuditEventName).IsAssignableFrom(type), type.Name);
        });
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);

    private HcmCaller Caller(Guid user) => _service.Caller(_tenant, user, HcmDrafts.DraftPermission, HcmDrafts.WidePermission, HcmDrafts.SubmitPermission);
}
