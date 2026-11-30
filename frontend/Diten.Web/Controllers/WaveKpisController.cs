using System.Globalization;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.WaveKpis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers;

// MOD-0180 DL-5 — Dalga Performansı (WAVEKPIS; pack §8.15, §8.16, §11 — its OWN page in the menu, D-16): the four daily series of one warehouse
// (released waves, average completion, cutoff hit rate, lines per picker hour) as charts with the same values in tables, and the CSV of the same
// series. Nothing is written here and nothing is stored. Same-origin proxy → Gateway 5000 /api/warehouse/waves/kpis…; the browser never calls the
// service. The page and the series need warehouse.waves.kpis.read; the CSV needs ITS OWN key warehouse.waves.kpis.export. The page's
// Accept-Language travels on every request (the service words the CSV header with it); the CSV is passed through as a stream, never buffered.
[Authorize]
[Route("Warehouse/WaveKpis")]
public sealed class WaveKpisController : Controller
{
    private const string ViewRoot = "~/Views/Warehouse/WaveKpis";
    private const string Base = WaveProxy.Base + "/kpis";

    /// <summary>Pack §8.16 / §12: a range holds at most 92 local days, both ends included (the service is the authority; the screen says it first).</summary>
    public const int MaxRangeDays = 92;

    /// <summary>The one WMS-WAVE-BUNDLE code only this screen can meet (pack §8.17) and the two shape refusals of its filter.</summary>
    public const string RangeTooLarge = "WAVE_KPI_RANGE_TOO_LARGE";
    public const string RangeTooLargeKey = "WaveKpi.Error.RangeTooLarge";
    public const string RangeInvalidKey = "WaveKpi.Error.RangeInvalid";
    public const string WarehouseRequiredKey = "WaveKpi.Error.WarehouseRequired";

    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IPermissionSnapshot _permissions;
    private readonly IStringLocalizer<WaveKpisIndex> _localizer;
    private readonly ILogger<WaveKpisController> _logger;

    public WaveKpisController(HttpClient httpClient, IConfiguration configuration, IPermissionSnapshot permissions,
        IStringLocalizer<WaveKpisIndex> localizer, ILogger<WaveKpisController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"] ?? throw new InvalidOperationException("GatewayUrl configuration is required.");
        _permissions = permissions;
        _localizer = localizer;
        _logger = logger;
    }

    // UAS-001 (pack AC-54): without warehouse.waves.kpis.read the reader gets the access explanation and NOTHING else — no heading, no filter, no
    // chart, no table, no CSV button — and stays on this address (no redirect).
    // The page action DECIDES and the view obeys: it draws the page only when this action said the reader holds the key (an action that says
    // nothing = no page — the view fails closed).
    [HttpGet("")]
    public IActionResult Index()
    {
        ViewData[WaveKpisIndex.AllowedKey] = _permissions.Has(WavePermissionKeys.KpisRead);
        return View($"{ViewRoot}/Index.cshtml");
    }

    // The series (draft getWaveKpis): one row per local day of the warehouse; the page draws the four charts and their tables from this ONE answer.
    [HttpGet("series")]
    public async Task<IActionResult> Series(CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.KpisRead)) return Refuse(403, null, null);
        if (Filter(Request.Query, out var query) is { } refusal) return Refuse(400, refusal.Code, null, refusal.Key);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}?{query}", ct);
        if (!reply.IsSuccess) return Failed("series", reply);
        return Content(reply.Body, "application/json; charset=utf-8");
    }

    // The CSV (draft exportWaveKpis): the service writes it — header in the page's language, numbers in the invariant culture — and this action
    // only passes the bytes through as they arrive. Its own key: a reader of the page without warehouse.waves.kpis.export is refused here.
    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.KpisExport)) return Refuse(403, null, null);
        if (Filter(Request.Query, out var query) is { } refusal) return Refuse(400, refusal.Code, null, refusal.Key);
        var reply = await WaveProxy.StreamFileAsync(_httpClient, _gatewayUrl, Request, User, $"{Base}/export?{query}", Response,
            "wave-kpis-" + DateTime.UtcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + ".csv", ct);
        return reply is null ? new EmptyResult() : Failed("export", reply);
    }

    [HttpGet("warehouses")]
    public async Task<IActionResult> Warehouses(CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.KpisRead)) return Refuse(403, null, null);
        var inventory = InventoryProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (inventory is null) return Refuse(401, null, null);
        var result = await new LocationPickerSource(inventory).ActiveWarehousesAsync(ct);
        return Json(new { items = result.Items.Select(o => new { value = o.Value, text = o.Text }), available = result.Available });
    }

    /// <summary>
    /// The page's filter as the service's query (<c>warehouseId</c>, <c>from</c>, <c>to</c>, <c>waveType?</c>) — only these four ever travel
    /// (no tenant, no company: the service resolves both). A value outside the contract is refused here, before the Gateway.
    /// </summary>
    public static (string Code, string Key)? Filter(IQueryCollection source, out string query)
    {
        query = string.Empty;
        if (!WarehouseProxy.TryId(WarehouseProxy.Single(source["warehouseId"]), out var warehouse)) return ("VALIDATION_ERROR", WarehouseRequiredKey);
        if (!Day(WarehouseProxy.Single(source["from"]), out var from) || !Day(WarehouseProxy.Single(source["to"]), out var to) || from > to)
            return ("VALIDATION_ERROR", RangeInvalidKey);
        if (to.DayNumber - from.DayNumber + 1 > MaxRangeDays) return (RangeTooLarge, RangeTooLargeKey);
        query = $"warehouseId={warehouse}&from={Wire(from)}&to={Wire(to)}";
        var type = WarehouseProxy.Single(source["waveType"]);
        if (type is null) return null;
        if (!WaveProxy.WaveTypes.Contains(type, StringComparer.Ordinal)) return ("VALIDATION_ERROR", WaveErrorMessages.Invalid);
        query += "&waveType=" + type;
        return null;
    }

    // invariant: the page may run in a culture with another calendar (ar), the wire day never does
    private static string Wire(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static bool Day(string? value, out DateOnly day) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out day);

    private IActionResult Failed(string operation, GatewayReply reply)
    {
        _logger.LogWarning("Wave KPI {Operation} refused with {Status} {Code} (correlation {CorrelationId}).",
            operation, reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
        return Refuse(reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
    }

    private IActionResult Refuse(int status, string? code, string? correlationId, string? key = null) =>
        WaveProxy.Error(status, code, _localizer[key ?? (code == RangeTooLarge ? RangeTooLargeKey : WaveErrorMessages.KeyFor(code, status))].Value, correlationId);
}
