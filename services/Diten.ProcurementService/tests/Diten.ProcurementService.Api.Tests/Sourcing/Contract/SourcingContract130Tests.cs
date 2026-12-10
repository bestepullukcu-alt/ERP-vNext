using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Xunit;
using static Diten.ProcurementService.Api.Tests.Suppliers.Contract.SupplierContractChecks;

namespace Diten.ProcurementService.Api.Tests.Sourcing;

/// <summary>
/// MOD-0145 DL-6 (pack §16 AC-13; Revizyon 3 F-4, Revizyon 7 H-7 / F-4): <c>sourcing.openapi.yaml</c> 1.2.0 → 1.3.0 (the number
/// is the slice-start <c>origin/main</c> version + one minor) is additive only — every node of the frozen 1.2.0 copy is still
/// there with the same value (only <c>info.version</c> differs; <c>StateConflict</c> and its users unchanged).
/// <c>recordBidEvaluation</c> carries the required <c>If-Match</c> and <c>Idempotency-Key</c>, 200 / 403 / 404 / 409 / 422 and
/// its own 409 component; <c>Bid</c> has an optional <c>version</c>; <c>createRfxEvent</c> answers 404; the create and bid 422
/// notes name SUPPLIER_NOT_TRANSACTABLE; the award 409 note names the closing date; no <c>RfxAwardedEvent</c> schema.
/// </summary>
public sealed class SourcingContract130Tests
{
    private const string ContractRelativePath = "docs/analysis/contracts/sourcing.openapi.yaml";
    private const string FixtureRelativePath =
        "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Sourcing/Contract/Fixtures/sourcing-v1.2.0.openapi.yaml";

    /// <summary>SHA-256 of <c>sourcing.openapi.yaml</c> 1.2.0 as frozen on <c>origin/main</c> <c>93cd3489c</c> (last change <c>a32ad6a45</c>).</summary>
    private const string Frozen120Sha256 = "eb0726143f1840c3ca1c9459dbf12abe156827c32e86011d67ed8622cfce11c2";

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
        Assert.Equal("MOD-0145", (string?)info["x-owner"]);
    }

    [Fact]
    public void Nothing_of_1_2_0_was_removed_or_changed() =>
        Assert.Empty(ContractAdditiveTestsBase.RemovedOrChanged(Parse(FixtureText), Parse(ContractText)));

    [Fact]
    public void The_DL6_additions_are_there() => Assert.Empty(MissingAdditions(Parse(ContractText)));

    [Fact]
    public void Guard_the_guard_a_removed_operation_an_optional_If_Match_a_missing_note_and_a_changed_conflict_turn_the_checks_red()
    {
        var contract = Parse(ContractText);

        var withoutOperation = (JsonObject)contract.DeepClone();
        ((JsonObject)withoutOperation["paths"]!).Remove("/events/{rfxId}/bids/{bidId}/evaluation");
        Assert.NotEmpty(MissingAdditions(withoutOperation));

        var optionalIfMatch = (JsonObject)contract.DeepClone();
        optionalIfMatch["components"]!["parameters"]!["IfMatch"]!["required"] = false;
        Assert.NotEmpty(MissingAdditions(optionalIfMatch));

        var without404 = (JsonObject)contract.DeepClone();
        ((JsonObject)without404["paths"]!["/events"]!["post"]!["responses"]!).Remove("404");
        Assert.NotEmpty(MissingAdditions(without404));

        var withEventSchema = (JsonObject)contract.DeepClone();
        withEventSchema["components"]!["schemas"]!["RfxAwardedEvent"] = new JsonObject { ["type"] = "object" };
        Assert.NotEmpty(MissingAdditions(withEventSchema));

        // the shared StateConflict text changed → a 1.2.0 node changed
        var changedConflict = (JsonObject)contract.DeepClone();
        changedConflict["components"]!["responses"]!["StateConflict"]!["description"] = "changed";
        Assert.NotEmpty(ContractAdditiveTestsBase.RemovedOrChanged(Parse(FixtureText), changedConflict));
    }

    private static List<string> MissingAdditions(JsonObject contract)
    {
        var missing = new List<string>();
        var paths = contract["paths"] as JsonObject;
        var components = contract["components"];

        var evaluation = paths?["/events/{rfxId}/bids/{bidId}/evaluation"]?["post"];
        if (evaluation?["operationId"]?.GetValue<string>() != "recordBidEvaluation")
        {
            missing.Add("recordBidEvaluation operation");
        }
        else
        {
            foreach (var code in new[] { "200", "403", "404", "409", "422" })
            {
                if (evaluation["responses"]?[code] is null) missing.Add($"recordBidEvaluation {code}");
            }

            if (evaluation["responses"]?["409"]?["$ref"]?.GetValue<string>() != "#/components/responses/ConcurrencyConflict")
                missing.Add("recordBidEvaluation 409 → ConcurrencyConflict");
            var refs = (evaluation["parameters"] as JsonArray)?.Select(p => p?["$ref"]?.GetValue<string>()).ToList() ?? [];
            foreach (var parameter in new[] { "#/components/parameters/IfMatch", "#/components/parameters/IdempotencyKey" })
            {
                if (!refs.Contains(parameter)) missing.Add($"recordBidEvaluation parameter {parameter}");
            }
        }

        if (components?["parameters"]?["IfMatch"]?["required"]?.GetValue<bool>() != true
            || components["parameters"]!["IfMatch"]!["name"]?.GetValue<string>() != "If-Match")
            missing.Add("IfMatch parameter (required header)");

        var conflict = components?["responses"]?["ConcurrencyConflict"]?["description"]?.GetValue<string>();
        if (conflict is null || !conflict.Contains("CONCURRENCY_CONFLICT", StringComparison.Ordinal))
            missing.Add("ConcurrencyConflict response names CONCURRENCY_CONFLICT");

        var bid = components?["schemas"]?["Bid"];
        if (bid?["properties"]?["version"]?["type"]?.GetValue<string>() != "integer")
            missing.Add("Bid.version");
        if ((bid?["required"] as JsonArray)?.Any(n => n?.GetValue<string>() == "version") == true)
            missing.Add("Bid.version must stay optional");

        if (paths?["/events"]?["post"]?["responses"]?["404"]?["$ref"]?.GetValue<string>() != "#/components/responses/UnknownReference")
            missing.Add("createRfxEvent 404 → UnknownReference");

        void Names(JsonNode? response, string what, string text)
        {
            var description = response?["description"]?.GetValue<string>();
            if (description is null || !description.Contains(text, StringComparison.Ordinal)) missing.Add($"{what} names {text}");
        }

        Names(paths?["/events"]?["post"]?["responses"]?["422"], "createRfxEvent 422", "SUPPLIER_NOT_TRANSACTABLE");
        Names(paths?["/events/{rfxId}/bids"]?["post"]?["responses"]?["422"], "submitBid 422", "SUPPLIER_NOT_TRANSACTABLE");
        Names(paths?["/events/{rfxId}/award"]?["post"]?["responses"]?["409"], "awardRfxEvent 409", "closesAt");

        if (components?["schemas"]?["RfxAwardedEvent"] is not null)
            missing.Add("RfxAwardedEvent schema must not be in the contract (Revizyon 3, F-4)");

        return missing;
    }
}
