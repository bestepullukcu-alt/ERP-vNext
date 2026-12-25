namespace Diten.ProcurementService.Application.Common;

/// <summary>How the LOCATION check of a receiving location ended (MOD-0142-FU01 §8.2 step 2a, §13).</summary>
public enum LocationCheckResult
{
    /// <summary>Exists, <c>Active</c>, stockable, the GRN's legal entity, and under the named warehouse.</summary>
    Valid = 0,

    /// <summary>404 or any rule not met → 422 <c>UNKNOWN_LOCATION</c> (INVENTORY's own code).</summary>
    Unknown = 1,

    /// <summary>403 → 403 <c>INVENTORY_FORBIDDEN</c>.</summary>
    Forbidden = 2,

    /// <summary>401 → 401.</summary>
    Unauthorized = 3,

    /// <summary>503, timeout, connection, 5xx, unreadable 2xx → 503 <c>LOCATION_MASTER_UNAVAILABLE</c>.</summary>
    Unavailable = 4,

    /// <summary>The lease renewal before a read did not hold — the read was not made.</summary>
    LeaseLost = 5
}

/// <summary>
/// LOCATION (MOD-0173-FU02) seam — O-R3-1 decision (Beste 2026-11-27): before any upstream WRITE the API checks the
/// receiving location with the caller's token (<c>GET api/locations/{id}</c> + <c>/path</c>). The legal-entity match is
/// unconditional here (GRN cannot read INVENTORY's policy switch; fail-closed). No stock, no lot effect.
/// </summary>
public interface ILocationReferenceClient
{
    Task<LocationCheckResult> ValidateReceivingLocationAsync(
        string warehouseId,
        string locationId,
        Func<CancellationToken, Task<bool>> beforeEachCall,
        CancellationToken cancellationToken = default);
}

/// <summary><c>Inventory:Mode = Mock</c> (Testing only): every location is valid.</summary>
public sealed class MockLocationReferenceClient : ILocationReferenceClient
{
    public async Task<LocationCheckResult> ValidateReceivingLocationAsync(
        string warehouseId, string locationId, Func<CancellationToken, Task<bool>> beforeEachCall, CancellationToken cancellationToken = default)
        => await beforeEachCall(cancellationToken) ? LocationCheckResult.Valid : LocationCheckResult.LeaseLost;
}

/// <summary>
/// What every upstream call of one GRN request carries (§8.1): the caller's token as it came, the GRN's legal entity and
/// ONE correlation id for the whole request (the caller's <c>X-Correlation-Id</c> when it is a UUID, otherwise generated once).
/// </summary>
public interface IUpstreamCallContext
{
    string? Authorization { get; }
    Guid LegalEntityId { get; }
    Guid CorrelationId { get; }

    /// <summary>The request's language (primary subtag of <c>Accept-Language</c>) for the localized error text; null → en.</summary>
    string? Language { get; }
}

/// <summary>
/// MOD-0142-FU01 §8.1 settings, validated at start-up (<c>InventoryModeRegistration</c>, AC-30):
/// <c>Grn:PostingLeaseSeconds</c> (default 60, ≥ 3 × <c>Inventory:RequestTimeoutSeconds</c>) and
/// <c>Grn:MaxPostingAttempts</c> (default 5, 1–20).
/// </summary>
public sealed record GrnPostingOptions(int PostingLeaseSeconds = 60, int MaxPostingAttempts = 5, int RequestTimeoutSeconds = 10);
