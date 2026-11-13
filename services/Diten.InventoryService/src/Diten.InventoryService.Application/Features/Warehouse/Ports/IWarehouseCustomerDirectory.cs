namespace Diten.InventoryService.Application.Features.Warehouse.Ports;

/// <summary>What CRM-ACCOUNT-LOOKUP U-1 says about the account an outbound names (MOD-0178-FU01 pack §8.5 item 4 — the contract's §5 table).</summary>
public enum CustomerCheck
{
    /// <summary>200, the asked account, contract 1.x, <c>isBillable = true</c> and <c>status = "active"</c>, code and name present (F-OK).</summary>
    Valid,

    /// <summary>404 — unknown, deleted or another tenant's account (CRM answers them alike; F-404) → 422 <c>WMS_CUSTOMER_NOT_FOUND</c>.</summary>
    NotFound,

    /// <summary>200, consistent, <c>isBillable = false</c> and <c>status ≠ "active"</c> (F-NE-x, F-UNK) → 422 <c>WMS_CUSTOMER_NOT_ACTIVE</c>.</summary>
    NotActive,

    /// <summary>
    /// An invalid or contradictory 200 (F-C1…F-C4, F-V, unparsable, no <c>data</c>), 400 / 401 / 403 (F-403) / 5xx (F-503), timeout, unreachable
    /// → 503 <c>WMS_CUSTOMER_DIRECTORY_UNAVAILABLE</c>.
    /// </summary>
    Unavailable
}

/// <summary>
/// MOD-0178-FU01 DL-2 (pack §8.5, Q-9): the outbound's CRM account check — CRM-ACCOUNT-LOOKUP 1.0.0 U-1
/// <c>GET /api/crm/accounts/{accountId}/lookup-validation</c> through the Gateway with the CALLER'S token and correlation id (no service identity,
/// no cache, one call). Warehouse's own reader: the MOD-0177 Recall reader is not shared (Q-9). A user request only.
/// </summary>
public interface IWarehouseCustomerDirectory
{
    Task<CustomerCheck> ValidateAsync(Guid accountId, CancellationToken cancellationToken = default);
}
