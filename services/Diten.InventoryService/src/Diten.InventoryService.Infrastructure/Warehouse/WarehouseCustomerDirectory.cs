using System.Globalization;
using System.Net;
using System.Text.Json;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Microsoft.Extensions.Logging;

namespace Diten.InventoryService.Infrastructure.Warehouse;

/// <summary>
/// MOD-0178-FU01 DL-2 (pack §8.5 item 4; Q-9: Warehouse's own reader — the MOD-0177 <c>CrmAccountLookupHttpReader</c> is the pattern, not shared)
/// — CRM-ACCOUNT-LOOKUP 1.0.0 U-1 <c>GET /api/crm/accounts/{accountId}/lookup-validation</c> through the Gateway with the CALLER'S token and
/// correlation id (<c>ForwardCallerHeadersHandler</c>); the tenant comes from the token only. No cache, one call, 2 s.
/// <para>Classification = the contract's §5 table with WMS codes (<see cref="Classify"/>): the decision is <c>isBillable</c>; <c>status</c> is the
/// consistency check only; comparisons are case-sensitive, <c>accountId</c> is compared as a GUID. 404 → NotFound; every other non-200 (400,
/// 401 / 403 included — r3 F-2, 5xx), a timeout or no answer → Unavailable.</para>
/// <para>Log (pack §2 rule, r3 F-9): on a failure only the account id, the outcome / HTTP status and the correlation id — never a body, a name,
/// a code or a status text from CRM.</para>
/// </summary>
public sealed class WarehouseCustomerDirectory : IWarehouseCustomerDirectory
{
    public const string ContractVersionPrefix = "crm-account-lookup/1.";
    public const string ActiveStatus = "active";
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(2);

    private readonly HttpClient _http;
    private readonly ILogger<WarehouseCustomerDirectory> _logger;

    public WarehouseCustomerDirectory(HttpClient http, ILogger<WarehouseCustomerDirectory> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<CustomerCheck> ValidateAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);
        using var request = new HttpRequestMessage(HttpMethod.Get, $"api/crm/accounts/{accountId:D}/lookup-validation");
        try
        {
            using var response = await _http.SendAsync(request, timeout.Token);
            var status = (int)response.StatusCode;
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                Log(accountId, CustomerCheck.NotFound, status.ToString(CultureInfo.InvariantCulture), request);
                return CustomerCheck.NotFound;
            }

            if (response.StatusCode != HttpStatusCode.OK)
            {
                Log(accountId, CustomerCheck.Unavailable, status.ToString(CultureInfo.InvariantCulture), request);
                return CustomerCheck.Unavailable;
            }

            var (check, reason) = Classify(accountId, await response.Content.ReadAsStringAsync(timeout.Token));
            if (check != CustomerCheck.Valid) Log(accountId, check, reason, request);
            return check;
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            Log(accountId, CustomerCheck.Unavailable, ex is OperationCanceledException ? "Timeout" : "Unreachable", request);
            return CustomerCheck.Unavailable;
        }
    }

    /// <summary>
    /// The CRM-ACCOUNT-LOOKUP §5 classification of a 200 body (§9 fixtures run against THIS method — "the fixtures are the consumer's test"). The
    /// reason is a fixed word for the log, never a value of the body.
    /// </summary>
    public static (CustomerCheck Check, string Reason) Classify(Guid accountId, string body)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(body);
        }
        catch (JsonException)
        {
            return (CustomerCheck.Unavailable, "Unparsable");
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object)
                return (CustomerCheck.Unavailable, "NoData");

            if (Text(data, "accountId") is not { } id || !Guid.TryParse(id, out var answered) || answered != accountId)
                return (CustomerCheck.Unavailable, "AccountMismatch");
            if (Text(data, "contractVersion") is not { } version || !version.StartsWith(ContractVersionPrefix, StringComparison.Ordinal))
                return (CustomerCheck.Unavailable, "ContractVersion");
            if (!data.TryGetProperty("isBillable", out var billable) || billable.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                return (CustomerCheck.Unavailable, "NoIsBillable");
            if (string.IsNullOrWhiteSpace(Text(data, "status")) || string.IsNullOrWhiteSpace(Text(data, "code")) || string.IsNullOrWhiteSpace(Text(data, "name")))
                return (CustomerCheck.Unavailable, "MissingMember");

            // §4 / §5: isBillable = true ⇔ status = "active" — a contradiction is not a verdict (F-C1, F-C4)
            var isBillable = billable.ValueKind == JsonValueKind.True;
            if (isBillable != string.Equals(Text(data, "status"), ActiveStatus, StringComparison.Ordinal))
                return (CustomerCheck.Unavailable, "Contradictory");

            return isBillable ? (CustomerCheck.Valid, "Valid") : (CustomerCheck.NotActive, "NotBillable");
        }
    }

    private static string? Text(JsonElement e, string name)
        => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private void Log(Guid accountId, CustomerCheck outcome, string reason, HttpRequestMessage request)
    {
        var correlation = request.Headers.TryGetValues(InventoryContract.CorrelationHeader, out var values) ? values.FirstOrDefault() : null;
        _logger.LogInformation("wms.customer.lookup_failed {AccountId} {Outcome} {Reason} correlation {CorrelationId}", accountId, outcome, reason, correlation);
    }
}
