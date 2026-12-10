using System.Globalization;
using System.Net;
using System.Text.Json;
using Diten.SafetyStockService.Application;
using MongoDB.Driver;
using Xunit;
using static Diten.SafetyStockService.Read.Tests.K1Series;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>
/// WP-MOD0191-DL1-TEST-GAPS G-5, producer half (AC-S11, PP-1 condition 5): the REAL effective read response of an
/// <c>Active</c> record (real host, T-6 guarded, real replica set) is validated against the
/// <c>EffectiveApprovedQuantity</c> schema of <c>contracts/drafts/safety-stock-read-v1.1.openapi.yaml</c> — read from that
/// file at test time (names, types, formats, required, enum, minimum), no copy of the contract in the test. Approved-only →
/// 404; broken integrity → 503 (DL-2 semantics). The consumer half is MOD-0189's
/// <c>SafetyStockReadContractConsumerTests</c> (CCC-11), driven by the same schema.
/// </summary>
public sealed class EffectiveReadProducerContractTests
{
    internal const string ContractPath = "services/Diten.SafetyStockService/contracts/drafts/safety-stock-read-v1.1.openapi.yaml";
    private static readonly DateOnly Monday = new(2026, 10, 19);
    private static readonly DateOnly Sunday = new(2026, 10, 25);
    private static ManualClock Noon() => new(new DateTimeOffset(2026, 10, 20, 12, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task AC_S11_Producer_ActiveRecord_RealResponseMatchesTheContractSchema()
    {
        var schema = ContractSchema.Read(ContractSchema.Locate(ContractPath), "EffectiveApprovedQuantity");
        Assert.Equal(7, schema.Properties.Count);
        var context = PolicyMutationMongoTests.Context();
        var series = await StartAsync(context, Noon());
        var approved = await series.ApprovedAsync(Monday, Sunday, 12.5m);
        Assert.Equal(ManualQuantityStatus.Updated, (await series.ActivateAsync(approved, series.Author)).Status);
        using var host = new Dl1GapHost(Noon(), context);

        var (status, body) = await host.SendAsync(HttpMethod.Get, Path(series), Reader(series), series.Company);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(new[] { "data" }, body.EnumerateObject().Select(p => p.Name).ToArray());
        var data = body.GetProperty("data");
        schema.Validate(data);
        Assert.Equal("Manual", data.GetProperty("source").GetString());
        Assert.Equal((12.5m, "EA", approved.PolicyRevisionId, "2026-10-19", "2026-10-25", 4L),
            (data.GetProperty("quantity").GetDecimal(), data.GetProperty("baseUomId").GetString(),
             data.GetProperty("policyRevisionId").GetGuid(), data.GetProperty("effectiveFrom").GetString(),
             data.GetProperty("effectiveUntil").GetString(), data.GetProperty("recordVersion").GetInt64()));
    }

    [Fact]
    public async Task AC_S11_Producer_ApprovedOnlyIs404_BrokenIntegrityIs503()
    {
        var context = PolicyMutationMongoTests.Context();
        var approvedOnly = await StartAsync(context, Noon());
        await approvedOnly.ApprovedAsync(Monday, Sunday);
        var broken = await StartAsync(context, Noon());
        var record = await broken.ApprovedAsync(Monday, Sunday);
        Assert.Equal(ManualQuantityStatus.Updated, (await broken.ActivateAsync(record, broken.Author)).Status);
        using var host = new Dl1GapHost(Noon(), context);
        Assert.Equal(HttpStatusCode.OK, (await host.SendAsync(HttpMethod.Get, Path(broken), Reader(broken), broken.Company)).Status);

        Assert.Equal(HttpStatusCode.NotFound,
            (await host.SendAsync(HttpMethod.Get, Path(approvedOnly), Reader(approvedOnly), approvedOnly.Company)).Status);

        // Integrity fault injected by the test (not a seed): the activation trail row of the Active record disappears.
        Assert.Equal(1, (await context.Audit.DeleteOneAsync(a => a.TenantId == broken.Tenant.ToString("D") &&
            a.RevisionId == record.Id.ToString("D") && a.Operation == "safety-stock.manual-quantity-activated")).DeletedCount);
        Assert.Equal(HttpStatusCode.ServiceUnavailable,
            (await host.SendAsync(HttpMethod.Get, Path(broken), Reader(broken), broken.Company)).Status);
    }

    private static string Path(K1Series series) => $"{Dl1GapHost.Route}/manual-quantities/effective" +
        $"?skuId={series.Sku:D}&warehouseId={series.Warehouse:D}&asOf=2026-10-21";

    private static string Reader(K1Series series) =>
        Dl1GapHost.Token(series.Tenant, Guid.NewGuid(), Dl1GapHost.ReviewerPermissions);
}

/// <summary>
/// One object schema of the OpenAPI draft, read from the YAML file itself. Only the subset the draft uses is understood
/// (block mappings, flow mappings <c>{ k: v }</c>, flow sequences <c>[a, b]</c>); anything else in the schema block fails
/// the test instead of being ignored.
/// </summary>
internal sealed record ContractSchema(IReadOnlyList<string> Required,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Properties)
{
    public static string Locate(string relative)
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = System.IO.Path.Combine(directory.FullName, relative);
            if (File.Exists(candidate)) return candidate;
        }
        throw new FileNotFoundException($"The contract draft {relative} was not found above {AppContext.BaseDirectory}.");
    }

