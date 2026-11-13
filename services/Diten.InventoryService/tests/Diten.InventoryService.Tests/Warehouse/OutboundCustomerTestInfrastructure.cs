using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Tests.TestInfrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Diten.InventoryService.Tests.Warehouse;

/// <summary>
/// MOD-0178-FU01 DL-2 — the warehouse host whose PRODUCTION <c>WarehouseCustomerDirectory</c> (DI unchanged: the typed client with the Gateway
/// base address and <c>ForwardCallerHeadersHandler</c>) talks to <see cref="FakeCrmLookup"/> as its primary handler, and every log line of the host
/// captured (pack §2 log rule, AC-22).
/// </summary>
public sealed class CustomerWarehouseApiFactory : WarehouseApiFactory
{
    public FakeCrmLookup Crm { get; } = new();

    public CapturingLoggerProvider Logs { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            services.AddHttpClient(nameof(IWarehouseCustomerDirectory)).ConfigurePrimaryHttpMessageHandler(() => Crm);
            services.AddSingleton<ILoggerProvider>(Logs);
        });
    }
}

/// <summary>How the fake CRM answers U-1 for one account.</summary>
public sealed record CrmAnswer(int Status, string? Body = null, bool Hang = false, bool Unreachable = false);

/// <summary>
/// CRM-ACCOUNT-LOOKUP 1.0.0 U-1 at the HTTP edge: <c>GET api/crm/accounts/{id}/lookup-validation</c>. An account belongs to one tenant; a caller of
/// another tenant (the <c>tenant_id</c> of the forwarded bearer token) gets the same 404 as an unknown account (CRM §5: F-404). Every call is
/// counted per account and its <c>Authorization</c> / <c>X-Correlation-Id</c> headers are kept (AC-22).
/// </summary>
public sealed class FakeCrmLookup : HttpMessageHandler
{
    public const string Name = "Ada Hastanesi Gizli";
    public const string Code = "ACC-GIZLI-0042";

    private readonly ConcurrentDictionary<Guid, (Guid Tenant, CrmAnswer Answer)> _accounts = new();

    public ConcurrentDictionary<Guid, int> Calls { get; } = new();

    public ConcurrentQueue<(Guid Account, string? Authorization, string? Correlation, string Path)> Requests { get; } = new();

    public int CallsFor(Guid account) => Calls.GetValueOrDefault(account);

    /// <summary>AC-18: every call throws (a CRM the request must never reach) — set only inside one test of a class (xUnit runs them one by one).</summary>
    public bool ThrowAlways { get; set; }

    /// <summary>The calls a caller made — the bearer token is the scenario's own.</summary>
    public int CallsWith(string token) => Requests.Count(r => r.Authorization == "Bearer " + token);

    /// <summary>An active, billable account of <paramref name="tenant"/> (F-OK).</summary>
    public Guid Active(Guid tenant) => Account(tenant, a => new CrmAnswer(200, Body(a, "active", true)));

    public Guid Account(Guid tenant, Func<Guid, CrmAnswer> answer)
    {
        var id = Guid.NewGuid();
        _accounts[id] = (tenant, answer(id));
        return id;
    }

    public void Answer(Guid account, CrmAnswer answer) => _accounts[account] = (_accounts[account].Tenant, answer);

    /// <summary>A U-1 200 envelope (contract §2.2 example); a null <paramref name="isBillable"/> leaves the member out (F-C3).</summary>
    public static string Body(Guid accountId, string status, bool? isBillable, string version = "crm-account-lookup/1.0", string? answeredId = null,
        string code = Code, string name = Name)
    {
        var data = new Dictionary<string, object?>
        {
            ["accountId"] = answeredId ?? accountId.ToString("D"), ["code"] = code, ["name"] = name, ["status"] = status, ["contractVersion"] = version
        };
        if (isBillable is { } b) data["isBillable"] = b;
        return JsonSerializer.Serialize(new Dictionary<string, object?> { ["data"] = data, ["errors"] = null, ["statusCode"] = 200, ["isSuccessful"] = true });
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments is not ["api", "crm", "accounts", var raw, "lookup-validation"] || !Guid.TryParse(raw, out var account))
            return new HttpResponseMessage(HttpStatusCode.NotFound);

        Calls.AddOrUpdate(account, 1, (_, n) => n + 1);
        var authorization = request.Headers.TryGetValues("Authorization", out var a) ? string.Join(",", a) : null;
        var correlation = request.Headers.TryGetValues("X-Correlation-Id", out var c) ? string.Join(",", c) : null;
        Requests.Enqueue((account, authorization, correlation, path));
        if (ThrowAlways) throw new InvalidOperationException("CRM must not be called here (AC-18 test).");

        if (!_accounts.TryGetValue(account, out var entry) || TenantOf(authorization) != entry.Tenant) return Json(404, NotFoundBody);
        var answer = entry.Answer;
        if (answer.Unreachable) throw new HttpRequestException("CRM unreachable (test)");
        if (answer.Hang) await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
        return Json(answer.Status, answer.Body ?? string.Empty);
    }

    private const string NotFoundBody = """{"data":null,"errors":["Account not found."],"statusCode":404,"isSuccessful":false}""";

    private static HttpResponseMessage Json(int status, string body)
        => new((HttpStatusCode)status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    /// <summary>The <c>tenant_id</c> claim of the forwarded bearer token (CRM takes the tenant from the token only).</summary>
    private static Guid? TenantOf(string? authorization)
    {
        if (authorization is null || !authorization.StartsWith("Bearer ", StringComparison.Ordinal)) return null;
        var parts = authorization["Bearer ".Length..].Split('.');
        if (parts.Length < 2) return null;
        var payload = parts[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
        using var document = JsonDocument.Parse(Convert.FromBase64String(payload));
        return document.RootElement.TryGetProperty("tenant_id", out var t) && Guid.TryParse(t.GetString(), out var tenant) ? tenant : null;
    }
}
