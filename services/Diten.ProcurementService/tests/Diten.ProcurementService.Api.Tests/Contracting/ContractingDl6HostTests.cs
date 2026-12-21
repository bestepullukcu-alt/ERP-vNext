using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Contracting;

/// <summary>
/// MOD-0144 DL-6 on the REAL Procurement host (<see cref="ProcurementApiFactory"/>: Program.cs, the [HasPermission] pipeline,
/// the tenant middleware, BL-501 with RequireEnlistment) over the test's own replica set, a fresh database per test — pack
/// §16 AC-1…AC-6, AC-12, the V-8 / X-2 / D-02 criteria and the 403 → 404 → 409 → 422 order. The host's TimeProvider is
/// pinned (<see cref="FixedClock"/>, 2026-12-09 12:00Z) so the date rules never depend on the moment the suite runs (no UTC
/// midnight flake). F-1 (CT review): when the central-audit row cannot be written, the contract write is not there either.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class ContractingDl6HostTests(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);
    private const string Contracts = ContractingIndexConfiguration.ContractCollectionName;
    private const string Past = "2020-01-31";
    private const string Future = "2030-12-31";

    private static readonly string[] Permissions =
    [
        "procurement.contracts.read", "procurement.contracts.create", "procurement.contracts.update",
        "procurement.contracts.activate", "procurement.contracts.delete", "procurement.contracts.bulk-delete"
    ];

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _company = Guid.NewGuid();
    private readonly Guid _otherTenant = Guid.NewGuid();
    private readonly Guid _otherCompany = Guid.NewGuid();
    private ProcurementApiFactory _factory = null!;
    private int _sequence;

    private IMongoDatabase Database => _factory.Database;

    private static readonly FixedClock HostClock = new(new DateTimeOffset(2026, 12, 9, 12, 0, 0, TimeSpan.Zero));
    private const string TodayUtc = "2026-12-09";

    public async Task InitializeAsync()
    {
        await mongo.FreshDatabaseAsync();
        _factory = new ProcurementApiFactory(mongo, "PerLegalEntity", HostClock);
        _ = _factory.Server;
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();
        return Task.CompletedTask;
    }

    private string Next(string prefix) => $"{prefix}-{Interlocked.Increment(ref _sequence):D4}";

    private HttpClient Operator(params string[] permissions) =>
        _factory.ClientFor(_tenant, _company, Guid.NewGuid(), permissions.Length == 0 ? Permissions : permissions);

    private IEnumerable<(string Who, HttpClient Client)> Strangers()
    {
        yield return ("another tenant (same company id)", _factory.ClientFor(_otherTenant, _company, Guid.NewGuid(), Permissions));
        yield return ("another company (same tenant)", _factory.ClientFor(_tenant, _otherCompany, Guid.NewGuid(), Permissions));
    }

    /// <summary>key: null = no header, "" = an empty header value.</summary>
    private static async Task<HttpResponseMessage> Send(HttpClient client, string method, string path, object? body = null, string? key = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType(), options: Web);
        }

        if (key is not null)
        {
            request.Headers.TryAddWithoutValidation("Idempotency-Key", key);
        }

        return await client.SendAsync(request);
    }

    private static async Task<JsonElement> Data(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"expected {(int)expected}, got {(int)response.StatusCode} {text}");
        return JsonDocument.Parse(text).RootElement.GetProperty("data");
    }

    /// <summary>"409 INVALID_STATE", "403", "422 VALIDATION_FAILED" …</summary>
    private static async Task AssertOutcome(HttpResponseMessage response, string expected, string what)
    {
        var status = ((int)response.StatusCode).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var text = await response.Content.ReadAsStringAsync();
        var actual = status;
        if (!string.IsNullOrWhiteSpace(text))
        {
            try
            {
                var root = JsonDocument.Parse(text).RootElement;
                if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("errors", out var errors)
                    && errors.ValueKind == JsonValueKind.Array && errors.GetArrayLength() > 0)
                {
                    actual = $"{status} {errors[0].GetString()}";
                }
            }
            catch (JsonException)
            {
            }
        }

        Assert.True(actual == expected, $"{what}: expected {expected}, got {actual} {text}");
    }

    private static object Body(string supplierId, string? currency = "TRY", string? rfxId = null, string title = "Frame agreement",
        string? effectiveTo = Future, bool omitCurrency = false) => omitCurrency
        ? new { supplierId, rfxId, title, effectiveFrom = "2020-01-01", effectiveTo }
        : new { supplierId, rfxId, title, effectiveFrom = "2020-01-01", effectiveTo, currency };

    private async Task<Contract> SeedAsync(ContractStatus status = ContractStatus.Draft, string? effectiveTo = Future, string supplierId = "SUP-SEEDED",
        string? activateKey = null, Guid? tenant = null, Guid? company = null, bool deleted = false)
    {
        var entity = new Contract
        {
            ContractId = Next("CTR"),
            SupplierId = supplierId,
            Title = "Seeded frame agreement",
            Status = status,
            EffectiveFrom = "2020-01-01",
            EffectiveTo = effectiveTo,
            Currency = "TRY",
            ActivateIdempotencyKey = activateKey,
            TenantId = tenant ?? _tenant,
            LegalEntityId = company ?? _company,
            IsDeleted = deleted,
            DeletedAt = deleted ? DateTimeOffset.UtcNow : null
        };
        await Database.GetCollection<Contract>(Contracts).InsertOneAsync(entity);
        return entity;
    }

    private async Task<string> SeedSupplierAsync()
    {
        var code = Next("SUP");
        await Database.GetCollection<Supplier>(SupplierIndexConfiguration.CollectionName).InsertOneAsync(new Supplier
        {
            SupplierId = code,
            Name = "DL-6 Host Test Supplier " + code,
            Status = SupplierStatus.Active,
            TenantId = _tenant,
            LegalEntityId = _company
        });
        return code;
    }

    private async Task<string> SeedRfxAsync(RfxStatus status, string? awardedTo, Guid? tenant = null, Guid? company = null)
    {
        var code = Next("RFX");
        await Database.GetCollection<RfxEvent>(SourcingIndexConfiguration.RfxCollectionName).InsertOneAsync(new RfxEvent
        {
            RfxId = code,
            Title = "Seeded RFx",
            Status = status,
            Award = awardedTo is null ? null : new AwardDecision { AwardedBidId = "BID-1", AwardedSupplierId = awardedTo },
            TenantId = tenant ?? _tenant,
            LegalEntityId = company ?? _company
        });
        return code;
    }

    private async Task<Contract> StoredAsync(Guid id) =>
        await Database.GetCollection<Contract>(Contracts).Find(x => x.Id == id).SingleAsync();

    private async Task<Contract> StoredAsync(string contractId) =>
        await Database.GetCollection<Contract>(Contracts).Find(x => x.ContractId == contractId).SingleAsync();

    private async Task<long> ContractCountAsync() =>
        await Database.GetCollection<Contract>(Contracts).CountDocumentsAsync(FilterDefinition<Contract>.Empty);

    /// <summary>The deliverable central-audit rows of this tenant for one command type (BL-501 outbox, real Mongo).</summary>
    private async Task<List<CentralAuditOutboxRecord>> AuditRowsAsync(string requestType) =>
        (await Database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName)
            .Find(r => r.TenantId == _tenant).ToListAsync())
        .Where(r => r.Status == CentralAuditOutboxStatus.Pending && r.RequestType == requestType)
        .ToList();

    private static async Task<List<string>> Codes(HttpResponseMessage response)
    {
        var data = await Data(response);
        return data.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("contractId").GetString()!).ToList();
    }

    // ============================================================================ AC-1, AC-2, W-5, AC-12 — the round trip
    [Fact]
    public async Task Submit_withdraw_resubmit_on_the_real_host_with_one_audit_row_per_written_transition()
    {
        var owner = Operator();
        var created = await Data(await Send(owner, "POST", "/api/contracts", Body(await SeedSupplierAsync()), Next("ctr")), HttpStatusCode.Created);
        var code = created.GetProperty("contractId").GetString()!;

        var submitted = await Data(await Send(owner, "POST", $"/api/contracts/{code}/submit", key: "s-1"));
        Assert.Equal("InReview", submitted.GetProperty("status").GetString());
        Assert.False(submitted.TryGetProperty("submitIdempotencyKey", out _));
        Assert.Equal((ContractStatus.InReview, "s-1"), ((await StoredAsync(code)).Status, (await StoredAsync(code)).SubmitIdempotencyKey));

        // replay: the record, no second transition, no second row
        var version = (await StoredAsync(code)).Version;
        Assert.Equal("InReview", (await Data(await Send(owner, "POST", $"/api/contracts/{code}/submit", key: "s-1"))).GetProperty("status").GetString());
        Assert.Equal(version, (await StoredAsync(code)).Version);

        // AC-2: InReview cannot be updated or deleted
        await AssertOutcome(await Send(owner, "PATCH", $"/api/contracts/{code}", Body("SUP-IGNORED")), "409 INVALID_STATE", "update InReview");
        await AssertOutcome(await Send(owner, "DELETE", $"/api/contracts/{code}"), "409 INVALID_STATE", "delete InReview");

        // W-5: withdraw → Draft; replay; update; old submit key 409; new key 200
        var withdrawn = await Data(await Send(owner, "POST", $"/api/contracts/{code}/withdraw", key: "w-1"));
        Assert.Equal("Draft", withdrawn.GetProperty("status").GetString());
        Assert.False(withdrawn.TryGetProperty("withdrawIdempotencyKey", out _));
        Assert.Equal("w-1", (await StoredAsync(code)).WithdrawIdempotencyKey);
        Assert.Equal("Draft", (await Data(await Send(owner, "POST", $"/api/contracts/{code}/withdraw", key: "w-1"))).GetProperty("status").GetString());
        await Data(await Send(owner, "PATCH", $"/api/contracts/{code}", Body("SUP-IGNORED", title: "After withdraw")));
        await AssertOutcome(await Send(owner, "POST", $"/api/contracts/{code}/submit", key: "s-1"), "409 INVALID_STATE", "old submit key");
        Assert.Equal("InReview", (await Data(await Send(owner, "POST", $"/api/contracts/{code}/submit", key: "s-2"))).GetProperty("status").GetString());
        await AssertOutcome(await Send(owner, "POST", $"/api/contracts/{code}/withdraw", key: "w-1"), "409 INVALID_STATE", "old withdraw key");
        await Data(await Send(owner, "POST", $"/api/contracts/{code}/withdraw", key: "w-2"));
        await Data(await Send(owner, "DELETE", $"/api/contracts/{code}"));
        Assert.True((await StoredAsync(code)).IsDeleted);
        Assert.Null((await StoredAsync(code)).WorkflowInstanceId);

        // AC-12: one row per written command; refusals and replays none
        var id = (await StoredAsync(code)).Id;
        foreach (var (command, rows) in new[]
                 {
                     ("CreateContractCommand", 1), ("SubmitContractCommand", 2), ("WithdrawContractCommand", 2), ("UpdateContractCommand", 1)
                 })
        {
            var audit = await AuditRowsAsync(command);
            Assert.True(audit.Count == rows, $"{command}: expected {rows} audit rows, got {audit.Count}");
            Assert.All(audit, r => Assert.Equal((id, "Contract", "procurement-contracts", "MasterData"), (r.EntityId!.Value, r.EntityType, r.SourceModule, r.Category)));
        }

        Assert.All(await AuditRowsAsync("SubmitContractCommand"), r => Assert.Equal("LifecycleTransition", r.Operation));
        Assert.All(await AuditRowsAsync("WithdrawContractCommand"), r => Assert.Equal("LifecycleTransition", r.Operation));
        Assert.Equal("Create", (await AuditRowsAsync("CreateContractCommand")).Single().Operation);
        Assert.Equal("Update", (await AuditRowsAsync("UpdateContractCommand")).Single().Operation);
    }

    [Theory]
    [InlineData("submit", ContractStatus.InReview, Future)]
    [InlineData("submit", ContractStatus.Active, Future)]
    [InlineData("submit", ContractStatus.Active, Past)]       // seen as Expired
    [InlineData("submit", ContractStatus.Terminated, Future)]
    [InlineData("withdraw", ContractStatus.Draft, Future)]
    [InlineData("withdraw", ContractStatus.Active, Future)]
    [InlineData("withdraw", ContractStatus.Active, Past)]     // seen as Expired
    [InlineData("withdraw", ContractStatus.Terminated, Future)]
    public async Task Submit_and_withdraw_in_the_wrong_state_are_409_change_nothing_and_leave_no_row(string action, ContractStatus status, string effectiveTo)
    {
        var record = await SeedAsync(status, effectiveTo);
        await AssertOutcome(await Send(Operator(), "POST", $"/api/contracts/{record.ContractId}/{action}", key: Next("k")), "409 INVALID_STATE", $"{action} {status}");
        var stored = await StoredAsync(record.Id);
        Assert.Equal((status, 0), (stored.Status, stored.Version));
        Assert.Empty(await AuditRowsAsync(action == "submit" ? "SubmitContractCommand" : "WithdrawContractCommand"));
    }

    // ============================================================================ AC-1, AC-6, the 403 → 404 → 409 → 422 order
    [Theory]
    [InlineData("submit", ContractStatus.Draft)]
    [InlineData("withdraw", ContractStatus.InReview)]
    public async Task Submit_and_withdraw_order_403_404_409_422(string action, ContractStatus movable)
    {
        var movableRecord = await SeedAsync(movable);
        var stuck = await SeedAsync(ContractStatus.Active);
        var deleted = await SeedAsync(movable, deleted: true);
        var withoutUpdate = Operator(Permissions.Where(p => p != "procurement.contracts.update").ToArray());

        await AssertOutcome(await Send(withoutUpdate, "POST", $"/api/contracts/CTR-NONE/{action}", key: "k-1"), "403", "no permission, unknown record");
        await AssertOutcome(await Send(withoutUpdate, "POST", $"/api/contracts/{movableRecord.ContractId}/{action}", key: "k-1"), "403", "no permission");
        await AssertOutcome(await Send(Operator(), "POST", $"/api/contracts/CTR-NONE/{action}", key: "k-1"), "404 NOT_FOUND", "unknown");
        await AssertOutcome(await Send(Operator(), "POST", $"/api/contracts/{deleted.ContractId}/{action}", key: "k-1"), "404 NOT_FOUND", "deleted");
        foreach (var (who, client) in Strangers())
        {
            await AssertOutcome(await Send(client, "POST", $"/api/contracts/{movableRecord.ContractId}/{action}", key: "k-1"), "404 NOT_FOUND", who);
        }

        foreach (var key in new string?[] { null, "" })
        {
            var what = key is null ? "no key" : "empty key";
            await AssertOutcome(await Send(Operator(), "POST", $"/api/contracts/CTR-NONE/{action}", key: key), "404 NOT_FOUND", $"{what}, unknown");
            await AssertOutcome(await Send(Operator(), "POST", $"/api/contracts/{stuck.ContractId}/{action}", key: key), "409 INVALID_STATE", $"{what}, Active");
            await AssertOutcome(await Send(Operator(), "POST", $"/api/contracts/{movableRecord.ContractId}/{action}", key: key), "422 VALIDATION_FAILED", $"{what}, {movable}");
        }

        Assert.Equal((movable, 0), ((await StoredAsync(movableRecord.Id)).Status, (await StoredAsync(movableRecord.Id)).Version));
        Assert.True((await StoredAsync(deleted.Id)).IsDeleted);
        Assert.Empty(await AuditRowsAsync(action == "submit" ? "SubmitContractCommand" : "WithdrawContractCommand"));
    }

    /// <summary>
    /// CT Y-1: two concurrent transitions that leave the SAME state through the same gate (two withdraws, two activates, each
    /// with its own key) — in every ordering exactly one writes: overlapping requests lose on the version filter, serial ones
    /// on the state gate. (Withdraw vs activate is not used: withdraw-then-activate is two valid transitions, Draft → Active.)
    /// The overlap itself is forced deterministically on the real repository in <see cref="ContractingRepositoryRaceTests"/>.
    /// </summary>
    [Theory]
    [InlineData("withdraw", "WithdrawContractCommand", ContractStatus.Draft)]
    [InlineData("activate", "ActivateContractCommand", ContractStatus.Active)]
    public async Task Concurrent_transitions_from_the_same_state_write_once_the_loser_is_409(string action, string command, ContractStatus target)
    {
        var record = await SeedAsync(ContractStatus.InReview);
        var owner = Operator();
        var answers = await Task.WhenAll(
            Send(owner, "POST", $"/api/contracts/{record.ContractId}/{action}", key: "k-1"),
            Send(owner, "POST", $"/api/contracts/{record.ContractId}/{action}", key: "k-2"));

        Assert.Equal(1, answers.Count(a => a.StatusCode == HttpStatusCode.OK));
        Assert.Equal(1, answers.Count(a => a.StatusCode == HttpStatusCode.Conflict));
        var stored = await StoredAsync(record.Id);
        Assert.Equal((target, 1), (stored.Status, stored.Version));
        Assert.Single(await AuditRowsAsync(command));
    }

    // ============================================================================ AC-3, AC-4 — the derived status in the Mongo filter
    [Fact]
    public async Task Expired_is_derived_in_reads_in_both_list_modes_in_the_export_and_an_expired_contract_is_terminated()
    {
        var expired = await SeedAsync(ContractStatus.Active, Past);
        var endsToday = await SeedAsync(ContractStatus.Active, TodayUtc);
        var future = await SeedAsync(ContractStatus.Active, Future);
        var open = await SeedAsync(ContractStatus.Active, null);
        var draftPast = await SeedAsync(ContractStatus.Draft, Past);
        var terminatedPast = await SeedAsync(ContractStatus.Terminated, Past);
        var owner = Operator();

        Assert.Equal("Expired", (await Data(await owner.GetAsync($"/api/contracts/{expired.ContractId}"))).GetProperty("status").GetString());
        foreach (var (record, seen) in new[] { (endsToday, "Active"), (open, "Active"), (draftPast, "Draft"), (terminatedPast, "Terminated") })
        {
            Assert.Equal(seen, (await Data(await owner.GetAsync($"/api/contracts/{record.ContractId}"))).GetProperty("status").GetString());
        }

        var activeSet = new[] { endsToday.ContractId, future.ContractId, open.ContractId }.Order(StringComparer.Ordinal).ToList();
        Assert.Equal([expired.ContractId], await Codes(await owner.GetAsync("/api/contracts?status=Expired")));
        Assert.Equal(activeSet, (await Codes(await owner.GetAsync("/api/contracts?status=Active"))).Order(StringComparer.Ordinal).ToList());
        Assert.Equal([expired.ContractId], await Codes(await owner.GetAsync("/api/contracts?start=0&length=50&status=Expired")));
        var both = await Data(await owner.GetAsync("/api/contracts?start=0&length=50&statuses=Active&statuses=Expired"));
        Assert.Equal(4, both.GetProperty("filteredTotal").GetInt64());
        Assert.Equal(6, both.GetProperty("total").GetInt64());
        var expiredRow = both.GetProperty("items").EnumerateArray().Single(i => i.GetProperty("contractId").GetString() == expired.ContractId);
        Assert.Equal("Expired", expiredRow.GetProperty("status").GetString());

        var file = await owner.GetAsync("/api/contracts/export?format=csv&columns=contractId&statuses=Expired");
        var lines = (await file.Content.ReadAsStringAsync()).TrimStart('﻿').Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Equal([expired.ContractId], lines.Skip(1).ToArray());

        // W-5: the Expired (stored Active) contract is terminated and leaves the Expired filter
        Assert.Equal("Terminated", (await Data(await Send(owner, "POST", $"/api/contracts/{expired.ContractId}/terminate"))).GetProperty("status").GetString());
        Assert.Empty(await Codes(await owner.GetAsync("/api/contracts?status=Expired")));
        Assert.Equal("Terminated", (await Data(await owner.GetAsync($"/api/contracts/{expired.ContractId}"))).GetProperty("status").GetString());
        Assert.Single(await AuditRowsAsync("TerminateContractCommand"));

        // stored values were never rewritten by a read
        Assert.Equal(ContractStatus.Active, (await StoredAsync(future.Id)).Status);
        await AssertOutcome(await Send(owner, "POST", $"/api/contracts/{draftPast.ContractId}/terminate"), "409 INVALID_STATE", "terminate Draft");
        Assert.Single(await AuditRowsAsync("TerminateContractCommand"));
    }

    // ============================================================================ V-8, X-2 — activation
    [Fact]
    public async Task Activation_writes_no_workflow_id_refuses_a_past_end_date_with_422_and_keeps_the_order()
    {
        var owner = Operator();
        var past = await SeedAsync(ContractStatus.Draft, Past);
        var pastInReview = await SeedAsync(ContractStatus.InReview, Past);
        var today = await SeedAsync(ContractStatus.Draft, TodayUtc);
        var open = await SeedAsync(ContractStatus.InReview, null);
        var terminatedPast = await SeedAsync(ContractStatus.Terminated, Past);
        var activePastReplay = await SeedAsync(ContractStatus.Active, Past, activateKey: "a-replay");
        var deletedPast = await SeedAsync(ContractStatus.Draft, Past, deleted: true);

        foreach (var record in new[] { past, pastInReview })
        {
            await AssertOutcome(await Send(owner, "POST", $"/api/contracts/{record.ContractId}/activate", key: Next("a")), "422 CONTRACT_EFFECTIVE_TO_PAST", record.Status.ToString());
            var stored = await StoredAsync(record.Id);
            Assert.Equal((record.Status, 0, (string?)null, (string?)null), (stored.Status, stored.Version, stored.ActivateIdempotencyKey, stored.WorkflowInstanceId));
        }

        foreach (var record in new[] { today, open })
        {
            var active = await Data(await Send(owner, "POST", $"/api/contracts/{record.ContractId}/activate", key: Next("a")));
            Assert.Equal("Active", active.GetProperty("status").GetString());
            Assert.Equal(JsonValueKind.Null, active.GetProperty("workflowInstanceId").ValueKind);
            Assert.Null((await StoredAsync(record.Id)).WorkflowInstanceId);
        }

        // order: 403 → 404 → replay → 409 → 422
        await AssertOutcome(await Send(Operator(Permissions.Where(p => p != "procurement.contracts.activate").ToArray()), "POST",
            $"/api/contracts/{past.ContractId}/activate", key: "a-x"), "403", "no permission");
        await AssertOutcome(await Send(owner, "POST", $"/api/contracts/{deletedPast.ContractId}/activate", key: "a-x"), "404 NOT_FOUND", "deleted");
        Assert.True((await StoredAsync(deletedPast.Id)).IsDeleted);
        foreach (var (who, client) in Strangers())
        {
            await AssertOutcome(await Send(client, "POST", $"/api/contracts/{past.ContractId}/activate", key: "a-x"), "404 NOT_FOUND", who);
        }

        Assert.Equal("Expired", (await Data(await Send(owner, "POST", $"/api/contracts/{activePastReplay.ContractId}/activate", key: "a-replay"))).GetProperty("status").GetString());
        await AssertOutcome(await Send(owner, "POST", $"/api/contracts/{terminatedPast.ContractId}/activate", key: "a-x"), "409 INVALID_STATE", "Terminated past");
        await AssertOutcome(await Send(owner, "POST", $"/api/contracts/{today.ContractId}/activate", key: "a-other"), "409 INVALID_STATE", "already Active");

        Assert.Equal(2, (await AuditRowsAsync("ActivateContractCommand")).Count);
    }

    // ============================================================================ AC-5, M-4 — currency on the real host
    [Fact]
    public async Task An_empty_currency_is_422_never_400_on_create_and_update_and_nothing_is_written()
    {
        var supplier = await SeedSupplierAsync();
        var owner = Operator();
        foreach (var (what, body) in new[]
                 {
                     ("currency absent", Body(supplier, omitCurrency: true)),
                     ("currency empty", Body(supplier, currency: "")),
                     ("currency blank", Body(supplier, currency: "   "))
                 })
        {
            await AssertOutcome(await Send(owner, "POST", "/api/contracts", body, Next("ctr")), "422 VALIDATION_FAILED", $"create, {what}");
        }

        Assert.Equal(0, await ContractCountAsync());

        var draft = await SeedAsync();
        var active = await SeedAsync(ContractStatus.Active);
        foreach (var (what, body) in new[]
                 {
                     ("currency absent", Body(supplier, omitCurrency: true)),
                     ("currency empty", Body(supplier, currency: "")),
                     ("currency blank", Body(supplier, currency: "   "))
                 })
        {
            await AssertOutcome(await Send(owner, "PATCH", "/api/contracts/CTR-NONE", body), "404 NOT_FOUND", $"update unknown, {what}");
            await AssertOutcome(await Send(owner, "PATCH", $"/api/contracts/{active.ContractId}", body), "409 INVALID_STATE", $"update Active, {what}");
            await AssertOutcome(await Send(owner, "PATCH", $"/api/contracts/{draft.ContractId}", body), "422 VALIDATION_FAILED", $"update Draft, {what}");
        }

        var stored = await StoredAsync(draft.Id);
        Assert.Equal(("TRY", 0), (stored.Currency, stored.Version));
        Assert.Empty(await AuditRowsAsync("CreateContractCommand"));
        Assert.Empty(await AuditRowsAsync("UpdateContractCommand"));

        // vacuity: with a currency both succeed, one row each; a create replay files no second row
        var key = Next("ctr");
        await Data(await Send(owner, "POST", "/api/contracts", Body(supplier, currency: "EUR"), key), HttpStatusCode.Created);
        await Data(await Send(owner, "POST", "/api/contracts", Body(supplier, currency: "EUR"), key), HttpStatusCode.Created);
        await Data(await Send(owner, "PATCH", $"/api/contracts/{draft.ContractId}", Body(supplier, currency: "EUR")));
        Assert.Single(await AuditRowsAsync("CreateContractCommand"));
        Assert.Single(await AuditRowsAsync("UpdateContractCommand"));
        Assert.Equal(3, await ContractCountAsync());
    }

    // ============================================================================ D-02 / J-4 — the RFx link on the real host
    [Fact]
    public async Task A_contract_links_only_an_rfx_awarded_to_its_supplier()
    {
        var supplier = await SeedSupplierAsync();
        var owner = Operator();
        var awarded = await SeedRfxAsync(RfxStatus.Awarded, supplier);
        var awardedElsewhere = await SeedRfxAsync(RfxStatus.Awarded, "SUP-ELSEWHERE");

        var created = await Data(await Send(owner, "POST", "/api/contracts", Body(supplier, rfxId: awarded), Next("ctr")), HttpStatusCode.Created);
        Assert.Equal(awarded, created.GetProperty("rfxId").GetString());

        var refused = new List<string> { awardedElsewhere };
        foreach (var status in new[] { RfxStatus.Draft, RfxStatus.Published, RfxStatus.Evaluating, RfxStatus.Cancelled })
        {
            refused.Add(await SeedRfxAsync(status, null));
        }

        refused.Add(await SeedRfxAsync(RfxStatus.Closed, supplier)); // J-4: closed after the award
        foreach (var rfx in refused)
        {
            await AssertOutcome(await Send(owner, "POST", "/api/contracts", Body(supplier, rfxId: rfx), Next("ctr")), "422 CONTRACT_RFX_NOT_AWARDED_TO_SUPPLIER", $"create {rfx}");
        }

        Assert.Equal(1, await ContractCountAsync());

        // another tenant's / company's awarded RFx is unknown here (no existence leak)
        foreach (var (tenant, company) in new[] { (_otherTenant, _company), (_tenant, _otherCompany) })
        {
            var foreign = await SeedRfxAsync(RfxStatus.Awarded, supplier, tenant, company);
            await AssertOutcome(await Send(owner, "POST", "/api/contracts", Body(supplier, rfxId: foreign), Next("ctr")), "404 UNKNOWN_REFERENCE", "foreign RFx");
        }

        // update: the record's (immutable) supplier is compared
        var draft = await SeedAsync(supplierId: supplier);
        await AssertOutcome(await Send(owner, "PATCH", $"/api/contracts/{draft.ContractId}", Body(supplier, rfxId: awardedElsewhere)), "422 CONTRACT_RFX_NOT_AWARDED_TO_SUPPLIER", "update elsewhere");
        Assert.Equal(((string?)null, 0), ((await StoredAsync(draft.Id)).RfxId, (await StoredAsync(draft.Id)).Version));
        Assert.Equal(awarded, (await Data(await Send(owner, "PATCH", $"/api/contracts/{draft.ContractId}", Body(supplier, rfxId: awarded)))).GetProperty("rfxId").GetString());

        Assert.Single(await AuditRowsAsync("CreateContractCommand"));
        Assert.Single(await AuditRowsAsync("UpdateContractCommand"));
    }

    // ============================================================================ F-1 — the audit row and the write share one transaction
    /// <summary>A real failure of the outbox insert (emsal GrnApiHostTests AC24): a unique index every new row violates.</summary>
    private async Task<Func<Task>> BlockOutboxAsync()
    {
        var outbox = Database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName);
        await outbox.InsertOneAsync(new CentralAuditOutboxRecord { Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), SourceService = "Diten.ProcurementService" });
        await outbox.Indexes.CreateOneAsync(new CreateIndexModel<CentralAuditOutboxRecord>(
            Builders<CentralAuditOutboxRecord>.IndexKeys.Ascending(x => x.SourceService), new CreateIndexOptions { Name = "ux_test_block", Unique = true }));
        return () => outbox.Indexes.DropOneAsync("ux_test_block");
    }

    private static async Task AssertNotWritten(Func<Task<HttpResponseMessage>> call, string what)
    {
        HttpResponseMessage? response = null;
        try
        {
            response = await call();
        }
        catch (Exception)
        {
            // the test server may surface the aborted transaction as an exception — the request still failed
        }

        Assert.True(response is null || !response.IsSuccessStatusCode, $"{what}: expected a failure, got {(int?)response?.StatusCode}");
    }

    [Fact]
    public async Task Create_when_the_audit_row_cannot_be_written_no_contract_is_stored_and_the_same_key_creates_it_later()
    {
        var supplier = await SeedSupplierAsync();
        var owner = Operator();
        var unblock = await BlockOutboxAsync();

        await AssertNotWritten(() => Send(owner, "POST", "/api/contracts", Body(supplier), "ctr-audit"), "create with a blocked outbox");
        Assert.Equal(0, await ContractCountAsync());
        Assert.Empty(await AuditRowsAsync("CreateContractCommand"));

        await unblock();
        await Data(await Send(owner, "POST", "/api/contracts", Body(supplier), "ctr-audit"), HttpStatusCode.Created);
        Assert.Equal(1, await ContractCountAsync());
        Assert.Single(await AuditRowsAsync("CreateContractCommand"));
    }

    [Fact]
    public async Task Submit_when_the_audit_row_cannot_be_written_the_contract_stays_draft_and_the_same_key_submits_it_later()
    {
        var draft = await SeedAsync();
        var owner = Operator();
        var unblock = await BlockOutboxAsync();

        await AssertNotWritten(() => Send(owner, "POST", $"/api/contracts/{draft.ContractId}/submit", key: "s-audit"), "submit with a blocked outbox");
        var stored = await StoredAsync(draft.Id);
        Assert.Equal((ContractStatus.Draft, 0, (string?)null), (stored.Status, stored.Version, stored.SubmitIdempotencyKey));
        Assert.Empty(await AuditRowsAsync("SubmitContractCommand"));

        await unblock();
        Assert.Equal("InReview", (await Data(await Send(owner, "POST", $"/api/contracts/{draft.ContractId}/submit", key: "s-audit"))).GetProperty("status").GetString());
        Assert.Single(await AuditRowsAsync("SubmitContractCommand"));
    }

    [Fact]
    public void Guard_every_contract_write_inside_the_transaction_callback_uses_its_session()
    {
        var text = Diten.ProcurementService.Api.Tests.Suppliers.Contract.SupplierContractChecks.Read(
            "services/Diten.ProcurementService/src/Diten.ProcurementService.Persistence/Repositories/ContractingRepository.cs");
        var callbacks = System.Text.RegularExpressions.Regex.Matches(text, @"WithTransactionAsync\(async \(s, ct\) =>(?<body>.*?)\}, cancellationToken",
            System.Text.RegularExpressions.RegexOptions.Singleline);
        Assert.Equal(2, callbacks.Count); // CreateAsync, UpdateAsync
        foreach (System.Text.RegularExpressions.Match callback in callbacks)
        {
            var writes = System.Text.RegularExpressions.Regex.Matches(callback.Groups["body"].Value, @"_contracts\.(?<op>\w+Async)\((?<first>[^,)]*)");
            Assert.NotEmpty(writes);
            Assert.All(writes, w => Assert.True(w.Groups["first"].Value.Trim() == "s", $"{w.Groups["op"].Value} outside the session"));
        }
    }
}
