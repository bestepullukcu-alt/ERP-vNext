using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Tests.TestInfrastructure;
using MongoDB.Driver;
using Xunit;
using YamlDotNet.Serialization;

namespace Diten.InventoryService.Tests.Expiry;

/// <summary>
/// D-28 (MOD-0176 bug fix, FEFO-BUNDLE 1.4.0) — "Raf Ömrü Kuralları ve Ayarlar" showed the person who saved the policy as
/// "58f27678 · bilinmeyen kullanıcı": the policy reads carried only the user id and the Web asked AuthService's display-label read with
/// the READER's token, which needs <c>auth.users.lookup</c> — a key an expiry role does not have (403 → no name). The service now names
/// <c>updatedBy</c> / <c>changedBy</c> itself, by the name the central audit queue recorded for the SAME save (correlation id + user,
/// this company) — the reader needs nothing but <c>expiry.policies.read</c>. Nothing recorded → no name (never the id, never borrowed).
/// </summary>
public sealed class ExpiryPolicyNameTests : IClassFixture<ExpiryApiFactory>
{
    private const string FrozenFefoV130Sha256 = "20a54dde7934cb17a86c4411d663c51e155df5993626cf08ae867e1badcb97d6";

    private readonly ExpiryApiFactory _factory;

    public ExpiryPolicyNameTests(ExpiryApiFactory factory) => _factory = factory;

    private static readonly string[] ManagerKeys = ["expiry.policies.read", "expiry.policies.manage"];

    [Fact]
    public async Task A_reader_with_only_the_policy_read_key_sees_who_saved_the_policy_by_the_name_at_the_save()
    {
        var s = new ExpiryScenario(_factory);
        var ayse = Guid.NewGuid();
        var ayseToken = TestTokens.Mint(s.Tenant, s.Ledger.LegalEntity, ayse, ManagerKeys, [new Claim("name", "Ayşe Demir")]);
        var reader = s.Mint(Guid.NewGuid(), ["expiry.policies.read"]);   // the D-28 reader: no auth.users.lookup, no other key

        Assert.Equal(200, (await s.PutPolicyAsync(ExpiryScenario.Policy(approaching: 120, critical: 45), "\"0\"", ayseToken)).Status);

        var policy = await s.ExpectAsync(HttpMethod.Get, "/api/expiry/policy", reader, null, 200);
        Assert.Equal((ayse.ToString("D"), "Ayşe Demir"), (policy.GetProperty("updatedBy").GetProperty("userId").GetString(),
            policy.GetProperty("updatedBy").GetProperty("name").GetString()));
        var history = await s.ExpectAsync(HttpMethod.Get, "/api/expiry/policy/history", reader, null, 200);
        Assert.Equal(2, history.GetProperty("items").GetArrayLength());
        Assert.All(history.GetProperty("items").EnumerateArray(), row => Assert.Equal("Ayşe Demir", row.GetProperty("changedBy").GetProperty("name").GetString()));

        // a second save by a user whose token carries no name: the head is not named by Ayşe's earlier save, her rows keep her name
        var mehmet = Guid.NewGuid();
        Assert.Equal(200, (await s.PutPolicyAsync(ExpiryScenario.Policy(approaching: 100, critical: 45), "W/\"1\"", s.Mint(mehmet, ManagerKeys))).Status);
        policy = await s.ExpectAsync(HttpMethod.Get, "/api/expiry/policy", reader, null, 200);
        Assert.Equal(mehmet.ToString("D"), policy.GetProperty("updatedBy").GetProperty("userId").GetString());
        Assert.False(policy.GetProperty("updatedBy").TryGetProperty("name", out _));
        var rows = (await s.ExpectAsync(HttpMethod.Get, "/api/expiry/policy/history", reader, null, 200)).GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(3, rows.Count);
        Assert.False(rows[0].GetProperty("changedBy").TryGetProperty("name", out _));                       // newest first: Mehmet's row
        Assert.Equal(mehmet.ToString("D"), rows[0].GetProperty("changedBy").GetProperty("userId").GetString());
        Assert.All(rows.Skip(1), row => Assert.Equal("Ayşe Demir", row.GetProperty("changedBy").GetProperty("name").GetString()));
    }

