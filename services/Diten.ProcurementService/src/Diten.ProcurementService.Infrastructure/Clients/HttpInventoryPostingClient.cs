using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.ProcurementService.Application.Common;
using Microsoft.Extensions.Configuration;

namespace Diten.ProcurementService.Infrastructure.Clients;

/// <summary>
/// INVENTORY 1.8.0 <c>postMovement</c> through the Gateway (MOD-0142-FU01 §7, §8.1; precedent: SupplyChain
/// <c>InventoryMovementClient</c>): <c>{Inventory:ReferenceBaseUrl}api/inventory/movements</c> with the caller's token
/// (S-1 decision). The body is written with the contract's member names (no inner type shared with INVENTORY); members GRN
/// does not send are absent. No retry inside the client — one call, bounded by the typed client's timeout.
/// </summary>
public sealed class HttpInventoryPostingClient(HttpClient client, IConfiguration configuration, IUpstreamCallContext context) : IInventoryPostingClient
{
    public async Task<InventoryCallOutcome> PostMovementAsync(InventoryMovementRequest request, CancellationToken cancellationToken = default)
    {
        using var message = UpstreamHttp.Request(
            HttpMethod.Post, UpstreamHttp.Root(configuration["Inventory:ReferenceBaseUrl"]), "api/inventory/movements", context, request.IdempotencyKey);
        message.Content = new StringContent(Body(request), Encoding.UTF8, "application/json");

        try
        {
            using var response = await client.SendAsync(message, cancellationToken);
            var status = (int)response.StatusCode;
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            if (status is >= 200 and < 300)
            {
                return Posted(status, text);
            }

            var (code, record) = UpstreamHttp.Error(text);
            return new InventoryCallOutcome(UpstreamHttp.Classify(response.StatusCode, code), status, ErrorCode: code, RecordNumber: record);
        }
        catch (HttpRequestException)
        {
            return new InventoryCallOutcome(UpstreamOutcomeKind.Uncertain);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // The typed client's timeout: INVENTORY may have committed — resend the same key to learn.
            return new InventoryCallOutcome(UpstreamOutcomeKind.Uncertain);
        }
    }

    /// <summary>§19.1 / §19.2 — the <c>MovementRequest</c> JSON. Dates are UTC with millisecond precision.</summary>
    public static string Body(InventoryMovementRequest request)
    {
        var body = new JsonObject
        {
            ["idempotencyKey"] = request.IdempotencyKey,
            ["movementType"] = request.MovementType,
            ["itemId"] = request.ItemId,
            ["skuId"] = request.SkuId,
            ["skuLevel"] = request.SkuLevel,
            ["quantity"] = request.Quantity,
            ["uomId"] = request.UomId,
            ["sourceModule"] = request.SourceModule,
            ["sourceType"] = request.SourceType,
            ["sourceDocumentId"] = request.SourceDocumentId,
            ["transactionDate"] = Date(request.TransactionDate),
            ["postingDate"] = Date(request.PostingDate)
        };
        Optional(body, "documentGroupId", request.DocumentGroupId);
        Optional(body, "toWarehouseId", request.ToWarehouseId);
        Optional(body, "toLocationId", request.ToLocationId);
        Optional(body, "toStockStatus", request.ToStockStatus);
        Optional(body, "lotId", request.LotId);
        Optional(body, "sourceLineId", request.SourceLineId);
        if (request.SerialIds is { Count: > 0 } serials)
        {
            body["serialIds"] = new JsonArray(serials.Select(s => (JsonNode?)JsonValue.Create(s)).ToArray());
        }

        return body.ToJsonString();
    }

    private static void Optional(JsonObject body, string name, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            body[name] = value;
        }
    }

    private static string Date(DateTimeOffset value)
        => value.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);

    /// <summary>A 2xx that cannot be read, or has no <c>transactionId</c>, may still be a posted movement → uncertain.</summary>
    private static InventoryCallOutcome Posted(int status, string text)
    {
        try
        {
            using var body = JsonDocument.Parse(text);
            var e = body.RootElement;
            if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty("transactionId", out var id)
                || id.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(id.GetString()))
            {
                return new InventoryCallOutcome(UpstreamOutcomeKind.Uncertain, status);
            }

            var replay = e.TryGetProperty("idempotentReplay", out var r) && r.ValueKind == JsonValueKind.True;
            var lot = e.TryGetProperty("balanceSnapshot", out var snapshot) && snapshot.ValueKind == JsonValueKind.Object
                      && snapshot.TryGetProperty("lotId", out var l) && l.ValueKind == JsonValueKind.String
                ? l.GetString()
                : null;
            return new InventoryCallOutcome(UpstreamOutcomeKind.Success, status, id.GetString(), replay, lot);
        }
        catch (JsonException)
        {
            return new InventoryCallOutcome(UpstreamOutcomeKind.Uncertain, status);
        }
    }
}
