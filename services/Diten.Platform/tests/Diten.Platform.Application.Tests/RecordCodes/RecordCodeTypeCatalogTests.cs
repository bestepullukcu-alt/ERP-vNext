using System.Text.RegularExpressions;
using System.Reflection;
using Diten.Platform.API.Controllers;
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

        // §3 and the catalogue agree on MOD-0217 (D148): AGR is the rule row, CTR is MOD-0144's code and not an automatic row.
        Assert.Contains("AGR", automatic);
        Assert.DoesNotContain("CTR", automatic);
        foreach (var (type, slice) in RuleAheadOfCatalogue)
        {
            Assert.True(automatic.Contains(type), $"{type} is no longer an OTOMATİK row of §3: remove it from RuleAheadOfCatalogue");
            Assert.False(RecordCodeTypeCatalog.TryGet(type, out _), $"{type} is in the catalogue now ({slice}): remove it from RuleAheadOfCatalogue");
        }

        // DL-3 (AC-62): TTY is the İKİSİ DE type the engine is measured with; every row's class is §3's class.
        var expected = automatic.Where(type => !RuleAheadOfCatalogue.ContainsKey(type))
            .Append("PLN").Append("TTY")
            .OrderBy(type => type, StringComparer.Ordinal).ToArray();
        Assert.Equal(expected, RecordCodeTypeCatalog.All.Select(d => d.RecordType).OrderBy(type => type, StringComparer.Ordinal).ToArray());
        var classes = ClassesInTheRule();
        Assert.All(RecordCodeTypeCatalog.All, d => Assert.Equal(classes[d.RecordType], d.Class));
    }

    [Theory]
    [InlineData("ACC")]
    [InlineData("CMP")]
    [InlineData("GP")]
    [InlineData("UID")]
    [InlineData("IT")]
    [InlineData("PFL")]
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
        // MOD-0049-FU01 DL-1: the business partner is tenant-wide — group prefix only.
        Assert.Equal([RecordCodePrefixScope.Group], scopes["BPT"]);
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

    // ── AC-62 (DL-3) ────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC62_tty_is_a_both_type_with_group_scope_and_only_the_in_process_caller()
    {
        var tty = Assert.Single(RecordCodeTypeCatalog.All, d => d.RecordType == "TTY");

        Assert.Equal(("İKİSİ DE", "MOD-0024", InProcessCaller, "platform.tasks.task-types.manage"),
            (tty.Class, tty.OwnerModule, tty.AllowedCaller, tty.RequiredPermission));
        Assert.Equal([RecordCodePrefixScope.Group], tty.AllowedScopes);
        Assert.DoesNotContain(TrustedRecordCodeCredentialAuthenticator.Consumers, c => c.RecordTypes.Contains("TTY"));
    }

    [Fact]
    public void AC62_the_tty_permission_is_the_task_type_controller_key()
    {
        var keys = new[] { "CreateTaskType", "UpdateTaskType" }
            .Select(name => Assert.Single(typeof(TasksController).GetMethods(BindingFlags.Public | BindingFlags.Instance), m => m.Name == name))
            .Select(action => Assert.Single(action.GetCustomAttributes<HasPermissionAttribute>()).Permission)
            .ToArray();

        Assert.True(RecordCodeTypeCatalog.TryGet("TTY", out var tty));
        Assert.All(keys, key => Assert.Equal(key, tty.RequiredPermission));
    }

    /// <summary>
    /// Every catalogue row's class is the class of its §3 row, matched on the TYPE prefix column (r15, F-6). Two named cases:
    /// AGR is §3's own row since D148 (it was §3's CTR row under K-7), PLN is the "Abonelik Planı" row matched by its name (§3 writes "(bkz. §5.3)" for the prefix).
    /// A catalogue row that cannot be matched is red.
    /// </summary>
    [Fact]
    public void AC62_every_catalogue_class_is_the_rule_s_class()
    {
        var classes = ClassesInTheRule();

        foreach (var definition in RecordCodeTypeCatalog.All)
        {
            Assert.True(classes.TryGetValue(definition.RecordType, out var ruleClass), $"{definition.RecordType} has no §3 row");
            Assert.Equal(ruleClass, definition.Class);
        }

        Assert.Equal("İKİSİ DE", classes["TTY"]);
        Assert.Equal("İKİSİ DE", classes["PLN"]);
        Assert.Equal("OTOMATİK", classes["AGR"]);
    }

    [Fact]
    public void AC40_every_mapped_service_name_is_in_the_door_s_closed_set_with_the_Platform_itself()
    {
        Assert.Contains("Diten.Platform", TransactionOwnedAuditSourceServices.Names);
        Assert.All(TrustedRecordCodeCredentialAuthenticator.Consumers,
            consumer => Assert.Contains(consumer.SourceService, TransactionOwnedAuditSourceServices.Names));
        Assert.Equal(TrustedRecordCodeCredentialAuthenticator.Consumers.Count + 1, TransactionOwnedAuditSourceServices.Names.Count);
    }

    /// <summary>§3's class per catalogue type: the TYPE prefix column (AGR is §3's own row since D148), PLN for "Abonelik Planı".</summary>
    private static Dictionary<string, string> ClassesInTheRule()
    {
        var classes = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var cells in RuleRows())
        {
            var ruleClass = cells[2].StartsWith("İKİSİ DE", StringComparison.Ordinal) ? "İKİSİ DE" : cells[2];
            if (cells[1] == "Abonelik Planı")
            {
                classes["PLN"] = ruleClass;
                continue;
            }

            foreach (Match prefix in Regex.Matches(cells[3], "`([A-Z]+)`"))
            {
                // §3 writes AGR for MOD-0217 since D148 (main); the K-7 CTR -> AGR mapping is gone (INT-MAIN-SYNC-01).
                classes[prefix.Groups[1].Value] = ruleClass;
            }
        }

        return classes;
    }

    private static IEnumerable<string[]> RuleRows()
    {
        var rule = File.ReadAllLines(Path.Combine(RepoPaths.Root(), ".antigravity", "rules", "record-coding-standard.md"));
        var start = Array.FindIndex(rule, line => line.StartsWith("## 3.", StringComparison.Ordinal));
        var end = Array.FindIndex(rule, start + 1, line => line.StartsWith("## ", StringComparison.Ordinal));
        return rule[start..end]
            .Where(line => line.StartsWith('|'))
            .Select(line => line.Split('|').Select(cell => cell.Trim()).ToArray())
            .Where(cells => cells.Length > 4 && cells[2] is not ("Sınıf" or "---"));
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

    // ── AC-76, AC-85 (DL-4) ─────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC76_pln_is_a_platform_type_bound_to_the_in_process_platform_caller()
    {
        var pln = Assert.Single(RecordCodeTypeCatalog.All, d => d.RecordType == "PLN");

        Assert.Equal("İKİSİ DE", pln.Class);
        Assert.Equal([RecordCodePrefixScope.Platform], pln.AllowedScopes);
        Assert.Null(pln.AllowedCaller);
        Assert.Null(pln.RequiredPermission);
        Assert.Equal(new RecordCodePlatformBinding("Diten.Platform", "platform.subscription-plans.create"), pln.PlatformBinding);
        // No other row reaches the tenant-less arm, and no HTTP credential binding carries the type.
        Assert.All(RecordCodeTypeCatalog.All.Where(d => d.RecordType != "PLN"), d => Assert.Null(d.PlatformBinding));
        Assert.DoesNotContain("PLN", TrustedRecordCodeCredentialAuthenticator.Consumers.SelectMany(c => c.RecordTypes));
    }

    [Fact]
    public void AC76_the_pln_permission_is_the_plan_controller_key()
    {
        var create = typeof(SubscriptionPlansController).GetMethod(nameof(SubscriptionPlansController.Create))!;
        var key = Assert.Single(create.GetCustomAttributes<HasPermissionAttribute>()).Permission;

        Assert.True(RecordCodeTypeCatalog.TryGet("PLN", out var pln));
        Assert.Equal(key, pln.PlatformBinding!.RequiredPermission);
    }

    [Fact]
    public void AC85_the_task_type_code_actions_carry_the_task_type_key()
    {
        Assert.True(RecordCodeTypeCatalog.TryGet("TTY", out var tty));
        var actions = new[]
        {
            nameof(TasksController.GetTaskTypeCodePreview), nameof(TasksController.GetTaskTypeCodeHistory), nameof(TasksController.ChangeTaskTypeCode)
        };

        foreach (var action in actions)
        {
            var method = typeof(TasksController).GetMethod(action)!;
            Assert.Equal(tty.RequiredPermission, Assert.Single(method.GetCustomAttributes<HasPermissionAttribute>()).Permission);
        }

        // The plan's two code reads carry the plan family's own keys.
        Assert.Equal("platform.subscription-plans.create", Assert.Single(typeof(SubscriptionPlansController)
            .GetMethod(nameof(SubscriptionPlansController.GetCodePreview))!.GetCustomAttributes<HasPermissionAttribute>()).Permission);
        Assert.Equal("platform.subscription-plans.read", Assert.Single(typeof(SubscriptionPlansController)
            .GetMethod(nameof(SubscriptionPlansController.GetCodeHistory))!.GetCustomAttributes<HasPermissionAttribute>()).Permission);
    }
}
