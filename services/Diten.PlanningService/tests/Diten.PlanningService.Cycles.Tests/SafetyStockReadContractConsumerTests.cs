using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.PlanningService.Api.Features.Mrp;
using Diten.PlanningService.Application.Features.Mrp;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace Diten.PlanningService.Cycles.Tests;

/// <summary>
/// MOD-0191 WP-MOD0191-DL1-TEST-GAPS G-5, consumer half (AC-S11, PP-1 condition 5; XMC-001 consent CCC-11, 2026-12-07:
/// this one new file only). The producer's draft contract
/// <c>services/Diten.SafetyStockService/contracts/drafts/safety-stock-read-v1.1.openapi.yaml</c> is read at test time; a
/// response instance is generated from its <c>EffectiveApprovedQuantity</c> schema (the draft carries no literal
/// <c>example</c>, so the instance is built from the schema's names, types, formats, enum and minimum — no copy of the
/// contract is kept here) and handed to MOD-0189's real <see cref="SafetyStockQuantityReader"/>: 200 → Found with every
/// field, 404 → NotFound, 503 → Unavailable, and dropping any required field → Unavailable. The producer half is
/// MOD-0191's <c>EffectiveReadProducerContractTests</c>, driven by the same schema.
/// </summary>
public sealed class SafetyStockReadContractConsumerTests
{
    private const string ContractPath = "services/Diten.SafetyStockService/contracts/drafts/safety-stock-read-v1.1.openapi.yaml";
    private static readonly DateOnly AsOf = new(2026, 10, 19);

    [Fact]
    public async Task AC_S11_Consumer_ContractInstance_IsFound_WithEveryField()
    {
        var schema = Schema.Read(Schema.Locate(ContractPath), "EffectiveApprovedQuantity");
        foreach (var source in schema.EnumValues("source"))
        {
            var instance = schema.Instance(AsOf, source);
            var result = await ReadAsync(HttpStatusCode.OK, new JsonObject { ["data"] = instance }.ToJsonString());

            Assert.Equal(MrpSafetyStockStatus.Found, result.Status);
            var value = result.Value!;
            Assert.Equal(instance["quantity"]!.GetValue<decimal>(), value.Quantity);
            Assert.Equal(instance["baseUomId"]!.GetValue<string>(), value.BaseUomId);
            Assert.Equal(Guid.Parse(instance["policyRevisionId"]!.GetValue<string>()), value.PolicyRevisionId);
            Assert.Equal(instance["effectiveFrom"]!.GetValue<string>(), value.EffectiveFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            Assert.Equal(instance["effectiveUntil"]!.GetValue<string>(), value.EffectiveUntil.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            Assert.Equal(instance["recordVersion"]!.GetValue<long>(), value.RecordVersion);
            Assert.Equal(source, value.Source);
        }
    }

    [Fact]
    public async Task AC_S11_Consumer_EveryRequiredContractFieldIsNeeded()
    {
        var schema = Schema.Read(Schema.Locate(ContractPath), "EffectiveApprovedQuantity");
        Assert.NotEmpty(schema.Required);
        foreach (var name in schema.Required)
        {
            var instance = schema.Instance(AsOf, schema.EnumValues("source")[0]);
            Assert.True(instance.Remove(name), name);
            var result = await ReadAsync(HttpStatusCode.OK, new JsonObject { ["data"] = instance }.ToJsonString());
            Assert.Equal((name, MrpSafetyStockStatus.Unavailable), (name, result.Status));
        }
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, MrpSafetyStockStatus.NotFound)]
    [InlineData(HttpStatusCode.ServiceUnavailable, MrpSafetyStockStatus.Unavailable)]
    public async Task AC_S11_Consumer_ContractStatuses_404IsNotFound_503IsUnavailable(HttpStatusCode status,
        MrpSafetyStockStatus expected)
    {
        var schema = Schema.Read(Schema.Locate(ContractPath), "EffectiveApprovedQuantity");
        Assert.True(schema.Responses.Contains(((int)status).ToString(CultureInfo.InvariantCulture)),
            $"the contract does not declare {(int)status}");
        Assert.Equal(expected, (await ReadAsync(status, "{}")).Status);
    }

    private static Task<MrpSafetyStockRead> ReadAsync(HttpStatusCode status, string body)
    {
        var tenant = Guid.NewGuid();
        var context = new DefaultHttpContext();
        context.Items["DemandPlanning.TenantId"] = tenant;
        context.Request.Headers.Authorization = "Bearer fixture";
        var reader = new SafetyStockQuantityReader(new Clients(_ => new HttpResponseMessage(status)
        {
            Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json")
        }), new HttpContextAccessor { HttpContext = context });
        return reader.ReadAsync(tenant, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), AsOf, CancellationToken.None);
    }

