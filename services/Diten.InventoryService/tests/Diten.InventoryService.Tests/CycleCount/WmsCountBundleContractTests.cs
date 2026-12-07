using System.Reflection;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Diten.InventoryService.Api.Controllers.CycleCounting;
using Diten.InventoryService.Api.CycleCounting;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.CycleCounting;
using Diten.InventoryService.Infrastructure.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;
using ServiceContract = Diten.InventoryService.Application.Features.CycleCounting.CycleCountContract;
using Dom = Diten.InventoryService.Domain.CycleCounting.Enums;
using Ledger = Diten.InventoryService.Domain.Enums;
using PostingKind = Diten.InventoryService.Application.Features.CycleCounting.Services.CycleCountPostingKind;

namespace Diten.InventoryService.Tests.CycleCounting;

/// <summary>
/// MOD-0181 CT freeze step (the MOD-0178 §19.7 pattern) — the frozen <c>wms-count-bundle.openapi.yaml</c> itself, measured against the production
/// code (not a copy of it):
/// <list type="bullet">
/// <item>the header: WMS-COUNT-BUNDLE 1.4.0 FROZEN, owner MOD-0181 / Diten.InventoryService, source pack r8 + MOD-0181-FU01 r4 + MOD-0181 r9
/// + MOD-0182 r9;</item>
/// <item>the 1.0.0 file is kept byte for byte as the fixture <c>Contract/Fixtures/wms-count-bundle-v1.0.0.openapi.yaml</c>, and 1.1.0 is 1.0.0
/// plus exactly the named DL-5 additions (the MOD-0178 WMS-BUNDLE 1.1.0 pattern);</item>
/// <item>the 1.1.0 file is kept byte for byte as the fixture <c>Contract/Fixtures/wms-count-bundle-v1.1.0.openapi.yaml</c>, and 1.2.0 is 1.1.0
/// plus exactly the MOD-0181-FU01 additions (pack r4 §8.5: four optional line display members, two optional list filters);</item>
/// <item>the 1.2.0 file is kept byte for byte as the fixture <c>Contract/Fixtures/wms-count-bundle-v1.2.0.openapi.yaml</c>, and 1.3.0 is 1.2.0
/// plus exactly the MOD-0181 r9 addition (pack §18 r9 / 9b, AA-7 / D-26: <c>COUNT_SELF_APPROVAL_FORBIDDEN</c> on <c>rejectCountVariance</c>);</item>
/// <item>the 1.3.0 file is kept byte for byte as the fixture <c>Contract/Fixtures/wms-count-bundle-v1.3.0.openapi.yaml</c>, and 1.4.0 is 1.3.0
/// plus exactly the MOD-0182 DL-3 additions (MOD-0182 pack r9 §5.1 X-3 / X-14, CCC-35 / CCC-69: three BARCODE_SESSION_* codes borrowed from
/// MOD-0182 on the two count entries, the scan-session: prefix rule, recordCycleCountLine's 422 answer);</item>
/// <item>the operations are exactly the routes the cycle-count controllers serve (DL-5 included), each with the action's <c>[HasPermission]</c>
/// key, and the writes are the service's <c>RequestOp</c> operationIds;</item>
/// <item>the error catalogue is exactly <c>CycleCountErrorCodes</c>; every other code an operation lists is an <c>InventoryErrorCodes</c> code;</item>
/// <item>the request bodies are the members the service's request readers accept;</item>
/// <item>JSON null is admitted nowhere (rule 4); every enum list equals its production value set.</item>
/// </list>
/// </summary>
public sealed class WmsCountBundleContractTests
{
    private static JsonObject File => CycleCountContract.Yaml;

    private static string FixtureV100Path
        => Path.Combine(TestInfrastructure.RepoPaths.ServiceRoot, "tests", "Diten.InventoryService.Tests", "Contract", "Fixtures", "wms-count-bundle-v1.0.0.openapi.yaml");

    /// <summary>The 1.0.0 file as frozen by the CT step (commit abaa7b8c7), LF line ends — the 1.1.0 comparison base.</summary>
    private const string FrozenV100Sha256 = "0edae306ab33a8f73df8e5d8298095e38d6cfb83a387f928cfbdb0a1f869d6fc";

    /// <summary>What 1.1.0 adds over 1.0.0 (DL-5 Evidence Pack) — nothing else may differ.</summary>
    private static readonly string[] Dl5OperationIds = ["createCountEvidenceExport", "listCountEvidenceExports", "getCountEvidenceExportFile"];
    private static readonly string[] V110Paths = ["/cycle-counts/{countId}/evidence-exports", "/count-evidence-exports", "/count-evidence-exports/{exportId}/file"];
    private static readonly string[] V110Parameters = ["ExportId", "AcceptLanguage"];
    private static readonly string[] V110Responses = ["EvidenceExport"];
    private static readonly string[] V110Schemas =
        ["CountEvidenceFormat", "CountEvidenceStatus", "CountEvidenceLanguage", "CountEvidenceExport", "CountEvidenceExportPage", "CreateCountEvidenceExportRequest"];
    private static readonly string[] V110ErrorCodes = [CycleCountErrorCodes.EvidenceNotFound, CycleCountErrorCodes.EvidenceIntegrity];

    private static string FixtureV110Path
        => Path.Combine(TestInfrastructure.RepoPaths.ServiceRoot, "tests", "Diten.InventoryService.Tests", "Contract", "Fixtures", "wms-count-bundle-v1.1.0.openapi.yaml");

    /// <summary>The 1.1.0 file as frozen by the CT step (commit 087e5974b, measured at 60379b0c1), LF line ends — the 1.2.0 comparison base.</summary>
    private const string FrozenV110Sha256 = "c78b20951446ec408f68a0583c1a7606a796ce48d1fdd852e233811fcd130b15";

    /// <summary>What 1.2.0 adds over 1.1.0 (MOD-0181-FU01 r4 §8.5) — nothing else may differ.</summary>
    private const string FuPackSourceFragment = "; MOD-0181-FU01 r4 (sha256 3ccd6397e5f011b2159c67c09b97a4b241653578205bf8b365cc30e0f607f7ba)";
    private static readonly string[] V120LineMembers = ["locationCode", "skuCode", "skuName", "lotNumber"];
    private static readonly string[] V120ListParameters = ["assignedTo", "unassigned"];

    private static string FixtureV120Path
        => Path.Combine(TestInfrastructure.RepoPaths.ServiceRoot, "tests", "Diten.InventoryService.Tests", "Contract", "Fixtures", "wms-count-bundle-v1.2.0.openapi.yaml");

    /// <summary>The 1.2.0 file as frozen by the CT step (commit 26e99b0ea, taken at the MVP-1 line ee02dfe11), LF line ends — the 1.3.0 comparison base.</summary>
    private const string FrozenV120Sha256 = "3bacafc159ee093913c017de15bc3799a2a305a0b79026b955c2e5d5102402da";

