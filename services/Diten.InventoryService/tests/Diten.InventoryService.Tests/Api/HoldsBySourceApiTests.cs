using System.Net.Http.Headers;
using System.Text.Json;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Quarantine.Entities;
using Diten.InventoryService.Domain.Quarantine.Enums;
using Diten.InventoryService.Persistence.Quarantine;
using Diten.InventoryService.Tests.TestInfrastructure;
using MongoDB.Driver;
using Xunit;

namespace Diten.InventoryService.Tests.Api;

/// <summary>
/// WP-0175-Q5-03 / FU-0175-Q5-03 — QUARANTINE 1.4.0 <c>listHoldsBySource</c> (<c>GET /api/quarantine/holds/by-source</c>) on the REAL host
/// and the suite's own Mongo. The fixture holds are written through the production class maps (the typed collection of the host) into
/// the scenario's tenant + company; one test goes the whole way (a MOD-0186 customer-return movement → the intake observer's hold →
/// the list), the defect CT-T1 of the MOD-0186 DL-6 live tour.
/// <para>Every call goes through the contract client (<see cref="ContractValidatingHandler"/>, its by-source entry listed before
/// <c>holds/{id}</c>); each 200 body is ALSO validated here against <c>quarantine.openapi.yaml</c> itself
/// (<see cref="ContractSchemas.ValidateQuarantine"/>, <c>HoldRef</c> items).</para>
/// </summary>
public sealed class HoldsBySourceApiTests : IClassFixture<QuarantineApiFactory>
{
    private const string Path = "/api/quarantine/holds/by-source";

    private static int _number = 10_000 + Random.Shared.Next(0, 80_000) * 10;

    private readonly QuarantineApiFactory _factory;
    private readonly HttpClient _client;

    public HoldsBySourceApiTests(QuarantineApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateContractClient();
    }

    private IMongoCollection<QuarantineHold> HoldsCollection()
    {
        _ = _factory.Services; // the host first: class maps registered, index gate run
        return _factory.Database.GetCollection<QuarantineHold>(QuarantineCollections.Holds);
    }

    private static string NextNumber() => $"KRN-2026-{Interlocked.Increment(ref _number):D6}";

    private QuarantineHold Seed(
        QuarantineScenario s, string module, string type, string documentId, HoldSource source = HoldSource.CustomerReturn,
        DateTimeOffset? entered = null, Guid? legalEntity = null, Guid? tenant = null, bool deleted = false, HoldStatus status = HoldStatus.Open,
        string? number = null)
    {
        var hold = new QuarantineHold
        {
            TenantId = tenant ?? s.Tenant,
            LegalEntityId = legalEntity ?? s.Ledger.LegalEntity,
            HoldNumber = number ?? NextNumber(),
            ItemId = s.Ledger.Item,
            SkuId = s.Ledger.Sku,
            SkuLevel = s.Ledger.Level,
            WarehouseId = s.Ledger.Warehouse,
            LocationId = s.Ledger.LocationA,
            StockStatus = StockStatus.Quarantine,
            Quantity = 3m,
            BaseUomId = "EA",
            Source = source,
            SourceDocument = new HoldSourceDocument { Module = module, Type = type, Id = documentId, Number = "DOC-" + documentId[..Math.Min(6, documentId.Length)] },
            EnteredAtUtc = entered ?? DateTimeOffset.UtcNow.AddHours(-1),
            CreatedBy = s.Ledger.User,
            Status = status,
            IsDeleted = deleted,
            DeletedAt = deleted ? DateTimeOffset.UtcNow : null
        };
        if (status == HoldStatus.Voided)
        {
            hold.Voided = new RecordVoid
            {
                AtUtc = DateTimeOffset.UtcNow, Reason = VoidReason.SourceReversed, ReversalTransactionId = Guid.NewGuid().ToString("D"),
                ReversalTransactionNumber = "INV-REV-1", ReversedByUserId = s.Ledger.User
            };
        }

        HoldsCollection().InsertOne(hold);
        return hold;
    }

