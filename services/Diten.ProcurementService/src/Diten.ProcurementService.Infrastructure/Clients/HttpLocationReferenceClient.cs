using System.Net;
using System.Text.Json;
using Diten.ProcurementService.Application.Common;
using Microsoft.Extensions.Configuration;

namespace Diten.ProcurementService.Infrastructure.Clients;

/// <summary>
/// LOCATION 1.1.0 through the Gateway (MOD-0142-FU01 §8.2 step 2a; O-R3-1 decision, Beste 2026-11-27):
/// <c>GET api/locations/{id}</c> and <c>GET api/locations/{id}/path</c> with the caller's token (no <c>Idempotency-Key</c> —
/// reads). Valid = 200, <c>status = Active</c>, <c>isStockable = true</c>, <c>legalEntityId</c> = the GRN's legal entity
/// (UNCONDITIONAL — GRN cannot read INVENTORY's policy switch; fail-closed) and a <c>type = Warehouse</c> entry with the
/// GRN's warehouse id on the path: INVENTORY's own rule (<c>MovementMasterDataValidator</c>), so a receipt this check lets
/// through is not refused for its location later.
/// </summary>
public sealed class HttpLocationReferenceClient(HttpClient client, IConfiguration configuration, IUpstreamCallContext context) : ILocationReferenceClient
{
    public async Task<LocationCheckResult> ValidateReceivingLocationAsync(
        string warehouseId, string locationId, Func<CancellationToken, Task<bool>> beforeEachCall, CancellationToken cancellationToken = default)
    {
        var root = UpstreamHttp.Root(configuration["Inventory:ReferenceBaseUrl"]);
        var id = Uri.EscapeDataString(locationId);

        var (result, location) = await GetAsync(root, $"api/locations/{id}", beforeEachCall, cancellationToken);
        if (result != LocationCheckResult.Valid)
        {
            return result;
        }

        var body = location!.RootElement;
        using (location)
        {
            if (body.ValueKind != JsonValueKind.Object)
            {
                return LocationCheckResult.Unavailable;
            }

            if (!string.Equals(Text(body, "status"), "Active", StringComparison.Ordinal))
            {
                return LocationCheckResult.Unknown;
            }

            if (!(body.TryGetProperty("isStockable", out var stockable) && stockable.ValueKind == JsonValueKind.True))
            {
                return LocationCheckResult.Unknown;
            }

            if (!(Guid.TryParse(Text(body, "legalEntityId"), out var owner) && owner == context.LegalEntityId))
            {
                return LocationCheckResult.Unknown;
            }
        }

        var (pathResult, path) = await GetAsync(root, $"api/locations/{id}/path", beforeEachCall, cancellationToken);
        if (pathResult != LocationCheckResult.Valid)
        {
            return pathResult;
        }

        using (path)
        {
            var pathBody = path!.RootElement;
            if (pathBody.ValueKind != JsonValueKind.Object || !pathBody.TryGetProperty("path", out var entries) || entries.ValueKind != JsonValueKind.Array)
            {
                return LocationCheckResult.Unavailable;
            }

            var underWarehouse = entries.EnumerateArray().Any(entry =>
                entry.ValueKind == JsonValueKind.Object
                && string.Equals(Text(entry, "type"), "Warehouse", StringComparison.Ordinal)
                && string.Equals(Text(entry, "id"), warehouseId, StringComparison.Ordinal));
            return underWarehouse ? LocationCheckResult.Valid : LocationCheckResult.Unknown;
        }
    }

    /// <summary>One read. <see cref="LocationCheckResult.Valid"/> here only means "200 with a readable body".</summary>
    private async Task<(LocationCheckResult Result, JsonDocument? Body)> GetAsync(
        Uri root, string relative, Func<CancellationToken, Task<bool>> beforeEachCall, CancellationToken cancellationToken)
    {
        if (!await beforeEachCall(cancellationToken))
        {
            return (LocationCheckResult.LeaseLost, null);
        }

        try
        {
            using var message = UpstreamHttp.Request(HttpMethod.Get, root, relative, context);
            using var response = await client.SendAsync(message, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    try
                    {
                        return (LocationCheckResult.Valid, JsonDocument.Parse(text));
                    }
                    catch (JsonException)
                    {
                        return (LocationCheckResult.Unavailable, null);
                    }

                case HttpStatusCode.NotFound:
                    return (LocationCheckResult.Unknown, null);
                case HttpStatusCode.Forbidden:
                    return (LocationCheckResult.Forbidden, null);
                case HttpStatusCode.Unauthorized:
                    return (LocationCheckResult.Unauthorized, null);
                default:
                    return (LocationCheckResult.Unavailable, null);
            }
        }
        catch (HttpRequestException)
        {
            return (LocationCheckResult.Unavailable, null);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (LocationCheckResult.Unavailable, null);
        }
    }

    private static string? Text(JsonElement item, string name)
        => item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
