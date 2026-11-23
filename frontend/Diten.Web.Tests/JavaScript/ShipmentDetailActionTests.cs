using System.Diagnostics;
using System.Text.RegularExpressions;
using Xunit;

namespace Diten.Web.Tests.JavaScript;

public sealed class ShipmentDetailActionTests
{
    private readonly string _details = Read("frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Shipments/details.js");
    private readonly string _create = Read("frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Shipments/create.js");
    [Fact] public void LifecycleMatrixAndPermissionSplitAreExact() { Assert.Contains("Draft: ['Planned', 'Cancelled']", _details); Assert.Contains("Delivered: ['Closed']", _details); Assert.Contains("target === 'Cancelled' ? permissions.canCancel : permissions.canDispatch", _details); Assert.Contains("['Dispatched', 'InTransit'].includes", _details); }
    // Q371: Create keeps ONE Idempotency-Key per form instance (the contract's intent). The old pin asserted the defect —
    // a key re-minted whenever the payload changed, so a corrected retry after an unknown commit created a duplicate.
    [Fact] public void StableIntentPreservesPayloadAndKey() { Assert.Contains("previous?.body === body", _details); Assert.Contains("'Idempotency-Key': intent.key", _details); Assert.Contains("const intentKey = crypto.randomUUID();", _create); Assert.Contains("'Idempotency-Key': intentKey", _create); Assert.DoesNotContain("intent.payload !== serialized", _create); }
    [Fact] public void UsesSharedModalAndDoesNotUploadOrStoreSecrets() { Assert.Contains("window.showConfirm?.", _details); Assert.Contains("window.showToast?.", _details); Assert.DoesNotContain("Swal.fire", _details); Assert.DoesNotContain("window.confirm", _details); Assert.DoesNotContain("FormData", _details); Assert.DoesNotContain("localStorage", _details + _create); Assert.DoesNotContain(":5061", _details + _create); }
    // MOD-0183 r11 CR-6 (DL-9): the page no longer reads the lifecycle root at all (before DL-9 this pin required
    // data.lifecycleCorrelationId for the Lifecycle Root cell). The request's own correlation stays the support reference.
    [Fact] public void TheLifecycleRootIsNotReadAndTheErrorCorrelationIsTheSupportReference() { Assert.DoesNotContain("lifecycleCorrelationId", _details); Assert.Contains("body?.error?.correlationId", _details); }
    // MOD-0183 r11 R11-7 / CR-7 (DL-8): the reverse of the old pin (MutationsUseOnlyValidatedAuthoritativeRoot). The page no
    // longer sends the lifecycle root: an intent mints one UUID and keeps it for its retries. The only place the root is
    // still read is the DL-9 display cell; the behaviour is measured by the Node test below.
    [Fact]
    public void MutationsMintOneCorrelationPerIntentAndNeverSendTheLifecycleRoot()
    {
        Assert.DoesNotContain("authoritativeRoot", _details);
        Assert.DoesNotContain("shipment.lifecycleCorrelationId", _details);
        Assert.DoesNotContain("shipment?.lifecycleCorrelationId", _details);
        Assert.DoesNotContain("if (!correlationId)", _details);
        Assert.Equal(Regex.Matches(_details, Regex.Escape("text('detailRoot', data.lifecycleCorrelationId)")).Count, Regex.Matches(_details, "lifecycleCorrelationId").Count);
        Assert.Contains("previous?.body === body ? previous : { body, key: uuid(), correlationId: uuid() }", _details);
        Assert.Contains("'X-Correlation-Id': intent.correlationId", _details);
        Assert.DoesNotContain("'X-Correlation-Id': uuid() }, body: intent.body", _details);
    }
    [Fact]
    public async Task DetailsJsSendsAFreshCorrelationPerIntentAndTheSameOneOnRetriesUnderNode()
    {
        var start = new ProcessStartInfo("node") { WorkingDirectory = Root(), RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        start.ArgumentList.Add("--test");
        start.ArgumentList.Add("--test-reporter=tap");
        start.ArgumentList.Add(Path.Combine("frontend", "Diten.Web.Tests", "JavaScript", "Node", "shipment-details-intent.test.mjs"));
        using var node = Process.Start(start)!;
        var error = node.StandardError.ReadToEndAsync();
        var output = await node.StandardOutput.ReadToEndAsync();
        await node.WaitForExitAsync();
        var report = $"{output}\n{await error}";
        Assert.True(node.ExitCode == 0, report);
        // A run that found no tests also exits 0; require the six cases the file defines.
        Assert.Matches(new Regex(@"^# pass 6$", RegexOptions.Multiline), output);
        Assert.Matches(new Regex(@"^# fail 0$", RegexOptions.Multiline), output);
    }
    [Fact] public void SafeNotFoundHidesShipmentSurfacesAndActions()
    {
        Assert.Contains("const renderSafeNotFound", _details);
        Assert.Contains("document.querySelector('#shipment-details .row.g-6')", _details);
        Assert.Contains("document.getElementById('shipmentActions')", _details);
        Assert.Contains("document.getElementById('offcanvasTransition')", _details);
        Assert.Contains("document.getElementById('offcanvasPod')", _details);
        Assert.Contains("element.hidden = !visible", _details);
        Assert.Contains("element.toggleAttribute('inert', !visible)", _details);
        Assert.Contains("document.getElementById('shipmentActions')?.replaceChildren()", _details);
        Assert.Contains("renderSafeNotFound(`${L.notFound}${correlation ? ` ${L.supportReference}: ${correlation}` : ''}`)", _details);
        Assert.DoesNotContain("window.location", _details);
    }
    [Fact] public void DetailLoadIgnoresLateAsyncResponses()
    {
        Assert.Contains("let loadVersion = 0", _details);
        Assert.Contains("const version = ++loadVersion", _details);
        Assert.Contains("if (version !== loadVersion) return", _details);
    }
    // 2026-10-18 (found while scoping G6): the adapter answers 400 without ?legalEntityId=, and the workspace sent it on no
    // call — so Details, transitions and POD could never succeed through the Web. Every workspace call is scoped now,
    // a missing scope fails closed before any request, and both ways into the workspace carry the scope.
    [Fact] public void EveryWorkspaceCallCarriesTheLegalEntityScopeAndAMissingScopeFailsClosed()
    {
        Assert.Contains("const legalEntityId = host?.dataset.legalEntityId || ''", _details);
        Assert.Contains("const scoped = (path) => `${path}?legalEntityId=${encodeURIComponent(legalEntityId)}`", _details);
        Assert.Contains("await fetch(scoped(`/SupplyChain/Shipments/api/${shipmentId}`), {", _details);
        Assert.Contains("await fetch(scoped(`/SupplyChain/Shipments/api/${shipmentId}/${kind}`), {", _details);
        Assert.DoesNotContain("fetch(`/SupplyChain/Shipments/api/${shipmentId}", _details);
        Assert.Contains("if (!uuidPattern.test(legalEntityId)) { hideSkeleton(); text('shipmentNumber', L.unavailable); showError(L.legalEntityRequired); return; }", _details);
        Assert.Contains("Details/${encodeURIComponent(id)}?legalEntityId=${encodeURIComponent(company())}", _index);
        Assert.Contains("Details/${encodeURIComponent(result.shipmentId)}?legalEntityId=${encodeURIComponent(company())}", _create);
        Assert.Contains("data-legal-entity-id=\"@ViewBag.LegalEntityId\"", _detailsView);
        Assert.Contains("ViewBag.LegalEntityId = LegalEntityScopeRequest.TryResolve(Request, out var legalEntityId)", _controller);
    }
    // ---- MOD-0183 r11 §26.3 / CR-6 (DL-9): the Details page shows no GUID --------------------------------------------------
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];
    private static readonly string[] RemovedKeys = ["LifecycleRoot", "CarrierId", "LoadId"];
    private static Dictionary<string, string> Resx(string language) =>
        System.Xml.Linq.XDocument.Load(Path.Combine(Root(), "frontend", "Diten.Web", "Resources", "Views", "SupplyChain", "Shipments", $"ShipmentsIndex.{language}.resx"))
            .Root!.Elements("data").ToDictionary(e => e.Attribute("name")!.Value, e => e.Element("value")?.Value ?? "");

