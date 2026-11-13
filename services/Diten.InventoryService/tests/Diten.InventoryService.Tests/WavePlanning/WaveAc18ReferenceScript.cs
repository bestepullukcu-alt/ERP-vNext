using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Tests.Warehouse;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using Xunit;
using Xunit.Abstractions;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 AC-18 — the EVIDENCE script (pack §16 AC-18, F-14; WP-0180-DL2 §0 item 5). It is NOT a guard and keeps NO reference copy: it creates
/// an outbound through the REAL MOD-0178 API in a warehouse that is not wave managed — once with no wave setting, once with the setting written
/// <c>waveManaged = false</c> — and prints the SHA-256 of what MOD-0178 produced (the create answer, the stored outbound, its timeline, its pick
/// tasks and their timeline), with ids, times and the scenario's random codes replaced by tokens in their order of appearance. The slice
/// record compares the value printed BEFORE X-1…X-5 with the value printed after them; the guard of "MOD-0178's default behaviour is unchanged"
/// is MOD-0178's own unchanged test files. With <c>WAVE_AC18_OUT</c> set the normalized text is also written to that file.
/// </summary>
public sealed partial class WaveAc18ReferenceScript : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;
    private readonly ITestOutputHelper _output;

    public WaveAc18ReferenceScript(WaveApiFactory factory, ITestOutputHelper output)
    {
        _factory = factory;
        _output = output;
    }

    [Fact]
    public async Task AC18_reference_output_of_an_outbound_in_a_warehouse_that_is_not_wave_managed()
    {
        var text = new StringBuilder();
        text.AppendLine("## no wave setting").AppendLine(await RunAsync(writeSetting: false));
        text.AppendLine("## wave setting waveManaged = false").AppendLine(await RunAsync(writeSetting: true));

        var normalized = text.ToString().Replace("\r\n", "\n");
        var sha = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized))).ToLowerInvariant();
        _output.WriteLine("AC-18 reference sha256 " + sha);
        if (Environment.GetEnvironmentVariable("WAVE_AC18_OUT") is { Length: > 0 } path)
        {
            File.WriteAllText(path, normalized, new UTF8Encoding(false));
            File.WriteAllText(path + ".sha256", sha, new UTF8Encoding(false));
        }

        Assert.Equal(64, sha.Length);
    }

    /// <summary>Fixture F-S2 of MOD-0178 (L1 30 EA on bin B, L2 50 EA on bin A), a 60 EA outbound: two allocations, two pick tasks.</summary>
    private async Task<string> RunAsync(bool writeSetting)
    {
        var s = await new OutboundScenario(_factory).ReadyAsync();
        _factory.TrackWaveTenant(s.Tenant);
        if (writeSetting)
        {
            var key = "wav-" + Guid.NewGuid().ToString("N");
            var body = new Dictionary<string, object?>
            {
                ["idempotencyKey"] = key, ["waveManaged"] = false, ["riskMinutesBeforeCutoff"] = 90, ["riskProgressPercent"] = 70,
                ["pendingTaskMinutes"] = 30, ["reason"] = "AC-18 referans kosusu"
            };
            using var response = await s.P.W.Send(HttpMethod.Post, $"/api/warehouse/waves/settings/{s.Warehouse:D}/update", body, key, "W/\"0\"",
                s.TokenFor("warehouse.waves.settings.configure"));
            Assert.True((int)response.StatusCode == 200, await response.Content.ReadAsStringAsync());
        }

        var l1 = s.Lot("2027-01-31");
        var l2 = s.Lot("2027-03-31");
        await s.ReceiveAsync(30, s.A02, l1);
        await s.ReceiveAsync(50, s.A01, l2);
        var requestBody = s.Body(s.Line(60, orderLineId: "SO-1/1"));
        var answer = await WarehouseScenario.Expect(s.CreateAsync(requestBody), 201);
        var id = OutboundScenario.Id(answer);

        var tasks = s.PickTasks(id).OrderBy(t => t["AllocSeq"].AsInt32).ThenBy(t => t["Number"].AsString, StringComparer.Ordinal).ToList();
        var taskOrder = tasks.Select((t, i) => (Id: t["_id"].ToString()!, i)).ToDictionary(x => x.Id, x => x.i);
        var taskEvents = s.P.W.Stored(WarehouseCollections.TaskEvents).Where(e => taskOrder.ContainsKey(e["TaskId"].ToString()!))
            .OrderBy(e => taskOrder[e["TaskId"].ToString()!]).ThenBy(e => e["Seq"].AsInt32).ToList();

        var settings = new JsonWriterSettings { OutputMode = JsonOutputMode.RelaxedExtendedJson, Indent = true, NewLineChars = "\n" };
        var raw = new StringBuilder();
        raw.AppendLine("# answer").AppendLine(JsonSerializer.Serialize(answer, new JsonSerializerOptions { WriteIndented = true }));
        raw.AppendLine("# outbound").AppendLine(s.StoredOutbound(id).ToJson(settings));
        raw.AppendLine("# outbound events");
        foreach (var e in s.OutboundEvents(id)) raw.AppendLine(e.ToJson(settings));
        raw.AppendLine("# pick tasks");
        foreach (var t in tasks) raw.AppendLine(t.ToJson(settings));
        raw.AppendLine("# pick task events");
        foreach (var e in taskEvents) raw.AppendLine(e.ToJson(settings));

        // the scenario's own random texts: location codes, lot numbers, the request key
        var random = _factory.Collection("inventory_locations").Find(new BsonDocument("TenantId", s.Tenant.ToString())).ToList()
            .Select(l => l["Code"].AsString)
            .Concat(_factory.Collection("trace_lots").Find(new BsonDocument("TenantId", s.Tenant.ToString())).ToList().Select(l => l["LotNumber"].AsString))
            .Append((string)requestBody["idempotencyKey"]!)
            .Distinct(StringComparer.Ordinal).OrderByDescending(v => v.Length).ToList();
        return Normalize(raw.ToString(), random);
    }

    private static string Normalize(string text, IReadOnlyList<string> randomTexts)
    {
        var tokens = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        string Token(string prefix, string value)
        {
            if (!tokens.TryGetValue(prefix + ":" + value, out var token))
            {
                token = $"<{prefix}{tokens.Keys.Count(k => k.StartsWith(prefix + ":", StringComparison.Ordinal)) + 1}>";
                tokens[prefix + ":" + value] = token;
            }

            return token;
        }

        text = text.Replace("\r\n", "\n");
        if (randomTexts.Count > 0)
        {
            var pattern = string.Join("|", randomTexts.Select(Regex.Escape));
            text = Regex.Replace(text, pattern, m => Token("text", m.Value));
        }

        text = Guid36().Replace(text, m => Token("id", m.Value));
        text = Hex64().Replace(text, "<hash>");
        text = Guid32().Replace(text, m => Token("hex", m.Value));
        text = IsoTime().Replace(text, "<time>");
        return text;
    }

    [GeneratedRegex("[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}")]
    private static partial Regex Guid36();

    [GeneratedRegex("(?<![0-9a-fA-F])[0-9a-fA-F]{64}(?![0-9a-fA-F])")]
    private static partial Regex Hex64();

    [GeneratedRegex("(?<![0-9a-fA-F])[0-9a-fA-F]{32}(?![0-9a-fA-F])")]
    private static partial Regex Guid32();

    [GeneratedRegex(@"\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?(Z|[+-]\d{2}:\d{2})?")]
    private static partial Regex IsoTime();
}
