using System.Text.RegularExpressions;
using System.Reflection;
using Diten.Platform.API.Controllers.Platform;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Features.Audit;
using Diten.Platform.Domain.Enums.RecordCodes;
using Diten.Platform.Domain.Features.RecordCodes;
using Xunit;

namespace Diten.Platform.Application.Tests.RecordCodes;

/// <summary>
/// MOD-0040-FU02 AC-9 / AC-14 / AC-16 / AC-40 — the code catalogue pinned to RCS-001 §3 (read from the rule file), the
/// allowed scope per type, the consumers' closed type lists, and the source-service names the door accepts.
/// </summary>
public sealed class RecordCodeTypeCatalogTests
{
    /// <summary>The one named difference from §3 (K-7): MOD-0217 is AGR, §3 still says CTR until DL-7 (A-3).</summary>
    private static readonly (string Rule, string Catalog) NamedException = ("CTR", "AGR");

    /// <summary>
    /// §3 rows that are ahead of the catalogue: the type is OTOMATİK in the rule and its code is issued today by another counter, the
    /// catalogue entry comes with a later slice. Each row names that slice; the test turns red when the rule row is gone or the catalogue
    /// gains the type, so the row is removed then. CNT (MOD-0181 count number): MOD-0178's temporary counter (Q-7 = B) until MOD-0040-FU02
    /// DL-8 (owner decision 2026-11-10, option a).
    /// ORD (RCS-001 §3, MOD-0168, kullanıcı onayı 2026-10-20): ortak üretici gelene kadar CRM kendi sayacıyla üretir; FU-0040-FU02-ORD ile kalkar.
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string> RuleAheadOfCatalogue = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["CNT"] = "MOD-0040-FU02 DL-8",
        ["WAV"] = "MOD-0040-FU02 DL-8",
        ["DVC"] = "MOD-0040-FU02 DL-8",
        ["LBL"] = "MOD-0040-FU02 DL-8",
        ["TPX"] = "MOD-0040-FU02 DL-8",
        ["BPT"] = "MOD-0049-FU01 DL-1",
        ["PUT"] = "MOD-0040-FU02 DL-8",
        ["PCK"] = "MOD-0040-FU02 DL-8",
        ["OUT"] = "MOD-0040-FU02 DL-8",
        ["PKG"] = "MOD-0040-FU02 DL-8",
        ["ORD"] = "FU-0040-FU02-ORD",
    };

    [Fact]
    public void AC16_the_catalogue_holds_every_automatic_row_of_RCS001_section_3_and_PLN_and_nothing_else()
    {
        var automatic = AutomaticTypesInTheRule();

        Assert.Contains(NamedException.Rule, automatic); // §3 changed: remove the named exception from this test (DL-7)
        Assert.DoesNotContain(NamedException.Catalog, automatic);
        foreach (var (type, slice) in RuleAheadOfCatalogue)
        {
            Assert.True(automatic.Contains(type), $"{type} is no longer an OTOMATİK row of §3: remove it from RuleAheadOfCatalogue");
            Assert.False(RecordCodeTypeCatalog.TryGet(type, out _), $"{type} is in the catalogue now ({slice}): remove it from RuleAheadOfCatalogue");
        }

        var expected = automatic.Where(type => !RuleAheadOfCatalogue.ContainsKey(type))
            .Select(type => type == NamedException.Rule ? NamedException.Catalog : type).Append("PLN")
            .OrderBy(type => type, StringComparer.Ordinal).ToArray();
        Assert.Equal(expected, RecordCodeTypeCatalog.All.Select(d => d.RecordType).OrderBy(type => type, StringComparer.Ordinal).ToArray());
        Assert.All(RecordCodeTypeCatalog.All.Where(d => d.RecordType != "PLN"), d => Assert.Equal("OTOMATİK", d.Class));
        Assert.Equal("İKİSİ DE", Assert.Single(RecordCodeTypeCatalog.All, d => d.RecordType == "PLN").Class);
    }

    [Theory]
    [InlineData("ACC")]
    [InlineData("CMP")]
    [InlineData("GP")]
    [InlineData("UID")]
    [InlineData("IT")]
    [InlineData("TTY")]
    [InlineData("PUT")]
    [InlineData("CTR")]
    [InlineData("ORD")]
    [InlineData("XYZ")]
    public void AC14_kalsin_ikisi_de_old_and_unknown_types_are_not_in_the_catalogue(string recordType) =>
        Assert.False(RecordCodeTypeCatalog.TryGet(recordType, out _));

    [Fact]
    public void AC09_each_type_allows_exactly_its_scopes_and_PLN_has_no_caller()
    {
        var scopes = RecordCodeTypeCatalog.All.ToDictionary(d => d.RecordType, d => d.AllowedScopes.OrderBy(s => s).ToArray());
        Assert.Equal([RecordCodePrefixScope.Group], scopes["BNK"]);
        Assert.Equal([RecordCodePrefixScope.LegalEntity, RecordCodePrefixScope.Group], scopes["BAC"]);
        foreach (var type in new[] { "PAY", "APD", "ARI", "CPS", "CTP", "AGR" })
        {
            Assert.Equal([RecordCodePrefixScope.LegalEntity], scopes[type]);
        }

        Assert.Equal([RecordCodePrefixScope.Platform], scopes["PLN"]);
        var pln = Assert.Single(RecordCodeTypeCatalog.All, d => d.RecordType == "PLN");
        Assert.Null(pln.AllowedCaller);
        Assert.Null(pln.RequiredPermission);

        // DL-2 (AC-48 replaces this test's ORG / POS sentence): one scope, LegalEntity.
        Assert.Equal([RecordCodePrefixScope.LegalEntity], scopes["ORG"]);
        Assert.Equal([RecordCodePrefixScope.LegalEntity], scopes["POS"]);
    }

    [Fact]
    public void AC14_the_consumer_map_is_the_catalogue_s_callers_and_no_binding_can_ask_for_another_s_types()
    {
        foreach (var consumer in TrustedRecordCodeCredentialAuthenticator.Consumers)
        {
            foreach (var type in consumer.RecordTypes)
            {
                Assert.True(RecordCodeTypeCatalog.TryGet(type, out var definition), type);
                Assert.Equal(consumer.SourceService, definition.AllowedCaller);
            }
        }

        var mapped = TrustedRecordCodeCredentialAuthenticator.Consumers.SelectMany(c => c.RecordTypes).ToArray();
        Assert.Equal(mapped.Length, mapped.Distinct(StringComparer.Ordinal).Count());
        // DL-2: Diten.Platform is the in-process caller (ORG / POS) and has no HTTP binding; every other caller is the map.
        Assert.Equal(RecordCodeTypeCatalog.All
                .Where(d => d.AllowedCaller is not null && d.AllowedCaller != InProcessCaller)
                .Select(d => d.RecordType).OrderBy(t => t),
            mapped.OrderBy(t => t));
        Assert.DoesNotContain("ORG", mapped);
        Assert.DoesNotContain("POS", mapped);
        Assert.DoesNotContain("PLN", mapped);
    }

    // ── AC-48 (DL-2) ────────────────────────────────────────────────────────────────────────────────────────

    private const string InProcessCaller = "Diten.Platform";

    [Theory]
    [InlineData("ORG", "platform.organization-units.create")]
    [InlineData("POS", "platform.positions.create")]
    public void AC48_org_and_pos_allow_only_legal_entity_and_only_the_in_process_caller(string recordType, string permission)
    {
        var definition = Assert.Single(RecordCodeTypeCatalog.All, d => d.RecordType == recordType);

        Assert.Equal([RecordCodePrefixScope.LegalEntity], definition.AllowedScopes);
        Assert.Equal(InProcessCaller, definition.AllowedCaller);
        Assert.Equal(permission, definition.RequiredPermission);
        Assert.DoesNotContain(TrustedRecordCodeCredentialAuthenticator.Consumers, c => c.RecordTypes.Contains(recordType));
        Assert.DoesNotContain(TrustedRecordCodeCredentialAuthenticator.Consumers, c => c.SourceService == InProcessCaller);
        Assert.Equal(3, TransactionOwnedAuditSourceServices.Names.Count);
        Assert.Contains(InProcessCaller, TransactionOwnedAuditSourceServices.Names);
    }

    [Theory]
    [InlineData("ORG", typeof(OrganizationUnitsController))]
    [InlineData("POS", typeof(PositionsController))]
    public void AC48_the_catalogue_permission_is_the_controller_s_has_permission_key(string recordType, Type controller)
    {
        var create = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .Single(m => m.GetCustomAttribute<Microsoft.AspNetCore.Mvc.HttpPostAttribute>() is { Template: null });
        var key = Assert.Single(create.GetCustomAttributes<HasPermissionAttribute>()).Permission;

        Assert.True(RecordCodeTypeCatalog.TryGet(recordType, out var definition));
        Assert.Equal(key, definition.RequiredPermission);
    }

    [Fact]
    public void AC40_every_mapped_service_name_is_in_the_door_s_closed_set_with_the_Platform_itself()
    {
        Assert.Contains("Diten.Platform", TransactionOwnedAuditSourceServices.Names);
        Assert.All(TrustedRecordCodeCredentialAuthenticator.Consumers,
            consumer => Assert.Contains(consumer.SourceService, TransactionOwnedAuditSourceServices.Names));
        Assert.Equal(TrustedRecordCodeCredentialAuthenticator.Consumers.Count + 1, TransactionOwnedAuditSourceServices.Names.Count);
    }

    private static string[] AutomaticTypesInTheRule()
    {
        var rule = File.ReadAllLines(Path.Combine(RepoPaths.Root(), ".antigravity", "rules", "record-coding-standard.md"));
        var start = Array.FindIndex(rule, line => line.StartsWith("## 3.", StringComparison.Ordinal));
        var end = Array.FindIndex(rule, start + 1, line => line.StartsWith("## ", StringComparison.Ordinal));
        return rule[start..end]
            .Where(line => line.StartsWith('|'))
            .Select(line => line.Split('|').Select(cell => cell.Trim()).ToArray())
            .Where(cells => cells.Length > 4 && cells[2] == "OTOMATİK")
            .Select(cells => Regex.Match(cells[3], "`([A-Z]+)`").Groups[1].Value)
            .ToArray();
    }
}
