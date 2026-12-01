using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Diten.ProcurementService.Api.Tests.Grn.Fu01;

/// <summary>
/// MOD-0142-FU01 §17 — the Gateway as the three GRN clients see it: one <see cref="HttpMessageHandler"/> that answers
/// INVENTORY <c>POST api/inventory/movements</c>, TRACE <c>POST / GET api/trace/lots</c> and LOCATION
/// <c>GET api/locations/{id}</c> (+ <c>/path</c>). The production HTTP clients run against it unchanged.
///
/// <para>INVENTORY is the fingerprint-checking fake the pack asks for — it follows INVENTORY's own rules, read from its code:
/// the same key with another request → 400 <c>IDEMPOTENCY_KEY_REUSED</c> (fingerprint members: <see cref="FingerprintFields"/>,
/// pinned to <c>RequestFingerprint.cs</c> by <c>GrnUpstreamClientTests</c>; dates compared as UTC ticks), the same key with the same
/// request → 200 replay; a REVERSAL must carry INVENTORY's envelope (<c>MOD-0173 / REVERSAL / original transactionId</c>) and
/// no direction, lot or serials (400 <c>INVALID_REQUEST</c>), a second reversal is 422 <c>ALREADY_REVERSED</c>; a receipt of an
/// <c>Active</c> serial is 422 <c>SERIAL_ALREADY_EXISTS</c>, the receipt's REVERSAL makes its serials <c>Consumed</c> and a
/// <c>Consumed</c> serial becomes <c>Active</c> on the next receipt.</para>
/// </summary>
public sealed class FakeUpstream : HttpMessageHandler
{
    /// <summary>The members of INVENTORY's request fingerprint (<c>RequestFingerprint.cs</c>, the always-present ones).</summary>
    public static readonly string[] FingerprintFields =
    [
        "idempotencyKey", "documentGroupId", "movementType", "movementReason", "itemId", "skuId", "skuLevel", "quantity", "uomId",
        "lotId", "serialIds", "fromWarehouseId", "fromLocationId", "fromStockStatus", "toWarehouseId", "toLocationId", "toStockStatus",
        "sourceModule", "sourceType", "sourceDocumentId", "sourceLineId", "sourceSystem", "transactionDate", "postingDate"
    ];

    public sealed record Call(
        int Number, string Method, string Path, string Query, string? IdempotencyKey, string? Authorization, string? LegalEntityId,
        string? CorrelationId, bool HasTenantHeader, string Body, JsonObject? Json)
    {
        public bool IsMovement => Method == "POST" && Path == "/api/inventory/movements";
        public bool IsCreateLot => Method == "POST" && Path == "/api/trace/lots";
        public bool IsListLots => Method == "GET" && Path == "/api/trace/lots";
        public bool IsLocation => Path.StartsWith("/api/locations/", StringComparison.Ordinal);
        public string? Text(string name) => Json?[name]?.GetValue<string>();
        public bool IsReversal => IsMovement && Text("movementType") == "REVERSAL";
        public bool IsReceipt => IsMovement && Text("movementType") == "GOODS_RECEIPT_PO";
    }

    public sealed record Movement(string TransactionId, string Key, JsonObject Body)
    {
        public bool Reversed { get; set; }
        public bool IsReceipt => Body["movementType"]!.GetValue<string>() == "GOODS_RECEIPT_PO";
    }

    public sealed record Lot(string LotId, string LotNumber, string SkuId, string SkuLevel, string? ManufacturerLot = null);

    public sealed record Location(string Status, bool IsStockable, Guid LegalEntityId, string WarehouseId);

    private sealed record Rule(Func<Call, bool> Match, Func<Call, HttpResponseMessage?> Respond, bool AfterProcessing)
    {
        public int Remaining { get; set; }
    }

    private readonly object _gate = new();
    private readonly List<Rule> _rules = new();
    private readonly List<(Func<Call, bool> Match, TaskCompletionSource Entered, TaskCompletionSource Release)> _holds = new();
    private readonly Dictionary<string, (string Fingerprint, string TransactionId)> _movementKeys = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (string Body, string LotId)> _lotKeys = new(StringComparer.Ordinal);
    private int _sequence;