    [Fact]
    public async Task A_name_recorded_for_another_company_of_the_tenant_never_names_this_company_policy()
    {
        var s = new ExpiryScenario(_factory);
        var ayse = Guid.NewGuid();
        var ayseToken = TestTokens.Mint(s.Tenant, s.Ledger.LegalEntity, ayse, ManagerKeys, [new Claim("name", "Ayşe Demir")]);
        Assert.Equal(200, (await s.PutPolicyAsync(ExpiryScenario.Policy(critical: 40), "\"0\"", ayseToken)).Status);

        var outbox = Diten.InventoryService.Tests.CentralAudit.CentralAuditInventoryTests.Outbox(_factory);
        var moved = await outbox.UpdateManyAsync(Builders<CentralAuditOutboxRecord>.Filter.Where(x => x.TenantId == s.Tenant && x.ActorId == ayse),
            Builders<CentralAuditOutboxRecord>.Update.Set(x => x.CompanyId, Guid.NewGuid()));
        Assert.True(moved.ModifiedCount > 0);

        var policy = await s.ExpectAsync(HttpMethod.Get, "/api/expiry/policy", s.AdminToken, null, 200);
        Assert.False(policy.GetProperty("updatedBy").TryGetProperty("name", out _));
        var row = Assert.Single((await s.ExpectAsync(HttpMethod.Get, "/api/expiry/policy/history", s.AdminToken, null, 200)).GetProperty("items").EnumerateArray());
        Assert.False(row.GetProperty("changedBy").TryGetProperty("name", out _));
    }

    // ── the contract step ────────────────────────────────────────────────────────────────────────────────────────────────────────

    private static JsonObject Load(string path)
        => (JsonObject)JsonNode.Parse(JsonSerializer.Serialize(new DeserializerBuilder().Build().Deserialize<object>(File.ReadAllText(path))))!;

    private static List<string> Strings(JsonNode? node) => node!.AsArray().Select(v => v!.GetValue<string>()).ToList();

    [Fact]
    public void The_fefo_v1_3_0_fixture_is_the_frozen_file_byte_for_byte()
        => Assert.Equal(FrozenFefoV130Sha256,
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(File.ReadAllText(FefoRecalledContractTests.FixtureV130Path).Replace("\r\n", "\n")))).ToLowerInvariant());

    [Fact]
    public void The_1_4_0_change_is_the_optional_UserRef_name_and_one_changelog_line()
    {
        var before = Load(FefoRecalledContractTests.FixtureV130Path);
        var after = Load(ContractSchemas.FefoContractPath);
        Assert.Equal(("1.3.0", "1.4.0"), (before["info"]!["version"]!.GetValue<string>(), after["info"]!["version"]!.GetValue<string>()));
        var oldLog = Strings(before["info"]!["x-changelog"]);
        var newLog = Strings(after["info"]!["x-changelog"]);
        Assert.Equal(oldLog, newLog.Take(oldLog.Count));
        Assert.StartsWith("1.4.0 — additive (D-28", Assert.Single(newLog.Skip(oldLog.Count)));

        var userRef = after["components"]!["schemas"]!["UserRef"]!.AsObject();
        Assert.Equal(["userId"], Strings(userRef["required"]));                                               // optional: nothing required changed
        Assert.Equal("string", userRef["properties"]!["name"]!["type"]!.GetValue<string>());

        foreach (var doc in new[] { before, after })
        {
            doc["info"]!.AsObject().Remove("version");
            doc["info"]!.AsObject().Remove("x-changelog");
        }

        after["components"]!["schemas"]!["UserRef"]!["properties"]!.AsObject().Remove("name");
        Assert.True(JsonNode.DeepEquals(before, after), "fefo.openapi.yaml 1.4.0 changes more than UserRef.name, the version and the changelog.");
    }
}