    private async Task<(int Status, JsonElement Body)> GetAsync(string? query, string? token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, query is null ? Path : $"{Path}?{query}");
        if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await _client.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        var body = text.Length == 0 ? default : JsonDocument.Parse(text).RootElement.Clone();
        var status = (int)response.StatusCode;
        if (status == 200)
        {
            var errors = ContractSchemas.ValidateQuarantine(ContractSchemas.HoldRefArray, text);
            Assert.True(errors.Count == 0, $"by-source 200 body does not match QUARANTINE HoldRef[]:\n  {string.Join("\n  ", errors)}\nBody: {text}");
        }
        else if (status is 400 or 403 or 404)
        {
            var errors = ContractSchemas.ValidateQuarantine(ContractSchemas.Error, text);
            Assert.True(errors.Count == 0, $"by-source {status} body does not match QUARANTINE Error: {string.Join("; ", errors)} Body: {text}");
        }

        return (status, body);
    }

    private async Task<List<JsonElement>> ListAsync(QuarantineScenario s, string module, string documentId, string? token = null)
    {
        var (status, body) = await GetAsync($"sourceModule={Uri.EscapeDataString(module)}&sourceDocumentId={Uri.EscapeDataString(documentId)}", token ?? s.Token);
        Assert.True(status == 200, $"expected 200, got {status}: {body}");
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        return body.EnumerateArray().ToList();
    }

    private static string S(JsonElement e, string name) => e.GetProperty(name).GetString()!;

    // ── AC-1, AC-2 ───────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC1_the_holds_of_one_return_come_back_as_a_HoldRef_array_and_nothing_of_another_document_or_module()
    {
        var s = new QuarantineScenario(_factory);
        var r1 = Guid.NewGuid().ToString("D");
        var a = Seed(s, "MOD-0186", "CUSTOMER_RETURN", r1);
        var b = Seed(s, "MOD-0186", "CUSTOMER_RETURN", r1);
        Seed(s, "MOD-0186", "CUSTOMER_RETURN", Guid.NewGuid().ToString("D"));                   // R2
        Seed(s, "MOD-0177", "RECALL_CASE", Guid.NewGuid().ToString("D"), HoldSource.Recall);     // C1
        Seed(s, "MOD-0177", "RECALL_CASE", r1, HoldSource.Recall);                               // the SAME id under another module (S5)

        var items = await ListAsync(s, "MOD-0186", r1);

        Assert.Equal(2, items.Count);
        Assert.Equal(new[] { a.Id.ToString("D"), b.Id.ToString("D") }.Order(), items.Select(i => S(i, "holdId")).Order());
        Assert.All(items, i =>
        {
            Assert.Equal("MOD-0186", S(i.GetProperty("sourceDocument"), "module"));
            Assert.Equal(r1, S(i.GetProperty("sourceDocument"), "id"));
            Assert.Matches(@"^KRN-\d{4}-\d{4,}$", S(i, "holdNumber"));
        });
    }

    [Fact]
    public async Task AC2_a_recall_case_lists_the_hold_it_caused_with_source_Recall()
    {
        var s = new QuarantineScenario(_factory);
        var c1 = Guid.NewGuid().ToString("D");
        var hold = Seed(s, "MOD-0177", "RECALL_CASE", c1, HoldSource.Recall);
        Seed(s, "MOD-0186", "CUSTOMER_RETURN", c1);                                              // same id, other module (S5)

        var item = Assert.Single(await ListAsync(s, "MOD-0177", c1));
        Assert.Equal(hold.Id.ToString("D"), S(item, "holdId"));
        Assert.Equal("Recall", S(item, "source"));
        Assert.Equal("RECALL_CASE", S(item.GetProperty("sourceDocument"), "type"));
    }

    [Fact]
    public async Task AC1_live_path_a_MOD0186_customer_return_into_quarantine_is_found_by_its_return_id_in_any_letter_case()
    {
        var s = new QuarantineScenario(_factory);
        var lot = await s.ReleasedLotAsync();
        var returnId = Guid.NewGuid();
        var body = s.Lots.Receipt("4", lot, null, "CUSTOMER_RETURN", "QUARANTINE");
        body["sourceModule"] = "MOD-0186";
        body["sourceType"] = "CUSTOMER_RETURN";
        body["sourceDocumentId"] = returnId.ToString();
        var tx = await s.Lots.PostOkAsync(body);
        var hold = await s.HoldBySourceAsync(tx);

        var lower = Assert.Single(await ListAsync(s, "MOD-0186", returnId.ToString("D")));
        Assert.Equal(S(hold, "holdId"), S(lower, "holdId"));
        Assert.Equal("CustomerReturn", S(lower, "source"));
        var upper = Assert.Single(await ListAsync(s, "MOD-0186", returnId.ToString("D").ToUpperInvariant()));    // K-4
        Assert.Equal(S(hold, "holdId"), S(upper, "holdId"));
    }

    // ── AC-3, AC-4 ───────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC3_another_tenants_holds_of_the_same_document_never_come_back_and_none_of_ours_is_an_empty_200()
    {
        var a = new QuarantineScenario(_factory);
        var b = new QuarantineScenario(_factory);
        var r1 = Guid.NewGuid().ToString("D");
        var theirs = Seed(b, "MOD-0186", "CUSTOMER_RETURN", r1);
        Assert.Single(await ListAsync(b, "MOD-0186", r1)); // B sees its own

        var (status, body) = await GetAsync($"sourceModule=MOD-0186&sourceDocumentId={r1}", a.Token);
        Assert.Equal(200, status);
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        Assert.Equal(0, body.GetArrayLength());
        Assert.DoesNotContain(theirs.Id.ToString("D"), body.GetRawText(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(theirs.HoldNumber, body.GetRawText(), StringComparison.Ordinal);

        var ours = Seed(a, "MOD-0186", "CUSTOMER_RETURN", r1);
        var item = Assert.Single(await ListAsync(a, "MOD-0186", r1));
        Assert.Equal(ours.Id.ToString("D"), S(item, "holdId"));
    }

    [Fact]
    public async Task AC4_another_company_of_the_tenant_and_a_deleted_hold_are_not_listed()
    {
        var s = new QuarantineScenario(_factory);
        var r1 = Guid.NewGuid().ToString("D");
        var ours = Seed(s, "MOD-0186", "CUSTOMER_RETURN", r1);
        var otherCompany = Seed(s, "MOD-0186", "CUSTOMER_RETURN", r1, legalEntity: Guid.NewGuid());
        var deleted = Seed(s, "MOD-0186", "CUSTOMER_RETURN", r1, deleted: true);

        var items = await ListAsync(s, "MOD-0186", r1);

        var item = Assert.Single(items);
        Assert.Equal(ours.Id.ToString("D"), S(item, "holdId"));
        Assert.DoesNotContain(items, i => S(i, "holdId") == otherCompany.Id.ToString("D"));
        Assert.DoesNotContain(items, i => S(i, "holdId") == deleted.Id.ToString("D"));
    }

    [Fact]
    public async Task AC4_a_company_with_only_a_deleted_hold_and_a_foreign_company_hold_gets_an_empty_list()
    {
        var s = new QuarantineScenario(_factory);
        var r1 = Guid.NewGuid().ToString("D");
        Seed(s, "MOD-0186", "CUSTOMER_RETURN", r1, legalEntity: Guid.NewGuid());
        Seed(s, "MOD-0186", "CUSTOMER_RETURN", r1, deleted: true);

        Assert.Empty(await ListAsync(s, "MOD-0186", r1));
    }

    // ── AC-5 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC5_by_source_is_its_own_route_getHold_still_answers_a_real_id_and_PATCH_by_source_stays_404()
    {
        var s = new QuarantineScenario(_factory);
        var lot = await s.ReleasedLotAsync();
        var (_, hold) = await s.HoldAsync("5", lot);
        var holdId = S(hold, "holdId");

        // a) by-source reaches listHoldsBySource: 200 + array (before this work: 404 QUARANTINE_HOLD_NOT_FOUND via holds/{holdId})
        var (status, body) = await GetAsync($"sourceModule=MOD-0186&sourceDocumentId={Guid.NewGuid():D}", s.Token);
        Assert.True(status == 200, $"{status} {body}");
        Assert.Equal(JsonValueKind.Array, body.ValueKind);

        // b) getHold unchanged: 200 + HoldDetail + ETag (the contract client checks the schema and the ETag)
        var (getStatus, detail, raw) = await s.SendAsync(HttpMethod.Get, $"/api/quarantine/holds/{holdId}");
        Assert.Equal(200, getStatus);
        Assert.Equal(holdId, S(detail, "holdId"));
        Assert.NotNull(raw.Headers.ETag);

        // c) PATCH holds/by-source keeps today's answer: updateHold, "by-source" is no hold id → 404 QUARANTINE_HOLD_NOT_FOUND
        var key = QuarantineScenario.Key("upd");
        var patched = await s.ExpectAsync(HttpMethod.Patch, Path, new { analysisNote = "x", idempotencyKey = key }, 404, key, "W/\"0\"");
        Assert.Equal("QUARANTINE_HOLD_NOT_FOUND", QuarantineScenario.Code(patched));
    }

    // ── AC-6 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC6_without_quarantine_holds_read_it_is_403_and_without_a_token_401()
    {
        var s = new QuarantineScenario(_factory);
        var r1 = Guid.NewGuid().ToString("D");
        Seed(s, "MOD-0186", "CUSTOMER_RETURN", r1);
        var query = $"sourceModule=MOD-0186&sourceDocumentId={r1}";

        var noRead = TestTokens.Mint(s.Tenant, s.Ledger.LegalEntity, s.Ledger.User,
            TestTokens.AllPermissions.Concat(QuarantineScenario.QuarantinePermissions.Where(p => p != "quarantine.holds.read")));
        var (forbidden, body403) = await GetAsync(query, noRead);
        Assert.True(forbidden == 403, $"{forbidden} {body403}");
        Assert.DoesNotContain(r1, body403.ValueKind == JsonValueKind.Undefined ? "" : body403.GetRawText(), StringComparison.Ordinal);

        var (anonymous, _) = await GetAsync(query, null);
        Assert.Equal(401, anonymous);

        var attribute = typeof(Diten.InventoryService.Api.Controllers.Quarantine.QuarantineController)
            .GetMethod(nameof(Diten.InventoryService.Api.Controllers.Quarantine.QuarantineController.ListHoldsBySource))!
            .GetCustomAttributes(typeof(Diten.InventoryService.Infrastructure.Authorization.HasPermissionAttribute), false)
            .Cast<Diten.InventoryService.Infrastructure.Authorization.HasPermissionAttribute>();
        Assert.Contains(attribute, a => a.Policy == "Permission:quarantine.holds.read");
    }

    // ── AC-7 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("sourceDocumentId=R1")]                                  // sourceModule missing
    [InlineData("sourceModule=MOD-0186")]                                // sourceDocumentId missing
    [InlineData(null)]                                                   // both missing
    [InlineData("sourceModule=&sourceDocumentId=")]                      // both empty
    [InlineData("sourceModule=%20%20&sourceDocumentId=%20")]             // both blank
    [InlineData("sourceModule=MOD-0186&sourceDocumentId=%20")]           // one blank
    [InlineData("sourceModule=MOD-0186&sourceDocumentId=LONG")]          // longer than 200
    [InlineData("sourceModule=LONG&sourceDocumentId=R1")]                // longer than 200
    public async Task AC7_a_missing_blank_or_too_long_parameter_is_400_INVALID_REQUEST_and_reads_nothing(string? query)
    {
        var s = new QuarantineScenario(_factory);
        Seed(s, "MOD-0186", "CUSTOMER_RETURN", "R1");
        Seed(s, "", "CUSTOMER_RETURN", "");                                // what an unvalidated blank read would find
        var longText = new string('x', 201);
        var q = query?.Replace("LONG", longText, StringComparison.Ordinal);

        var (status, body) = await GetAsync(q, s.Token);

        Assert.True(status == 400, $"{status} {body}");
        Assert.Equal("INVALID_REQUEST", QuarantineScenario.Code(body));
    }

    [Fact]
    public async Task AC7_exactly_200_characters_is_still_a_valid_query()
    {
        var s = new QuarantineScenario(_factory);
        var id = new string('d', 200);
        Seed(s, "MOD-0186", "CUSTOMER_RETURN", id);
        Assert.Single(await ListAsync(s, "MOD-0186", id));
    }

    // ── AC-8 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC8_at_most_200_oldest_first_ties_by_hold_number_and_every_status_including_Voided()
    {
        var s = new QuarantineScenario(_factory);
        var r1 = Guid.NewGuid().ToString("D");
        var t0 = new DateTimeOffset(2026, 1, 5, 8, 0, 0, TimeSpan.Zero);
        var prefix = $"KRN-2026-{Random.Shared.Next(1000, 9999)}";

        // the first ten share ONE EnteredAtUtc and are inserted in REVERSE number order (S9: only the HoldNumber tie-break puts them
        // back); among them a Voided, a Decided and a DecisionPending hold (BBB-9). The 201st hold is the newest.
        var holds = HoldsCollection();
        var tiedStatuses = new[] { HoldStatus.Voided, HoldStatus.Decided, HoldStatus.DecisionPending };
        var seeded = Enumerable.Range(1, 10).Reverse()
            .Select(n => Build(s, r1, t0, prefix + n.ToString("D3"), n <= 3 ? tiedStatuses[n - 1] : HoldStatus.Open)).ToList();
        for (var i = 0; i < 191; i++)
        {
            seeded.Add(Build(s, r1, t0.AddMinutes(i + 1), prefix + (100 + i).ToString("D3"), HoldStatus.Open));
        }

        holds.InsertMany(seeded);
        Assert.Equal(201, seeded.Count);

        var items = await ListAsync(s, "MOD-0186", r1);

        Assert.Equal(200, items.Count);
        Assert.Equal(Enumerable.Range(1, 10).Select(n => prefix + n.ToString("D3")), items.Take(10).Select(i => S(i, "holdNumber")));
        Assert.Equal(new[] { "Voided", "Decided", "DecisionPending" }, items.Take(3).Select(i => S(i, "status")));
        Assert.True(items[0].TryGetProperty("voided", out var voided) && voided.ValueKind == JsonValueKind.Object);
        var entered = items.Select(i => i.GetProperty("enteredAtUtc").GetDateTimeOffset()).ToList();
        Assert.Equal(entered.Order(), entered);
        Assert.Equal(prefix + "289", S(items[^1], "holdNumber"));
        Assert.DoesNotContain(items, i => S(i, "holdNumber") == prefix + "290"); // the newest (the 201st) is cut
    }

    private static QuarantineHold Build(QuarantineScenario s, string documentId, DateTimeOffset entered, string number, HoldStatus status)
    {
        var hold = new QuarantineHold
        {
            TenantId = s.Tenant, LegalEntityId = s.Ledger.LegalEntity, HoldNumber = number, ItemId = s.Ledger.Item, SkuId = s.Ledger.Sku,
            SkuLevel = s.Ledger.Level, WarehouseId = s.Ledger.Warehouse, LocationId = s.Ledger.LocationA, StockStatus = StockStatus.Quarantine,
            Quantity = 1m, BaseUomId = "EA", Source = HoldSource.CustomerReturn,
            SourceDocument = new HoldSourceDocument { Module = "MOD-0186", Type = "CUSTOMER_RETURN", Id = documentId, Number = "RMA-1" },
            EnteredAtUtc = entered, CreatedBy = s.Ledger.User, Status = status, DecidedAtUtc = status == HoldStatus.Decided ? entered.AddHours(1) : null
        };
        if (status == HoldStatus.Voided)
        {
            hold.Voided = new RecordVoid
            {
                AtUtc = entered.AddHours(1), Reason = VoidReason.SourceReversed, ReversalTransactionId = Guid.NewGuid().ToString("D"),
                ReversalTransactionNumber = "INV-REV-1", ReversedByUserId = s.Ledger.User
            };
        }

        return hold;
    }
}
