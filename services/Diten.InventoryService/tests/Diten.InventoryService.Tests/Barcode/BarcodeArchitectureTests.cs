using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.InventoryService.Api.Barcode;
using Diten.InventoryService.Api.Warehouse;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using Diten.InventoryService.Infrastructure.Authorization;
using Diten.InventoryService.Tests.Architecture;
using Diten.InventoryService.Tests.TestInfrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-1 — the guards that read PRODUCTION code (types by reflection, sources from the repo): the draft's binding table against
/// the controllers (AC-1), permissions and the manifest (AC-6), insert-only scan events (AC-8), no GS1 parser of its own (AC-10), no PIN in
/// a fingerprint (AC-19 c), GET / POST only (AC-25), no stock and no write to another module (AC-26), the seven languages (AC-28).
/// </summary>
public sealed class BarcodeArchitectureTests
{
    private static readonly string[] OwnFolders =
    [
        "Diten.InventoryService.Domain/Barcode/", "Diten.InventoryService.Application/Features/Barcode/",
        "Diten.InventoryService.Application/Features/BarcodeScans/", "Diten.InventoryService.Application/Features/ScanDevices/",
        "Diten.InventoryService.Application/Features/BarcodeSettings/", "Diten.InventoryService.Application/Features/LabelTemplates/",
        "Diten.InventoryService.Application/Features/LabelPrints/", "Diten.InventoryService.Persistence/Barcode/",
        "Diten.InventoryService.Api/Barcode/", "Diten.InventoryService.Api/Controllers/Barcode/"
    ];

    /// <summary>Every production source file of MOD-0182, comments removed.</summary>
    private static IReadOnlyList<SourceScan.SourceFile> OwnSources()
    {
        var files = SourceScan.Production().Where(f => OwnFolders.Any(folder => f.RelativePath.Replace('\\', '/').Contains(folder, StringComparison.Ordinal)))
            .Where(f => f.RelativePath.EndsWith(".cs", StringComparison.Ordinal))
            .Select(f => f with { Body = SourceScan.WithoutComments(f.Body) }).ToList();
        Assert.True(files.Count >= 50, $"the scan found only {files.Count} MOD-0182 source files"); // the scan is not vacuous
        return files;
    }

    private static IEnumerable<Type> Controllers()
        => typeof(BarcodeRfidManifestProvider).Assembly.GetTypes()
            .Where(t => typeof(Microsoft.AspNetCore.Mvc.ControllerBase).IsAssignableFrom(t) && !t.IsAbstract
                        && t.Namespace?.EndsWith(".Controllers.Barcode", StringComparison.Ordinal) == true);

