using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Xunit;
using static Diten.ProcurementService.Api.Tests.Suppliers.Contract.SupplierContractChecks;

namespace Diten.ProcurementService.Api.Tests.RequisitionPo;

/// <summary>
/// MOD-0141 DL-6 + DL-7 (WP-0141-APPROVAL-UPDATE-01 DL-1 + DL-2; pack §16 AC-12, §19 Revizyon 3 F-7): <c>requisition-po.openapi.yaml</c>
/// 1.2.0 → 1.3.0 is additive only — every node of the frozen 1.2.0 copy is still there with the same value (only
/// <c>info.version</c> differs); the two PATCH operations, the approve / reject operations, the optional <c>version</c> and
/// decision fields and the separate <c>ConcurrencyConflict</c> response are there; <c>StateConflict</c> is unchanged.
/// </summary>
public sealed class RequisitionPoContract130Tests
{
    private const string ContractRelativePath = "docs/analysis/contracts/requisition-po.openapi.yaml";
    private const string FixtureRelativePath =
        "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/RequisitionPo/Contract/Fixtures/requisition-po-v1.2.0.openapi.yaml";

    /// <summary>SHA-256 of <c>requisition-po.openapi.yaml</c> 1.2.0 as frozen on <c>origin/main</c> <c>108e6137e</c>.</summary>
    private const string Frozen120Sha256 = "c0052e81f5892f5749ba57296fff433519278a17a4d38020bab7ef2810d4268f";

    private static readonly string ContractText = Read(ContractRelativePath);
    private static readonly string FixtureText = Read(FixtureRelativePath);

    [Fact]
    public void The_fixture_is_the_frozen_1_2_0_file()
    {
        var sha = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(FixtureText))).ToLowerInvariant();
        Assert.Equal(Frozen120Sha256, sha);
        Assert.Equal("1.2.0", (string?)Parse(FixtureText)["info"]!["version"]);
    }

    [Fact]
    public void The_contract_is_1_3_0_and_frozen()
    {
        var info = Parse(ContractText)["info"]!;
        Assert.Equal("1.3.0", (string?)info["version"]);
        Assert.Equal("FROZEN", (string?)info["x-status"]);
        Assert.Equal("MOD-0141", (string?)info["x-owner"]);
    }

    [Fact]
    public void Nothing_of_1_2_0_was_removed_or_changed() =>
        Assert.Empty(ContractAdditiveTestsBase.RemovedOrChanged(Parse(FixtureText), Parse(ContractText)));

    [Fact]
    public void The_DL6_and_DL7_additions_are_there() => Assert.Empty(MissingAdditions(Parse(ContractText)));

    [Fact]
    public void Guard_the_guard_a_removed_operation_a_changed_conflict_response_and_a_missing_version_turn_the_checks_red()
    {
        var contract = Parse(ContractText);

        var withoutReject = (JsonObject)contract.DeepClone();
        ((JsonObject)withoutReject["paths"]!).Remove("/requisitions/{requisitionId}/reject");
        Assert.NotEmpty(MissingAdditions(withoutReject));

        var withoutVersion = (JsonObject)contract.DeepClone();
        ((JsonObject)withoutVersion["components"]!["schemas"]!["PurchaseOrder"]!["properties"]!).Remove("version");
        Assert.NotEmpty(MissingAdditions(withoutVersion));

        // CONCURRENCY_CONFLICT written into the shared StateConflict response (F-7 forbids it) → a 1.2.0 node changed
        var sharedConflict = (JsonObject)contract.DeepClone();
        sharedConflict["components"]!["responses"]!["StateConflict"]!["description"] = "INVALID_STATE | CONCURRENCY_CONFLICT";
        Assert.NotEmpty(ContractAdditiveTestsBase.RemovedOrChanged(Parse(FixtureText), sharedConflict));
    }

    private static List<string> MissingAdditions(JsonObject contract)
    {
        var missing = new List<string>();
        var paths = contract["paths"] as JsonObject;

        void Operation(string path, string method, string operationId, params string[] codes)
        {
            var operation = paths?[path]?[method];
            if (operation?["operationId"]?.GetValue<string>() != operationId)
            {
                missing.Add($"{path} {method} {operationId}");
                return;
            }

            foreach (var code in codes)
            {
                if (operation["responses"]?[code] is null)
                {
                    missing.Add($"{operationId} {code}");
                }
            }
        }

        Operation("/requisitions/{requisitionId}", "patch", "updateRequisition", "200", "403", "404", "409", "422");
        Operation("/purchase-orders/{poId}", "patch", "updatePurchaseOrder", "200", "403", "404", "409", "422");
        Operation("/requisitions/{requisitionId}/approve", "post", "approveRequisition", "200", "403", "404", "409", "422");
        Operation("/requisitions/{requisitionId}/reject", "post", "rejectRequisition", "200", "403", "404", "409", "422");

        foreach (var (path, operationId) in new[] { ("/requisitions/{requisitionId}", "updateRequisition"), ("/purchase-orders/{poId}", "updatePurchaseOrder") })
        {
            var conflict = paths?[path]?["patch"]?["responses"]?["409"]?["$ref"]?.GetValue<string>();
            if (conflict != "#/components/responses/ConcurrencyConflict")
            {
                missing.Add($"{operationId} 409 → ConcurrencyConflict");
            }

            var ifMatch = (paths?[path]?["patch"]?["parameters"] as JsonArray)?
                .Select(p => p?["$ref"]?.GetValue<string>() is { } reference
                    ? contract["components"]?["parameters"]?[reference.Split('/')[^1]]
                    : p)
                .Any(p => p?["name"]?.GetValue<string>() == "If-Match" && p?["in"]?.GetValue<string>() == "header"
                          && p?["required"]?.GetValue<bool>() == true) ?? false;
            if (!ifMatch)
            {
                missing.Add($"{operationId} If-Match header");
            }
        }

        var schemas = contract["components"]?["schemas"];
        foreach (var schema in new[] { "Requisition", "PurchaseOrder" })
        {
            if (schemas?[schema]?["properties"]?["version"]?["type"]?.GetValue<string>() != "integer")
            {
                missing.Add($"{schema}.version");
            }
        }

        foreach (var field in new[] { "submittedBy", "submittedAt", "decidedBy", "decidedAt", "decisionReason" })
        {
            if (schemas?["Requisition"]?["properties"]?[field] is null)
            {
                missing.Add($"Requisition.{field}");
            }
        }

        if (contract["components"]?["responses"]?["ConcurrencyConflict"] is null)
        {
            missing.Add("components.responses.ConcurrencyConflict");
        }

        return missing;
    }
}
