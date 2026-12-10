using System.Reflection;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Diten.InventoryService.Application.Features.Warehouse;
using Diten.InventoryService.Infrastructure.Authorization;
using Diten.InventoryService.Tests.TestInfrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;
using YamlDotNet.Serialization;

namespace Diten.InventoryService.Tests.Warehouse;

/// <summary>
/// MOD-0178 CT freeze step (pack §19.7, AC-60) — the frozen <c>wms-bundle.openapi.yaml</c> itself:
/// <list type="bullet">
/// <item>its outbound part is WAREHOUSE-OUTBOUND 1.0.0 (Q-06 superset rule): the 1.0.0 file (kept as the fixture
/// <c>wms-bundle-v1.0.0.openapi.yaml</c>) path-for-path and schema-for-schema EQUAL to <c>warehouse-outbound.openapi.yaml</c>; the current
/// file equal but for the proposal §2.3 optional members (its single list) and the S2 methods on the two frozen path items;</item>
/// <item>1.1.0 is additive over 1.0.0 (nothing of 1.0.0 removed or changed but the named widenings); both compared as the frozen
/// fixtures <c>wms-bundle-v1.0.0</c> / <c>wms-bundle-v1.1.0.openapi.yaml</c>;</item>
/// <item>1.2.0 (MOD-0180 wave members, pack r11 §5.1 X-8 / CT-1) is additive over the 1.1.0 fixture; both compared as the frozen fixtures
/// <c>wms-bundle-v1.1.0</c> / <c>wms-bundle-v1.2.0.openapi.yaml</c>;</item>
/// <item>1.3.0 (MOD-0178-FU01 DL-2 customerRef, pack §8.7 / AC-21) is additive over the 1.2.0 fixture, and WAREHOUSE-OUTBOUND 1.1.0 (the same CT
/// step) is additive over its 1.0.0 fixture <c>warehouse-outbound-v1.0.0.openapi.yaml</c> with exactly the same superset members;</item>
/// <item>1.4.0 (MOD-0182 DL-3 scan-session gate, MOD-0182 pack r9 §5.1 X-2 / X-14, CCC-33 / CCC-35 / CCC-36) is additive over the 1.3.0 fixture
/// <c>wms-bundle-v1.3.0.openapi.yaml</c>: three BARCODE_SESSION_* codes BORROWED from MOD-0182 on the two confirmations, descriptions only;</item>
/// <item>the operations are the routes the warehouse controllers serve, with their permission keys;</item>
/// <item>JSON null is admitted at exactly the two named §8.23 members (rule 4 exception) and nowhere else in the WMS part.</item>
/// </list>
/// </summary>
public sealed class WmsBundleContractTests
{
    private static string FixtureV10Path
        => Path.Combine(RepoPaths.ServiceRoot, "tests", "Diten.InventoryService.Tests", "Contract", "Fixtures", "wms-bundle-v1.0.0.openapi.yaml");

    /// <summary>The 1.0.0 file as frozen by the CT step (commit 3adf141da), LF line ends — the 1.1.0 comparison base.</summary>
    private const string FrozenV10Sha256 = "3d60be9bd2427a689a05545a65c1032503f727110750acd5f5b788d038056a2c";

    private static string FixtureV11Path
        => Path.Combine(RepoPaths.ServiceRoot, "tests", "Diten.InventoryService.Tests", "Contract", "Fixtures", "wms-bundle-v1.1.0.openapi.yaml");

    /// <summary>The 1.1.0 file as frozen (commits aff1cb49e + f46906485; taken at bc067110b), LF line ends — the 1.2.0 comparison base.</summary>
    private const string FrozenV11Sha256 = "20be50d5f4778376e1d1f58d93a435f2dcbddf51cf8c0e3c837115566c6ef3f0";

    private static string FixtureV12Path
        => Path.Combine(RepoPaths.ServiceRoot, "tests", "Diten.InventoryService.Tests", "Contract", "Fixtures", "wms-bundle-v1.2.0.openapi.yaml");

    /// <summary>The 1.2.0 file as frozen (taken at 98a5bb2c9), LF line ends — the 1.3.0 comparison base.</summary>
    private const string FrozenV12Sha256 = "16e8c4836dcd5c57bc45bcf8ccf977f667234818e6042bf87d581fa7c7f1eedb";

    private static string FixtureV13Path
        => Path.Combine(RepoPaths.ServiceRoot, "tests", "Diten.InventoryService.Tests", "Contract", "Fixtures", "wms-bundle-v1.3.0.openapi.yaml");

    /// <summary>The 1.3.0 file as frozen (commit 2a1ce1c85, taken at the MVP-1 line ee02dfe11), LF line ends — the 1.4.0 comparison base.</summary>
    private const string FrozenV13Sha256 = "5bec13fbaeb0eff913798ff67c37352be482d63044fd23f0743d52d63381bc50";

    /// <summary>
    /// The MOD-0182 codes WMS-BUNDLE 1.4.0 BORROWS (CCC-35 a: catalogue group <c>reused-barcode</c>, not <c>WarehouseErrorCodes</c>, never copied).
    /// <c>BARCODE_SESSION_INVALID</c> is a <c>BarcodeErrorCodes</c> constant since MOD-0182 DL-1; the other two come with the MOD-0182 DL-3 code
    /// (pack §8.15) — named here until it lands, the test stays green afterwards without an edit (DL-3 may not touch this directory, AC-41).
    /// </summary>
    private static readonly string[] BorrowedBarcodeCodes = ["BARCODE_SESSION_REQUIRED", "BARCODE_SESSION_INVALID", "BARCODE_SESSION_CONSUMED"];

    private static readonly string[] BarcodeDl3Pending = ["BARCODE_SESSION_REQUIRED", "BARCODE_SESSION_CONSUMED"];
    private static readonly string[] GatedConfirmations = ["confirmPutawayTask", "confirmPickTask"];