    public List<Call> Calls { get; } = new();

    /// <summary>Upstream calls and (through the harness) repository writes, in the order they happened.</summary>
    public List<string> Journal { get; } = new();

    public List<Movement> Ledger { get; } = new();
    public List<Lot> Lots { get; } = new();
    public Dictionary<string, Location> Locations { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> Serials { get; } = new(StringComparer.Ordinal);
    public HashSet<string> LotControlledSkus { get; } = new(StringComparer.Ordinal);
    public HashSet<string> QualityLockedTransactions { get; } = new(StringComparer.Ordinal);
    public HashSet<string> InactiveLocations { get; } = new(StringComparer.Ordinal);

    /// <summary>Runs right before a call is answered (move the clock, look at the record…).</summary>
    public Func<Call, Task>? BeforeEach { get; set; }

    public IReadOnlyList<Call> Movements => Snapshot().Where(c => c.IsMovement).ToList();
    public IReadOnlyList<Call> Since(int callCount) => Snapshot().Skip(callCount).ToList();
    public int CallCount { get { lock (_gate) { return Calls.Count; } } }

    /// <summary>Receipts INVENTORY holds that no REVERSAL undid — the net stock effect.</summary>
    public IReadOnlyList<Movement> OpenReceipts { get { lock (_gate) { return Ledger.Where(m => m.IsReceipt && !m.Reversed).ToList(); } } }

    public List<Call> Snapshot() { lock (_gate) { return Calls.ToList(); } }

    public void Log(string entry) { lock (_gate) { Journal.Add(entry); } }

    /// <summary>Answer the next <paramref name="times"/> matching calls with <paramref name="respond"/> INSTEAD of processing them.</summary>
    public void Script(Func<Call, bool> match, Func<Call, HttpResponseMessage?> respond, int times = 1)
    {
        lock (_gate) { _rules.Add(new Rule(match, respond, AfterProcessing: false) { Remaining = times }); }
    }

    /// <summary>Process the next matching call normally (the movement IS stored), then answer with <paramref name="respond"/> — a lost answer.</summary>
    public void ScriptAfterProcessing(Func<Call, bool> match, Func<Call, HttpResponseMessage?> respond, int times = 1)
    {
        lock (_gate) { _rules.Add(new Rule(match, respond, AfterProcessing: true) { Remaining = times }); }
    }

    /// <summary>The next matching call waits: <c>Entered</c> completes when it arrives, it continues when <c>Release</c> is completed.</summary>
    public (Task Entered, TaskCompletionSource Release) Hold(Func<Call, bool> match)
    {
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (_gate) { _holds.Add((match, entered, release)); }
        return (entered.Task, release);
    }

    public static HttpResponseMessage Error(int status, string? code, string? recordNumber = null)
    {
        if (code is null)
        {
            return new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent(string.Empty) };
        }

        var error = new JsonObject { ["code"] = code, ["message"] = code };
        if (recordNumber is not null)
        {
            error["details"] = new JsonObject { ["recordNumber"] = recordNumber };
        }

        return Json(status, new JsonObject { ["error"] = error, ["contractVersion"] = "v1" });
    }

