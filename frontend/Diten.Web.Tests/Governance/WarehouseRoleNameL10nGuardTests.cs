using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace Diten.Web.Tests.Governance;

/// <summary>
/// MOD-0018-FU31 AC-14 — the three depot system roles (MOD-0178 PUTAWAY-PICKING-PACKING) have a localized name and
/// description in all SEVEN tenant languages and are drawn from the bridges of the three role screens. The expected role
/// set is read FROM THE PRODUCTION PROFILE SOURCE (no hand-typed list): a role added to the profile without resources is red
/// the moment it is written. The values are the owner-approved table of the pack (decision 02: K-2 / K-14).
///
/// AC-32 (1)–(2) — the Platform owner's conditions for <c>role_provisioning_skipped</c> (decision 04 / 06): the Platform
/// Audit Log resources and payload change by ADDITION only (digest of everything else = the base tree 603802760), and the
/// label lives in the resx, never as a literal in the screen's script or views.
/// </summary>
public sealed class WarehouseRoleNameL10nGuardTests
{
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

    private const string ProfilePath =
        "services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs";

    // The pack's "Görünen adlar" and "Açıklamalar" tables (Authorization Convention), as approved (K-2 / K-14).
    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Names = new Dictionary<string, IReadOnlyDictionary<string, string>>
    {
        ["WarehouseSupervisor"] = Row("Warehouse Supervisor", "Depo Sorumlusu", "Responsable d'entrepôt", "Supervisor de almacén", "仓库主管", "مشرف المستودع", "Начальник склада"),
        ["ShippingPlanner"] = Row("Shipping Planner", "Sevkiyat Planlayıcısı", "Planificateur des expéditions", "Planificador de envíos", "发运计划员", "مخطط الشحن", "Планировщик отгрузок"),
        ["WarehouseOperator"] = Row("Warehouse Operator", "Depo Operatörü", "Opérateur d'entrepôt", "Operario de almacén", "仓库操作员", "مشغل المستودع", "Оператор склада")
    };

    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Descriptions = new Dictionary<string, IReadOnlyDictionary<string, string>>
    {
        ["WarehouseSupervisor"] = Row(
            "Manages all warehouse tasks, location roles, outbound shipments and packages, including integrity resolution.",
            "Bütün depo görevlerini, lokasyon rollerini, outbound sevkiyatları ve kolileri yönetir; bütünlük hatalarını uzlaştırır.",
            "Gère toutes les tâches d'entrepôt, les rôles d'emplacement, les expéditions sortantes et les colis, y compris la résolution des incohérences.",
            "Gestiona todas las tareas de almacén, los roles de ubicación, los envíos de salida y los paquetes, incluida la resolución de incidencias de integridad.",
            "管理所有仓库任务、库位角色、出库发运和包裹，包括处理完整性错误。",
            "يدير جميع مهام المستودع وأدوار المواقع والشحنات الصادرة والطرود، بما في ذلك معالجة أخطاء السلامة.",
            "Управляет всеми складскими задачами, ролями мест хранения, исходящими отгрузками и упаковками, включая устранение ошибок целостности."),
        ["ShippingPlanner"] = Row(
            "Plans and releases outbound shipments and reads packages; sees the ship-to address.",
            "Outbound sevkiyatları planlar ve sevke hazırlar, kolileri okur; alıcı adresini görür.",
            "Planifie et libère les expéditions sortantes et consulte les colis ; voit l'adresse du destinataire.",
            "Planifica y libera los envíos de salida y consulta los paquetes; ve la dirección del destinatario.",
            "计划并放行出库发运，查看包裹；可见收货地址。",
            "يخطط الشحنات الصادرة ويجهزها للشحن ويطّلع على الطرود؛ يرى عنوان المستلم.",
            "Планирует и выпускает исходящие отгрузки, просматривает упаковки; видит адрес получателя."),
        ["WarehouseOperator"] = Row(
            "Confirms putaway and pick tasks and packs; does not see the ship-to address.",
            "Yerleştirme ve toplama görevlerini onaylar, koli hazırlar; alıcı adresini görmez.",
            "Confirme les tâches de rangement et de prélèvement et prépare les colis ; ne voit pas l'adresse du destinataire.",
            "Confirma las tareas de ubicación y de preparación y prepara paquetes; no ve la dirección del destinatario.",
            "确认上架和拣货任务并打包；不可见收货地址。",
            "يؤكد مهام التخزين والالتقاط ويجهز الطرود؛ لا يرى عنوان المستلم.",
            "Подтверждает задачи размещения и отбора и упаковывает; не видит адрес получателя.")
    };

