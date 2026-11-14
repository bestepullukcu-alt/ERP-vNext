using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.InventoryService.Api.ThirdPartyLogistics;
using Diten.InventoryService.Api.Warehouse;
using Diten.InventoryService.Application.Features.ThirdPartyChannels;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyPartners;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using Diten.InventoryService.Infrastructure.Authorization;
using Diten.InventoryService.Persistence.ThirdPartyLogistics;
using Diten.InventoryService.Tests.Architecture;
using Diten.InventoryService.Tests.TestInfrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;

namespace Diten.InventoryService.Tests.ThirdPartyLogistics;

/// <summary>
/// MOD-0179 DL-1 — the guards that read PRODUCTION code (types by reflection, sources from the repo): the draft's binding table against the
/// controllers (AC-1), no business-partner master data on the link (AC-2), action-level permissions, no anonymous action and the manifest
/// (AC-7), no member for a secret (AC-9), Find-only on other modules and no stock (AC-22), GET / POST only and no delete (AC-23), the seven
/// languages (pack §3 "Dil").
/// </summary>
public sealed class ThirdPartyArchitectureTests
{
    private const string ControllerNamespace = "Diten.InventoryService.Api.Controllers.ThirdPartyLogistics";

    private static readonly string[] OwnFolders =
    [
        "Diten.InventoryService.Domain/ThirdPartyLogistics/", "Diten.InventoryService.Application/Features/ThirdPartyLogistics/",
        "Diten.InventoryService.Application/Features/ThirdPartyPartners/", "Diten.InventoryService.Application/Features/ThirdPartyChannels/",
        "Diten.InventoryService.Application/Features/ThirdPartyMappings/", "Diten.InventoryService.Persistence/ThirdPartyLogistics/",
        "Diten.InventoryService.Api/ThirdPartyLogistics/", "Diten.InventoryService.Api/Controllers/ThirdPartyLogistics/"
    ];

    /// <summary>Every production source file of MOD-0179, comments removed.</summary>
    private static IReadOnlyList<SourceScan.SourceFile> OwnSources()
    {
        var files = SourceScan.Production().Where(f => OwnFolders.Any(folder => f.RelativePath.Replace('\\', '/').Contains(folder, StringComparison.Ordinal)))
            .Where(f => f.RelativePath.EndsWith(".cs", StringComparison.Ordinal))
            .Select(f => f with { Body = SourceScan.WithoutComments(f.Body) }).ToList();
        Assert.True(files.Count >= 75, $"the scan found only {files.Count} MOD-0179 source files"); // the scan is not vacuous
        return files;
    }

    private static IReadOnlyList<Type> Controllers()
        => typeof(ThirdPartyLogisticsManifestProvider).Assembly.GetTypes()
            .Where(t => typeof(Microsoft.AspNetCore.Mvc.ControllerBase).IsAssignableFrom(t) && !t.IsAbstract && t.Namespace == ControllerNamespace).ToList();