    public static HttpResponseMessage Json(int status, JsonNode body)
        => new((HttpStatusCode)status) { Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json") };

    public Lot AddLot(string lotNumber, string skuId, string skuLevel = "Lsku", string? manufacturerLot = null)
    {
        lock (_gate)
        {
            var lot = new Lot($"lot-{Lots.Count + 1:000}", lotNumber, skuId, skuLevel, manufacturerLot);
            Lots.Add(lot);
            return lot;
        }
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var text = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        JsonObject? json = null;
        try
        {
            json = string.IsNullOrWhiteSpace(text) ? null : JsonNode.Parse(text) as JsonObject;
        }
        catch (JsonException)
        {
        }

        Call call;
        (Func<Call, bool> Match, TaskCompletionSource Entered, TaskCompletionSource Release)? hold = null;
        lock (_gate)
        {
            call = new Call(
                ++_sequence, request.Method.Method, request.RequestUri!.AbsolutePath, request.RequestUri.Query,
                Header(request, "Idempotency-Key"), Header(request, "Authorization"), Header(request, "X-Legal-Entity-Id"),
                Header(request, "X-Correlation-Id"), request.Headers.Contains("X-Tenant-Id"), text, json);
            Calls.Add(call);
            Journal.Add($"http {call.Method} {call.Path}");
            var index = _holds.FindIndex(h => h.Match(call));
            if (index >= 0)
            {
                hold = _holds[index];
                _holds.RemoveAt(index);
            }
        }

        if (BeforeEach is not null)
        {
            await BeforeEach(call);
        }

        if (hold is { } held)
        {
            held.Entered.TrySetResult();
            await held.Release.Task.WaitAsync(TimeSpan.FromSeconds(30), cancellationToken);
        }

        Rule? rule;
        lock (_gate)
        {
            rule = _rules.FirstOrDefault(r => r.Remaining > 0 && r.Match(call));
            if (rule is not null)
            {
                rule.Remaining--;
            }
        }

        if (rule is { AfterProcessing: false })
        {
            return rule.Respond(call) ?? throw new HttpRequestException("connection lost (scripted)");
        }

        HttpResponseMessage answer;
        lock (_gate)
        {
            answer = Route(call);
        }

        if (rule is { AfterProcessing: true })
        {
            answer.Dispose();
            return rule.Respond(call) ?? throw new HttpRequestException("connection lost after processing (scripted)");
        }

        return answer;
    }

    private HttpResponseMessage Route(Call call)
    {
        if (call.IsMovement)
        {
            return PostMovement(call);
        }

        if (call.IsCreateLot)
        {
            return CreateLot(call);
        }

        if (call.IsListLots)
        {
            return ListLots(call);
        }

        if (call.Method == "GET" && call.IsLocation)
        {
            return GetLocation(call);
        }

        return Error(404, "NOT_FOUND");
    }

    // ── INVENTORY ───────────────────────────────────────────────────────────────────────────────────────────────────

    private HttpResponseMessage PostMovement(Call call)
    {
        var body = call.Json;
        if (body is null || call.IdempotencyKey is null || body["idempotencyKey"]?.GetValue<string>() != call.IdempotencyKey)
        {
            return Error(400, "INVALID_REQUEST");
        }

        var scopedKey = call.LegalEntityId + "|" + call.IdempotencyKey;
        var fingerprint = Fingerprint(body);
        if (_movementKeys.TryGetValue(scopedKey, out var known))
        {
            return known.Fingerprint == fingerprint
                ? Json(200, new JsonObject { ["transactionId"] = known.TransactionId, ["idempotentReplay"] = true, ["contractVersion"] = "v1" })
                : Error(400, "IDEMPOTENCY_KEY_REUSED");
        }

        var type = body["movementType"]?.GetValue<string>();
        var serials = (body["serialIds"] as JsonArray)?.Select(s => s!.GetValue<string>()).ToList() ?? new List<string>();
        if (type == "REVERSAL")
        {
            if (body["sourceModule"]?.GetValue<string>() != "MOD-0173" || body["sourceType"]?.GetValue<string>() != "REVERSAL"
                || new[] { "fromWarehouseId", "fromLocationId", "fromStockStatus", "toWarehouseId", "toLocationId", "toStockStatus", "lotId", "serialIds" }
                    .Any(body.ContainsKey))
            {
                return Error(400, "INVALID_REQUEST");
            }

            var original = Ledger.FirstOrDefault(m => m.TransactionId == body["sourceDocumentId"]?.GetValue<string>());
            if (original is null || new[] { "itemId", "skuId", "skuLevel", "quantity", "uomId" }
                    .Any(f => original.Body[f]?.ToJsonString() != body[f]?.ToJsonString()))
            {
                return Error(400, "INVALID_REQUEST");
            }

            if (original.Reversed)
            {
                return Error(422, "ALREADY_REVERSED");
            }

            if (QualityLockedTransactions.Contains(original.TransactionId))
            {
                return Error(422, "REVERSAL_QUALITY_RECORD_LOCKED", "QR-" + original.TransactionId);
            }

            if (InactiveLocations.Contains(original.Body["toLocationId"]!.GetValue<string>()))
            {
                return Error(422, "UNKNOWN_LOCATION");
            }

            original.Reversed = true;
            foreach (var serial in (original.Body["serialIds"] as JsonArray)?.Select(s => s!.GetValue<string>()) ?? [])
            {
                Serials[serial] = "Consumed";
            }
        }
        else
        {
            if (body["toWarehouseId"] is null || body["toLocationId"] is null || body.ContainsKey("lotNumber"))
            {
                return Error(400, "INVALID_REQUEST");
            }

            if (InactiveLocations.Contains(body["toLocationId"]!.GetValue<string>()))
            {
                return Error(422, "UNKNOWN_LOCATION");
            }

            var lotId = body["lotId"]?.GetValue<string>();
            if (LotControlledSkus.Contains(body["skuId"]!.GetValue<string>()) && lotId is null)
            {
                return Error(422, "LOT_REQUIRED");
            }

            if (lotId is not null && Lots.All(l => l.LotId != lotId))
            {
                return Error(422, "UNKNOWN_LOT");
            }

            if (serials.Any(s => Serials.TryGetValue(s, out var status) && status == "Active"))
            {
                return Error(422, "SERIAL_ALREADY_EXISTS");
            }

            foreach (var serial in serials)
            {
                Serials[serial] = "Active";
            }
        }

        var transactionId = Guid.NewGuid().ToString("D");
        Ledger.Add(new Movement(transactionId, call.IdempotencyKey, (JsonObject)body.DeepClone()));
        _movementKeys[scopedKey] = (fingerprint, transactionId);
        var answer = new JsonObject { ["transactionId"] = transactionId, ["idempotentReplay"] = false, ["contractVersion"] = "v1" };
        if (body["lotId"] is { } lot)
        {
            answer["balanceSnapshot"] = new JsonObject { ["lotId"] = lot.GetValue<string>() };
        }

        return Json(201, answer);
    }

    /// <summary>INVENTORY's canonical request: the fingerprint members by name; dates as UTC ticks, quantity as a number.</summary>
    private static string Fingerprint(JsonObject body)
    {
        var canonical = new SortedDictionary<string, string?>(StringComparer.Ordinal);
        foreach (var field in FingerprintFields)
        {
            var value = body[field];
            canonical[field] = field switch
            {
                "transactionDate" or "postingDate" when value is not null
                    => DateTimeOffset.Parse(value.GetValue<string>(), CultureInfo.InvariantCulture).UtcTicks.ToString(CultureInfo.InvariantCulture),
                "quantity" when value is not null
                    => decimal.Parse(value.GetValue<string>(), CultureInfo.InvariantCulture).ToString("G29", CultureInfo.InvariantCulture),
                _ => value?.ToJsonString()
            };
        }

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(canonical))));
    }

    // ── TRACE ───────────────────────────────────────────────────────────────────────────────────────────────────────

    private HttpResponseMessage CreateLot(Call call)
    {
        var body = call.Json;
        if (body is null || call.IdempotencyKey is null)
        {
            return Error(400, "INVALID_REQUEST");
        }

        var scopedKey = call.LegalEntityId + "|" + call.IdempotencyKey;
        var canonical = body.ToJsonString();
        if (_lotKeys.TryGetValue(scopedKey, out var known))
        {
            return known.Body == canonical ? Json(200, LotJson(Lots.Single(l => l.LotId == known.LotId))) : Error(400, "IDEMPOTENCY_KEY_REUSED");
        }

        var number = body["lotNumber"]!.GetValue<string>().Trim().ToUpperInvariant();
        var skuId = body["skuId"]!.GetValue<string>();
        var skuLevel = body["skuLevel"]!.GetValue<string>();
        if (!LotControlledSkus.Contains(skuId))
        {
            return Error(422, "PRODUCT_NOT_LOT_CONTROLLED");
        }

        // The business key is tenant-wide: SKU (id + level) + normalized lot number. The 409 names no lot.
        if (Lots.Any(l => l.LotNumber == number && l.SkuId == skuId && l.SkuLevel == skuLevel))
        {
            return Error(409, "LOT_ALREADY_EXISTS");
        }

        var lot = new Lot($"lot-{Lots.Count + 1:000}", number, skuId, skuLevel);
        Lots.Add(lot);
        _lotKeys[scopedKey] = (canonical, lot.LotId);
        return Json(201, LotJson(lot));
    }

    private HttpResponseMessage ListLots(Call call)
    {
        var query = call.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Split('=', 2)).ToDictionary(p => p[0], p => Uri.UnescapeDataString(p.Length > 1 ? p[1] : string.Empty), StringComparer.Ordinal);
        var q = query.GetValueOrDefault("q") ?? string.Empty;
        IEnumerable<Lot> matches = Lots.Where(l =>
            l.LotNumber.Contains(q, StringComparison.OrdinalIgnoreCase) || (l.ManufacturerLot?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false));
        if (query.TryGetValue("skuId", out var skuId))
        {
            matches = matches.Where(l => l.SkuId == skuId);
        }

        if (query.TryGetValue("skuLevel", out var skuLevel))
        {
            matches = matches.Where(l => l.SkuLevel == skuLevel);
        }

        var all = matches.ToList();
        var page = int.Parse(query.GetValueOrDefault("page") ?? "1", CultureInfo.InvariantCulture);
        var size = int.Parse(query.GetValueOrDefault("pageSize") ?? all.Count.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        var items = new JsonArray(all.Skip((page - 1) * size).Take(size).Select(l => (JsonNode?)LotJson(l)).ToArray());
        return Json(200, new JsonObject { ["items"] = items, ["total"] = all.Count, ["page"] = page, ["pageSize"] = size, ["contractVersion"] = "v1" });
    }

    private static JsonObject LotJson(Lot lot) => new()
    {
        ["lotId"] = lot.LotId, ["lotNumber"] = lot.LotNumber, ["skuId"] = lot.SkuId, ["skuLevel"] = lot.SkuLevel,
        ["manufacturerLot"] = lot.ManufacturerLot, ["status"] = "Draft", ["contractVersion"] = "v1"
    };

    // ── LOCATION ────────────────────────────────────────────────────────────────────────────────────────────────────

    private HttpResponseMessage GetLocation(Call call)
    {
        var rest = call.Path["/api/locations/".Length..];
        var isPath = rest.EndsWith("/path", StringComparison.Ordinal);
        var id = Uri.UnescapeDataString(isPath ? rest[..^"/path".Length] : rest);
        if (!Locations.TryGetValue(id, out var location))
        {
            return Error(404, "UNKNOWN_LOCATION");
        }

        if (isPath)
        {
            return Json(200, new JsonObject
            {
                ["locationId"] = id,
                ["path"] = new JsonArray(
                    new JsonObject { ["type"] = "Site", ["id"] = "site-1", ["code"] = "S1" },
                    new JsonObject { ["type"] = "Warehouse", ["id"] = location.WarehouseId, ["code"] = "WH" },
                    new JsonObject { ["type"] = "Bin", ["id"] = id, ["code"] = "BIN" }),
                ["contractVersion"] = "v1"
            });
        }

        return Json(200, new JsonObject
        {
            ["locationId"] = id, ["code"] = "BIN", ["name"] = "Bin", ["type"] = "Bin", ["legalEntityId"] = location.LegalEntityId.ToString("D"),
            ["status"] = location.Status, ["isStockable"] = location.IsStockable, ["contractVersion"] = "v1"
        });
    }

    private static string? Header(HttpRequestMessage request, string name)
        => request.Headers.TryGetValues(name, out var values) ? values.FirstOrDefault() : null;
}