    private static IReadOnlyDictionary<string, string> Row(params string[] values)
        => Languages.Zip(values).ToDictionary(pair => pair.First, pair => pair.Second);

    private static string Root()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "AGENTS.md"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Checkout required");
    }

    private static string Read(string relative) => File.ReadAllText(Path.Combine(Root(), relative));

    /// <summary>The dedicated role codes the production profile declares (<c>public const string …Role = "…";</c>).</summary>
    private static IReadOnlyList<string> ProfileRoles()
    {
        var roles = Regex.Matches(Read(ProfilePath), @"public const string \w+Role = ""(?<code>\w+)"";")
            .Select(m => m.Groups["code"].Value)
            .ToList();
        Assert.NotEmpty(roles);
        return roles;
    }

    private static IReadOnlyDictionary<string, string> Resx(string relative)
        => XDocument.Parse(Read(relative)).Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? string.Empty, StringComparer.Ordinal);

    // AC-14 (i), (ii), (iv). Sabotage: a row deleted from SharedResource.ar.resx, a value made equal to en, or a role added
    // to the profile without resources → red.
    [Fact]
    public void Every_depot_role_has_a_name_and_a_description_in_all_seven_languages_equal_to_the_approved_table()
    {
        var roles = ProfileRoles();
        Assert.Equal(Names.Keys.Order(StringComparer.Ordinal), roles.Order(StringComparer.Ordinal));
        var files = Languages.ToDictionary(lang => lang, lang => Resx($"frontend/Diten.Web/Resources/SharedResource.{lang}.resx"));

        foreach (var role in roles)
        {
            foreach (var (prefix, table) in new[] { ("RoleName_", Names), ("RoleDescription_", Descriptions) })
            {
                var key = prefix + role;
                foreach (var lang in Languages)
                {
                    Assert.True(files[lang].TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value), $"{key} missing or empty in {lang}");
                    Assert.Equal(table[role][lang], value);
                    if (lang != "en") Assert.NotEqual(files["en"][key], value);
                }
            }
        }
    }

    // AC-14 (iii). Sabotage: an entry removed from the Roles bridge → red.
    [Fact]
    public void The_three_role_screens_bridge_the_depot_role_names_and_the_two_description_screens_their_descriptions()
    {
        var roleAssignments = Read("frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml");
        var userRoleAssignments = Read("frontend/Diten.Web/Views/Governance/UserRoleAssignments/_IndexL10n.cshtml");
        var roles = Read("frontend/Diten.Web/Views/Governance/Roles/_IndexL10n.cshtml");

        foreach (var role in ProfileRoles())
        {
            var name = $"[\"{role}\"] = SharedLocalizer[\"RoleName_{role}\"].Value";
            var description = $"[\"{role}\"] = SharedLocalizer[\"RoleDescription_{role}\"].Value";
            Assert.Contains(name, roleAssignments);
            Assert.Contains(name, userRoleAssignments);
            Assert.Contains(name, roles);
            Assert.Contains(description, userRoleAssignments);
            Assert.Contains(description, roles);
        }

        Assert.Contains("RoleDescriptions = new Dictionary<string, string>", userRoleAssignments);
        Assert.Contains("RoleDescriptions = new Dictionary<string, string>", roles);
        Assert.Contains("RoleNames = new Dictionary<string, string>", roles);

        // The Roles screen draws a SYSTEM role's name (table column, quick view) and description from the bridge.
        var rolesJs = Read("frontend/Diten.Web/wwwroot/assets/js/Governance/Roles/index.js");
        Assert.Contains("(role?.isSystem && L().RoleNames?.[role.name])", rolesJs);
        Assert.Contains("(role?.isSystem && L().RoleDescriptions?.[role.name])", rolesJs);
        Assert.Contains("escapeHtml(roleDisplayName(full) || data)", rolesJs);
        Assert.Contains("byId('oc-desc').innerText = roleDescription(data)", rolesJs);
        var userRolesJs = Read("frontend/Diten.Web/wwwroot/assets/js/Governance/UserRoleAssignments/index.js");
        Assert.Contains("(role.isSystem && L.RoleDescriptions && L.RoleDescriptions[role.name])", userRolesJs);
    }

    // ── AC-32: the Platform owner's conditions for role_provisioning_skipped ─────────────────────────────────────────
    private const string SkipKey = "AuditLog.Event.role_provisioning_skipped";

    private const string PayloadLine =
        "            [\"role_provisioning_skipped\"] = Localizer[\"AuditLog.Event.role_provisioning_skipped\"].Value,\n";

    // Digests of the base tree 603802760 (measured at code time): the resx (name, value) set and the payload file text.
    private static readonly IReadOnlyDictionary<string, string> BaseResxDigest = new Dictionary<string, string>
    {
        ["en"] = "0ea620c153cd4b5c7ae5380e1424fd0f4e38107d17a2ef0975a9c1ffb03fae50",
        ["tr"] = "a6ac08fa6b23aeea3c17d4f258215cd22391a411b3d2dfdd6152db5eebf080b5"
    };

    private const string BasePayloadDigest = "e761c2eeb901aeef47bd747b0bfaac1ab98d65169667feea1d630450db13d3aa";

    private static string Sha256(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();

    // AC-32 (1) — additions only. Sabotage: an existing label (e.g. AuditLog.Event.role_created) changed → red.
    [Theory]
    [InlineData("en", "Role setup skipped (name in use)")]
    [InlineData("tr", "Rol kurulumu atlandı (ad kullanımda)")]
    public void Platform_audit_log_resx_only_adds_the_skip_label(string lang, string expected)
    {
        var rows = Resx($"frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.{lang}.resx");
        Assert.Equal(expected, rows[SkipKey]);
        var rest = rows.Where(kv => kv.Key != SkipKey)
            .Select(kv => kv.Key + "\u0001" + kv.Value)
            .Order(StringComparer.Ordinal);
        Assert.Equal(BaseResxDigest[lang], Sha256(string.Join("\n", rest)));
    }

    [Fact]
    public void Platform_audit_log_payload_only_adds_the_one_skip_line()
    {
        var text = Read("frontend/Diten.Web/Views/Platform/AuditLog/_IndexL10n.cshtml").Replace("\r\n", "\n");
        Assert.Contains(PayloadLine, text);
        Assert.Equal(BasePayloadDigest, Sha256(text.Replace(PayloadLine, string.Empty)));
    }

    // AC-32 (2) — the label lives in the resx; the screen's script and views never carry it as a literal.
    // Sabotage: the label written into Platform/AuditLog/index.js as a literal → red.
    [Fact]
    public void Platform_audit_log_screen_carries_the_skip_label_only_through_the_localizer()
    {
        var labels = new[] { "en", "tr" }
            .Select(lang => Resx($"frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.{lang}.resx")[SkipKey])
            .ToArray();
        var root = Root();
        var sources = Directory.EnumerateFiles(Path.Combine(root, "frontend/Diten.Web/wwwroot/assets/js/Platform/AuditLog"), "*.js")
            .Concat(Directory.EnumerateFiles(Path.Combine(root, "frontend/Diten.Web/Views/Platform/AuditLog"), "*.cshtml"))
            .ToList();
        Assert.NotEmpty(sources);
        foreach (var file in sources)
        {
            var text = File.ReadAllText(file);
            foreach (var label in labels) Assert.DoesNotContain(label, text);
        }

        Assert.Contains("[\"role_provisioning_skipped\"] = Localizer[\"AuditLog.Event.role_provisioning_skipped\"].Value",
            Read("frontend/Diten.Web/Views/Platform/AuditLog/_IndexL10n.cshtml"));
    }
}