    private static IEnumerable<MethodInfo> Actions()
        => Controllers().SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any());

    private static string Key(MethodInfo action) => action.GetCustomAttribute<HasPermissionAttribute>()?.Policy?.Replace("Permission:", string.Empty) ?? string.Empty;

    private static string Route(HttpMethodAttribute http) => $"{http.HttpMethods.Single()} /{Regex.Replace(http.Template!, @":guid\}", "}")}";

    // ── AC-1 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC1_the_draft_names_34_operations_and_its_binding_tables_are_the_controllers_routes_and_keys()
    {
        var rows = BarcodeDraftContract.DraftRows();
        Assert.Equal(34, rows.Count); // r8: + getSupervisorPinStatus (DL-2)
        Assert.Equal(34, rows.Select(r => r.OperationId).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(34, rows.Select(r => r.Method + " " + r.Path).Distinct(StringComparer.Ordinal).Count());
        Assert.All(rows, r => Assert.StartsWith(BarcodePermissions.Prefix, r.Permission, StringComparison.Ordinal));
        Assert.All(rows, r => Assert.Contains(r.Method, new[] { "GET", "POST" })); // no PUT / DELETE anywhere in the bundle
        var draft = File.ReadAllText(Path.Combine(RepoPaths.Root, BarcodeDraftContract.DraftPath.Replace('/', Path.DirectorySeparatorChar)));
        Assert.Contains("1.0.0-draft", draft);
        // the points the draft must state (pack AC-1 r4 / r5)
        foreach (var point in new[] { "diten-scan-pair:1:{code}", "keyDelivery", "pairingCodeNotice", "Şirket başına kayıt", "QR kiracı / şirket taşımaz", "`installationId` gösterimi" })
            Assert.Contains(point, draft);

        var binding = rows.Where(r => r.Binding).Select(r => $"{r.Method} {r.Path} {r.Permission}").Order(StringComparer.Ordinal).ToList();
        var served = Actions().SelectMany(a => a.GetCustomAttributes<HttpMethodAttribute>().Select(h => $"{Route(h)} {Key(a)}")).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(28, binding.Count); // §4.1 the 16 of DL-1 + §4.3 the one of DL-2 + §4.4 the 11 of DL-4
        Assert.Equal(binding, served); // the draft's binding tables = what the service serves (route, verb, key)
        Assert.Contains("GET /barcode/supervisor-pin " + BarcodePermissions.ScanOverridesApprove, binding);
        Assert.Contains("POST /barcode/label-previews " + BarcodePermissions.LabelPrintsCreate, binding); // the preview needs the print key (pack §14)

        // the test's own operation table (what the contract handler validates) is the draft's binding tables too
        Assert.Equal(rows.Where(r => r.Binding).Select(r => $"{r.Method} {r.Path} {r.OperationId}").Order(StringComparer.Ordinal),
            BarcodeDraftContract.Operations.Select(o => $"{o.Method} /{o.Template} {o.OperationId}").Order(StringComparer.Ordinal));
    }

    // ── AC-6, AC-25 ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC6_every_action_enforces_a_barcode_key_and_the_manifest_declares_exactly_those_keys()
    {
        Assert.Equal(5, Controllers().Count()); // DL-1: scans, devices, settings; DL-4: label templates, label prints
        Assert.All(Actions(), a => Assert.StartsWith(BarcodePermissions.Prefix, Key(a), StringComparison.Ordinal)); // no action without [HasPermission]
        Assert.Equal(28, Actions().Count());

        var enforced = Actions().Select(Key).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
        var manifest = new BarcodeRfidManifestProvider().GetManifest();
        var reachable = manifest.Pages.Select(p => p.RequiredPermission).Concat(manifest.Pages.SelectMany(p => p.Actions).Select(a => a.PermissionKey))
            .Concat(manifest.ApiPermissions.Select(p => p.PermissionKey)).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();

        // the own completeness case (the counterpart of the MOD-0173 test's Controllers.Barcode exclusion, X-15): every enforced key is
        // reachable from the BARCODE-RFID manifest — and the manifest declares nothing that is not enforced
        Assert.Equal(enforced, reachable);
        Assert.Equal(BarcodePermissions.Implemented.Order(StringComparer.Ordinal), enforced);
        Assert.All(reachable, key => Assert.StartsWith(BarcodePermissions.Prefix, key, StringComparison.Ordinal));
        Assert.Equal(BarcodeCentralAudit.Module, manifest.ModuleCode);
        Assert.Equal("BARCODE-RFID", manifest.ModuleCode);
        Assert.Equal(182, manifest.SortOrder);

        // the override endpoint is the worker's: scans.create, not scan-overrides.approve (pack §8.5, r3 F-3)
        var overrideAction = Assert.Single(Actions(), a => a.GetCustomAttributes<HttpMethodAttribute>().Any(h => h.Template!.EndsWith("/override", StringComparison.Ordinal)));
        Assert.Equal(BarcodePermissions.ScansCreate, Key(overrideAction));
    }

    [Fact]
    public void AC6_the_warehouse_barcode_sub_namespace_is_MOD_0182s_alone()
    {
        var warehouse = new PutawayPickingPackingManifestProvider().GetManifest();
        var keys = warehouse.Pages.Select(p => p.RequiredPermission).Concat(warehouse.Pages.SelectMany(p => p.Actions).Select(a => a.PermissionKey))
            .Concat(warehouse.ApiPermissions.Select(p => p.PermissionKey)).ToList();
        Assert.NotEmpty(keys);
        Assert.DoesNotContain(keys, k => k.StartsWith(BarcodePermissions.Prefix, StringComparison.Ordinal));

        // no MOD-0182 controller sits in MOD-0178's namespace
        Assert.All(Controllers(), c => Assert.Equal("Diten.InventoryService.Api.Controllers.Barcode", c.Namespace));
    }

    [Fact]
    public void AC25_the_barcode_controllers_open_GET_and_POST_only_under_api_warehouse()
    {
        Assert.All(Controllers(), c => Assert.Equal("api/warehouse", c.GetCustomAttribute<Microsoft.AspNetCore.Mvc.RouteAttribute>()!.Template));
        var verbs = Actions().SelectMany(a => a.GetCustomAttributes<HttpMethodAttribute>());
        Assert.All(verbs, h =>
        {
            Assert.Contains(h.HttpMethods.Single(), new[] { "GET", "POST" });
            Assert.StartsWith("barcode/", h.Template, StringComparison.Ordinal);
        });
        // the source carries no other verb attribute either (the Gateway route test reads the source)
        Assert.DoesNotContain(OwnSources(), f => Regex.IsMatch(f.Body, @"\[Http(Put|Delete|Patch)\b"));
    }

    // ── AC-8 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC8_a_scan_event_and_an_override_can_only_be_inserted_and_read()
    {
        var members = typeof(IBarcodeRepository).GetMethods().Concat(typeof(IBarcodeWriteSession).GetMethods()).ToList();
        bool Touches(MethodInfo m, Type entity) => m.GetParameters().Any(p => p.ParameterType == entity) || m.Name.Contains(entity.Name, StringComparison.Ordinal);
        foreach (var (entity, insert) in new[] { (typeof(ScanEvent), "InsertScanEventAsync"), (typeof(ScanOverride), "InsertOverrideAsync") })
        {
            var writers = members.Where(m => typeof(IBarcodeWriteSession) == m.DeclaringType && Touches(m, entity)).Select(m => m.Name).ToList();
            Assert.Equal([insert], writers);
        }

        Assert.DoesNotContain(members, m => Regex.IsMatch(m.Name, "^(Update|Replace|Delete|Remove)(Scan|ScanEvent|Override|ScanOverride)", RegexOptions.None));

        // the store itself: the two collections are never updated, replaced or deleted from
        var repository = Assert.Single(OwnSources(), f => Path.GetFileName(f.RelativePath) == "BarcodeRepository.cs").Body;
        Assert.DoesNotMatch(@"_(scans|overrides)\s*\.\s*(Update|Replace|Delete|FindOneAndUpdate|FindOneAndReplace|FindOneAndDelete|BulkWrite)", repository);
        Assert.Matches(@"_scans\.InsertOneAsync", repository);
    }

    // ── AC-10 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC10_parsing_is_MOD_0174s_parser_and_MOD_0182_has_no_GS1_table_of_its_own()
    {
        var sources = OwnSources();
        // no application-identifier literal anywhere in MOD-0182 (the table lives in MOD-0174's Gs1CodeParser)
        var literal = new Regex("\"(00|01|02|10|11|13|15|17|21|37|240)\"");
        Assert.DoesNotContain(sources, f => literal.IsMatch(f.Body));
        Assert.DoesNotContain(sources, f => Regex.IsMatch(f.Body, @"class\s+\w*Gs1\w*Parser"));

        var verifier = Assert.Single(sources, f => Path.GetFileName(f.RelativePath) == "ScanVerifier.cs").Body;
        Assert.Contains("Gs1CodeParser.TryParse(", verifier);
        // the raw value goes into the event as it arrived
        var handler = Assert.Single(sources, f => Path.GetFileName(f.RelativePath) == "RecordScanHandler.cs").Body;
        Assert.Matches(@"RawValue\s*=\s*input\.RawValue!\s*,", handler);
    }

    // ── AC-19 (c) ────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC19_no_fingerprint_has_a_pin_field()
    {
        var calls = OwnSources().SelectMany(f => Regex.Matches(f.Body, @"BarcodeSupport\.Fingerprint\((?<args>.*?)\);", RegexOptions.Singleline)
            .Select(m => (File: Path.GetFileName(f.RelativePath), Fields: Regex.Matches(m.Groups["args"].Value, "\\(\"(?<name>[A-Za-z]+)\"\\s*,").Select(x => x.Groups["name"].Value).ToList())))
            .ToList();

        // every write command builds one — the two that carry a PIN included
        Assert.Contains(calls, c => c.File == "OverrideScanHandler.cs");
        Assert.Contains(calls, c => c.File == "SetSupervisorPinHandler.cs");
        Assert.True(calls.Count >= 9, $"only {calls.Count} fingerprint calls were found");
        Assert.All(calls, c => Assert.NotEmpty(c.Fields));
        // "pin" itself, or a name ending in it (the setting's pinMaxAttempts / pinLockMinutes / pinValidityDays are thresholds, not a PIN)
        Assert.All(calls, c => Assert.DoesNotContain(c.Fields, name => name.Equals("pin", StringComparison.OrdinalIgnoreCase) || name.EndsWith("Pin", StringComparison.Ordinal)));
        Assert.Equal(["op", "scanId", "supervisorUserId", "note"], calls.Single(c => c.File == "OverrideScanHandler.cs").Fields);

        // the stored answers have no member for a secret (the type cannot carry one)
        foreach (var stored in new[] { typeof(Application.Features.ScanDevices.ScanDeviceStoredResult), typeof(Application.Features.BarcodeScans.SupervisorPinDto),
                     typeof(Application.Features.BarcodeScans.ScanOverrideResultDto), typeof(BarcodeCommandRequest), typeof(ScanOverrideAttempt), typeof(ScanOverride) })
        {
            Assert.DoesNotContain(stored.GetProperties(), p => Regex.IsMatch(p.Name, "Pin$|^Pin|DeviceKey$|PairingCode$|^Code$|QrPng|KeyHash|Salt", RegexOptions.IgnoreCase));
        }
    }

    // ── CT FIX-01: a record that carries a secret never prints it ────────────────────────────────────────

    [Fact]
    public void FIX01_no_record_prints_a_pin_a_device_key_or_a_pairing_code()
    {
        const string secret = "S3CR3T-VALUE-0182";
        var credentials = new DeviceCredentials(Guid.NewGuid().ToString("D"), secret);
        var pairing = new Application.Features.ScanDevices.ScanDevicePairingDto(secret, secret, "2026-11-13T00:00:00.000Z");
        var overrideInput = new Application.Features.BarcodeScans.OverrideScanInput(Guid.NewGuid(), secret, "not");
        object[] carriers =
        [
            new Application.Features.BarcodeScans.Commands.SetSupervisorPinCommand(secret, "key-12345678"),
            new Application.Features.ScanDevices.Commands.PairScanDeviceCommand(secret, "installation-1", "key-12345678"),
            credentials, pairing, overrideInput,
            // … and the commands that CARRY one of them print it through the carrier's own ToString
            new Application.Features.BarcodeScans.Commands.OverrideScanCommand(Guid.NewGuid(), credentials, overrideInput, null, "key-12345678"),
            new Application.Features.BarcodeScans.Commands.RecordScanCommand(credentials, null, null, "key-12345678"),
            new Application.Features.ScanDevices.Commands.RecordDeviceHeartbeatCommand(Guid.NewGuid(), credentials, null, null)
        ];

        Assert.All(carriers, carrier =>
        {
            var printed = carrier.ToString()!;
            Assert.DoesNotContain(secret, printed, StringComparison.Ordinal);
            Assert.Contains(carrier.GetType().Name, printed, StringComparison.Ordinal); // it still says what it is
        });
        // what is not secret is still printed
        Assert.Contains("installation-1", carriers[1].ToString(), StringComparison.Ordinal);
    }

    // ── AC-26 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC26_no_barcode_record_is_stock_and_barcode_code_writes_no_other_modules_data()
    {
        var entities = typeof(ScanEvent).Assembly.GetTypes().Where(t => t.Namespace == "Diten.InventoryService.Domain.Barcode.Entities").ToList();
        Assert.True(entities.Count >= 10);
        Assert.DoesNotContain(entities.SelectMany(t => t.GetProperties()),
            p => Regex.IsMatch(p.Name, "^(OnHand|Available|Reserved|Quantity|ExpectedQuantity|Balance|InTransit)$", RegexOptions.IgnoreCase));

        var sources = OwnSources();
        // none of the owners' repositories is named anywhere in MOD-0182 — their data is read through MOD-0182's own Find-only reader
        var repositories = new Regex(@"\bI(WarehouseTask|OutboundShipment|CycleCount|Lot|Serial|InventoryLedger|WarehouseLocationRole|Reservation)Repository\b");
        Assert.DoesNotContain(sources, f => repositories.IsMatch(f.Body));

        // the reader of the others' collections: Find only
        var reader = Assert.Single(sources, f => Path.GetFileName(f.RelativePath) == "ScanContextReader.cs").Body;
        Assert.Contains(".Find(", reader);
        Assert.DoesNotMatch(@"\.(Insert|Update|Replace|Delete|BulkWrite|FindOneAnd)\w*\(", reader);

        // DL-4: the reader of LOCATION and MOD-0178's location roles for the shelf label — Find only, through the owners' constants
        var labels = Assert.Single(sources, f => Path.GetFileName(f.RelativePath) == "LabelSourceReader.cs").Body;
        Assert.Contains(".Find(", labels);
        Assert.Contains("InventoryCollections.Locations", labels);
        Assert.Contains("WarehouseCollections.LocationRoles", labels);
        Assert.DoesNotMatch(@"\.(Insert|Update|Replace|Delete|BulkWrite|FindOneAnd)\w*\(", labels);

        // the repository writes only the wms_barcode_* collections
        var repository = Assert.Single(sources, f => Path.GetFileName(f.RelativePath) == "BarcodeRepository.cs").Body;
        Assert.All(Regex.Matches(repository, @"GetCollection<[^>]+>\(([^)]*)\)").Select(m => m.Groups[1].Value.Trim()),
            arg => Assert.StartsWith("BarcodeCollections.", arg, StringComparison.Ordinal));
        Assert.All(Diten.InventoryService.Persistence.Barcode.BarcodeCollections.All, name => Assert.StartsWith("wms_barcode_", name, StringComparison.Ordinal));
    }

    // ── AC-51 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC51_the_server_never_reaches_a_printer_no_socket_no_tcp_and_no_http_client_in_MOD_0182()
    {
        var sources = OwnSources();
        // Q-5 = A (owner decision 03): the PDF goes back to the caller; the browser / the phone prints it
        var network = new Regex(@"\b(Socket|TcpClient|UdpClient|HttpClient|IHttpClientFactory|WebClient|WebRequest|NetworkStream|SslStream)\b|System\.Net\.Sockets");
        Assert.DoesNotContain(sources, f => network.IsMatch(f.Body));
        // the renderer is in the scan (the guard is not vacuous for DL-4)
        Assert.Contains(sources, f => Path.GetFileName(f.RelativePath) == "LabelRenderer.cs");
        Assert.Contains(sources, f => Path.GetFileName(f.RelativePath) == "CreateLabelPrintJobHandler.cs");
    }

    // ── AC-28 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC28_the_seven_language_files_hold_the_same_keys_and_every_code_has_its_text()
    {
        var folder = Path.Combine(RepoPaths.ServiceRoot, "src", "Diten.InventoryService.Application", "Features", "Barcode", "Resources");
        var files = BarcodeText.Languages.ToDictionary(language => language, language =>
            XDocument.Load(Path.Combine(folder, $"BarcodeText.{language}.resx")).Root!.Elements("data")
                .ToDictionary(d => d.Attribute("name")!.Value, d => d.Element("value")!.Value, StringComparer.Ordinal));
        Assert.Equal(["ar", "en", "es", "fr", "ru", "tr", "zh"], files.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(7, Directory.GetFiles(folder, "BarcodeText.*.resx").Length);

        var english = files["en"].Keys.Order(StringComparer.Ordinal).ToList();
        Assert.All(files, f => Assert.Equal(english, f.Value.Keys.Order(StringComparer.Ordinal)));
        Assert.All(files.Values.SelectMany(f => f.Values), value => Assert.False(string.IsNullOrWhiteSpace(value)));
        // a translation is a translation: outside English no text equals the English one
        Assert.All(files.Where(f => f.Key != "en"), f => Assert.DoesNotContain(f.Value, pair => pair.Value == files["en"][pair.Key]));

        // every scan result code and every HTTP error code of the module has a text
        Assert.All(ScanReasonCodes.All, code => Assert.Contains(BarcodeText.ScanKey(code), english));
        var errors = typeof(BarcodeErrorCodes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(f => (string)f.GetRawConstantValue()!).ToList();
        Assert.True(errors.Count >= 22);
        Assert.All(errors, code => Assert.Contains(BarcodeText.ErrorKey(code), english));

        // the lookup itself: the language's text, English for an unknown language
        Assert.Equal("Cihaz bulunamadı.", BarcodeText.Of(BarcodeText.Normal("tr-TR"), BarcodeText.ErrorKey(BarcodeErrorCodes.DeviceNotFound)));
        Assert.Equal("Device not found.", BarcodeText.Of(BarcodeText.Normal("xx"), BarcodeText.ErrorKey(BarcodeErrorCodes.DeviceNotFound)));
        Assert.Equal("en", BarcodeText.Normal(null));
    }
}