    private sealed class Clients(Func<HttpRequestMessage, HttpResponseMessage> reply) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(new Handler(reply)) { BaseAddress = new Uri("http://127.0.0.1:5069/") };
    }

    private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> reply) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(reply(request));
    }

    /// <summary>
    /// The <c>EffectiveApprovedQuantity</c> schema and the effective path's declared responses, read from the YAML draft.
    /// Only the subset the draft uses is understood; anything else in the schema block fails the test.
    /// </summary>
    private sealed record Schema(IReadOnlyList<string> Required,
        IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Properties, IReadOnlySet<string> Responses)
    {
        public static string Locate(string relative)
        {
            for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            {
                var candidate = Path.Combine(directory.FullName, relative);
                if (File.Exists(candidate)) return candidate;
            }
            throw new FileNotFoundException($"The contract draft {relative} was not found above {AppContext.BaseDirectory}.");
        }

        public static Schema Read(string file, string name)
        {
            var lines = File.ReadAllLines(file);
            var path = Array.FindIndex(lines, l => l == "  /policies/manual-quantities/effective:");
            Assert.True(path >= 0, "effective path not found");
            var responses = lines.Skip(path + 1).TakeWhile(l => l.Trim().Length == 0 || Indent(l) > 2)
                .SkipWhile(l => l.Trim() != "responses:").Skip(1)
                .Where(l => Indent(l) == 8 && l.Trim().StartsWith('\''))
                .Select(l => l.Trim()[1..4]).ToHashSet(StringComparer.Ordinal);
            var start = Array.FindIndex(lines, l => l == "  schemas:");
            Assert.True(start >= 0, "components.schemas not found");
            var head = Array.FindIndex(lines, start, l => l == $"    {name}:");
            Assert.True(head >= 0, $"schema {name} not found");
            var block = lines.Skip(head + 1).TakeWhile(l => l.Trim().Length == 0 || Indent(l) > 4)
                .Where(l => l.Trim().Length > 0).ToList();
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
            return new(required, properties, responses);
        }

        public IReadOnlyList<string> EnumValues(string property) => Sequence(Properties[property]["enum"]);

        /// <summary>A schema-conformant instance: uuid → new GUID, date → <paramref name="asOf"/>, enum → the given value,
        /// number / integer → the schema minimum + 1 (1 when none), other strings → "EA".</summary>
        public JsonObject Instance(DateOnly asOf, string enumValue)
        {
            var instance = new JsonObject();
            foreach (var (name, rules) in Properties)
            {
                var minimum = rules.TryGetValue("minimum", out var min) ? decimal.Parse(min, CultureInfo.InvariantCulture) : 0m;
                instance[name] = rules["type"] switch
                {
                    "number" => JsonValue.Create(minimum + 1.5m),
                    "integer" => JsonValue.Create((long)minimum + 1),
                    "string" when rules.TryGetValue("enum", out _) => JsonValue.Create(enumValue),
                    "string" when rules.TryGetValue("format", out var format) => JsonValue.Create(format switch
                    {
                        "uuid" => Guid.NewGuid().ToString("D"),
                        "date" => asOf.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        _ => throw new InvalidOperationException($"unsupported format {format}")
                    }),
                    "string" => JsonValue.Create("EA"),
                    var other => throw new InvalidOperationException($"unsupported type {other}")
                };
            }
            return instance;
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

        private static IReadOnlyList<string> Sequence(string text)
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
}
