using System.Security.Cryptography;
using System.Text.Json;
using Xunit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0290-FU04 S4 — the contract file the schema tests read. v1.1 is not on this branch: the YAML is copied byte for
/// byte from the contract (1.1.0-draft.17, MOD-0290-FU07 DL-1; provenance in Fixtures/.../SOURCE.txt) and
/// pinned by SHA-256; the JSON next to it is its rendering (YAML → JSON, no edit) and is tied back to the YAML by every
/// name it carries.
/// <para>
/// What the pins catch: a fixture byte changed HERE. They cannot see the line move on — a contract changed by CT keeps
/// these pins green until the fixture is copied again. That drift is the job of
/// <see cref="S4_Fixture_v11_is_the_contract_lines_current_file"/>: where the line's worktree is on the machine it
/// compares the two; where it is not, the test says so by name (it is not proof then).
/// </para>
/// </summary>
public sealed class ProductMasterContractFixtureTests
{
    public const string V11YamlSha256 = "0129f81ef1861aa56933af94a66997b7f5ea5a6db330564a0ddc364ccdd9b7db";
    public const string V11JsonSha256 = "467de609d03a07ce817c6bc73edc46b20bcc5ac1a0fc64d1a5ed244de771c0ef";
    public const string V10JsonSha256 = "9dec887b5b124acfa8d022df155789113fded5abc06e976b41366a1950182e8d";
    // The frozen v1.0 (the contract line's product-master-bundle.v1.0.openapi.yaml; measured byte-identical to the v1.0
    // file this branch carries). Copied too, so the test never reads outside its fixtures.
    public const string V10YamlSha256 = "8c5ed4679319be39f73ad6b03fa89beb734ea16d8607cdb1c5b53844a383ca3a";

    [Fact]
    public void S4_Fixture_v11_yaml_is_the_pinned_contract_draft_byte_for_byte() =>
        Assert.Equal(V11YamlSha256, Sha256(ProductMasterContractSchema.FixturePath(ProductMasterContractSchema.V11Yaml)));

    // S4 FIX1 (R6): the fixture against the contract line's own file, found through SOURCE.txt (the line's worktree next
    // to this one under .claude/worktrees). S4 FIX2 (M5): where the line is not on the machine (CI, another checkout) the
    // test is SKIPPED by name — reported as skipped, never as a green that proved nothing.
    [ContractLineFact]
    public void S4_Fixture_v11_is_the_contract_lines_current_file()
    {
        var line = ContractLine.Locate()!;
        Assert.True(V11YamlSha256 == Sha256(line.V11),
            "The contract line moved on: copy its product-master-bundle.openapi.yaml into the fixture again (and its JSON).");
        Assert.Equal(V10YamlSha256, Sha256(line.V10));
    }


    [Fact]
    public void S4_Fixture_json_renderings_are_pinned()
    {
        Assert.Equal(V11JsonSha256, Sha256(ProductMasterContractSchema.FixturePath(ProductMasterContractSchema.V11Json)));
        Assert.Equal(V10JsonSha256, Sha256(ProductMasterContractSchema.FixturePath(ProductMasterContractSchema.V10Json)));
    }

    [Fact]
    public void S4_Fixture_v10_yaml_is_the_frozen_v10() =>
        Assert.Equal(V10YamlSha256, Sha256(ProductMasterContractSchema.FixturePath(ProductMasterContractSchema.V10Yaml)));

    // The JSON is the YAML's rendering: every path, operation, schema, property and enum value it names is in the YAML.
    [Fact]
    public void S4_Fixture_json_names_only_what_the_yaml_says()
    {
        var yaml = File.ReadAllText(ProductMasterContractSchema.FixturePath(ProductMasterContractSchema.V11Yaml));
        var root = ProductMasterContractSchema.V11.Root;
        Assert.Equal("1.1.0-draft.17", root.GetProperty("info").GetProperty("version").GetString());
        var names = new List<string>();
        foreach (var path in root.GetProperty("paths").EnumerateObject())
        {
            names.Add(path.Name);
            foreach (var operation in path.Value.EnumerateObject())
                if (operation.Value.TryGetProperty("operationId", out var id)) names.Add(id.GetString()!);
        }
        foreach (var schema in root.GetProperty("components").GetProperty("schemas").EnumerateObject())
        {
            names.Add(schema.Name + ":");
            if (schema.Value.TryGetProperty("properties", out var properties))
                names.AddRange(properties.EnumerateObject().Select(x => x.Name + ":"));
            if (schema.Value.TryGetProperty("enum", out var values))
                names.AddRange(values.EnumerateArray().Select(x => x.GetString()!));
        }
        Assert.True(names.Count > 100, $"only {names.Count} names read");
        Assert.All(names, name => Assert.Contains(name, yaml, StringComparison.Ordinal));
    }