    [Fact]
    public void DetailsShowsNoLifecycleRootCarrierOrLoadCell()
    {
        foreach (var cell in new[] { "detailRoot", "detailCarrier", "detailLoad" })
        {
            Assert.DoesNotContain(cell, _detailsView);
            Assert.DoesNotContain(cell, _details);
        }
        foreach (var key in RemovedKeys) Assert.DoesNotContain($"Localizer[\"{key}\"]", _detailsView);
        foreach (var field in new[] { "lifecycleCorrelationId", "carrierId", "loadId", ".issueTransactionId", ".itemId", ".skuId", ".lotId", ".fromLocationId", "warehouseReferenceId" })
            Assert.DoesNotContain(field, _details);
    }

    // SB-10 is replaced: an unresolved name is the localized text alone. No stored reference is read by the page, and no
    // title or tooltip is written by it.
    [Fact]
    public void AnUnresolvedNameShowsOnlyTheLocalizedTextNeverTheReference()
    {
        Assert.Contains("const nameCell = (cell) => cell?.state === 'resolved' ? cell.label : L.nameUnavailable;", _details);
        Assert.DoesNotContain(".reference", _details);
        Assert.DoesNotContain(".title", _details);
        Assert.DoesNotContain("'title'", _details);
        Assert.DoesNotContain(" title=", _detailsView);
        Assert.DoesNotContain("data-bs-toggle=\"tooltip\"", _detailsView);
    }