    /// <summary>
    /// What 1.3.0 adds over 1.2.0 (MOD-0181 r9 / 9b §18, AA-7 / D-26) — nothing else may differ. The pin is the LF sha256 of the r9 approval row
    /// (<c>execution/approvals/approvals.tsv</c>, MOD-0181 r9, approver GMG-ERP); a later header-only edit of the pack does not move it (§18 item 4).
    /// </summary>
    private const string R9PackSourceFragment = "; MOD-0181 r9 (sha256 746afb6fa853d9a70bb008ae1eed0ba221e5a5bbb39e16c2c5d43264bfe5ccb1)";

    private static string FixtureV130Path
        => Path.Combine(TestInfrastructure.RepoPaths.ServiceRoot, "tests", "Diten.InventoryService.Tests", "Contract", "Fixtures", "wms-count-bundle-v1.3.0.openapi.yaml");

    /// <summary>The 1.3.0 file as frozen by the CT step (commit b0e7ea18e), LF line ends — the 1.4.0 comparison base.</summary>
    private const string FrozenV130Sha256 = "1a5457d583e683d2481a7ba91b1f90a544a25bce762df14f5c192e62c37ec2e8";

    /// <summary>What 1.4.0 adds over 1.3.0 (MOD-0182 DL-3, pack r9 §5.1 X-3 / X-14; CCC-35 / CCC-69) — nothing else may differ.</summary>
    private const string Mod0182PackSourceFragment = "; MOD-0182 r9 (sha256 6838d3973246347770f424dd7fc3d75b476dc19f0ea5b00a43cc9403eef0d05d)";

    /// <summary>
    /// The MOD-0182 codes the count contract BORROWS (CCC-35 a: section <c>x-reused-barcode-error-codes</c>, not <c>CycleCountErrorCodes</c>,
    /// never copied). <c>BARCODE_SESSION_INVALID</c> is a <c>BarcodeErrorCodes</c> constant since MOD-0182 DL-1; the other two are written by
    /// the MOD-0182 DL-3 code (pack §8.15 DL-3 row) — <see cref="BarcodeDl3Pending"/> names them until it lands; afterwards they are constants
    /// too and the test stays green without an edit (the DL-3 slice may not touch this directory — MOD-0182 AC-41).
    /// </summary>
    internal static readonly string[] BorrowedBarcodeCodes = ["BARCODE_SESSION_REQUIRED", "BARCODE_SESSION_INVALID", "BARCODE_SESSION_CONSUMED"];

    internal static readonly string[] BarcodeDl3Pending = ["BARCODE_SESSION_REQUIRED", "BARCODE_SESSION_CONSUMED"];
    private static readonly string[] ScanEntryOperations = ["/cycle-counts/{countId}/lines", "/cycle-counts/{countId}/lines/{lineId}/count"];

    private static IEnumerable<JsonObject> OperationNodes
        => File["paths"]!.AsObject().SelectMany(p => p.Value!.AsObject().Where(m => m.Value is JsonObject o && o["operationId"] is not null)
            .Select(m => m.Value!.AsObject()));

    private static string[] Strings(JsonNode? list) => list?.AsArray().Select(v => v!.GetValue<string>()).ToArray() ?? [];