    // The validator itself: every example the contract carries passes its own schema (the contract says it was checked);
    // a broken answer does not.
    [Fact]
    public void S4_Validator_accepts_every_contract_example()
    {
        var schema = ProductMasterContractSchema.V11;
        var checkedExamples = 0;
        foreach (var path in schema.Root.GetProperty("paths").EnumerateObject())
        foreach (var operation in path.Value.EnumerateObject())
        {
            if (!operation.Value.TryGetProperty("operationId", out var id)) continue;
            foreach (var response in operation.Value.GetProperty("responses").EnumerateObject())
            {
                if (!response.Value.TryGetProperty("content", out var content)
                    || !content.GetProperty("application/json").TryGetProperty("examples", out var examples)) continue;
                foreach (var example in examples.EnumerateObject())
                {
                    var failures = schema.ValidateResponse(id.GetString()!, int.Parse(response.Name),
                        example.Value.GetProperty("value"));
                    Assert.True(failures.Count == 0, $"{id.GetString()} / {example.Name}: {string.Join("; ", failures)}");
                    checkedExamples++;
                }
            }
        }
        Assert.True(checkedExamples >= 15, $"only {checkedExamples} examples");
    }

    [Theory]
    [InlineData("""{"skuId":"not-a-uuid","skuLevel":"Item","contractVersion":"v1.1"}""", "is not a uuid")]
    [InlineData("""{"skuId":"d4e5f6a7-0000-0000-0000-000000000003","skuLevel":"Box","contractVersion":"v1.1"}""", "is not in the enum")]
    [InlineData("""{"skuId":"d4e5f6a7-0000-0000-0000-000000000003","lotControlled":"yes","contractVersion":"v1.1"}""", "is not boolean|null")]
    [InlineData("""{"skuId":"d4e5f6a7-0000-0000-0000-000000000003","shelfLifeDaysSource":null}""", "null is not allowed")]
    [InlineData("""{"skuId":"d4e5f6a7-0000-0000-0000-000000000003","onHand":5}""", "'onHand' is not in the contract")]
    [InlineData("""{"skuId":"d4e5f6a7-0000-0000-0000-000000000003","packQuantity":"1e3"}""", "does not match")]
    public void S4_Validator_refuses_a_wrong_sku_answer(string body, string expected)
    {
        using var document = JsonDocument.Parse(body);
        var failures = ProductMasterContractSchema.V11.ValidateResponse("getSku", 200, document.RootElement);
        Assert.Contains(failures, failure => failure.Contains(expected, StringComparison.Ordinal));
    }

    [Fact]
    public void S4_Validator_refuses_a_stockable_row_without_its_required_fields()
    {
        using var document = JsonDocument.Parse(
            """{"items":[{"skuId":"d4e5f6a7-0000-0000-0000-000000000003","skuLevel":"Item"}],"page":1,"pageSize":25,"totalCount":1,"contractVersion":"v1.1"}""");
        var failures = ProductMasterContractSchema.V11.ValidateResponse("searchStockableItems", 200, document.RootElement);
        Assert.Contains(failures, failure => failure.Contains("required 'itemKind' is missing", StringComparison.Ordinal));
    }

    internal static string Sha256(string path) =>
        Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}

/// <summary>The contract line's two files on this machine (SOURCE.txt names them), or null when the line is not here.</summary>
internal sealed record ContractLine(string Worktree, string V11, string V10)
{
    public static ContractLine? Locate()
    {
        var source = File.ReadAllLines(ProductMasterContractSchema.FixturePath("SOURCE.txt"));
        var worktree = Value(source, "worktree:");
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (directory.Name != "worktrees" || directory.Parent?.Name != ".claude") continue;
            var root = Path.Combine(directory.FullName, worktree);
            var line = new ContractLine(worktree, Path.Combine(root, Value(source, "v1.1:")), Path.Combine(root, Value(source, "v1.0:")));
            return File.Exists(line.V11) ? line : null;
        }
        return null;
    }

    private static string Value(IEnumerable<string> lines, string key) =>
        lines.Single(line => line.StartsWith(key, StringComparison.Ordinal))[key.Length..].Trim();
}

/// <summary>A fact that runs only where the contract line is on the machine; elsewhere it is reported SKIPPED by name.</summary>
public sealed class ContractLineFactAttribute : FactAttribute
{
    public ContractLineFactAttribute()
    {
        if (ContractLine.Locate() is null)
            // WP-CI-SERVICE-TESTS-05 (BL-646 item 6): the reason starts with a code, so the CI skip check can name it
            // (scripts/ci-skip-allowlist.tsv, mdm-api CONTRACT_LINE_ABSENT, at most 1) instead of counting it as unexplained.
            Skip = "CONTRACT_LINE_ABSENT: the contract line (SOURCE.txt) is not on this machine: the fixture was not compared with the line's current file.";
    }
}