    // The one allowed id-like text besides the shipment number: the labelled support reference, in an alert only.
    [Fact]
    public void TheSupportReferenceIsLabelledAndWrittenOnlyThroughAnAlert()
    {
        Assert.Equal(2, Regex.Matches(_details, Regex.Escape("${L.supportReference}: ${correlation}")).Count);
        Assert.Contains("showError(`${message}${correlation ? ` ${L.supportReference}: ${correlation}` : ''}`, alertId);", _details);
        Assert.Contains("renderSafeNotFound(`${L.notFound}${correlation ? ` ${L.supportReference}: ${correlation}` : ''}`)", _details);
        Assert.DoesNotMatch(new Regex(@"text\('[A-Za-z]+',[^;]*correlation", RegexOptions.IgnoreCase), _details);
        Assert.DoesNotMatch(new Regex(@"fillCell\([^;]*correlation", RegexOptions.IgnoreCase), _details);
    }

    [Fact]
    public void TheSevenLanguagesDropTheThreeKeysAndStillHoldEveryTextTheDetailsPageReads()
    {
        var used = Regex.Matches(_detailsView, "(?<!Shared)Localizer\\[\"([A-Za-z0-9]+)\"\\]").Select(m => m.Groups[1].Value).Distinct().ToArray();
        Assert.Contains("SourceAndDestination", used); Assert.Contains("Schedule", used);
        var english = Resx("en");
        foreach (var language in Languages)
        {
            var resx = Resx(language);
            foreach (var key in RemovedKeys) Assert.False(resx.ContainsKey(key), $"{language}: {key} is still in the resx");
            foreach (var key in used.Append("NameUnavailable").Append("SupportReference"))
                Assert.False(string.IsNullOrWhiteSpace(resx.GetValueOrDefault(key)), $"{language}: no text for {key}");
            Assert.True(english.Keys.OrderBy(k => k, StringComparer.Ordinal).SequenceEqual(resx.Keys.OrderBy(k => k, StringComparer.Ordinal)), $"{language}: key set differs from en");
            if (language != "en") Assert.NotEqual(english["NameUnavailable"], resx["NameUnavailable"]);
        }
    }

    // ar (RTL): the three removed cells were the page's only forced-LTR islands (dir="ltr" for a raw id), and the small LTR
    // reference after "name unavailable" was the only one the script created. With them gone every cell follows the page.
    [Fact]
    public void NoForcedLtrIslandIsLeftForRightToLeftLanguages()
    {
        Assert.DoesNotContain("dir=\"ltr\"", _detailsView);
        Assert.DoesNotContain("dir = 'ltr'", _details);
        Assert.DoesNotContain("text-start", _detailsView); Assert.DoesNotContain("text-end", _detailsView);
        Assert.False(string.IsNullOrWhiteSpace(Resx("ar")["NameUnavailable"]));
    }

    [Fact]
    public async Task DetailsJsWritesNoGuidToThePageUnderNode()
    {
        var start = new ProcessStartInfo("node") { WorkingDirectory = Root(), RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        start.ArgumentList.Add("--test");
        start.ArgumentList.Add("--test-reporter=tap");
        start.ArgumentList.Add(Path.Combine("frontend", "Diten.Web.Tests", "JavaScript", "Node", "shipment-details-no-guid.test.mjs"));
        using var node = Process.Start(start)!;
        var error = node.StandardError.ReadToEndAsync();
        var output = await node.StandardOutput.ReadToEndAsync();
        await node.WaitForExitAsync();
        var report = $"{output}\n{await error}";
        Assert.True(node.ExitCode == 0, report);
        // A run that found no tests also exits 0; require the five cases the file defines.
        Assert.Matches(new Regex(@"^# pass 5$", RegexOptions.Multiline), output);
        Assert.Matches(new Regex(@"^# fail 0$", RegexOptions.Multiline), output);
    }
    private readonly string _index = Read("frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Shipments/index.js");
    private readonly string _detailsView = Read("frontend/Diten.Web/Views/SupplyChain/Shipments/Details.cshtml");
    private readonly string _controller = Read("frontend/Diten.Web/Controllers/SupplyChainShipmentsController.cs");
    private static string Read(string path) => File.ReadAllText(Path.Combine(Root(), path));
    private static string Root() { var dir = new DirectoryInfo(AppContext.BaseDirectory); while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "AGENTS.md"))) dir = dir.Parent; return dir?.FullName ?? throw new DirectoryNotFoundException(); }
}