    private static string[] StringConstants(Type type)
        => type.GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!).ToArray();

    private static JsonObject Load(string path)
    {
        var raw = new YamlDotNet.Serialization.DeserializerBuilder().Build().Deserialize<object>(System.IO.File.ReadAllText(path));
        return (JsonObject)JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(raw))!;
    }

    [Fact]
    public void The_contract_is_WMS_COUNT_BUNDLE_1_4_0_frozen_owned_by_MOD_0181()
    {
        var info = File["info"]!;
        Assert.Equal("3.1.0", File["openapi"]!.GetValue<string>());
        Assert.Equal("WMS-COUNT-BUNDLE", info["title"]!.GetValue<string>());
        Assert.Equal("1.4.0", info["version"]!.GetValue<string>());
        Assert.Equal("FROZEN", info["x-status"]!.GetValue<string>());
        Assert.Equal("MOD-0181", info["x-owner"]!.GetValue<string>());
        Assert.Equal(ServiceContract.ModuleId, info["x-owner"]!.GetValue<string>());
        Assert.Equal("Diten.InventoryService", info["x-owner-service"]!.GetValue<string>());
        Assert.Equal("control-tower", info["x-authored-by"]!.GetValue<string>());
        Assert.Equal("docs/analysis/contracts/drafts/wms-count-bundle-v1-proposal.md", info["x-source-proposal"]!.GetValue<string>());
        Assert.Contains(" r8 (sha256 f943ab48c0bcdcab512cc1fd21dd80e0710649b29bb520fb90bae2f840eaa856)", info["x-source-pack"]!.GetValue<string>(), StringComparison.Ordinal);
        Assert.Contains(FuPackSourceFragment, info["x-source-pack"]!.GetValue<string>(), StringComparison.Ordinal);
        Assert.Contains(R9PackSourceFragment, info["x-source-pack"]!.GetValue<string>(), StringComparison.Ordinal);
        Assert.EndsWith(Mod0182PackSourceFragment, info["x-source-pack"]!.GetValue<string>(), StringComparison.Ordinal);
        Assert.Equal(CycleCountContract.BasePath, File["servers"]![0]!["url"]!.GetValue<string>());
        var changelog = Strings(info["x-changelog"]);
        Assert.Equal(5, changelog.Length);
        Assert.StartsWith("1.0.0 — CT freeze of DL-1…DL-4", changelog[0], StringComparison.Ordinal);
        Assert.StartsWith("1.1.0 — additive (MOD-0181 DL-5 Evidence Pack", changelog[1], StringComparison.Ordinal);
        Assert.StartsWith("1.2.0 — additive (MOD-0181-FU01 r4 line display codes and assignee filter", changelog[2], StringComparison.Ordinal);
        Assert.StartsWith("1.3.0 — additive (MOD-0181 r9 four eyes on reject", changelog[3], StringComparison.Ordinal);
        Assert.StartsWith("1.4.0 — additive (MOD-0182 DL-3 scan-session gate on the count entries", changelog[4], StringComparison.Ordinal);
        Assert.Null(info["x-not-in-this-version"]);
    }

    [Fact]
    public void The_v1_0_0_fixture_is_the_frozen_1_0_0_file_byte_for_byte()
    {
        var lf = System.IO.File.ReadAllText(FixtureV100Path).Replace("\r\n", "\n");
        Assert.Equal(FrozenV100Sha256,
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(lf))).ToLowerInvariant());
        var fixture = Load(FixtureV100Path);
        Assert.Equal("1.0.0", fixture["info"]!["version"]!.GetValue<string>());
        Assert.Equal("FROZEN", fixture["info"]!["x-status"]!.GetValue<string>());
    }

    [Fact]
    public void The_v1_1_0_fixture_is_the_frozen_1_1_0_file_byte_for_byte()
    {
        var lf = System.IO.File.ReadAllText(FixtureV110Path).Replace("\r\n", "\n");
        Assert.Equal(FrozenV110Sha256,
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(lf))).ToLowerInvariant());
        var fixture = Load(FixtureV110Path);
        Assert.Equal("1.1.0", fixture["info"]!["version"]!.GetValue<string>());
        Assert.Equal("FROZEN", fixture["info"]!["x-status"]!.GetValue<string>());
    }

    [Fact]
    public void The_v1_2_0_fixture_is_the_frozen_1_2_0_file_byte_for_byte()
    {
        var lf = System.IO.File.ReadAllText(FixtureV120Path).Replace("\r\n", "\n");
        Assert.Equal(FrozenV120Sha256,
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(lf))).ToLowerInvariant());
        var fixture = Load(FixtureV120Path);
        Assert.Equal("1.2.0", fixture["info"]!["version"]!.GetValue<string>());
        Assert.Equal("FROZEN", fixture["info"]!["x-status"]!.GetValue<string>());
    }

    [Fact]
    public void The_v1_3_0_fixture_is_the_frozen_1_3_0_file_byte_for_byte()
    {
        var lf = System.IO.File.ReadAllText(FixtureV130Path).Replace("\r\n", "\n");
        Assert.Equal(FrozenV130Sha256,
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(lf))).ToLowerInvariant());
        var fixture = Load(FixtureV130Path);
        Assert.Equal("1.3.0", fixture["info"]!["version"]!.GetValue<string>());
        Assert.Equal("FROZEN", fixture["info"]!["x-status"]!.GetValue<string>());
    }

    /// <summary>
    /// 1.1.0 is ADDITIVE over the frozen 1.0.0 (K16): the version, one appended changelog line, DL-5 moved from <c>x-not-in-this-version</c> to
    /// <c>x-implemented-by-slice</c>, one paragraph appended to the description (1.0.0's text is its prefix) and exactly the named DL-5 paths,
    /// parameters, response, schemas and codes. Any other changed or removed path, parameter, property, type, required list, status code, enum
    /// value or code turns this red. Since 1.2.0 both sides are the frozen fixtures (1.0.0 → 1.1.0; the historical evidence is kept).
    /// </summary>
    [Fact]
    public void The_1_1_0_change_is_additive_only_the_DL5_evidence_pack()
    {
        var before = Load(FixtureV100Path);
        var after = Load(FixtureV110Path);
        var (bi, ai) = (before["info"]!.AsObject(), after["info"]!.AsObject());
        Assert.Equal(("1.0.0", "1.1.0"), (bi["version"]!.GetValue<string>(), ai["version"]!.GetValue<string>()));
        Assert.StartsWith(bi["description"]!.GetValue<string>() + "\n1.1.0 (CT single-writer step, additive over 1.0.0", ai["description"]!.GetValue<string>(),
            StringComparison.Ordinal);
        Assert.Equal(Strings(bi["x-changelog"]), Strings(ai["x-changelog"]).SkipLast(1));
        Assert.Equal(Dl5OperationIds, Strings(bi["x-not-in-this-version"]!["DL-5"]));
        Assert.Null(ai["x-not-in-this-version"]);
        Assert.Null(bi["x-implemented-by-slice"]!["DL-5"]);
        Assert.Equal(Dl5OperationIds, Strings(ai["x-implemented-by-slice"]!["DL-5"]));
        ai["x-implemented-by-slice"]!.AsObject().Remove("DL-5");
        foreach (var info in new[] { bi, ai })
        {
            info.Remove("version");
            info.Remove("description");
            info.Remove("x-changelog");
            info.Remove("x-not-in-this-version");
        }

        void Added(Func<JsonObject, JsonObject> section, string[] names, string what)
        {
            Assert.All(names, n => Assert.True(section(before)[n] is null, $"{what} {n} was already in 1.0.0"));
            Assert.All(names, n => Assert.True(section(after)[n] is not null, $"{what} {n} is not in 1.1.0"));
            foreach (var n in names) section(after).Remove(n);
        }

        Added(d => d["paths"]!.AsObject(), V110Paths, "path");
        Added(d => d["components"]!["parameters"]!.AsObject(), V110Parameters, "parameter");
        Added(d => d["components"]!["responses"]!.AsObject(), V110Responses, "response");
        Added(d => d["components"]!["schemas"]!.AsObject(), V110Schemas, "schema");
        Added(d => d["components"]!["x-error-codes"]!.AsObject(), V110ErrorCodes, "error code");
        Assert.True(JsonNode.DeepEquals(before, after), "wms-count-bundle.openapi.yaml 1.1.0 changes more of 1.0.0 than the declared DL-5 additions.");
    }

    /// <summary>
    /// 1.2.0 is ADDITIVE over the frozen 1.1.0 fixture (K16; MOD-0181-FU01 r4 §8.5, AC-13): the version, one appended changelog line, one
    /// paragraph appended to the description (1.1.0's text is its prefix), the FU01 fragment appended to <c>x-source-pack</c> (the r8 part
    /// stays), the four optional <c>Text</c> members of <c>CycleCountLine</c> (not in <c>required</c>) and the two optional query parameters of
    /// <c>listCycleCounts</c>. <c>CycleCountLine.description</c>, the 25 operations and the 27 codes do not change; any other changed or removed
    /// path, parameter, property, type, required list, status code, enum value or code turns this red. Since 1.3.0 both sides are the frozen
    /// fixtures (1.1.0 → 1.2.0; the historical evidence is kept).
    /// </summary>
    [Fact]
    public void The_1_2_0_change_is_additive_only_the_FU01_line_display_members_and_list_filters()
    {
        var before = Load(FixtureV110Path);
        var after = Load(FixtureV120Path);
        var v120 = Load(FixtureV120Path);
        var (bi, ai) = (before["info"]!.AsObject(), after["info"]!.AsObject());
        Assert.Equal(("1.1.0", "1.2.0"), (bi["version"]!.GetValue<string>(), ai["version"]!.GetValue<string>()));
        Assert.StartsWith(bi["description"]!.GetValue<string>() + "\n1.2.0 (CT single-writer step, additive over 1.1.0", ai["description"]!.GetValue<string>(),
            StringComparison.Ordinal);
        Assert.Equal(Strings(bi["x-changelog"]), Strings(ai["x-changelog"]).SkipLast(1));
        Assert.Equal(bi["x-source-pack"]!.GetValue<string>() + FuPackSourceFragment, ai["x-source-pack"]!.GetValue<string>());
        foreach (var info in new[] { bi, ai })
        {
            info.Remove("version");
            info.Remove("description");
            info.Remove("x-changelog");
            info.Remove("x-source-pack");
        }

        // CycleCountLine: four optional display members ($ref Text), never required; the schema's description is unchanged (r3 F-3 (c))
        var beforeLine = before["components"]!["schemas"]!["CycleCountLine"]!.AsObject();
        var afterLine = after["components"]!["schemas"]!["CycleCountLine"]!.AsObject();
        Assert.Equal(beforeLine["description"]!.GetValue<string>(), afterLine["description"]!.GetValue<string>());
        Assert.All(V120LineMembers, m => Assert.DoesNotContain(m, Strings(afterLine["required"])));
        foreach (var m in V120LineMembers)
        {
            Assert.True(beforeLine["properties"]![m] is null, $"CycleCountLine.{m} was already in 1.1.0");
            var member = afterLine["properties"]![m];
            Assert.True(member is not null, $"CycleCountLine.{m} is not in 1.2.0");
            Assert.Equal("#/components/schemas/Text", member!["$ref"]!.GetValue<string>());
            Assert.Single(member.AsObject());
            afterLine["properties"]!.AsObject().Remove(m);
        }

        // listCycleCounts: assignedTo (query, uuid) and unassigned (query, boolean), both optional
        var beforeParameters = before["paths"]!["/cycle-counts"]!["get"]!["parameters"]!.AsArray();
        var afterParameters = after["paths"]!["/cycle-counts"]!["get"]!["parameters"]!.AsArray();
        foreach (var name in V120ListParameters)
        {
            Assert.DoesNotContain(beforeParameters, p => p!["name"]?.GetValue<string>() == name);
            var parameter = Assert.Single(afterParameters, p => p!["name"]?.GetValue<string>() == name)!;
            Assert.Equal("query", parameter["in"]!.GetValue<string>());
            Assert.Equal("false", parameter["required"]!.GetValue<string>());
            afterParameters.Remove(parameter);
        }

        var assignedTo = Assert.Single(v120["paths"]!["/cycle-counts"]!["get"]!["parameters"]!.AsArray(), p => p!["name"]?.GetValue<string>() == "assignedTo")!;
        Assert.Equal(("string", "uuid"), (assignedTo["schema"]!["type"]!.GetValue<string>(), assignedTo["schema"]!["format"]!.GetValue<string>()));
        var unassigned = Assert.Single(v120["paths"]!["/cycle-counts"]!["get"]!["parameters"]!.AsArray(), p => p!["name"]?.GetValue<string>() == "unassigned")!;
        Assert.Equal("boolean", unassigned["schema"]!["type"]!.GetValue<string>());

        Assert.True(JsonNode.DeepEquals(before, after), "wms-count-bundle.openapi.yaml 1.2.0 changes more of 1.1.0 than the declared MOD-0181-FU01 additions.");
    }

    /// <summary>
    /// 1.3.0 is ADDITIVE over the frozen 1.2.0 fixture (K16; MOD-0181 r9 / 9b §18 items 1–4, AA-7 / D-26, AC-58 (e)): the version, one appended
    /// changelog line, one paragraph appended to the description (1.2.0's text is its prefix), the r9 fragment appended to <c>x-source-pack</c>
    /// (the r8 and FU01 parts stay) and <c>COUNT_SELF_APPROVAL_FORBIDDEN</c> appended at the END of <c>rejectCountVariance</c>'s
    /// <c>x-error-codes</c>. Nothing else: the catalogue entry (status 403, meaning), the operation summary, its responses and
    /// <c>x-implemented-by-slice</c> are unchanged. Scope guard (AA-7): <c>requestCountRecount</c> and
    /// <c>resolveCountAdjustmentIntegrity</c> do not list the code; <c>approveCountVariance</c>'s list is unchanged. Since 1.4.0 both sides are
    /// the frozen fixtures (1.2.0 → 1.3.0; the historical evidence is kept).
    /// </summary>
    [Fact]
    public void The_1_3_0_change_is_additive_only_the_r9_four_eyes_on_reject()
    {
        var before = Load(FixtureV120Path);
        var after = Load(FixtureV130Path);
        var (bi, ai) = (before["info"]!.AsObject(), after["info"]!.AsObject());
        Assert.Equal(("1.2.0", "1.3.0"), (bi["version"]!.GetValue<string>(), ai["version"]!.GetValue<string>()));
        Assert.StartsWith(bi["description"]!.GetValue<string>() + "\n1.3.0 (CT single-writer step, additive over 1.2.0", ai["description"]!.GetValue<string>(),
            StringComparison.Ordinal);
        Assert.Equal(Strings(bi["x-changelog"]), Strings(ai["x-changelog"]).SkipLast(1));
        Assert.Equal(bi["x-source-pack"]!.GetValue<string>() + R9PackSourceFragment, ai["x-source-pack"]!.GetValue<string>());
        foreach (var info in new[] { bi, ai })
        {
            info.Remove("version");
            info.Remove("description");
            info.Remove("x-changelog");
            info.Remove("x-source-pack");
        }

        const string code = CycleCountErrorCodes.SelfApprovalForbidden;
        JsonObject Op(JsonObject doc, string path) => doc["paths"]![path]!["post"]!.AsObject();
        var beforeReject = Strings(Op(before, "/count-variances/{lineId}/reject")["x-error-codes"]);
        var afterReject = Strings(Op(after, "/count-variances/{lineId}/reject")["x-error-codes"]);
        Assert.DoesNotContain(code, beforeReject);
        Assert.Equal([.. beforeReject, code], afterReject);
        Op(after, "/count-variances/{lineId}/reject")["x-error-codes"] = JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(beforeReject));

        // the catalogue entry is the existing one (403); recount and resolve-integrity stay outside four eyes (AA-7)
        Assert.Equal("403", after["components"]!["x-error-codes"]![code]!["status"]!.GetValue<string>());
        Assert.DoesNotContain(code, Strings(Op(after, "/cycle-counts/{countId}/recount")["x-error-codes"]));
        Assert.DoesNotContain(code, Strings(Op(after, "/count-variances/{lineId}/resolve-integrity")["x-error-codes"]));

        Assert.True(JsonNode.DeepEquals(before, after), "wms-count-bundle.openapi.yaml 1.3.0 changes more of 1.2.0 than the declared MOD-0181 r9 addition.");
    }

    /// <summary>
    /// 1.4.0 is ADDITIVE over the frozen 1.3.0 fixture (K16; MOD-0182 pack r9 §5.1 X-3 / X-14, owner decisions CCC-34 / CCC-35 / CCC-69): the
    /// version, one appended changelog line, one paragraph appended to the description (1.3.0's text is its prefix), the MOD-0182 r9 fragment
    /// appended to <c>x-source-pack</c>, the three borrowed codes appended at the END of <c>recordCycleCountLine</c>'s and
    /// <c>addCycleCountLine</c>'s <c>x-error-codes</c>, the 422 answer of <c>recordCycleCountLine</c> (CountError), the section
    /// <c>components.x-reused-barcode-error-codes</c> and a <c>description</c> carrying the <c>scan-session:</c> prefix rule on the three
    /// <c>scanRef</c> members (the line's keeps its "opaque (Q-12 = A)" start). No request member, constraint, COUNT_* code, enum or event changes.
    /// </summary>
    [Fact]
    public void The_1_4_0_change_is_additive_only_the_MOD_0182_DL3_scan_session_gate()
    {
        var before = Load(FixtureV130Path);
        var after = (JsonObject)File.DeepClone();
        var (bi, ai) = (before["info"]!.AsObject(), after["info"]!.AsObject());
        Assert.Equal(("1.3.0", "1.4.0"), (bi["version"]!.GetValue<string>(), ai["version"]!.GetValue<string>()));
        Assert.StartsWith(bi["description"]!.GetValue<string>() + "\n1.4.0 (CT single-writer step, additive over 1.3.0", ai["description"]!.GetValue<string>(),
            StringComparison.Ordinal);
        Assert.Equal(Strings(bi["x-changelog"]), Strings(ai["x-changelog"]).SkipLast(1));
        Assert.Equal(bi["x-source-pack"]!.GetValue<string>() + Mod0182PackSourceFragment, ai["x-source-pack"]!.GetValue<string>());
        foreach (var info in new[] { bi, ai })
        {
            info.Remove("version");
            info.Remove("description");
            info.Remove("x-changelog");
            info.Remove("x-source-pack");
        }

        // the two entries: the three codes appended at the end; recordCycleCountLine gains the 422 answer
        foreach (var path in ScanEntryOperations)
        {
            var b = before["paths"]![path]!["post"]!.AsObject();
            var a = after["paths"]![path]!["post"]!.AsObject();
            var (bc, ac) = (Strings(b["x-error-codes"]), Strings(a["x-error-codes"]));
            Assert.Empty(bc.Intersect(BorrowedBarcodeCodes));
            Assert.Equal([.. bc, .. BorrowedBarcodeCodes], ac);
            a["x-error-codes"] = JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(bc));
            Assert.Equal("#/components/responses/CountError", a["responses"]!["422"]!["$ref"]!.GetValue<string>());
            if (b["responses"]!["422"] is null) a["responses"]!.AsObject().Remove("422");
        }

        Assert.Null(before["paths"]!["/cycle-counts/{countId}/lines/{lineId}/count"]!["post"]!["responses"]!["422"]);

        // the three scanRef members: only a description with the prefix rule (no constraint changes)
        foreach (var schema in new[] { "CycleCountLine", "RecordCycleCountLineRequest", "AddCycleCountLineRequest" })
        {
            var b = before["components"]!["schemas"]![schema]!["properties"]!["scanRef"]!.AsObject();
            var a = after["components"]!["schemas"]![schema]!["properties"]!["scanRef"]!.AsObject();
            var text = a["description"]!.GetValue<string>();
            Assert.Contains("scan-session:", text, StringComparison.Ordinal);
            if (b["description"] is { } old)
            {
                Assert.StartsWith(old.GetValue<string>(), text, StringComparison.Ordinal);
                a["description"] = old.GetValue<string>();
            }
            else a.Remove("description");
        }

        // the borrowed section (CCC-35 a)
        Assert.Null(before["components"]!["x-reused-barcode-error-codes"]);
        Assert.NotNull(after["components"]!["x-reused-barcode-error-codes"]);
        after["components"]!.AsObject().Remove("x-reused-barcode-error-codes");

        Assert.True(JsonNode.DeepEquals(before, after), "wms-count-bundle.openapi.yaml 1.4.0 changes more of 1.3.0 than the declared MOD-0182 DL-3 additions.");
    }

    /// <summary>
    /// CCC-35 (a): the MOD-0182 codes are BORROWED, not copied — the section <c>x-reused-barcode-error-codes</c> holds exactly the three
    /// <c>BARCODE_SESSION_*</c> codes, each 422 with source MOD-0182; none is a <c>CycleCountErrorCodes</c> or <c>InventoryErrorCodes</c> constant
    /// (no second definition); each is a <c>BarcodeErrorCodes</c> constant or one of the two the MOD-0182 DL-3 code adds; only the two count
    /// entries list them.
    /// </summary>
    [Fact]
    public void The_borrowed_barcode_codes_are_MOD_0182_codes_and_are_not_copied()
    {
        var borrowed = File["components"]!["x-reused-barcode-error-codes"]!.AsObject();
        Assert.Equal(BorrowedBarcodeCodes, borrowed.Select(c => c.Key).ToArray());
        var barcode = StringConstants(typeof(Diten.InventoryService.Application.Features.Barcode.BarcodeErrorCodes));
        foreach (var (code, entry) in borrowed)
        {
            Assert.Equal("422", entry!["status"]!.GetValue<string>());
            Assert.Equal("MOD-0182", entry["source"]!.GetValue<string>());
            Assert.False(string.IsNullOrWhiteSpace(entry["meaning"]!.GetValue<string>()));
            Assert.True(barcode.Contains(code) || BarcodeDl3Pending.Contains(code), $"{code} is neither a BarcodeErrorCodes constant nor a named MOD-0182 DL-3 code");
            Assert.DoesNotContain(code, StringConstants(typeof(CycleCountErrorCodes)));
            Assert.DoesNotContain(code, StringConstants(typeof(InventoryErrorCodes)));
        }

        Assert.Contains(Diten.InventoryService.Application.Features.Barcode.BarcodeErrorCodes.SessionInvalid, BorrowedBarcodeCodes);
        var listing = OperationNodes.Where(o => Strings(o["x-error-codes"]).Intersect(BorrowedBarcodeCodes).Any())
            .Select(o => o["operationId"]!.GetValue<string>()).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(["addCycleCountLine", "recordCycleCountLine"], listing);
    }

    /// <summary>
    /// Proposal §3.11: <c>CountEvidenceExport</c> is closed and every one of its 13 members is required (no null — rule 4); the file answer of
    /// <c>getCountEvidenceExportFile</c> names the two media types and requires <c>X-Content-SHA256</c> and <c>Content-Disposition</c>; the
    /// language enum is the service's 7 languages.
    /// </summary>
    [Fact]
    public void The_DL5_export_record_is_closed_with_13_required_members_and_the_file_answer_is_declared()
    {
        var export = File["components"]!["schemas"]!["CountEvidenceExport"]!;
        Assert.Equal("false", export["additionalProperties"]!.GetValue<string>());
        var members = export["properties"]!.AsObject().Select(p => p.Key).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(["contractVersion", "countId", "countNumber", "exportId", "fileName", "format", "language", "requestedAt", "requestedBy",
            "requestedLanguage", "sha256", "sizeBytes", "status"], members);
        Assert.Equal(members, Strings(export["required"]).Order(StringComparer.Ordinal));

        var file = File["paths"]!["/count-evidence-exports/{exportId}/file"]!["get"]!["responses"]!["200"]!;
        Assert.Equal(new[] { "application/pdf", "text/csv" }, file["content"]!.AsObject().Select(c => c.Key).Order(StringComparer.Ordinal).ToArray());
        Assert.All(new[] { "X-Content-SHA256", "Content-Disposition" }, h => Assert.Equal("true", file["headers"]![h]!["required"]!.GetValue<string>()));
        var operation = CycleCountContract.Operations.Single(o => o.OperationId == "getCountEvidenceExportFile");
        Assert.Equal(new[] { 200 }, operation.Files.Keys.ToArray());
        Assert.DoesNotContain(200, operation.Declared);
    }

    /// <summary>
    /// The operations are exactly the routes the cycle-count controllers serve (method + path, ids as <c>{}</c>), each with the controller action's
    /// <c>[HasPermission]</c> key as its <c>x-permission</c>; together they use every key the service enforces.
    /// </summary>
    [Fact]
    public void Every_served_cycle_count_route_is_an_operation_with_its_permission_key()
    {
        string Normal(string path) => Regex.Replace(Regex.Replace(path, @"\{[^}]+\}", "{}"), "/+$", string.Empty);
        var contract = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var (path, item) in File["paths"]!.AsObject())
        foreach (var (method, operation) in item!.AsObject())
            contract[$"{method.ToUpperInvariant()} {Normal(CycleCountContract.BasePath + path)}"] = operation!["x-permission"]?.GetValue<string>();

        var served = new Dictionary<string, string>(StringComparer.Ordinal);
        var controllers = typeof(CycleCountsController).Assembly.GetTypes()
            .Where(t => t.Namespace == typeof(CycleCountsController).Namespace && typeof(ControllerBase).IsAssignableFrom(t));
        foreach (var controller in controllers)
        {
            var into = served;
            var prefix = "/" + controller.GetCustomAttribute<RouteAttribute>()!.Template;
            foreach (var action in controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            foreach (var verb in action.GetCustomAttributes<HttpMethodAttribute>())
            foreach (var method in verb.HttpMethods)
            {
                var permission = action.GetCustomAttribute<HasPermissionAttribute>()!.Policy!["Permission:".Length..];
                into[$"{method} {Normal(prefix + (string.IsNullOrEmpty(verb.Template) ? string.Empty : "/" + verb.Template))}"] = permission;
            }
        }

        Assert.Equal(served.Keys.Order(StringComparer.Ordinal), contract.Keys.Order(StringComparer.Ordinal));
        // CycleCountsController 13 (DL-1 9, DL-2 3, DL-4 1) + CountVariancesController 9 (DL-3) + CountEvidenceExportsController 3 (DL-5)
        Assert.Equal(13 + 9 + 3, served.Count);
        foreach (var (route, permission) in served) Assert.Equal(permission, contract[route]);
        Assert.Equal(CycleCountPermissions.Implemented.Order(StringComparer.Ordinal), served.Values.Distinct().Order(StringComparer.Ordinal));
    }

    /// <summary>The write operationIds are the service's own <c>RequestOp</c> names (the key events store them, rule 5) — no more, no fewer.</summary>
    [Fact]
    public void The_write_operationIds_are_the_service_RequestOp_names()
    {
        var writes = File["paths"]!.AsObject().SelectMany(p => p.Value!.AsObject())
            .Where(m => m.Key is "post" or "put").Select(m => m.Value!["operationId"]!.GetValue<string>()).Order(StringComparer.Ordinal).ToArray();
        var service = typeof(ServiceContract).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.Name.StartsWith("Op", StringComparison.Ordinal)).Select(f => (string)f.GetRawConstantValue()!)
            .Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(service, writes);
        Assert.Equal(15, writes.Length); // DL-1…DL-4 14 + DL-5 createCountEvidenceExport
        Assert.Equal(["updateCycleCountSettings"], File["paths"]!.AsObject().SelectMany(p => p.Value!.AsObject())
            .Where(m => m.Key == "put").Select(m => m.Value!["operationId"]!.GetValue<string>()).ToArray()); // rule 8: the one PUT
        Assert.DoesNotContain(File["paths"]!.AsObject().SelectMany(p => p.Value!.AsObject()), m => m.Key is "delete" or "patch");
    }

    /// <summary>1.1.0 = DL-1…DL-5: every operation is in exactly one slice, DL-5 is the three Evidence Pack operations, nothing is deferred.</summary>
    [Fact]
    public void Every_operation_is_in_one_slice_and_DL5_is_the_evidence_pack()
    {
        var operationIds = OperationNodes.Select(o => o["operationId"]!.GetValue<string>()).ToList();
        var slices = File["info"]!["x-implemented-by-slice"]!.AsObject();
        Assert.Equal(["DL-1", "DL-2", "DL-3", "DL-4", "DL-5"], slices.Select(s => s.Key).ToArray());
        Assert.Equal(operationIds.Order(StringComparer.Ordinal), slices.SelectMany(s => Strings(s.Value)).Order(StringComparer.Ordinal));
        Assert.Equal(Dl5OperationIds, Strings(slices["DL-5"]));
        Assert.Null(File["info"]!["x-not-in-this-version"]);
    }

    /// <summary>
    /// The contract's own error catalogue is exactly <c>CycleCountErrorCodes</c>; every code an operation lists is a catalogue code or a named
    /// reused <c>InventoryErrorCodes</c> code or (1.4.0) a code borrowed from MOD-0182; every catalogue code is written by at least one operation.
    /// </summary>
    [Fact]
    public void The_error_catalogue_is_exactly_CycleCountErrorCodes()
    {
        var catalogue = File["components"]!["x-error-codes"]!.AsObject().Select(c => c.Key).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(StringConstants(typeof(CycleCountErrorCodes)).Order(StringComparer.Ordinal), catalogue);
        Assert.Equal(25 + 2, catalogue.Length); // 1.0.0's 25 + DL-5 COUNT_EVIDENCE_NOT_FOUND, COUNT_EVIDENCE_INTEGRITY

        var reused = Strings(File["components"]!["x-reused-error-codes"]);
        Assert.All(reused, code => Assert.Contains(code, StringConstants(typeof(InventoryErrorCodes))));
        Assert.Empty(reused.Intersect(catalogue));

        var listed = OperationNodes.SelectMany(o => Strings(o["x-error-codes"])).ToHashSet(StringComparer.Ordinal);
        // 1.4.0 (CCC-35 a): a code may also be one BORROWED from MOD-0182 (x-reused-barcode-error-codes) — never a catalogue or reused code
        var borrowed = File["components"]!["x-reused-barcode-error-codes"]?.AsObject().Select(c => c.Key).ToArray() ?? [];
        Assert.Empty(borrowed.Intersect(catalogue));
        Assert.Empty(borrowed.Intersect(reused));
        Assert.All(listed, code => Assert.True(catalogue.Contains(code) || reused.Contains(code) || borrowed.Contains(code),
            $"{code} is listed by an operation but is neither catalogued, reused nor borrowed"));
        Assert.All(catalogue, code => Assert.Contains(code, listed));
        // 500 is a catalogue status for exactly one code: the stored evidence file does not hash to its record (DL-5, never served)
        Assert.All(File["components"]!["x-error-codes"]!.AsObject(), c => Assert.Matches(
            c.Key == CycleCountErrorCodes.EvidenceIntegrity ? "^500$" : "^(400|403|404|409|422|503)$", c.Value!["status"]!.GetValue<string>()));
    }

    /// <summary>Every request body is the member set the service's request reader accepts (an unknown member is a 400 there).</summary>
    [Fact]
    public void The_request_bodies_are_the_members_the_request_reader_accepts()
    {
        var schemas = File["components"]!["schemas"]!.AsObject();
        string[] Members(string schema) => schemas[schema]!["properties"]!.AsObject().Select(p => p.Key).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(CycleCountRequestReader.FormMembers.Order(StringComparer.Ordinal), Members("CycleCountFormRequest"));
        Assert.Equal(CycleCountRequestReader.BulkDeleteMembers.Order(StringComparer.Ordinal), Members("BulkDeleteCycleCountsRequest"));
        Assert.Equal(CycleCountRequestReader.KeyMembers.Order(StringComparer.Ordinal), Members("KeyRequest"));
        Assert.Equal(CycleCountRequestReader.ReasonMembers.Order(StringComparer.Ordinal), Members("ReasonRequest"));
        Assert.Equal(CycleCountRequestReader.EntryMembers.Order(StringComparer.Ordinal), Members("RecordCycleCountLineRequest"));
        Assert.Equal(CycleCountRequestReader.FoundLineMembers.Order(StringComparer.Ordinal), Members("AddCycleCountLineRequest"));
        Assert.Equal(CycleCountRequestReader.RecountMembers.Order(StringComparer.Ordinal), Members("RequestCountRecountRequest"));
        Assert.Equal(CycleCountRequestReader.ResolveMembers.Order(StringComparer.Ordinal), Members("ResolveCountAdjustmentIntegrityRequest"));
        Assert.Equal(CycleCountRequestReader.SettingsMembers.Order(StringComparer.Ordinal), Members("UpdateCycleCountSettingsRequest"));
        // DL-5: the evidence controller's own member set (any other member is 400 there)
        var exportMembers = (IEnumerable<string>)typeof(CountEvidenceExportsController)
            .GetField("ExportMembers", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        Assert.Equal(exportMembers.Order(StringComparer.Ordinal), Members("CreateCountEvidenceExportRequest"));
        Assert.Equal(Members("CreateCountEvidenceExportRequest"), Strings(schemas["CreateCountEvidenceExportRequest"]!["required"]).Order(StringComparer.Ordinal));
    }

    /// <summary>
    /// Rule 4: no schema of the file admits JSON null (no "null" type, no nullable) — including the dashboard's accuracyPercent /
    /// manualCountMovements, which the proposal §3.10 words as "null" and the service leaves out. The validator refuses a null member.
    /// </summary>
    [Fact]
    public void JSON_null_is_admitted_nowhere()
    {
        var nullable = new List<string>();
        void Scan(JsonNode? node, string at)
        {
            switch (node)
            {
                case JsonObject o:
                    if (o["type"] is JsonArray types && types.Any(t => t is null || t.GetValue<string>() == "null")) nullable.Add(at);
                    if (o["type"] is JsonValue type && type.GetValue<string>() == "null") nullable.Add(at);
                    if (o["enum"] is JsonArray values && values.Any(v => v is null || v.GetValue<string>() is "null" or "")) nullable.Add(at);
                    if (o["nullable"] is not null) nullable.Add(at);
                    foreach (var (k, v) in o) Scan(v, $"{at}.{k}");
                    break;
                case JsonArray a:
                    for (var i = 0; i < a.Count; i++) Scan(a[i], $"{at}[{i}]");
                    break;
            }
        }

        Scan(File["components"]!["schemas"], "schemas");
        Scan(File["paths"], "paths");
        Assert.Empty(nullable);

        const string id = "6f1c2c5e-0d7b-4b0e-9f6a-1c2d3e4f5a6b";
        JsonObject Count() => new()
        {
            ["countId"] = id, ["number"] = "GMG-CNT-000001", ["warehouseId"] = id, ["countType"] = "Cycle", ["blind"] = false,
            ["scopeLocationIds"] = new JsonArray(id), ["scopeSkuIds"] = new JsonArray(), ["plannedDate"] = "2026-11-12", ["note"] = "x",
            ["status"] = "Draft", ["scopeBinIds"] = new JsonArray(), ["lineCount"] = 0, ["createdBy"] = id, ["createdAt"] = "2026-11-12T10:00:00.000Z",
            ["version"] = 1, ["contractVersion"] = "v1"
        };
        var schema = ContractSchemasName("getCycleCount", 200);
        Assert.Empty(CycleCountContract.Validate(schema, Count().ToJsonString()));
        var withNull = Count();
        withNull["note"] = null;
        Assert.NotEmpty(CycleCountContract.Validate(schema, withNull.ToJsonString()));
        var extra = Count();
        extra["snapshotTransactionIds"] = new JsonArray(id); // internal evidence, not a wire member
        Assert.NotEmpty(CycleCountContract.Validate(schema, extra.ToJsonString()));

        JsonObject Dashboard() => new()
        {
            ["periodDays"] = 31, ["periodStart"] = "2026-10-12T00:00:00.000Z", ["openCounts"] = 0, ["awaitingApprovalLines"] = 0,
            ["refusedAdjustments"] = 0, ["countedLines"] = 0, ["exactLines"] = 0, ["contractVersion"] = "v1"
        };
        var dashboard = ContractSchemasName("getCycleCountDashboard", 200);
        Assert.Empty(CycleCountContract.Validate(dashboard, Dashboard().ToJsonString()));
        var nullAccuracy = Dashboard();
        nullAccuracy["accuracyPercent"] = null;
        Assert.NotEmpty(CycleCountContract.Validate(dashboard, nullAccuracy.ToJsonString()));
    }

    /// <summary>
    /// Every <c>enum:</c> list of the frozen file (paths and schemas) is mapped to the production value set it stands for and is EQUAL to it in
    /// both directions — a value removed from the file or added to the code (or the other way round) turns this red. A new enum list in the
    /// file without a mapping here is red too. Wire spellings go through the service's own conversion (<c>WireNames</c>) where it has one.
    /// <para>Named exception (no enum in the code): <c>CycleCountAdjustment.integrityReason</c> — the service writes the two string literals
    /// <c>"KeyReused"</c> / <c>"HolderReversed"</c> (<c>CycleCountPostingEngine</c>), chosen by the integrity kinds of
    /// <c>CycleCountPostingKind</c>; the set is pinned to the names of those two kinds.</para>
    /// </summary>
    [Fact]
    public void Every_enum_list_equals_the_production_value_set_both_ways()
    {
        static string[] Names<T>() where T : struct, Enum => Enum.GetNames<T>();
        var countMovements = Enum.GetValues<Ledger.MovementType>().Where(Diten.InventoryService.Domain.CycleCounting.Rules.CycleCountDecisionRules.IsCountType)
            .Select(Diten.InventoryService.Domain.Rules.WireNames.ToWire).ToArray();
        var expected = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["paths./count-variances.get.parameters[0].schema"] = [ServiceContract.SourceCount, ServiceContract.SourceManual, ServiceContract.SourceAll],
            ["schemas.SkuLevel"] = Enum.GetValues<Ledger.SkuLevel>().Select(Diten.InventoryService.Domain.Rules.WireNames.ToWire).ToArray(),
            ["schemas.CycleCountType"] = Names<Dom.CycleCountType>(),
            ["schemas.CycleCountStatus"] = Names<Dom.CycleCountStatus>(),
            ["schemas.CycleCountLineOrigin"] = Names<Dom.CycleCountLineOrigin>(),
            ["schemas.CycleCountLineStatus"] = Names<Dom.CycleCountLineStatus>(),
            ["schemas.CycleCountDecision.properties.kind"] = Names<Dom.CycleCountDecisionKind>(),
            ["schemas.CycleCountDecision.properties.source"] = Names<Dom.CycleCountDecisionSource>(),
            ["schemas.CycleCountAdjustment.properties.movementType"] = countMovements,
            ["schemas.CycleCountAdjustment.properties.status"] = Names<Dom.CycleCountAdjustmentStatus>(),
            ["schemas.CycleCountAdjustment.properties.integrityReason"] = [nameof(PostingKind.KeyReused), nameof(PostingKind.HolderReversed)], // named exception
            ["schemas.CycleCountIntegrityResolution.properties.kind"] = Names<Dom.CycleCountIntegrityDecision>(),
            ["schemas.CountManualMovement.properties.movementType"] = countMovements,
            ["schemas.CycleCountEventKind"] = Names<Dom.CycleCountEventKind>(),
            ["schemas.BulkDeleteCycleCountsResult.properties.results.items.properties.outcome"] =
                [ServiceContract.RowDeleted, ServiceContract.RowConflict, ServiceContract.RowNotFound, ServiceContract.RowInvalidState],
            ["schemas.ResolveCountAdjustmentIntegrityRequest.properties.decision"] = Names<Dom.CycleCountIntegrityDecision>(),
            // 1.1.0 (DL-5): the Evidence Pack format / status (domain enums) and the 7 file languages (the service's text family)
            ["schemas.CountEvidenceFormat"] = Names<Dom.CountEvidenceFormat>(),
            ["schemas.CountEvidenceStatus"] = Names<Dom.CountEvidenceStatus>(),
            ["schemas.CountEvidenceLanguage"] = [.. CycleCountEvidenceText.Languages]
        };

        var found = new Dictionary<string, string[]>(StringComparer.Ordinal);
        void Scan(JsonNode? node, string at)
        {
            switch (node)
            {
                case JsonObject o:
                    if (o["enum"] is JsonArray values) found[at] = values.Select(v => v!.GetValue<string>()).ToArray();
                    foreach (var (k, v) in o) Scan(v, at.Length == 0 ? k : $"{at}.{k}");
                    break;
                case JsonArray a:
                    for (var i = 0; i < a.Count; i++) Scan(a[i], $"{at}[{i}]");
                    break;
            }
        }

        Scan(File["paths"], "paths");
        Scan(File["components"]!["schemas"], "schemas");
        Assert.Equal(expected.Keys.Order(StringComparer.Ordinal), found.Keys.Order(StringComparer.Ordinal));
        foreach (var (at, values) in found)
        {
            Assert.True(values.Distinct(StringComparer.Ordinal).Count() == values.Length, $"{at}: repeated value");
            Assert.True(expected[at].ToHashSet(StringComparer.Ordinal).SetEquals(values),
                $"{at}: file [{string.Join(", ", values)}] != code [{string.Join(", ", expected[at])}]");
        }
    }

    /// <summary>
    /// MOD-0181-FU01 AC-14 (DL-1): the query parameters of <c>listCycleCounts</c> are exactly the <c>[FromQuery]</c> names of
    /// <c>CycleCountsController.List</c> — both ways (a parameter the file names and the action does not bind would be silently ignored).
    /// </summary>
    [Fact]
    public void The_listCycleCounts_query_parameters_are_the_FromQuery_names_of_the_List_action_both_ways()
    {
        var declared = File["paths"]!["/cycle-counts"]!["get"]!["parameters"]!.AsArray()
            .Select(p => p!["$ref"] is { } reference ? File["components"]!["parameters"]![reference.GetValue<string>().Split('/')[^1]]! : p)
            .Where(p => p["in"]!.GetValue<string>() == "query").Select(p => p["name"]!.GetValue<string>()).ToArray();
        var bound = typeof(CycleCountsController).GetMethod(nameof(CycleCountsController.List))!.GetParameters()
            .Where(p => p.GetCustomAttribute<FromQueryAttribute>() is not null)
            .Select(p => p.GetCustomAttribute<FromQueryAttribute>()!.Name ?? p.Name!).ToArray();

        Assert.Equal(declared.Length, declared.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(new[] { "assignedTo", "page", "pageSize", "q", "status", "unassigned", "warehouseId" }, declared.Order(StringComparer.Ordinal));
        Assert.Equal(declared.Order(StringComparer.Ordinal), bound.Order(StringComparer.Ordinal));
        // every other parameter of the action is the cancellation token — nothing is bound from the body, the route or a header
        Assert.All(typeof(CycleCountsController).GetMethod(nameof(CycleCountsController.List))!.GetParameters()
            .Where(p => p.GetCustomAttribute<FromQueryAttribute>() is null), p => Assert.Equal(typeof(CancellationToken), p.ParameterType));
    }

    private static string ContractSchemasName(string operationId, int status) => TestInfrastructure.ContractSchemas.WmsResponse(operationId, status);
}