    public static ContractSchema Read(string file, string name)
    {
        var lines = File.ReadAllLines(file);
        var start = Array.FindIndex(lines, l => l == "  schemas:");
        Assert.True(start >= 0, "components.schemas not found");
        var head = Array.FindIndex(lines, start, l => l == $"    {name}:");
        Assert.True(head >= 0, $"schema {name} not found");
        var block = lines.Skip(head + 1).TakeWhile(l => l.Trim().Length == 0 || Indent(l) > 4).Where(l => l.Trim().Length > 0)
            .ToList();
        string? type = null;
        var required = new List<string>();
        var properties = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
        Dictionary<string, string>? current = null;
        var inProperties = false;
        foreach (var line in block)
        {
            var (key, value) = Split(line.Trim());
            switch (Indent(line))
            {
                case 6:
                    inProperties = key == "properties";
                    if (key == "type") type = value;
                    else if (key == "required") required.AddRange(Sequence(value));
                    else Assert.True(inProperties, $"unsupported schema key '{key}'");
                    break;
                case 8 when inProperties:
                    current = value.Length == 0 ? new Dictionary<string, string>() : Flow(value);
                    properties.Add(key, current);
                    break;
                case 10 when inProperties && current is not null:
                    current.Add(key, value);
                    break;
                default:
                    Assert.Fail($"unsupported schema line '{line}'");
                    break;
            }
        }
        Assert.Equal("object", type);
        return new(required, properties);
    }

    /// <summary>Exact property set, required present, and each value's type / format / enum / minimum / minLength.</summary>
    public void Validate(JsonElement value)
    {
        Assert.Equal(JsonValueKind.Object, value.ValueKind);
        Assert.Equal(Properties.Keys.OrderBy(k => k, StringComparer.Ordinal),
            value.EnumerateObject().Select(p => p.Name).OrderBy(k => k, StringComparer.Ordinal));
        foreach (var name in Required) Assert.True(value.TryGetProperty(name, out _), $"required '{name}' missing");
        foreach (var (name, rules) in Properties)
        {
            var field = value.GetProperty(name);
            switch (rules["type"])
            {
                case "number":
                    Assert.Equal(JsonValueKind.Number, field.ValueKind);
                    break;
                case "integer":
                    Assert.Equal(JsonValueKind.Number, field.ValueKind);
                    Assert.True(field.TryGetInt64(out _), $"'{name}' is not an int64");
                    break;
                case "string":
                    Assert.Equal(JsonValueKind.String, field.ValueKind);
                    var text = field.GetString()!;
                    if (rules.TryGetValue("format", out var format))
                        Assert.True(format switch
                        {
                            "uuid" => Guid.TryParseExact(text, "D", out _),
                            "date" => DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _),
                            _ => throw new InvalidOperationException($"unsupported format {format}")
                        }, $"'{name}' is not a {format}");
                    if (rules.TryGetValue("minLength", out var length))
                        Assert.True(text.Length >= int.Parse(length, CultureInfo.InvariantCulture), $"'{name}' too short");
                    if (rules.TryGetValue("enum", out var values))
                        Assert.Contains(text, Sequence(values));
                    break;
                default:
                    throw new InvalidOperationException($"unsupported type {rules["type"]}");
            }
            if (rules.TryGetValue("minimum", out var minimum))
                Assert.True(field.GetDecimal() >= decimal.Parse(minimum, CultureInfo.InvariantCulture), $"'{name}' below minimum");
        }
    }

    private static int Indent(string line) => line.Length - line.TrimStart(' ').Length;

    private static (string Key, string Value) Split(string text)
    {
        var colon = text.IndexOf(':');
        Assert.True(colon > 0, $"not a mapping line '{text}'");
        return (text[..colon].Trim(), text[(colon + 1)..].Trim());
    }

    private static Dictionary<string, string> Flow(string text)
    {
        Assert.True(text.StartsWith('{') && text.EndsWith('}'), $"not a flow mapping '{text}'");
        return TopLevel(text[1..^1]).Select(Split).ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
    }

    internal static IReadOnlyList<string> Sequence(string text)
    {
        Assert.True(text.StartsWith('[') && text.EndsWith(']'), $"not a flow sequence '{text}'");
        return TopLevel(text[1..^1]).ToList();
    }

    private static IEnumerable<string> TopLevel(string text)
    {
        var depth = 0;
        var start = 0;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] is '[' or '{') depth++;
            else if (text[i] is ']' or '}') depth--;
            else if (text[i] == ',' && depth == 0)
            {
                yield return text[start..i].Trim();
                start = i + 1;
            }
        }
        if (text[start..].Trim().Length > 0) yield return text[start..].Trim();
    }
}