    /// <summary>
    /// Served routes the CT single-writer step has not frozen yet (route → key): MOD-0178-FU02 DL-1's layout view (FU02 pack §15, K-2 / Y-2).
    /// <see cref="Every_served_warehouse_route_is_an_operation_with_its_permission_key"/> turns red when the contract gains one of them.
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string> ContractStepPending = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["GET /api/warehouse/layout-view"] = WarehousePermissions.LayoutViewRead
    };

    private static string OutboundFixtureV10Path
        => Path.Combine(RepoPaths.ServiceRoot, "tests", "Diten.InventoryService.Tests", "Contract", "Fixtures", "warehouse-outbound-v1.0.0.openapi.yaml");

    /// <summary>WAREHOUSE-OUTBOUND 1.0.0 as frozen (the MVP-6 baseline hash, e.g. docs/records/audits/2026-09/mod-0183-readiness-and-acceptance-check-2026-09-15.md),
    /// LF line ends — the WAREHOUSE-OUTBOUND 1.1.0 comparison base and the WMS-BUNDLE 1.0.0 equality partner.</summary>
    private const string FrozenOutboundV10Sha256 = "2389ce2064570812b8f7efda249af0c1d261f21841443bd88414eda8fb72ba6c";

    /// <summary>MOD-0178-FU01 DL-2 (pack §4.1a / §8.7): the WAREHOUSE-OUTBOUND 1.1.0 = WMS-BUNDLE 1.3.0 superset members.</summary>
    private static readonly (string Schema, string[] Members)[] Fu01Superset =
    [
        ("OutboundShipment", ["customerRef", "customerAddressId"]),
        ("Address", ["countryName", "cityRef", "district", "districtRef"])
    ];

    /// <summary>The schemas, responses and paths WAREHOUSE-OUTBOUND 1.0.0 defines (copied unchanged into WMS-BUNDLE).</summary>
    private static readonly string[] OutboundSchemas =
        ["Decimal", "SkuLevel", "OutboundStatus", "Address", "OutboundLine", "Package", "OutboundShipment", "OutboundShipmentReadyEvent", "Error"];

    /// <summary>Proposal §2.3 — the single list of the 1.1.0 optional members (Package.contents and SkuLevel Item are NOT in it) + §7 eventId.</summary>
    private static readonly (string Schema, string[] Members)[] Section23 =
    [
        ("OutboundShipment", ["outboundNumber", "legalEntityId"]),
        ("OutboundLine", ["lotId", "fromWarehouseId", "fromLocationId", "stockStatus", "reservationId", "fefoBypassReason"]),
        ("OutboundShipmentReadyEvent", ["eventId", "tenantId", "legalEntityId", "outboundNumber"])
    ];

    private static JsonObject Load(string path)
    {
        var raw = new DeserializerBuilder().Build().Deserialize<object>(File.ReadAllText(path));
        return (JsonObject)JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(raw))!;
    }

    private static JsonObject Current => Load(ContractSchemas.WmsContractPath);

    private static JsonObject Outbound => Load(RepoPaths.Contract("warehouse-outbound.openapi.yaml"));

    private static readonly string[] CustomerCodes =
        [WarehouseErrorCodes.CustomerNotFound, WarehouseErrorCodes.CustomerNotActive, WarehouseErrorCodes.CustomerDirectoryUnavailable];

    private static string Sha256(string path)
        => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(File.ReadAllText(path).Replace("\r\n", "\n"))))
            .ToLowerInvariant();

    [Fact]
    public void The_contract_is_WMS_BUNDLE_1_4_0_frozen_owned_by_MOD_0178()
    {
        var file = Current;
        var info = file["info"]!;
        Assert.Equal("WMS-BUNDLE", info["title"]!.GetValue<string>());
        Assert.Equal("1.4.0", info["version"]!.GetValue<string>());
        Assert.Equal("warehouse-outbound.openapi.yaml 1.1.0", info["x-superset-of"]!.GetValue<string>());
        Assert.Equal("FROZEN", info["x-status"]!.GetValue<string>());
        Assert.Equal("MOD-0178", info["x-owner"]!.GetValue<string>());
        Assert.Equal("Diten.InventoryService", info["x-owner-service"]!.GetValue<string>());
        Assert.Equal("control-tower", info["x-authored-by"]!.GetValue<string>());
        Assert.Equal("3.1.0", file["openapi"]!.GetValue<string>());
        Assert.Equal(WarehouseContract.BasePath, file["servers"]![0]!["url"]!.GetValue<string>());
        var changelog = info["x-changelog"]!.AsArray().Select(v => v!.GetValue<string>()).ToList();
        Assert.Equal(5, changelog.Count);
        Assert.StartsWith("1.0.0 — CT freeze of S1", changelog[0], StringComparison.Ordinal);
        Assert.StartsWith("1.1.0 — additive", changelog[1], StringComparison.Ordinal);
        Assert.StartsWith("1.2.0 — additive", changelog[2], StringComparison.Ordinal);
        Assert.StartsWith("1.3.0 — additive (MOD-0178-FU01 DL-2 customerRef", changelog[3], StringComparison.Ordinal);
        Assert.StartsWith("1.4.0 — additive (MOD-0182 DL-3 scan-session gate", changelog[4], StringComparison.Ordinal);
        Assert.Contains("1.3.0 (MOD-0178-FU01 DL-2 customerRef", info["description"]!.GetValue<string>(), StringComparison.Ordinal);
        Assert.Contains("1.4.0 (MOD-0182 DL-3 scan-session gate", info["description"]!.GetValue<string>(), StringComparison.Ordinal);

        var outbound = Outbound["info"]!;
        Assert.Equal("WAREHOUSE-OUTBOUND", outbound["title"]!.GetValue<string>());
        Assert.Equal("1.1.0", outbound["version"]!.GetValue<string>());
        Assert.Equal("FROZEN", outbound["x-status"]!.GetValue<string>());
        Assert.Equal("MOD-0178", outbound["x-owner"]!.GetValue<string>());
        Assert.Equal("control-tower", outbound["x-authored-by"]!.GetValue<string>());
        var outboundChangelog = outbound["x-changelog"]!.AsArray().Select(v => v!.GetValue<string>()).ToList();
        Assert.Equal(2, outboundChangelog.Count);
        Assert.StartsWith("1.1.0 — additive (MOD-0178-FU01 DL-2", outboundChangelog[1], StringComparison.Ordinal);
    }

    [Fact]
    public void The_v1_0_fixture_is_the_1_0_0_file_byte_for_byte()
    {
        Assert.Equal(FrozenV10Sha256, Sha256(FixtureV10Path));
        var fixture = Load(FixtureV10Path);
        Assert.Equal("1.0.0", fixture["info"]!["version"]!.GetValue<string>());
        Assert.Equal("FROZEN", fixture["info"]!["x-status"]!.GetValue<string>());
    }

    [Fact]
    public void The_v1_1_fixture_is_the_1_1_0_file_byte_for_byte()
    {
        Assert.Equal(FrozenV11Sha256, Sha256(FixtureV11Path));
        var fixture = Load(FixtureV11Path);
        Assert.Equal("1.1.0", fixture["info"]!["version"]!.GetValue<string>());
        Assert.Equal("FROZEN", fixture["info"]!["x-status"]!.GetValue<string>());
    }

    [Fact]
    public void The_v1_2_fixture_is_the_1_2_0_file_byte_for_byte()
    {
        Assert.Equal(FrozenV12Sha256, Sha256(FixtureV12Path));
        var fixture = Load(FixtureV12Path);
        Assert.Equal("1.2.0", fixture["info"]!["version"]!.GetValue<string>());
        Assert.Equal("FROZEN", fixture["info"]!["x-status"]!.GetValue<string>());
    }

    [Fact]
    public void The_v1_3_fixture_is_the_1_3_0_file_byte_for_byte()
    {
        Assert.Equal(FrozenV13Sha256, Sha256(FixtureV13Path));
        var fixture = Load(FixtureV13Path);
        Assert.Equal("1.3.0", fixture["info"]!["version"]!.GetValue<string>());
        Assert.Equal("FROZEN", fixture["info"]!["x-status"]!.GetValue<string>());
    }

    [Fact]
    public void The_warehouse_outbound_v1_0_fixture_is_the_1_0_0_file_byte_for_byte()
    {
        Assert.Equal(FrozenOutboundV10Sha256, Sha256(OutboundFixtureV10Path));
        var fixture = Load(OutboundFixtureV10Path);
        Assert.Equal("1.0.0", fixture["info"]!["version"]!.GetValue<string>());
        Assert.Equal("FROZEN", fixture["info"]!["x-status"]!.GetValue<string>());
    }

    /// <summary>
    /// AC-60 / Q-06 "uyum testi": the outbound part of WMS-BUNDLE 1.0.0 is WAREHOUSE-OUTBOUND 1.0.0 path-for-path (every method, parameter, response,
    /// status code, example) and schema-for-schema (every property, type, enum value, required list) — compared as data.
    /// </summary>
    [Fact]
    public void The_1_0_0_outbound_part_equals_WAREHOUSE_OUTBOUND_1_0_0()
    {
        var outbound = Load(OutboundFixtureV10Path);
        var wms = Load(FixtureV10Path);
        Assert.Equal("1.0.0", outbound["info"]!["version"]!.GetValue<string>());
        Assert.Equal(["/outbound-shipments", "/outbound-shipments/{outboundId}"], outbound["paths"]!.AsObject().Select(p => p.Key).ToArray());
        foreach (var (path, item) in outbound["paths"]!.AsObject())
            Assert.True(JsonNode.DeepEquals(item, wms["paths"]![path]), $"path {path} differs from WAREHOUSE-OUTBOUND 1.0.0");
        Assert.Equal(OutboundSchemas, outbound["components"]!["schemas"]!.AsObject().Select(s => s.Key).ToArray());
        foreach (var (name, schema) in outbound["components"]!["schemas"]!.AsObject())
            Assert.True(JsonNode.DeepEquals(schema, wms["components"]!["schemas"]![name]), $"schema {name} differs from WAREHOUSE-OUTBOUND 1.0.0");
        foreach (var (name, response) in outbound["components"]!["responses"]!.AsObject())
            Assert.True(JsonNode.DeepEquals(response, wms["components"]!["responses"]![name]), $"response {name} differs from WAREHOUSE-OUTBOUND 1.0.0");
        Assert.True(JsonNode.DeepEquals(outbound["components"]!["securitySchemes"], wms["components"]!["securitySchemes"]));
        Assert.True(JsonNode.DeepEquals(outbound["servers"], wms["servers"]));
        Assert.True(JsonNode.DeepEquals(outbound["security"], wms["security"]));
    }

    /// <summary>
    /// The current file's outbound part: the current WAREHOUSE-OUTBOUND (1.1.0 — 1.0.0 + the FU01 superset members, present and optional in both
    /// files) + exactly the proposal §2.3 optional members (none of them required;
    /// <c>Package</c> and <c>SkuLevel</c> untouched — <c>contents</c> / <c>Item</c> are "next contract version"), the event's correlationId a UUID,
    /// the list example's outboundId a UUID, and the S2 methods (POST on the list path, PUT on the detail path). Any other changed path,
    /// parameter, property, type, enum value, required list or status code turns this red.
    /// </summary>
    [Fact]
    public void The_current_outbound_part_is_WAREHOUSE_OUTBOUND_1_0_0_plus_the_section_2_3_members_only()
    {
        var outbound = Outbound;
        var wms = Current;
        foreach (var (path, item) in outbound["paths"]!.AsObject())
        {
            var mine = (JsonObject)wms["paths"]![path]!.DeepClone();
            Assert.Equal(path == "/outbound-shipments" ? ["get", "post"] : ["get", "put"], mine.Select(m => m.Key).ToArray());
            mine.Remove(path == "/outbound-shipments" ? "post" : "put");
            var example = mine["get"]!["responses"]!["200"]!["content"]!["application/json"]!.AsObject();
            if (path == "/outbound-shipments")
            {
                Assert.Matches("^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$", example["example"]!["items"]![0]!["outboundId"]!.GetValue<string>());
                example.Remove("example");
                ((JsonObject)item!["get"]!["responses"]!["200"]!["content"]!["application/json"]!).Remove("example");
            }

            Assert.True(JsonNode.DeepEquals(item, mine), $"path {path} differs from WAREHOUSE-OUTBOUND 1.0.0 beyond the 1.1.0 additions");
        }

        foreach (var (schema, members) in Fu01Superset)
        foreach (var file in new[] { outbound, wms })
        {
            Assert.All(members, m => Assert.True(file["components"]!["schemas"]![schema]!["properties"]!.AsObject().ContainsKey(m), $"{schema}.{m} (FU01) missing"));
            Assert.All(members, m => Assert.DoesNotContain(m, file["components"]!["schemas"]![schema]!["required"]!.AsArray().Select(r => r!.GetValue<string>())));
        }

        var schemas = (JsonObject)wms["components"]!["schemas"]!.DeepClone();
        foreach (var (schema, members) in Section23)
        {
            var properties = schemas[schema]!["properties"]!.AsObject();
            Assert.All(members, m => Assert.True(properties.ContainsKey(m), $"{schema}.{m} (§2.3) missing"));
            Assert.All(members, m => Assert.DoesNotContain(m, schemas[schema]!["required"]!.AsArray().Select(r => r!.GetValue<string>())));
            foreach (var m in members) properties.Remove(m);
        }

        Assert.Equal("uuid", schemas["OutboundShipmentReadyEvent"]!["properties"]!["correlationId"]!["format"]!.GetValue<string>());
        schemas["OutboundShipmentReadyEvent"]!["properties"]!["correlationId"]!.AsObject().Remove("format");
        foreach (var (name, schema) in outbound["components"]!["schemas"]!.AsObject())
            Assert.True(JsonNode.DeepEquals(schema, schemas[name]), $"schema {name} differs from WAREHOUSE-OUTBOUND 1.0.0 beyond §2.3");
        Assert.True(JsonNode.DeepEquals(outbound["components"]!["responses"]!["UnknownOutbound"], wms["components"]!["responses"]!["UnknownOutbound"]));
    }

    /// <summary>
    /// 1.1.0 is additive over the 1.0.0 fixture: every member of 1.0.0 is still there with the same value. Allowed: new keys (paths, methods,
    /// schemas, properties, responses, extensions) except a NEW constraint keyword on an existing schema; enum lists and x- lists only grow at
    /// their end; descriptions / summaries / examples are free text. Named exceptions (pick kind, 1.1.0): the task number and postingKey
    /// patterns admit PCK / wms:pck; OutboundShipmentReadyEvent.correlationId gains format uuid (§2.3).
    /// </summary>
    [Fact]
    public void The_1_1_0_change_is_additive_over_1_0_0()
    {
        var before = Load(FixtureV10Path);
        var after = Load(FixtureV11Path);
        var allowed = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["$.components.schemas.WarehouseTaskMembers.properties.number.pattern"] = "^[A-Z]{2,5}-(PUT|PCK)-\\d{6,}$",
            ["$.components.schemas.TaskConfirmation.properties.postingKey.pattern"] = "^wms:(put|pck):[0-9a-f-]{36}:[1-9][0-9]*$",
            ["$.components.schemas.OutboundShipmentReadyEvent.properties.correlationId.format"] = "uuid",
            ["$.info.version"] = "1.1.0"
        };
        var problems = new List<string>();
        Compare(before, after, "$", allowed, problems);
        Assert.True(problems.Count == 0, string.Join("\n", problems));
        Assert.Equal(1, after["info"]!["x-changelog"]!.AsArray().Count - before["info"]!["x-changelog"]!.AsArray().Count);
    }

    /// <summary>
    /// 1.2.0 (MOD-0180 pack r11 §5.1 X-8 / X-7, CT-1) is additive over the 1.1.0 fixture under the same rules as above. Named changes: only
    /// info.version and one more x-changelog entry (descriptions are free text). Named growth: listPickTasks gains the optional waveId query
    /// parameter appended at the end of its parameter list. The X-8 members are there, optional and never required.
    /// </summary>
    [Fact]
    public void The_1_2_0_change_is_additive_over_1_1_0()
    {
        var before = Load(FixtureV11Path);
        var after = Load(FixtureV12Path);
        var allowed = new Dictionary<string, string>(StringComparer.Ordinal) { ["$.info.version"] = "1.2.0" };
        var growing = new HashSet<string>(StringComparer.Ordinal) { "$.paths./pick-tasks.get.parameters" };
        var problems = new List<string>();
        Compare(before, after, "$", allowed, problems, growing);
        Assert.True(problems.Count == 0, string.Join("\n", problems));
        Assert.Equal(1, after["info"]!["x-changelog"]!.AsArray().Count - before["info"]!["x-changelog"]!.AsArray().Count);

        var schemas = after["components"]!["schemas"]!;
        foreach (var (schema, member, target) in new[]
                 {
                     ("WarehouseTaskMembers", "wave", "WaveRef"), ("OutboundPickTask", "wave", "WaveRef"),
                     ("OutboundShipmentView", "pickIssuance", "PickIssuance")
                 })
        {
            Assert.Equal($"#/components/schemas/{target}", schemas[schema]!["properties"]![member]!["$ref"]!.GetValue<string>());
            Assert.DoesNotContain(member, schemas[schema]!["required"]!.AsArray().Select(r => r!.GetValue<string>()));
        }

        Assert.Equal(["PickTasksIssued", "PickTasksWithdrawn"],
            schemas["OutboundEventKind"]!["enum"]!.AsArray().Select(v => v!.GetValue<string>()).Skip(15).ToArray());
        var parameters = after["paths"]!["/pick-tasks"]!["get"]!["parameters"]!.AsArray();
        Assert.Equal(before["paths"]!["/pick-tasks"]!["get"]!["parameters"]!.AsArray().Count + 1, parameters.Count);
        Assert.Equal("waveId", parameters[^1]!["name"]!.GetValue<string>());
        Assert.Equal("false", parameters[^1]!["required"]!.GetValue<string>());
        Assert.Contains("waveSequence", parameters.Single(p => p!["name"]?.GetValue<string>() == "orderBy")!["schema"]!["enum"]!.AsArray()
            .Select(v => v!.GetValue<string>()));
    }

    /// <summary>
    /// 1.3.0 (MOD-0178-FU01 DL-2, pack §4.1a / §8.7, AC-21 / AC-23) is additive over the 1.2.0 fixture under the same rules. Named changes:
    /// info.version, info.x-superset-of (WAREHOUSE-OUTBOUND 1.1.0) and one more x-changelog entry. The new members are there, optional and never
    /// required; a stored customerRef is a lower-case GUID; the three codes are appended to the create / update x-error-codes; the update gains
    /// 422 and 503; preview gets no customer code (it never calls CRM). Since 1.4.0 both sides are the frozen fixtures (1.2.0 → 1.3.0).
    /// </summary>
    [Fact]
    public void The_1_3_0_change_is_additive_over_1_2_0()
    {
        var before = Load(FixtureV12Path);
        var after = Load(FixtureV13Path);
        var allowed = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["$.info.version"] = "1.3.0",
            ["$.info.x-superset-of"] = "warehouse-outbound.openapi.yaml 1.1.0"
        };
        var problems = new List<string>();
        Compare(before, after, "$", allowed, problems);
        Assert.True(problems.Count == 0, string.Join("\n", problems));
        Assert.Equal(1, after["info"]!["x-changelog"]!.AsArray().Count - before["info"]!["x-changelog"]!.AsArray().Count);

        var schemas = after["components"]!["schemas"]!;
        foreach (var (schema, members) in new (string, string[])[]
                 {
                     ("CreateOutboundShipmentRequest", ["customerRef", "customerAddressId"]),
                     ("PreviewOutboundAllocationRequest", ["customerRef", "customerAddressId"]),
                     ("UpdateOutboundShipmentRequest", ["customerRef", "customerAddressId", "removeCustomerRef"]),
                     ("OutboundShipmentView", ["customerRef", "customerAddressId"]),
                     ("OutboundShipment", ["customerRef", "customerAddressId"]),
                     ("ShipToAddressInput", ["countryName", "cityRef", "district", "districtRef"]),
                     ("ShipToAddress", ["countryName", "cityRef", "district", "districtRef"]),
                     ("Address", ["countryName", "cityRef", "district", "districtRef"])
                 })
        {
            var properties = schemas[schema]!["properties"]!.AsObject();
            Assert.All(members, m => Assert.True(properties.ContainsKey(m), $"{schema}.{m} (1.3.0) missing"));
            Assert.All(members, m => Assert.DoesNotContain(m, schemas[schema]!["required"]!.AsArray().Select(r => r!.GetValue<string>())));
        }

        Assert.Equal("boolean", schemas["UpdateOutboundShipmentRequest"]!["properties"]!["removeCustomerRef"]!["type"]!.GetValue<string>());
        Assert.Empty(ContractSchemas.ValidateWms("CustomerRefValue", "\"3c9a1f2e-7b4d-4e61-9a2c-5d8e0f1a2b3c\""));
        Assert.NotEmpty(ContractSchemas.ValidateWms("CustomerRefValue", "\"3C9A1F2E-7B4D-4E61-9A2C-5D8E0F1A2B3C\""));
        Assert.Empty(ContractSchemas.ValidateWms("CustomerRefInput", "\"3C9A1F2E-7B4D-4E61-9A2C-5D8E0F1A2B3C\""));
        Assert.NotEmpty(ContractSchemas.ValidateWms("CustomerAddressIdValue", "\"\""));
        Assert.NotEmpty(ContractSchemas.ValidateWms("CustomerAddressIdValue", $"\"{new string('a', 101)}\""));

        var catalogue = after["components"]!["x-error-codes"]!.AsObject();
        Assert.Equal(["422", "422", "503"], CustomerCodes.Select(c => catalogue[c]!["status"]!.GetValue<string>()).ToArray());
        AssertListed(CustomerCodes, "createOutboundShipment", "updateOutboundShipment");
        var preview = Operation(after, "previewOutboundAllocation");
        Assert.All(CustomerCodes, c => Assert.DoesNotContain(c, preview["x-error-codes"]!.AsArray().Select(v => v!.GetValue<string>())));
        var update = Operation(after, "updateOutboundShipment");
        foreach (var status in new[] { "422", "503" })
            Assert.Equal("#/components/responses/WmsError", update["responses"]![status]!["$ref"]!.GetValue<string>());
        var create = Operation(after, "createOutboundShipment")["x-error-codes"]!.AsArray().Select(v => v!.GetValue<string>()).ToArray();
        Assert.Equal(CustomerCodes, create[^3..]);
    }

    /// <summary>
    /// 1.4.0 (MOD-0182 DL-3 scan-session gate, MOD-0182 pack r9 §5.1 X-2 / X-14; CCC-33 / CCC-35 / CCC-36) is additive over the 1.3.0 fixture under
    /// the same rules. Named changes: info.version and one more x-changelog entry; x-superset-of stays WAREHOUSE-OUTBOUND 1.1.0. The three
    /// borrowed codes are appended at the END of confirmPutawayTask's and confirmPickTask's x-error-codes (no other operation lists them), the
    /// catalogue gains the group <c>reused-barcode</c>, and the scanRef members of TaskConfirmation / ConfirmPutawayTaskRequest /
    /// ConfirmPickTaskRequest carry the <c>scan-session:</c> prefix rule as a description — their member sets do not change (no request member).
    /// </summary>
    [Fact]
    public void The_1_4_0_change_is_additive_over_1_3_0()
    {
        var before = Load(FixtureV13Path);
        var after = Current;
        var allowed = new Dictionary<string, string>(StringComparer.Ordinal) { ["$.info.version"] = "1.4.0" };
        var problems = new List<string>();
        Compare(before, after, "$", allowed, problems);
        Assert.True(problems.Count == 0, string.Join("\n", problems));
        Assert.Equal(1, after["info"]!["x-changelog"]!.AsArray().Count - before["info"]!["x-changelog"]!.AsArray().Count);
        Assert.Equal("warehouse-outbound.openapi.yaml 1.1.0", after["info"]!["x-superset-of"]!.GetValue<string>());

        foreach (var id in GatedConfirmations)
        {
            var b = Operation(before, id)["x-error-codes"]!.AsArray().Select(v => v!.GetValue<string>()).ToArray();
            var a = Operation(after, id)["x-error-codes"]!.AsArray().Select(v => v!.GetValue<string>()).ToArray();
            Assert.Equal([.. b, .. BorrowedBarcodeCodes], a);
            Assert.Equal("#/components/responses/WmsError", Operation(after, id)["responses"]!["422"]!["$ref"]!.GetValue<string>());
        }

        var schemas = after["components"]!["schemas"]!;
        foreach (var schema in new[] { "TaskConfirmation", "ConfirmPutawayTaskRequest", "ConfirmPickTaskRequest" })
        {
            Assert.Equal(before["components"]!["schemas"]![schema]!["properties"]!.AsObject().Select(p => p.Key),
                schemas[schema]!["properties"]!.AsObject().Select(p => p.Key));
            Assert.Contains("scan-session:", schemas[schema]!["properties"]!["scanRef"]!["description"]!.GetValue<string>(), StringComparison.Ordinal);
        }

        Assert.Null(before["components"]!["x-error-codes"]!["reused-barcode"]);
        Assert.NotNull(after["components"]!["x-error-codes"]!["reused-barcode"]);
    }

    /// <summary>
    /// CCC-35 (a): the MOD-0182 codes are BORROWED, not copied — the catalogue group <c>reused-barcode</c> holds exactly the three
    /// <c>BARCODE_SESSION_*</c> codes, each 422 with source MOD-0182; none is a <c>WarehouseErrorCodes</c> or <c>InventoryErrorCodes</c> constant;
    /// each is a <c>BarcodeErrorCodes</c> constant or one of the two the MOD-0182 DL-3 code adds; only the two gated confirmations list them.
    /// </summary>
    [Fact]
    public void The_borrowed_barcode_codes_are_MOD_0182_codes_and_are_not_copied()
    {
        static string[] Constants(Type type) => type.GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string)).Select(f => (string)f.GetRawConstantValue()!).ToArray();

        var borrowed = Current["components"]!["x-error-codes"]!["reused-barcode"]!.AsObject();
        Assert.Equal(BorrowedBarcodeCodes, borrowed.Select(c => c.Key).ToArray());
        var barcode = Constants(typeof(Diten.InventoryService.Application.Features.Barcode.BarcodeErrorCodes));
        string[] warehouse = [.. WarehouseErrorCodes.All, .. Constants(typeof(WarehouseErrorCodes))];
        var inventory = Constants(typeof(Diten.InventoryService.Application.Common.InventoryErrorCodes));
        foreach (var (code, entry) in borrowed)
        {
            Assert.Equal("422", entry!["status"]!.GetValue<string>());
            Assert.Equal("MOD-0182", entry["source"]!.GetValue<string>());
            Assert.False(string.IsNullOrWhiteSpace(entry["meaning"]!.GetValue<string>()));
            Assert.True(barcode.Contains(code) || BarcodeDl3Pending.Contains(code), $"{code} is neither a BarcodeErrorCodes constant nor a named MOD-0182 DL-3 code");
            Assert.DoesNotContain(code, warehouse);
            Assert.DoesNotContain(code, inventory);
        }

        var listing = Current["paths"]!.AsObject()
            .SelectMany(p => p.Value!.AsObject().Where(o => o.Value is JsonObject { } op && op["operationId"] is not null).Select(o => o.Value!.AsObject()))
            .Where(op => (op["x-error-codes"]?.AsArray().Select(c => c!.GetValue<string>()) ?? []).Intersect(BorrowedBarcodeCodes).Any())
            .Select(op => op["operationId"]!.GetValue<string>()).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(GatedConfirmations.Order(StringComparer.Ordinal), listing);
    }

    /// <summary>
    /// WAREHOUSE-OUTBOUND 1.1.0 (the same CT step, superset rule) is additive over its 1.0.0 fixture: only info.version changes (and an
    /// x-changelog appears); OutboundShipment and Address gain exactly the FU01 superset members, optional; paths and the event are untouched.
    /// </summary>
    [Fact]
    public void WAREHOUSE_OUTBOUND_1_1_0_is_additive_over_1_0_0_with_the_FU01_members_only()
    {
        var before = Load(OutboundFixtureV10Path);
        var after = Outbound;
        var problems = new List<string>();
        Compare(before, after, "$", new Dictionary<string, string>(StringComparer.Ordinal) { ["$.info.version"] = "1.1.0" }, problems);
        Assert.True(problems.Count == 0, string.Join("\n", problems));
        Assert.True(JsonNode.DeepEquals(before["paths"], after["paths"]), "WAREHOUSE-OUTBOUND paths changed");
        var oldSchemas = before["components"]!["schemas"]!.AsObject();
        var newSchemas = (JsonObject)after["components"]!["schemas"]!.DeepClone();
        Assert.Equal(oldSchemas.Select(s => s.Key).ToArray(), newSchemas.Select(s => s.Key).ToArray());
        foreach (var (schema, members) in Fu01Superset)
        {
            var properties = newSchemas[schema]!["properties"]!.AsObject();
            Assert.All(members, m => Assert.True(properties.ContainsKey(m), $"{schema}.{m} (WAREHOUSE-OUTBOUND 1.1.0) missing"));
            foreach (var m in members) properties.Remove(m);
        }

        foreach (var (name, schema) in oldSchemas)
            Assert.True(JsonNode.DeepEquals(schema, newSchemas[name]), $"schema {name} differs from WAREHOUSE-OUTBOUND 1.0.0 beyond the FU01 members");
    }

    private static JsonObject Operation(JsonObject file, string operationId)
        => file["paths"]!.AsObject().SelectMany(p => p.Value!.AsObject().Select(o => o.Value)).OfType<JsonObject>()
            .Single(op => op["operationId"]?.GetValue<string>() == operationId);

    private static readonly HashSet<string> Constraints = new(StringComparer.Ordinal)
    {
        "type", "format", "pattern", "enum", "const", "required", "minimum", "maximum", "minLength", "maxLength", "minItems", "maxItems",
        "additionalProperties", "unevaluatedProperties", "$ref", "items", "nullable"
    };

    private static void Compare(JsonNode? before, JsonNode? after, string at, IReadOnlyDictionary<string, string> allowed, List<string> problems,
        IReadOnlySet<string>? growingLists = null)
    {
        var key = at[(at.LastIndexOf('.') + 1)..];
        if (allowed.TryGetValue(at, out var expected))
        {
            if (after?.GetValue<string>() != expected) problems.Add($"{at}: expected the named change to '{expected}'");
            return;
        }

        if (key is "description" or "summary" or "example") return;
        switch (before)
        {
            case JsonObject b when after is JsonObject a:
                foreach (var (name, value) in b) Compare(value, a[name], $"{at}.{name}", allowed, problems, growingLists);
                foreach (var (name, _) in a.Where(p => !b.ContainsKey(p.Key)))
                {
                    if (Constraints.Contains(name) && !allowed.ContainsKey($"{at}.{name}")) problems.Add($"{at}: new constraint '{name}' on an existing schema");
                    else if (allowed.ContainsKey($"{at}.{name}")) Compare(null, a[name], $"{at}.{name}", allowed, problems, growingLists);
                }

                break;
            case JsonArray b when after is JsonArray a:
                var growing = key == "enum" || key.StartsWith("x-", StringComparison.Ordinal) || growingLists?.Contains(at) == true;
                if (growing ? a.Count < b.Count : a.Count != b.Count) problems.Add($"{at}: list changed ({b.Count} -> {a.Count})");
                for (var i = 0; i < Math.Min(a.Count, b.Count); i++) Compare(b[i], a[i], $"{at}[{i}]", allowed, problems, growingLists);
                break;
            default:
                if (!JsonNode.DeepEquals(before, after)) problems.Add($"{at}: {before?.ToJsonString() ?? "absent"} -> {after?.ToJsonString() ?? "removed"}");
                break;
        }
    }

    /// <summary>
    /// The operations are exactly the routes the warehouse controllers serve (method + path, ids as <c>{}</c>), each with the controller action's
    /// <c>[HasPermission]</c> key as its <c>x-permission</c> (the two frozen GETs: the outbound read key, not named in the frozen copy).
    /// </summary>
    [Fact]
    public void Every_served_warehouse_route_is_an_operation_with_its_permission_key()
    {
        string Normal(string path) => Regex.Replace(Regex.Replace(path, @"\{[^}]+\}", "{}"), "/+$", string.Empty);
        var contract = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var (path, item) in Current["paths"]!.AsObject())
        foreach (var (method, operation) in item!.AsObject())
            contract[$"{method.ToUpperInvariant()} {Normal(WarehouseContract.BasePath + path)}"] = operation!["x-permission"]?.GetValue<string>();

        var served = new Dictionary<string, string>(StringComparer.Ordinal);
        var controllers = typeof(Diten.InventoryService.Api.Controllers.Warehouse.PutawayTasksController).Assembly.GetTypes()
            .Where(t => t.Namespace == typeof(Diten.InventoryService.Api.Controllers.Warehouse.PutawayTasksController).Namespace && typeof(ControllerBase).IsAssignableFrom(t));
        foreach (var controller in controllers)
        {
            var prefix = "/" + controller.GetCustomAttribute<RouteAttribute>()!.Template;
            foreach (var action in controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            foreach (var verb in action.GetCustomAttributes<HttpMethodAttribute>())
            foreach (var method in verb.HttpMethods)
            {
                var permission = action.GetCustomAttribute<HasPermissionAttribute>()!.Policy!["Permission:".Length..];
                served[$"{method} {Normal(prefix + (string.IsNullOrEmpty(verb.Template) ? string.Empty : "/" + verb.Template))}"] = permission;
            }
        }

        // MOD-0178-FU02 DL-1: the layout view is served before the CT single-writer step freezes it into the next additive WMS-BUNDLE version
        // (FU02 pack §15, K-2 / Y-2 — the developer never writes the contract). It is named here, served with its key and ABSENT from the
        // contract; the day the CT step adds it this assertion turns red and the entry is removed (the BarcodeDl3Pending pattern).
        foreach (var (route, key) in ContractStepPending)
        {
            Assert.Equal(key, served[route]);
            Assert.False(contract.ContainsKey(route), $"{route} is in the contract now — remove it from ContractStepPending");
        }

        Assert.Equal(served.Keys.Except(ContractStepPending.Keys).Order(StringComparer.Ordinal), contract.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(20 + 2 + 26 + 1, served.Count); // S1 20 (§4) + the frozen 2 + §11's 26 (S2 23 + S3 3) + MOD-0178-FU02 DL-1's 1
        foreach (var (route, permission) in served.Where(r => !ContractStepPending.ContainsKey(r.Key)))
        {
            if (contract[route] is null) Assert.Equal(WarehousePermissions.OutboundShipmentsRead, permission); // the two frozen GETs
            else Assert.Equal(permission, contract[route]);
        }
    }

    /// <summary>
    /// Rule 4 and its one named exception (pack §8.23): across the WMS part of the file JSON null is admitted only by
    /// <c>WarehouseExceptionDetails.stagingDifference</c> and <c>.differenceDeferredBy</c> (the copied WAREHOUSE-OUTBOUND schemas keep their
    /// 1.0.0 <c>nullable</c> as frozen). The validator admits null there and refuses it on any other member of the same details object.
    /// </summary>
    [Fact]
    public void JSON_null_is_admitted_only_at_the_two_named_ShortDispatchUnresolved_members()
    {
        var schemas = Current["components"]!["schemas"]!.AsObject();
        var nullable = new List<string>();
        void Scan(JsonNode? node, string at)
        {
            switch (node)
            {
                case JsonObject o:
                    if (o["type"] is JsonArray types && types.Any(t => t is null || t.GetValue<string>() == "null")) nullable.Add(at);
                    if (o["enum"] is JsonArray values && values.Any(v => v is null || v.GetValue<string>() is "null" or "")) nullable.Add(at);
                    if (o["nullable"] is not null) nullable.Add(at);
                    foreach (var (k, v) in o) Scan(v, $"{at}.{k}");
                    break;
                case JsonArray a:
                    for (var i = 0; i < a.Count; i++) Scan(a[i], $"{at}[{i}]");
                    break;
            }
        }

        foreach (var (name, schema) in schemas.Where(s => !OutboundSchemas.Contains(s.Key))) Scan(schema, name);
        Assert.Equal(["StagingDifferenceDeferral", "WarehouseExceptionDetails.properties.stagingDifference"], nullable.Order(StringComparer.Ordinal).ToArray());
        Assert.Equal("#/components/schemas/StagingDifferenceDeferral",
            schemas["WarehouseExceptionDetails"]!["properties"]!["differenceDeferredBy"]!["$ref"]!.GetValue<string>());
        Assert.Contains("NAMED EXCEPTION TO RULE 4", Current["info"]!["description"]!.GetValue<string>(), StringComparison.Ordinal);
        Assert.Contains("NAMED EXCEPTION TO RULE 4", schemas["WarehouseExceptionDetails"]!["description"]!.GetValue<string>(), StringComparison.Ordinal);

        const string id = "6f1c2c5e-0d7b-4b0e-9f6a-1c2d3e4f5a6b";
        JsonObject Page(JsonObject details) => new()
        {
            ["items"] = new JsonArray(new JsonObject
            {
                ["exceptionId"] = $"ShortDispatchUnresolved:{id}:{id}", ["kind"] = "ShortDispatchUnresolved", ["outboundId"] = id, ["warehouseId"] = id,
                ["details"] = details, ["openedAtUtc"] = "2026-11-02T10:00:00Z", ["status"] = "Open"
            }),
            ["total"] = 1, ["page"] = 1, ["pageSize"] = 25, ["contractVersion"] = "v1"
        };
        JsonObject Details() => new()
        {
            ["outboundNumber"] = "GMG-OUT-000001", ["skuId"] = id, ["expected"] = "30.000", ["issued"] = "25.000", ["reason"] = "LotMissing",
            ["stagingLocationId"] = id, ["stagingDifference"] = null, ["differenceDeferredBy"] = "PendingConfirmation"
        };

        Assert.Empty(WmsContract.Validate(WmsContract.ExceptionPage, Page(Details()).ToJsonString()));
        var computed = Details();
        computed["stagingDifference"] = new JsonArray(new JsonObject { ["lotId"] = "L1", ["onHand"] = "5.000", ["bound"] = "0.000", ["difference"] = "5.000" });
        computed["differenceDeferredBy"] = null;
        Assert.Empty(WmsContract.Validate(WmsContract.ExceptionPage, Page(computed).ToJsonString()));
        var third = Details();
        third["lotId"] = null;
        Assert.NotEmpty(WmsContract.Validate(WmsContract.ExceptionPage, Page(third).ToJsonString()));
        var extra = Details();
        extra["note"] = "x";
        Assert.NotEmpty(WmsContract.Validate(WmsContract.ExceptionPage, Page(extra).ToJsonString()));
        var badDeferral = Details();
        badDeferral["differenceDeferredBy"] = "Later";
        Assert.NotEmpty(WmsContract.Validate(WmsContract.ExceptionPage, Page(badDeferral).ToJsonString()));
    }

    /// <summary>
    /// The WMS error catalogue names only codes the service defines (WarehouseErrorCodes) and every code the service writes: the proposal §5.1
    /// codes plus the two the owner added at the freeze (K-2, Beste 2026-11-10) — WMS_PACKAGE_NOT_FOUND (404 of the package paths) and
    /// WMS_ASSIGNEE_DIRECTORY_UNAVAILABLE (503 of the assignee check, Q-13 A; the service writes it but WarehouseErrorCodes.All does not list it).
    /// Each sits in the x-error-codes list of the operations that write it.
    /// </summary>
    [Fact]
    public void The_error_catalogue_is_every_code_the_service_writes_and_the_service_defines_each()
    {
        var catalogue = Current["components"]!["x-error-codes"]!.AsObject().Select(c => c.Key).Where(k => !k.StartsWith("reused", StringComparison.Ordinal)).ToHashSet(StringComparer.Ordinal);
        string[] written = [.. WarehouseErrorCodes.All, WarehouseErrorCodes.AssigneeDirectoryUnavailable];
        Assert.All(catalogue, code => Assert.Contains(code, written));
        Assert.Empty(written.Except(catalogue));
        AssertListed(WarehouseErrorCodes.PackageNotFound, "updatePackage", "closePackage");
        // MOD-0178-FU01 DL-2 (AC-23, WMS-BUNDLE 1.3.0): the three customer codes on create and update
        AssertListed(CustomerCodes, "createOutboundShipment", "updateOutboundShipment");
        AssertListed(WarehouseErrorCodes.AssigneeDirectoryUnavailable, "createPutawayTask", "updatePutawayTask", "bulkAssignPutawayTasks", "bulkAssignPickTasks");
    }

    private static void AssertListed(string[] codes, params string[] operationIds)
    {
        foreach (var code in codes) AssertListed(code, operationIds);
    }

    private static void AssertListed(string code, params string[] operationIds)
    {
        var lists = Current["paths"]!.AsObject()
            .SelectMany(p => p.Value!.AsObject().Where(o => o.Value is JsonObject { } op && op["operationId"] is not null).Select(o => o.Value!.AsObject()))
            .ToDictionary(op => op["operationId"]!.GetValue<string>(), op => op["x-error-codes"]?.AsArray().Select(c => c!.GetValue<string>()).ToArray() ?? [], StringComparer.Ordinal);
        Assert.All(operationIds, id => Assert.Contains(code, lists[id]));
    }
}