    private static IReadOnlyList<MethodInfo> Actions()
        => Controllers().SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any()).ToList();

    private static string Key(MethodInfo action) => action.GetCustomAttribute<HasPermissionAttribute>()?.Policy?.Replace("Permission:", string.Empty) ?? string.Empty;

    private static string Route(HttpMethodAttribute http) => $"{http.HttpMethods.Single()} /{Regex.Replace(http.Template!, @":guid\}", "}")}";

    private static bool IsPermissionAttribute(object attribute) => Regex.IsMatch(attribute.GetType().Name, "^Has(Any)?Permission");

    // ── AC-1 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC1_the_draft_names_the_42_endpoints_and_its_DL1_table_is_the_controllers_routes_and_keys()
    {
        var rows = ThirdPartyDraftContract.DraftRows();
        var inbound = ThirdPartyDraftContract.InboundRows();
        Assert.Equal(41, rows.Count);      // every management endpoint of pack §3
        Assert.Single(inbound);            // + the signed inbound endpoint (no permission key) = 42
        Assert.Equal("POST /third-party-logistics/inbound/{keyId}/messages", inbound[0].Method + " " + inbound[0].Path);
        Assert.Equal(42, rows.Select(r => r.OperationId).Append(inbound[0].OperationId).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(41, rows.Select(r => r.Method + " " + r.Path).Distinct(StringComparer.Ordinal).Count());
        Assert.All(rows, r => Assert.StartsWith(ThirdPartyLogisticsPermissions.Prefix, r.Permission, StringComparison.Ordinal));
        Assert.All(rows, r => Assert.Contains(r.Method, new[] { "GET", "POST" })); // no PUT / DELETE anywhere in the bundle
        Assert.All(rows, r => Assert.StartsWith("/third-party-logistics/", r.Path, StringComparison.Ordinal));

        var draft = File.ReadAllText(Path.Combine(RepoPaths.Root, ThirdPartyDraftContract.DraftPath.Replace('/', Path.DirectorySeparatorChar)));
        // the points the draft must state (pack §8.16, §8.17; WP §1.1)
        foreach (var point in new[]
                 {
                     "1.0.0-draft", "TASLAK", "paket kazanır", "1ac6e1a7a22a05c90c56a69ffe65e2a9b7ea62b79e35b7db31eadbddc7d354ab", "Q-15 açık", "BRIDGE-BASE",
                     "X-TPL-Timestamp", "X-TPL-Signature", "X-TPL-Message-Id", "X-Tenant-Id", "401 gövdesizdir", "InvoiceAdvice", "v1.1 ekleri", "EDIFACT", "X12",
                     "ShipmentInstruction", "InventoryReport"
                 })
        {
            Assert.Contains(point, draft);
        }

        Assert.DoesNotContain("FROZEN`\n", draft.Replace("`FROZEN` işareti koymaz", string.Empty)); // the developer does not freeze

        var binding = rows.Where(r => r.Dl1).Select(r => $"{r.Method} {r.Path} {r.Permission}").Order(StringComparer.Ordinal).ToList();
        var served = Actions().SelectMany(a => a.GetCustomAttributes<HttpMethodAttribute>().Select(h => $"{Route(h)} {Key(a)}")).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(17, binding.Count);
        Assert.Equal(binding, served); // the draft's binding table = what the service serves (route, verb, key)

        // the test's own operation table (what the contract handler validates) is the draft's DL-1 table too
        Assert.Equal(rows.Where(r => r.Dl1).Select(r => $"{r.Method} {r.Path} {r.OperationId}").Order(StringComparer.Ordinal),
            ThirdPartyDraftContract.Operations.Select(o => $"{o.Method} /{o.Template} {o.OperationId}").Order(StringComparer.Ordinal));

        // the operationIds stored on the idempotency records are the draft's
        var ops = typeof(ThirdPartyContract).GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.Name.StartsWith("Op", StringComparison.Ordinal))
            .Select(f => (string)f.GetRawConstantValue()!).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(12, ops.Count);
        Assert.Equal(rows.Where(r => r.Dl1 && r.Method == "POST").Select(r => r.OperationId).Order(StringComparer.Ordinal), ops);
    }

    // ── AC-2 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC2_the_partner_link_carries_no_name_address_contact_or_tax_number_of_the_business_partner()
    {
        // the business partner's master data stays in MDM: the entity keeps its id and its immutable code only
        var forbidden = new Regex("^(Name|DisplayName|LegalName|TradeName|Title|Address.*|Street|City|Country.*|PostalCode|Contact.*|Phone.*|Email.*|Tax.*|Vat.*)$",
            RegexOptions.IgnoreCase);
        var entity = typeof(ThirdPartyPartner).GetProperties().Select(p => p.Name).ToList();
        Assert.Contains(nameof(ThirdPartyPartner.BusinessPartnerId), entity);
        Assert.Contains(nameof(ThirdPartyPartner.PartnerCode), entity);
        Assert.DoesNotContain(entity, name => forbidden.IsMatch(name));
        Assert.DoesNotContain(typeof(ThirdPartyThresholds).GetProperties(), p => forbidden.IsMatch(p.Name));

        // … and no form can send one: neither the input record nor the reader's member lists
        Assert.DoesNotContain(typeof(ThirdPartyPartnerFormInput).GetProperties(), p => forbidden.IsMatch(p.Name));
        Assert.DoesNotContain(ThirdPartyRequestReader.PartnerCreateMembers.Concat(ThirdPartyRequestReader.PartnerUpdateMembers), name => forbidden.IsMatch(name));

        // the port to MDM is read-only (no write member)
        Assert.Equal(["GetAsync", "ListAsync"], typeof(IBusinessPartnerDirectory).GetMethods().Select(m => m.Name).Order(StringComparer.Ordinal));
    }

    // ── AC-7 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC7_every_action_carries_its_own_key_no_class_carries_one_and_no_action_is_anonymous()
    {
        Assert.Equal(3, Controllers().Count);
        Assert.Equal(17, Actions().Count);
        Assert.All(Controllers(), c => Assert.Equal(ControllerNamespace, c.Namespace)); // never MOD-0178's Controllers.Warehouse

        // (a) every management action enforces a warehouse.third-party-logistics.* key AT ACTION LEVEL
        Assert.All(Actions(), a => Assert.StartsWith(ThirdPartyLogisticsPermissions.Prefix, Key(a), StringComparison.Ordinal));

        // (b) no class of the namespace — the shared base included — carries a permission attribute (pack §14, F-12): a class-level key would
        //     satisfy the service's AuthorizationGuardTests for an action that has none
        foreach (var controller in Controllers())
        {
            for (var type = controller; type is not null && type != typeof(object); type = type.BaseType)
                Assert.DoesNotContain(type.GetCustomAttributes(false), IsPermissionAttribute);
            Assert.Single(controller.GetCustomAttributes<AuthorizeAttribute>(true)); // the plain [Authorize] only
        }

        // (c) DL-1 has no anonymous action at all (the signed inbound action arrives with DL-5 and is the only one that ever may be)
        Assert.DoesNotContain(Controllers(), c => c.GetCustomAttributes<AllowAnonymousAttribute>(true).Any());
        Assert.DoesNotContain(Actions(), a => a.GetCustomAttributes<AllowAnonymousAttribute>(true).Any());
        Assert.DoesNotContain(OwnSources(), f => f.Body.Contains("AllowAnonymous", StringComparison.Ordinal));
    }

    [Fact]
    public void AC7_the_manifest_declares_exactly_the_third_party_logistics_keys_the_slice_implements()
    {
        var enforced = Actions().Select(Key).Distinct(StringComparer.Ordinal).ToList();
        var manifest = new ThirdPartyLogisticsManifestProvider().GetManifest();
        var declared = manifest.Pages.Select(p => p.RequiredPermission).Concat(manifest.Pages.SelectMany(p => p.Actions).Select(a => a.PermissionKey))
            .Concat(manifest.ApiPermissions.Select(p => p.PermissionKey)).ToList();

        // the own completeness case (the counterpart of the MOD-0173 test's Controllers.ThirdPartyLogistics exclusion, X-9): every enforced key
        // is reachable from the THIRD-PARTY-LOGISTICS manifest; the manifest declares nothing but the slice's keys, each once
        Assert.Equal(declared.Count, declared.Distinct(StringComparer.Ordinal).Count());
        Assert.All(enforced, key => Assert.Contains(key, declared));
        Assert.Equal(ThirdPartyLogisticsPermissions.Implemented.Order(StringComparer.Ordinal), declared.Order(StringComparer.Ordinal));
        Assert.Equal(11, declared.Count);
        Assert.All(declared, key => Assert.StartsWith(ThirdPartyLogisticsPermissions.Prefix, key, StringComparison.Ordinal));

        // the only declared key without an endpoint is settings.read (its page is DL-3; CT decision B-1)
        Assert.Equal(ThirdPartyLogisticsPermissions.DeclaredWithoutEndpoint, declared.Except(enforced, StringComparer.Ordinal));
        Assert.Equal([ThirdPartyLogisticsPermissions.SettingsRead], ThirdPartyLogisticsPermissions.DeclaredWithoutEndpoint);

        Assert.Equal(ThirdPartyCentralAudit.Module, manifest.ModuleCode);
        Assert.Equal("THIRD-PARTY-LOGISTICS", manifest.ModuleCode);
        Assert.Equal(179, manifest.SortOrder);
        Assert.Empty(manifest.Pages); // DL-1 has no screen (DL-3)

        // no verb the platform does not know, and no delete key (pack §14, G-0179-01)
        Assert.All(declared, key => Assert.Contains(key.Split('.')[^1], new[] { "read", "create", "update", "activate", "deactivate", "configure" }));

        // MOD-0178's manifest holds none of the sub-namespace
        var warehouse = new PutawayPickingPackingManifestProvider().GetManifest();
        var warehouseKeys = warehouse.Pages.Select(p => p.RequiredPermission).Concat(warehouse.Pages.SelectMany(p => p.Actions).Select(a => a.PermissionKey))
            .Concat(warehouse.ApiPermissions.Select(p => p.PermissionKey)).ToList();
        Assert.NotEmpty(warehouseKeys);
        Assert.DoesNotContain(warehouseKeys, k => k.StartsWith(ThirdPartyLogisticsPermissions.Prefix, StringComparison.Ordinal));
    }

    [Fact]
    public void B1_each_endpoint_enforces_the_key_the_control_tower_decided()
    {
        var expected = new Dictionary<string, string>
        {
            ["GET /third-party-logistics/partners"] = ThirdPartyLogisticsPermissions.PartnersRead,
            ["GET /third-party-logistics/partners/{partnerId}"] = ThirdPartyLogisticsPermissions.PartnersRead,
            ["POST /third-party-logistics/partners"] = ThirdPartyLogisticsPermissions.PartnersCreate,
            ["POST /third-party-logistics/partners/{partnerId}/update"] = ThirdPartyLogisticsPermissions.PartnersUpdate,
            ["POST /third-party-logistics/partners/{partnerId}/suspend"] = ThirdPartyLogisticsPermissions.PartnersDeactivate,
            ["POST /third-party-logistics/partners/{partnerId}/activate"] = ThirdPartyLogisticsPermissions.PartnersActivate,
            ["POST /third-party-logistics/partners/{partnerId}/thresholds"] = ThirdPartyLogisticsPermissions.SettingsConfigure,
            ["GET /third-party-logistics/channels"] = ThirdPartyLogisticsPermissions.ChannelsRead,
            ["GET /third-party-logistics/channels/{channelId}"] = ThirdPartyLogisticsPermissions.ChannelsRead,
            ["POST /third-party-logistics/channels"] = ThirdPartyLogisticsPermissions.ChannelsConfigure,
            ["POST /third-party-logistics/channels/{channelId}/update"] = ThirdPartyLogisticsPermissions.ChannelsConfigure,
            ["POST /third-party-logistics/channels/{channelId}/close"] = ThirdPartyLogisticsPermissions.ChannelsConfigure,
            ["POST /third-party-logistics/channels/{channelId}/open"] = ThirdPartyLogisticsPermissions.ChannelsConfigure,
            ["GET /third-party-logistics/mappings"] = ThirdPartyLogisticsPermissions.MappingsRead,
            ["POST /third-party-logistics/mappings"] = ThirdPartyLogisticsPermissions.MappingsUpdate,
            ["POST /third-party-logistics/mappings/{mappingId}/update"] = ThirdPartyLogisticsPermissions.MappingsUpdate,
            ["POST /third-party-logistics/mappings/{mappingId}/deactivate"] = ThirdPartyLogisticsPermissions.MappingsUpdate
        };
        var served = Actions().ToDictionary(a => Route(a.GetCustomAttributes<HttpMethodAttribute>().Single()), Key);
        Assert.Equal(expected.OrderBy(p => p.Key, StringComparer.Ordinal), served.OrderBy(p => p.Key, StringComparer.Ordinal));
    }

    // ── AC-9 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC9_no_answer_form_or_stored_record_has_a_member_for_a_secret_value()
    {
        // a channel answer says of a secret: its name, whether it is set, when its reference was set — and nothing else
        Assert.Equal(["IsSet", "Name", "RefSetAt"], typeof(ThirdPartyChannelSecretDto).GetProperties().Select(p => p.Name).Order(StringComparer.Ordinal));
        var secretish = new Regex("Secret(?!s$)|Password|ApiKey|Token|Credential|Signature|^Ref$|^Value$", RegexOptions.IgnoreCase);
        foreach (var type in new[] { typeof(ThirdPartyChannelDto), typeof(ThirdPartyChannelApiDto), typeof(ThirdPartyChannelFormInput), typeof(ThirdPartyApiInput),
                     typeof(ThirdPartyCommandRequest), typeof(ThirdPartyApiSettings) })
        {
            Assert.DoesNotContain(type.GetProperties(), p => secretish.IsMatch(p.Name));
        }

        // the stored reference names the secret and the configuration key — it has no member for a value
        Assert.Equal(["Name", "Ref", "RefSetAt", "RefSetBy"], typeof(ThirdPartySecretRef).GetProperties().Select(p => p.Name).Order(StringComparer.Ordinal));

        // no body can carry a secret, a reference or the inbound key id: the reader's member lists are closed and secret-free
        Assert.Equal(["authType", "outboundBaseUrl", "timeoutSeconds"], ThirdPartyRequestReader.ApiMembers.Order(StringComparer.Ordinal));
        var members = ThirdPartyRequestReader.ChannelCreateMembers.Concat(ThirdPartyRequestReader.ChannelUpdateMembers).Concat(ThirdPartyRequestReader.ApiMembers).ToList();
        Assert.DoesNotContain(members, name => Regex.IsMatch(name, "secret|ref$|key(?!$)|inboundKeyId|password|token", RegexOptions.IgnoreCase) && name != "idempotencyKey");

        // DL-1 has no command that writes a reference or resolves one for use: only the DTO builder asks "is it set"
        var resolving = OwnSources().Where(f => f.Body.Contains(".ResolveAsync(", StringComparison.Ordinal)).Select(f => Path.GetFileName(f.RelativePath)).ToList();
        Assert.Equal(["ThirdPartyChannelModels.cs"], resolving);
        Assert.DoesNotContain(OwnSources(), f => Regex.IsMatch(f.Body, @"SecretRefs\s*(=|\.Add|\.Insert)") && !f.RelativePath.Replace('\\', '/').Contains("/Entities/"));
    }

    // ── AC-22 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC22_no_3PL_record_is_stock_and_3PL_code_only_finds_in_other_modules_data()
    {
        var entities = typeof(ThirdPartyPartner).Assembly.GetTypes().Where(t => t.Namespace == "Diten.InventoryService.Domain.ThirdPartyLogistics.Entities").ToList();
        Assert.True(entities.Count >= 6);
        Assert.DoesNotContain(entities.SelectMany(t => t.GetProperties()),
            p => Regex.IsMatch(p.Name, "^(OnHand|Available|Reserved|Quantity|Balance|InTransit|Stock.*Quantity)$", RegexOptions.IgnoreCase));

        var sources = OwnSources();
        // none of the owners' repositories is named anywhere in MOD-0179 — LOCATION is read through MOD-0179's own Find-only reader
        var repositories = new Regex(@"\bI(Location|WarehouseTask|OutboundShipment|CycleCount|Lot|Serial|InventoryLedger|WarehouseLocationRole|Reservation|Wave|Barcode)Repository\b");
        Assert.DoesNotContain(sources, f => repositories.IsMatch(f.Body));

        // the reader of LOCATION: Find only
        var reader = Assert.Single(sources, f => Path.GetFileName(f.RelativePath) == "ThirdPartyWarehouseReader.cs").Body;
        Assert.Contains(".Find(", reader);
        Assert.DoesNotMatch(@"\.(Insert|Update|Replace|Delete|BulkWrite|FindOneAnd)\w*\(", reader);

        // in MOD-0179's Persistence every collection handle is a wms_tpl_* one — except the reader's LOCATION handle
        var persistence = sources.Where(f => f.RelativePath.Replace('\\', '/').Contains("Diten.InventoryService.Persistence/ThirdPartyLogistics/")).ToList();
        Assert.Equal(5, persistence.Count);
        foreach (var file in persistence)
        {
            var handles = Regex.Matches(file.Body, @"GetCollection<[^>]+>\(([^)]*)\)").Select(m => m.Groups[1].Value.Trim()).ToList();
            if (Path.GetFileName(file.RelativePath) == "ThirdPartyWarehouseReader.cs")
                Assert.Equal(["InventoryCollections.Locations"], handles);
            else
                Assert.All(handles, arg => Assert.StartsWith("ThirdPartyLogisticsCollections.", arg, StringComparison.Ordinal));
        }

        Assert.Equal(4, ThirdPartyLogisticsCollections.All.Count);
        Assert.All(ThirdPartyLogisticsCollections.All, name => Assert.StartsWith("wms_tpl_", name, StringComparison.Ordinal));
        Assert.Equal(7, ThirdPartyIndexConfiguration.UniqueIndexes.Count);
    }

    // ── AC-23 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC23_the_3PL_controllers_open_GET_and_POST_only_under_api_warehouse_and_nothing_deletes()
    {
        Assert.All(Controllers(), c => Assert.Equal("api/warehouse", c.GetCustomAttribute<Microsoft.AspNetCore.Mvc.RouteAttribute>()!.Template));
        var verbs = Actions().SelectMany(a => a.GetCustomAttributes<HttpMethodAttribute>()).ToList();
        Assert.All(verbs, h =>
        {
            Assert.Contains(h.HttpMethods.Single(), new[] { "GET", "POST" });
            Assert.StartsWith("third-party-logistics/", h.Template, StringComparison.Ordinal);
        });
        // every path id is :guid constrained
        Assert.All(verbs.Where(h => h.Template!.Contains('{')), h => Assert.Matches(@"\{[a-zA-Z]+Id:guid\}", h.Template!));
        // the source carries no other verb attribute either (the Gateway route test reads the source)
        Assert.DoesNotContain(OwnSources(), f => Regex.IsMatch(f.Body, @"\[Http(Put|Delete|Patch)\b"));

        // nothing of MOD-0179 is deleted (pack §2.3 rule 6, G-0179-01): no delete command, no delete member on the store, no delete call
        var types = typeof(ThirdPartyContract).Assembly.GetTypes().Where(t => (t.Namespace ?? string.Empty).Contains(".ThirdParty", StringComparison.Ordinal)).ToList();
        Assert.DoesNotContain(types, t => Regex.IsMatch(t.Name, "^(Bulk)?Delete|^Remove"));
        var store = typeof(IThirdPartyRepository).GetMethods().Concat(typeof(IThirdPartyWriteSession).GetMethods()).Select(m => m.Name).ToList();
        Assert.DoesNotContain(store, name => Regex.IsMatch(name, "Delete|Remove"));
        Assert.DoesNotContain(OwnSources(), f => Regex.IsMatch(f.Body, @"\.(DeleteOne|DeleteMany|FindOneAndDelete)\w*\("));
        Assert.DoesNotContain(ThirdPartyLogisticsPermissions.Implemented, k => k.EndsWith(".delete", StringComparison.Ordinal));
    }

    // ── the seven languages (pack §3 "Dil", M-7) ─────────────────────────────────────────────────────────

    [Fact]
    public void The_seven_language_files_hold_the_same_keys_and_every_code_has_its_text()
    {
        var folder = Path.Combine(RepoPaths.ServiceRoot, "src", "Diten.InventoryService.Application", "Features", "ThirdPartyLogistics", "Resources");
        var files = ThirdPartyText.Languages.ToDictionary(language => language, language =>
            XDocument.Load(Path.Combine(folder, $"ThirdPartyText.{language}.resx")).Root!.Elements("data")
                .ToDictionary(d => d.Attribute("name")!.Value, d => d.Element("value")!.Value, StringComparer.Ordinal));
        Assert.Equal(["ar", "en", "es", "fr", "ru", "tr", "zh"], files.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(7, Directory.GetFiles(folder, "ThirdPartyText.*.resx").Length); // no eighth language (no German)

        var english = files["en"].Keys.Order(StringComparer.Ordinal).ToList();
        Assert.All(files, f => Assert.Equal(english, f.Value.Keys.Order(StringComparer.Ordinal)));
        Assert.All(files.Values.SelectMany(f => f.Values), value => Assert.False(string.IsNullOrWhiteSpace(value)));
        // a translation is a translation: outside English no text equals the English one
        Assert.All(files.Where(f => f.Key != "en"), f => Assert.DoesNotContain(f.Value, pair => pair.Value == files["en"][pair.Key]));

        // every code MOD-0179 answers has a text — and the code list is the constants of the class
        var codes = typeof(ThirdPartyErrorCodes).GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral).Select(f => (string)f.GetRawConstantValue()!).ToList();
        Assert.Equal(15, codes.Count);
        Assert.All(codes, code => Assert.Contains(code, ThirdPartyErrorCodes.Dl1));
        Assert.Equal(16, ThirdPartyErrorCodes.Dl1.Count); // + IDEMPOTENCY_KEY_REUSED
        Assert.Equal(ThirdPartyErrorCodes.Dl1.Select(ThirdPartyText.ErrorKey).Order(StringComparer.Ordinal), english);

        // the lookup itself: the language's text, English for an unknown language
        Assert.Equal("Kayıt bulunamadı.", ThirdPartyText.Of(ThirdPartyText.Normal("tr-TR"), ThirdPartyText.ErrorKey(ThirdPartyErrorCodes.NotFound)));
        Assert.Equal("Record not found.", ThirdPartyText.Of(ThirdPartyText.Normal("de"), ThirdPartyText.ErrorKey(ThirdPartyErrorCodes.NotFound)));
        Assert.Equal("en", ThirdPartyText.Normal(null));

        // no handler writes a text of its own for a coded refusal: Response.Fail is reached only through the support class
        var direct = OwnSources().Where(f => Regex.IsMatch(f.Body, @"Response<[^>]+>\.Fail\(")).Select(f => Path.GetFileName(f.RelativePath)).ToList();
        Assert.Equal(["ThirdPartySupport.cs"], direct);
    }
}
