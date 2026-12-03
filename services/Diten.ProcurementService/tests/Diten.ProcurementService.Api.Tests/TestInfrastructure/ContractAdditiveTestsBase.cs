using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Diten.ProcurementService.Api.Tests.Suppliers.Contract;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.TestInfrastructure;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (the packs' DL-5: AC-C3 / AC-C6 "sözleşmeye yalnız ekleme; fark ölçümünde silinen / değişen öğe
/// 0") — a Procurement contract against the version it replaces. The previous version is a fixture copied from
/// <c>origin/main</c> and pinned by SHA-256; the check walks every node of the previous version and requires the same
/// node in the new one (object keys present, array positions kept, scalars equal). Only <c>info.version</c> may differ.
/// Additions anywhere are allowed. Every check returns its violations so the same check runs on sabotaged copies.
/// </summary>
public abstract class ContractAdditiveTestsBase
{
    protected abstract string ContractRelativePath { get; }
    protected abstract string FixtureRelativePath { get; }
    protected abstract string FixtureSha256 { get; }
    protected abstract string PreviousVersion { get; }
    protected abstract string NewVersion { get; }

    /// <summary>The operations this version adds (path, method, operationId).</summary>
    protected abstract (string Path, string OperationId)[] AddedGetOperations { get; }

    /// <summary>The list operation that gains the server-mode parameters, and the parameter names it must carry.</summary>
    protected abstract (string Path, string[] Parameters) ServerModeList { get; }

    /// <summary>A path whose first GET parameter existed in the previous version (the guard retypes it).</summary>
    protected virtual string RetypeTargetPath => ServerModeList.Path;

    protected string ContractText => SupplierContractChecks.Read(ContractRelativePath);
    protected string FixtureText => SupplierContractChecks.Read(FixtureRelativePath);

    public static List<string> RemovedOrChanged(JsonNode? before, JsonNode? after, string path = "")
    {
        var violations = new List<string>();
        Walk(before, after, path, violations);
        return violations;
    }

    private static void Walk(JsonNode? before, JsonNode? after, string path, List<string> violations)
    {
        if (path == "/info/version") return;
        switch (before)
        {
            case JsonObject o:
                if (after is not JsonObject n) { violations.Add($"{path}: object became {after?.GetType().Name ?? "missing"}"); return; }
                foreach (var (key, value) in o)
                {
                    if (!n.ContainsKey(key)) { violations.Add($"{path}/{key}: removed"); continue; }
                    Walk(value, n[key], $"{path}/{key}", violations);
                }

                return;
            case JsonArray a:
                if (after is not JsonArray m) { violations.Add($"{path}: array became {after?.GetType().Name ?? "missing"}"); return; }
                for (var i = 0; i < a.Count; i++)
                {
                    if (i >= m.Count) { violations.Add($"{path}/{i}: removed"); continue; }
                    Walk(a[i], m[i], $"{path}/{i}", violations);
                }

                return;
            default:
                var b = before?.ToJsonString();
                var c = after?.ToJsonString();
                if (b != c) violations.Add($"{path}: {b} → {c}");
                return;
        }
    }

    public static List<string> MissingAdditions(JsonObject contract, (string Path, string OperationId)[] operations, (string Path, string[] Parameters) list)
    {
        var missing = new List<string>();
        var paths = contract["paths"] as JsonObject;
        foreach (var (path, operationId) in operations)
        {
            var get = paths?[path]?["get"];
            if (get?["operationId"]?.GetValue<string>() != operationId) { missing.Add($"{path} GET {operationId}"); continue; }
            foreach (var code in new[] { "200", "400", "403", "413" })
                if (get["responses"]?[code] is null) missing.Add($"{operationId} {code}");
        }

        var names = (paths?[list.Path]?["get"]?["parameters"] as JsonArray)?
            .Select(p => p?["name"]?.GetValue<string>()).ToHashSet() ?? [];
        missing.AddRange(list.Parameters.Where(p => !names.Contains(p)).Select(p => $"{list.Path} GET parameter {p}"));
        return missing;
    }

    [Fact]
    public void The_fixture_is_the_previous_version_as_frozen_on_main()
    {
        var sha = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(FixtureText))).ToLowerInvariant();
        Assert.Equal(FixtureSha256, sha);
        Assert.Equal(PreviousVersion, SupplierContractChecks.Parse(FixtureText)["info"]!["version"]!.ToString());
    }

    [Fact]
    public void The_contract_is_the_next_minor_version_and_stays_frozen()
    {
        var contract = SupplierContractChecks.Parse(ContractText);
        Assert.Equal(NewVersion, contract["info"]!["version"]!.ToString());
        Assert.Equal("FROZEN", contract["info"]!["x-status"]!.ToString());
    }

    [Fact]
    public void Nothing_of_the_previous_version_was_removed_or_changed() =>
        Assert.Empty(RemovedOrChanged(SupplierContractChecks.Parse(FixtureText), SupplierContractChecks.Parse(ContractText)));

    [Fact]
    public void The_export_operation_and_the_server_mode_parameters_are_there() =>
        Assert.Empty(MissingAdditions(SupplierContractChecks.Parse(ContractText), AddedGetOperations, ServerModeList));

    [Fact]
    public void Guard_the_guard_a_removed_export_and_a_retyped_parameter_turn_the_checks_red()
    {
        var contract = SupplierContractChecks.Parse(ContractText);
        var withoutExport = (JsonObject)contract.DeepClone();
        ((JsonObject)withoutExport["paths"]!).Remove(AddedGetOperations[0].Path);
        Assert.NotEmpty(MissingAdditions(withoutExport, AddedGetOperations, ServerModeList));

        var before = SupplierContractChecks.Parse(FixtureText);
        var retyped = (JsonObject)contract.DeepClone();
        var firstParameter = retyped["paths"]![RetypeTargetPath]!["get"]!["parameters"]![0]!;
        firstParameter["schema"] = new JsonObject { ["type"] = "array", ["items"] = new JsonObject { ["type"] = "string" } };
        Assert.NotEmpty(RemovedOrChanged(before, retyped));
    }
}
