using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.ProcurementService.Application.Common;
using Microsoft.Extensions.Configuration;

namespace Diten.ProcurementService.Infrastructure.Clients;

/// <summary>
/// TRACE 1.4.0 through the Gateway (MOD-0142-FU01 §8.2 step 3): <c>POST api/trace/lots</c> (createLot) with
/// <c>idempotencyKey, itemId, lotNumber, skuId, skuLevel</c> only (S-6), and — S-4 decision (Beste 2026-11-27) — on
/// 409 <c>LOT_ALREADY_EXISTS</c> (which names no lot) the existing lot is found with <c>GET api/trace/lots</c>:
/// paged (200 per page, at most 5 pages — the unpaged call returns the whole list), and since <c>q</c> is a
/// case-insensitive CONTAINS over three fields the match is made HERE: <c>lotNumber</c> ordinal-equal to the normalized
/// number AND the same <c>skuId</c> and <c>skuLevel</c>. Exactly one → that lot; none, several or more than 5 pages →
/// <c>LOT_RESOLUTION_FAILED</c>. The lease-renewal callback runs before EVERY HTTP call, each page included.
/// </summary>
public sealed class HttpTraceLotClient(HttpClient client, IConfiguration configuration, IUpstreamCallContext context) : ITraceLotClient
{
    public async Task<TraceLotOutcome> CreateOrResolveLotAsync(
        TraceLotRequest request, Func<CancellationToken, Task<bool>> beforeEachCall, CancellationToken cancellationToken = default)
    {
        var root = UpstreamHttp.Root(configuration["Inventory:ReferenceBaseUrl"]);
        if (!await beforeEachCall(cancellationToken))
        {
            return new TraceLotOutcome(UpstreamOutcomeKind.LeaseLost);
        }

        using var message = UpstreamHttp.Request(HttpMethod.Post, root, "api/trace/lots", context, request.IdempotencyKey);
        message.Content = new StringContent(new JsonObject
        {
            ["idempotencyKey"] = request.IdempotencyKey,
            ["itemId"] = request.ItemId,
            ["lotNumber"] = request.LotNumber,
            ["skuId"] = request.SkuId,
            ["skuLevel"] = request.SkuLevel
        }.ToJsonString(), Encoding.UTF8, "application/json");

        try
        {
            using var response = await client.SendAsync(message, cancellationToken);
            var status = (int)response.StatusCode;
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            if (status is >= 200 and < 300)
            {
                return LotId(text) is { } lotId
                    ? new TraceLotOutcome(UpstreamOutcomeKind.Success, status, lotId)
                    : new TraceLotOutcome(UpstreamOutcomeKind.Uncertain, status);
            }

            var (code, _) = UpstreamHttp.Error(text);
            if (response.StatusCode == HttpStatusCode.Conflict && string.Equals(code, TraceLotCodes.LotAlreadyExists, StringComparison.Ordinal))
            {
                return await ResolveAsync(root, request, beforeEachCall, cancellationToken);
            }

            // Any other 409 is not an answer createLot declares for this request (no dateOverride is sent) → uncertain;
            // the lot phase has no stock effect.
            return new TraceLotOutcome(UpstreamHttp.Classify(response.StatusCode, code), status, ErrorCode: code);
        }
        catch (HttpRequestException)
        {
            return new TraceLotOutcome(UpstreamOutcomeKind.Uncertain);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new TraceLotOutcome(UpstreamOutcomeKind.Uncertain);
        }
    }

    private async Task<TraceLotOutcome> ResolveAsync(
        Uri root, TraceLotRequest request, Func<CancellationToken, Task<bool>> beforeEachCall, CancellationToken cancellationToken)
    {
        var matches = new List<string>();
        var seen = 0;
        for (var page = 1; page <= TraceLotCodes.ResolveMaxPages; page++)
        {
            if (!await beforeEachCall(cancellationToken))
            {
                return new TraceLotOutcome(UpstreamOutcomeKind.LeaseLost);
            }

            var query = string.Create(CultureInfo.InvariantCulture,
                $"api/trace/lots?skuId={Uri.EscapeDataString(request.SkuId)}&skuLevel={Uri.EscapeDataString(request.SkuLevel)}&q={Uri.EscapeDataString(request.LotNumber)}&page={page}&pageSize={TraceLotCodes.ResolvePageSize}");
            using var message = UpstreamHttp.Request(HttpMethod.Get, root, query, context);
            using var response = await client.SendAsync(message, cancellationToken);
            var status = (int)response.StatusCode;
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            if (status is < 200 or >= 300)
            {
                var (code, _) = UpstreamHttp.Error(text);

                // A read: nothing can have been processed. 422 / 400 / 403 are definite; the rest is "try again".
                var kind = UpstreamHttp.Classify(response.StatusCode, code);
                return new TraceLotOutcome(kind, status, ErrorCode: code);
            }

            if (!TryReadPage(text, out var items, out var total))
            {
                return new TraceLotOutcome(UpstreamOutcomeKind.Uncertain, status);
            }

            seen += items.Count;
            matches.AddRange(items
                .Where(i => string.Equals(i.LotNumber, request.LotNumber, StringComparison.Ordinal)
                            && string.Equals(i.SkuId, request.SkuId, StringComparison.OrdinalIgnoreCase)
                            && string.Equals(i.SkuLevel, request.SkuLevel, StringComparison.Ordinal))
                .Select(i => i.LotId));

            if (items.Count == 0 || seen >= total)
            {
                return matches.Count == 1
                    ? new TraceLotOutcome(UpstreamOutcomeKind.Success, 200, matches[0])
                    : ResolutionFailed();
            }
        }

        // More than 5 pages: not read to the end — closed.
        return ResolutionFailed();
    }

    private static TraceLotOutcome ResolutionFailed()
        => new(UpstreamOutcomeKind.Rejected, 422, ErrorCode: TraceLotCodes.LotResolutionFailed, ResolutionFailed: true);

    private static string? LotId(string text)
    {
        try
        {
            using var body = JsonDocument.Parse(text);
            return body.RootElement.ValueKind == JsonValueKind.Object
                   && body.RootElement.TryGetProperty("lotId", out var id) && id.ValueKind == JsonValueKind.String
                   && !string.IsNullOrWhiteSpace(id.GetString())
                ? id.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static bool TryReadPage(string text, out List<(string LotId, string? LotNumber, string? SkuId, string? SkuLevel)> items, out int total)
    {
        items = new();
        total = 0;
        try
        {
            using var body = JsonDocument.Parse(text);
            var root = body.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("items", out var array) || array.ValueKind != JsonValueKind.Array)
            {
                return false;
            }

            foreach (var item in array.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object || Text(item, "lotId") is not { } lotId)
                {
                    return false;
                }

                items.Add((lotId, Text(item, "lotNumber"), Text(item, "skuId"), Text(item, "skuLevel")));
            }

            total = root.TryGetProperty("total", out var t) && t.ValueKind == JsonValueKind.Number && t.TryGetInt32(out var n) ? n : items.Count;
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static string? Text(JsonElement item, string name)
        => item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
