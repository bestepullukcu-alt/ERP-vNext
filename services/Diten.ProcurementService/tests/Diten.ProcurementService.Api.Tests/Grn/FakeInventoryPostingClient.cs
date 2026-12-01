using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn.Services;
using Diten.ProcurementService.Application.Interfaces;
using Diten.ProcurementService.Domain.Repositories;
using Microsoft.Extensions.Logging.Abstractions;

namespace Diten.ProcurementService.Api.Tests.Grn;

/// <summary>
/// Test double for the INVENTORY (MOD-0173) posting seam. Records every posted movement so tests can pin the
/// G2A / no-shadow-stock rule: recordGrn MUST post each line to the INVENTORY seam with movementType GOODS_RECEIPT_PO
/// and persist the returned transactionId — the GRN itself holds NO stock balance (inventory truth stays in 0173).
/// The returned transactionId is DETERMINISTIC per idempotencyKey (0173's idempotent-replay semantics), so a replay that
/// re-posted would be visible as a second call with the same key. MOD-0142-FU01: answers the new outcome type.
/// </summary>
public sealed class FakeInventoryPostingClient : IInventoryPostingClient
{
    public List<InventoryMovementRequest> Calls { get; } = new();

    public int CallCount => Calls.Count;

    public Task<InventoryCallOutcome> PostMovementAsync(InventoryMovementRequest request, CancellationToken cancellationToken = default)
    {
        Calls.Add(request);
        return Task.FromResult(InventoryCallOutcome.Posted("txn-" + Deterministic(request.IdempotencyKey), request.LotId));
    }

    private static string Deterministic(string seed)
    {
        var bytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(seed));
        return Convert.ToHexString(bytes)[..12].ToLowerInvariant();
    }
}

/// <summary>The caller of a handler test: a fixed user, token, legal entity and correlation id.</summary>
public sealed class StubCallContext(Guid legalEntityId, Guid userId, string authorization = "Bearer test-token", string? language = null)
    : IUpstreamCallContext, ICurrentUserContext
{
    public string? Authorization { get; } = authorization;
    public Guid LegalEntityId { get; } = legalEntityId;
    public Guid CorrelationId { get; } = Guid.NewGuid();
    public string? Language { get; } = language;
    public Guid UserId { get; } = userId;
    public string UserName => "Procurement Tester";
}

/// <summary>A clock a test moves by hand (lease expiry, stable dates). Starts off the millisecond grid on purpose.</summary>
public sealed class ManualTimeProvider : TimeProvider
{
    private DateTimeOffset _now = new DateTimeOffset(2026, 11, 30, 9, 0, 0, TimeSpan.Zero).AddTicks(1234567);

    public override DateTimeOffset GetUtcNow() => _now;

    public void Advance(TimeSpan by) => _now = _now.Add(by);
}

/// <summary>Builds the production posting service over whatever seams a test gives it.</summary>
public static class GrnTestKit
{
    public static GrnInventoryPostingService Service(
        IGrnRepository repository,
        IInventoryPostingClient inventory,
        ITraceLotClient trace,
        ILocationReferenceClient locations,
        IUpstreamCallContext context,
        TimeProvider clock,
        GrnPostingOptions? options = null)
        => new(repository, inventory, trace, locations, context, options ?? new GrnPostingOptions(), clock, NullLogger<GrnInventoryPostingService>.Instance);
}
