using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.SupervisorPin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers;

// MOD-0182 DL-2 — Sorumlu PIN'i (SUPERVISORPIN) — pack §8.5, §8.14, §11: tenant shell MVC controller, route /Warehouse/SupervisorPin. The
// caller's OWN PIN only: the status read (GET /barcode/supervisor-pin — set / expiry dates, the running lock, the last lock) and the set
// (POST /barcode/supervisor-pin) name no user; the service reads the JWT. Both need warehouse.barcode.scan-overrides.approve.
//
// THE PIN IS NEVER LOGGED (AC-37, S-37): this controller logs the operation, the status and the code of a refusal — never the request body,
// never the model. The model's ToString() masks the PIN as a second guard.
[Authorize]
[Route("Warehouse/SupervisorPin")]
public sealed partial class SupervisorPinController : Controller
{
    private const string ViewRoot = "~/Views/Warehouse/SupervisorPin";
    private const string Base = BarcodeProxy.Base + "/supervisor-pin";

    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IPermissionSnapshot _permissions;
    private readonly IStringLocalizer<SupervisorPinIndex> _localizer;
    private readonly ILogger<SupervisorPinController> _logger;

    public SupervisorPinController(HttpClient httpClient, IConfiguration configuration, IPermissionSnapshot permissions,
        IStringLocalizer<SupervisorPinIndex> localizer, ILogger<SupervisorPinController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"] ?? throw new InvalidOperationException("GatewayUrl configuration is required.");
        _permissions = permissions;
        _localizer = localizer;
        _logger = logger;
    }

    // UAS-001: the view draws _AccessDenied (and nothing else) without warehouse.barcode.scan-overrides.approve — no redirect.
    [HttpGet("")]
    public IActionResult Index() => View($"{ViewRoot}/Index.cshtml");

    // The caller's own PIN dates (getSupervisorPinStatus): the closed list setAt?, expiresAt?, lockedUntil?, lastLockedUntil? — and, computed
    // here from expiresAt against the Web clock, whether the PIN has expired (the service still names the dates of an expired PIN).
    [HttpGet("status")]
    public async Task<IActionResult> Status(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.ScanOverridesApprove)) return Refuse(403, null, null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync(Base, ct);
        if (!reply.IsSuccess) return Failed("status", reply);
        if (BarcodeProxy.Node(reply) is not JsonObject status) return Refuse(503, null, reply.CorrelationId);
        Response.Headers.CacheControl = "no-store";
        return Content(new JsonObject { ["status"] = Shape(status, DateTimeOffset.UtcNow) }.ToJsonString(), "application/json");
    }

    /// <summary>The four dates as the service wrote them — nothing else of the answer travels on — plus <c>expired</c>.</summary>
    public static JsonObject Shape(JsonObject status, DateTimeOffset now)
    {
        var shaped = new JsonObject();
        foreach (var name in new[] { "setAt", "expiresAt", "lockedUntil", "lastLockedUntil" })
            if (BarcodeProxy.Text(status, name) is { Length: > 0 } value) shaped[name] = value;
        if (BarcodeProxy.Text(status, "expiresAt") is { } expires && DateTimeOffset.TryParse(expires, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AssumeUniversal, out var at))
            shaped["expired"] = at <= now;
        return shaped;
    }

    // Set / change the caller's own PIN (setSupervisorPin): 4–8 digits; the service refuses an easy one (1111, 1234).
    [HttpPost("set")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Set([FromBody] SupervisorPinWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.ScanOverridesApprove)) return Refuse(403, null, null);
        if (model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || model.Pin is null || !PinPattern().IsMatch(model.Pin))
            return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        var reply = await gateway.SendAsync(HttpMethod.Post, Base, new Dictionary<string, object?> { ["idempotencyKey"] = key, ["pin"] = model.Pin }, key, null, ct);
        // the service refuses an easy PIN (one repeated digit, a run) with 400: the page says what a PIN must be, not "invalid request"
        if (reply.StatusCode == 400 && reply.Error?.Code == "INVALID_REQUEST")
        {
            _logger.LogWarning("Supervisor PIN {Operation} refused with {Status} {Code} (correlation {CorrelationId}).",
                "set", reply.StatusCode, reply.Error.Code, reply.Error.CorrelationId ?? reply.CorrelationId);
            return BarcodeProxy.Error(400, "INVALID_REQUEST", _localizer["Barcode.Pin.Invalid"].Value, reply.Error.CorrelationId ?? reply.CorrelationId);
        }

        if (!reply.IsSuccess) return Failed("set", reply);
        Response.Headers.CacheControl = "no-store";
        return Content(new JsonObject { ["success"] = true, ["message"] = _localizer["Barcode.Saved.Pin"].Value }.ToJsonString(), "application/json");
    }

    private IActionResult Failed(string operation, GatewayReply reply)
    {
        // operation + status + code only: no body, no model (the PIN is in neither line)
        _logger.LogWarning("Supervisor PIN {Operation} refused with {Status} {Code} (correlation {CorrelationId}).",
            operation, reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
        return Refuse(reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
    }

    private IActionResult Refuse(int status, string? code, string? correlationId) =>
        BarcodeProxy.Error(status, code, _localizer[BarcodeErrorMessages.KeyFor(code, status)].Value, correlationId);

    [GeneratedRegex(@"^\d{4,8}$")]
    private static partial Regex PinPattern();
}
