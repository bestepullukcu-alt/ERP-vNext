using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;

namespace Diten.Web.Models.SupplyChain.Shipments;

/// <summary>
/// WP-0187-PICK-01 §2.7 (CCC-16, XMC-001): the read-time customer name of a shipment row, shared by MOD-0186 Returns and
/// MOD-0187 Claims. One instance per request: per-request de-duplication, at most four concurrent reads, no cache across
/// requests or tenants. The rule (moved unchanged from Returns' <c>ReturnNames.CustomerAsync</c>): no customerRef →
/// "oldRecord"; not a lower-case Guid → "notFound" with no CRM call; CRM 404 → "notFound"; 200 → "resolved" with name and
/// code (<see cref="ShipmentCustomer.ReadDetail"/>); anything else, or a failed read → "unavailable". Never an id.
/// <para>
/// The Gateway read comes from the caller (<c>gatewayGet</c>), so each controller reads with its own header policy and the
/// caller's token; this class sees no HttpClient, Request, User or controller. Nothing read from CRM is logged (RB-26).
/// A caller that already limits its other reads with a gate passes that gate, so the per-request ceiling stays one number
/// (Returns: customer, location and lot reads share one gate of four).
/// </para>
/// </summary>
public sealed class ShipmentCustomerNames
{
    /// <summary>The CRM account read permission; without it a controller does not create this class and sends no customer.</summary>
    public const string CrmAccountRead = "crm.account.read";

    /// <summary>The per-request ceiling of concurrent reads when the caller passes no gate of its own.</summary>
    public const int MaxConcurrentReads = 4;

    private readonly Func<string, CancellationToken, Task<(int Status, string Body)>> _gatewayGet;
    private readonly SemaphoreSlim _gate;
    private readonly Dictionary<string, Task<JsonObject>> _reads = new(StringComparer.Ordinal);
    private readonly object _sync = new();

    /// <param name="gatewayGet">GET of a Gateway path with the caller's headers; returns the status (0 = unreachable) and body.</param>
    /// <param name="gate">The caller's own concurrency gate, shared with its other reads; a gate of four when omitted.</param>
    public ShipmentCustomerNames(Func<string, CancellationToken, Task<(int Status, string Body)>> gatewayGet, SemaphoreSlim? gate = null)
    {
        _gatewayGet = gatewayGet ?? throw new ArgumentNullException(nameof(gatewayGet));
        _gate = gate ?? new SemaphoreSlim(MaxConcurrentReads);
    }

    public Task<JsonObject> CustomerAsync(string? customerRef, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(customerRef)) return Task.FromResult(State("oldRecord"));
        if (!ShipmentCustomer.IsCustomerRef(customerRef)) return Task.FromResult(State("notFound"));
        lock (_sync)
        {
            if (_reads.TryGetValue(customerRef, out var existing)) return existing;
            var read = ReadAsync(customerRef, cancellationToken);
            _reads[customerRef] = read;
            return read;
        }
    }

    private async Task<JsonObject> ReadAsync(string customerRef, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync();
        try
        {
            var (status, body) = await _gatewayGet($"/api/crm/accounts/{customerRef}", cancellationToken);
            if (status == StatusCodes.Status404NotFound) return State("notFound");
            var account = status == StatusCodes.Status200OK ? ShipmentCustomer.ReadDetail(body) : null;
            return account is null
                ? State("unavailable")
                : new JsonObject { ["state"] = "resolved", ["name"] = account.Name, ["code"] = account.Code };
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            return State("unavailable");
        }
        finally
        {
            _gate.Release();
        }
    }

    private static JsonObject State(string state) => new() { ["state"] = state };
}
