using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Xunit;
using static Diten.ProcurementService.Api.Tests.Suppliers.Contract.SupplierContractChecks;

namespace Diten.ProcurementService.Api.Tests.Contracting;

/// <summary>
/// MOD-0144 DL-6 (pack §16 AC-13, Revizyon 4 F-3, Revizyon 5 X-2, Revizyon 6 D-02): <c>contracting.openapi.yaml</c> 1.2.0 → 1.3.0
/// is additive only — every node of the frozen 1.2.0 copy is still there with the same value (only <c>info.version</c>
/// differs; <c>ContractUpsert.currency</c> stays optional in the schema); <c>submitContract</c> and <c>withdrawContract</c>
/// carry 200 / 403 / 404 / 409 / 422; <c>activateContract</c> carries a 422 naming CONTRACT_EFFECTIVE_TO_PAST; the create and
/// update 422 descriptions name the new RFx code (create also SUPPLIER_NOT_TRANSACTABLE); terminate says Expired is terminated.
/// </summary>
public sealed class ContractingContract130Tests
{
    private const string ContractRelativePath = "docs/analysis/contracts/contracting.openapi.yaml";
    private const string FixtureRelativePath =
        "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Contracting/Contract/Fixtures/contracting-v1.2.0.openapi.yaml";

    /// <summary>SHA-256 of <c>contracting.openapi.yaml</c> 1.2.0 as frozen on <c>origin/main</c> <c>adcdf19c6</c> (last change <c>a32ad6a45</c>).</summary>
    private const string Frozen120Sha256 = "c53deb59c889be78c4e1a946444990a7e58991f6aa7683bf84be7abd4ec6931b";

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
        Assert.Equal("MOD-0144", (string?)info["x-owner"]);
    }

    [Fact]
    public void Nothing_of_1_2_0_was_removed_or_changed() =>
        Assert.Empty(ContractAdditiveTestsBase.RemovedOrChanged(Parse(FixtureText), Parse(ContractText)));

    [Fact]
    public void The_DL6_additions_are_there() => Assert.Empty(MissingAdditions(Parse(ContractText)));

    [Fact]
    public void Guard_the_guard_a_removed_operation_a_missing_code_and_a_required_currency_turn_the_checks_red()
    {
        var contract = Parse(ContractText);

        var withoutWithdraw = (JsonObject)contract.DeepClone();
        ((JsonObject)withoutWithdraw["paths"]!).Remove("/{contractId}/withdraw");
        Assert.NotEmpty(MissingAdditions(withoutWithdraw));

        var withoutActivate422 = (JsonObject)contract.DeepClone();
        ((JsonObject)withoutActivate422["paths"]!["/{contractId}/activate"]!["post"]!["responses"]!).Remove("422");
        Assert.NotEmpty(MissingAdditions(withoutActivate422));

        var withoutRfxNote = (JsonObject)contract.DeepClone();
        withoutRfxNote["paths"]!["/{contractId}"]!["patch"]!["responses"]!["422"]!["description"] = "VALIDATION_FAILED";
        Assert.NotEmpty(MissingAdditions(withoutRfxNote));

        // currency made required in the schema (AC-13 forbids it) → a 1.2.0 node changed
        var requiredCurrency = (JsonObject)contract.DeepClone();
        requiredCurrency["components"]!["schemas"]!["ContractUpsert"]!["required"] = new JsonArray("supplierId", "currency", "title", "effectiveFrom");
        Assert.NotEmpty(ContractAdditiveTestsBase.RemovedOrChanged(Parse(FixtureText), requiredCurrency));
    }

    private static List<string> MissingAdditions(JsonObject contract)
    {
        var missing = new List<string>();
        var paths = contract["paths"] as JsonObject;

        JsonNode? Operation(string path, string method, string operationId, params string[] codes)
        {
            var operation = paths?[path]?[method];
            if (operation?["operationId"]?.GetValue<string>() != operationId)
            {
                missing.Add($"{path} {method} {operationId}");
                return null;
            }

            foreach (var code in codes)
            {
                if (operation["responses"]?[code] is null)
                {
                    missing.Add($"{operationId} {code}");
                }
            }

            return operation;
        }

        void Names(JsonNode? operation, string operationId, string where, params string[] texts)
        {
            var text = where == "description" ? operation?["description"]?.GetValue<string>() : operation?["responses"]?[where]?["description"]?.GetValue<string>();
            foreach (var expected in texts)
            {
                if (text is null || !text.Contains(expected, StringComparison.Ordinal))
                {
                    missing.Add($"{operationId} {where} names {expected}");
                }
            }
        }

        Operation("/{contractId}/submit", "post", "submitContract", "200", "403", "404", "409", "422");
        Operation("/{contractId}/withdraw", "post", "withdrawContract", "200", "403", "404", "409", "422");
        Names(Operation("/{contractId}/activate", "post", "activateContract", "422"), "activateContract", "422", "CONTRACT_EFFECTIVE_TO_PAST");
        Names(Operation("/", "post", "createContract", "422"), "createContract", "422", "CONTRACT_RFX_NOT_AWARDED_TO_SUPPLIER", "SUPPLIER_NOT_TRANSACTABLE", "currency");
        Names(Operation("/{contractId}", "patch", "updateContract", "422"), "updateContract", "422", "CONTRACT_RFX_NOT_AWARDED_TO_SUPPLIER", "currency");
        Names(Operation("/{contractId}/terminate", "post", "terminateContract"), "terminateContract", "description", "Expired");

        var status = contract["components"]?["schemas"]?["Contract"]?["properties"]?["status"]?["description"]?.GetValue<string>();
        if (status is null || !status.Contains("Expired", StringComparison.Ordinal))
        {
            missing.Add("Contract.status derived Expired note");
        }

        if (((contract["components"]?["schemas"]?["ContractUpsert"]?["required"] as JsonArray)?.Select(n => n?.GetValue<string>()) ?? []).Contains("currency"))
        {
            missing.Add("ContractUpsert.currency must stay optional");
        }

        return missing;
    }
}
