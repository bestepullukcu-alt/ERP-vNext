using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;
using Diten.HcmService.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>Ek-1 — how an edit works: what is sent changes, what is not stays, and a repeated or a competing edit is told apart.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftPatchTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private const string Database = "hcm_draft_patch";

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, Database);
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();

    [Fact]
    public async Task Every_field_is_stored_and_read_back()
    {
        var caller = Caller(_service);
        var (id, etag) = await caller.OpenAsync();
        var sent = new Dictionary<string, object?>
        {
            ["legalEntityId"] = Guid.NewGuid(),
            ["plannedStartDate"] = "2027-02-28",
            ["workerType"] = "permanent",
            ["contractType"] = "fixed-term",
            ["workMode"] = "part-time",
            ["legalFirstName"] = "Yapay",
            ["legalMiddleName"] = "Orta",
            ["legalLastName"] = "Kişi",
            ["workEmail"] = "yapay.is@example.test",
            ["dateOfBirth"] = "1990-03-12",
            ["organizationUnitId"] = Guid.NewGuid(),
            ["positionId"] = Guid.NewGuid(),
            ["contractEndDate"] = "2028-02-29",
            ["probationEndDate"] = "2027-04-30",
            ["firstHireDate"] = "2020-01-01",
            ["personalEmail"] = "yapay.ozel@example.test",
            ["mobilePhone"] = "+90 555 000 00 00"
        };

        var saved = await caller.PatchAsync(id, etag, new Dictionary<string, object?>(sent) { ["idempotencyKey"] = "p" });
        Assert.True(saved.Status == HttpStatusCode.OK, saved.Body);

        var read = (await caller.GetAsync(HcmDrafts.PathOf(id))).Data;
        foreach (var (field, value) in sent)
        {
            Assert.Equal(value!.ToString(), read.GetProperty(field).GetString());
        }
    }

    [Fact]
    public async Task A_field_that_is_not_sent_stays_and_null_or_blank_empties_it()
    {
        var caller = Caller(_service);
        var (id, etag) = await caller.OpenAsync();
        var first = await caller.PatchAsync(id, etag, new { idempotencyKey = "1", legalFirstName = "Yapay", legalLastName = "Kişi", dateOfBirth = "1990-03-12", mobilePhone = "+90 555 000 00 00" });

        var second = await caller.PatchAsync(id, Tag(first), """{"idempotencyKey":"2","legalLastName":null,"mobilePhone":"   ","dateOfBirth":null}""");

        Assert.Equal("Yapay", second.Data.GetProperty("legalFirstName").GetString());
        foreach (var emptied in new[] { "legalLastName", "mobilePhone", "dateOfBirth" })
        {
            Assert.Null(second.Data.GetProperty(emptied).GetString());
        }

        Assert.False((await Db.DocumentAsync(HcmCollections.DraftSessions, id))!.TryGetValue("Protected", out var stored) && !stored.IsBsonNull);
    }

    [Fact]
    public async Task The_same_key_with_the_old_version_and_an_edit_that_changes_nothing_are_200_and_leave_nothing()
    {
        var caller = Caller(_service);
        var (id, etag) = await caller.OpenAsync();
        var first = await caller.PatchAsync(id, etag, new { idempotencyKey = "1", legalFirstName = "Yapay", personalEmail = "yapay@example.test" });

        var repeated = await caller.PatchAsync(id, etag, new { idempotencyKey = "1", legalFirstName = "Yapay", personalEmail = "yapay@example.test" });
        var unchanged = await caller.PatchAsync(id, Tag(first), new { idempotencyKey = "2", legalFirstName = "Yapay", personalEmail = "yapay@example.test" });

        foreach (var answer in new[] { repeated, unchanged })
        {
            Assert.True(answer.Status == HttpStatusCode.OK, answer.Body);
            Assert.Equal("\"2\"", Tag(answer));
            Assert.Equal("Yapay", answer.Data.GetProperty("legalFirstName").GetString());
        }

        await AssertEditsAsync(id, 1);
        Assert.Equal(HttpStatusCode.Conflict, (await caller.PatchAsync(id, etag, new { idempotencyKey = "3", legalFirstName = "Başka" })).Status);
    }

    [Theory]
    [InlineData("a", "b", new[] { HttpStatusCode.OK, HttpStatusCode.Conflict })]
    [InlineData("a", "a", new[] { HttpStatusCode.OK, HttpStatusCode.OK })]
    public async Task Of_two_edits_that_read_the_same_version_together_one_is_applied(string firstKey, string secondKey, HttpStatusCode[] expected)
    {
        // Both requests have read the draft before either of them writes it.
        using var barrier = new Barrier(2);
        var waits = 2;
        await using var service = new HcmApiFactory(mongo.ConnectionString, Database).WithServices(services =>
            services.AddScoped<IEmployeeDraftSessionRepository>(provider => new MeetingRepository(
                ActivatorUtilities.CreateInstance<EmployeeDraftSessionRepository>(provider),
                () =>
                {
                    if (Interlocked.Decrement(ref waits) >= 0)
                    {
                        Assert.True(barrier.SignalAndWait(TimeSpan.FromSeconds(10)), "the two edits did not meet");
                    }
                })));
        var (id, etag) = await Caller(_service).OpenAsync();
        var caller = Caller(service);

        var answers = await Task.WhenAll(new[] { firstKey, secondKey }.Select(key =>
            Task.Run(() => caller.PatchAsync(id, etag, new { idempotencyKey = key, legalFirstName = $"Yapay {key}" }))));

        Assert.Equal(expected.Order(), answers.Select(answer => answer.Status).Order());
        Assert.All(answers.Where(answer => answer.Status == HttpStatusCode.Conflict), answer => Assert.Equal(["HCM_CONFLICT"], answer.Errors));
        await AssertEditsAsync(id, 1);
    }

    [Fact]
    public async Task What_only_the_server_decides_is_not_taken_from_the_body()
    {
        var caller = Caller(_service);
        var (id, etag) = await caller.OpenAsync();

        var saved = await caller.PatchAsync(id, etag, new
        {
            idempotencyKey = "p",
            legalFirstName = "Yapay",
            ownerUserId = Guid.NewGuid(),
            tenantId = Guid.NewGuid(),
            requestStatus = "Approved",
            submissionNo = 7,
            isOpen = false,
            version = 9,
            requestedAccountUserId = Guid.NewGuid()
        });

        Assert.True(saved.Status == HttpStatusCode.OK, saved.Body);
        Assert.Equal("Draft", saved.Data.GetProperty("requestStatus").GetString());
        var stored = (await Db.DocumentAsync(HcmCollections.DraftSessions, id))!;
        Assert.Equal(_user.ToString("D"), stored["OwnerUserId"].AsString);
        Assert.Equal(_tenant.ToString("D"), stored["TenantId"].AsString);
        Assert.Equal("Draft", stored["RequestStatus"].AsString);
        Assert.Equal(0, stored["SubmissionNo"].AsInt32);
        Assert.True(stored["IsOpen"].AsBoolean);
        Assert.Equal(2, stored["Version"].AsInt32);
        Assert.False(stored.Contains("RequestedAccountUserId"));
    }

    [Theory]
    [InlineData("workerType")]
    [InlineData("contractType")]
    [InlineData("workMode")]
    public async Task A_code_that_is_not_in_its_list_is_400(string field)
    {
        var caller = Caller(_service);
        var (id, etag) = await caller.OpenAsync();

        var answer = await caller.PatchAsync(id, etag, new Dictionary<string, object?> { ["idempotencyKey"] = "p", [field] = "listede-yok" });

        Assert.Equal(HttpStatusCode.BadRequest, answer.Status);
        await AssertEditsAsync(id, 0);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);

    private HcmCaller Caller(HcmApiFactory service) => service.Caller(_tenant, _user, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);

    private static string Tag(HcmResult answer) => answer.Data.GetProperty("eTag").GetString()!;

    /// <summary>The version, the history and the audit rows all moved by this many edits.</summary>
    private async Task AssertEditsAsync(Guid id, int edits)
    {
        Assert.Equal(1 + edits, (await Db.DocumentAsync(HcmCollections.DraftSessions, id))!["Version"].AsInt32);
        Assert.Equal(1 + edits, await Db.CountAsync(HcmCollections.ChangeHistory, _tenant));
        Assert.Equal(1 + edits, (await Db.AuditRowsAsync(_tenant)).Count(row => row.IsSuccess()));
    }

    private sealed class MeetingRepository(IEmployeeDraftSessionRepository repository, Action afterRead) : IEmployeeDraftSessionRepository
    {
        public IAsyncEnumerable<EmployeeDraftSession> FindOpenSimilarAsync(Guid tenantId, Guid exceptDraftId, SimilarPersonCriteria criteria, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<IReadOnlyList<EmployeeDraftSession>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> draftSessionIds, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<IReadOnlyList<EmployeeDraftSession>> ListOpenLinkedAsync(Guid tenantId, Guid exceptDraftId, IReadOnlyCollection<Guid> employeeIds, IReadOnlyCollection<Guid> personIds, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public async Task<EmployeeDraftSession?> GetByIdAsync(Guid tenantId, Guid draftSessionId, CancellationToken cancellationToken)
        {
            var draft = await repository.GetByIdAsync(tenantId, draftSessionId, cancellationToken);
            afterRead();
            return draft;
        }

        public Task<EmployeeDraftSession?> GetByCreateIdempotencyKeyAsync(Guid tenantId, Guid ownerUserId, string idempotencyKeyHash, CancellationToken cancellationToken)
            => repository.GetByCreateIdempotencyKeyAsync(tenantId, ownerUserId, idempotencyKeyHash, cancellationToken);

        public Task AddAsync(EmployeeDraftSession draftSession, CancellationToken cancellationToken) => repository.AddAsync(draftSession, cancellationToken);

        public Task<bool> ReplaceAsync(EmployeeDraftSession draftSession, int expectedVersion, CancellationToken cancellationToken)
            => repository.ReplaceAsync(draftSession, expectedVersion, cancellationToken);
    }
}
