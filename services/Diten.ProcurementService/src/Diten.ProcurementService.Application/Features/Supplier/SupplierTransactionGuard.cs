using Diten.ProcurementService.Domain.Entities;
using Diten.Shared.Core;
using SupplierEntity = Diten.ProcurementService.Domain.Entities.Supplier;

namespace Diten.ProcurementService.Application.Features.Supplier;

/// <summary>
/// MOD-0140 DL-6 (pack §8, §13; PACK-CHANGE-PROPOSAL K-7; Revizyon 9.4 P-1 / P-2, name Revizyon 9.5): the single "no new
/// transaction with a supplier whose relationship with the caller company is not <c>Active</c>" rule. The five Procurement
/// create points (PO, invoice capture, RFx invitees, bid, contract) call it right after their "is the supplier known"
/// check — after the idempotent replay and the 404 <c>UNKNOWN_REFERENCE</c>, so a replay still returns the existing record
/// and an unknown / deleted / other-tenant supplier stays 404 — and never repeat the condition themselves.
/// <para>
/// The records come from <c>ISupplierRepository</c>, which is scoped to Tenant + LegalEntity + !IsDeleted under both
/// <c>Suppliers:Model</c> values (<c>PerLegalEntity</c>: the company's own record; <c>TenantShared</c>: the caller company's
/// relationship status via <c>TenantSharedSupplierLookup</c>). The condition is "status is not Active", not a list of closed
/// statuses: OnHold, Blocked, Inactive and any status added later are refused. It is the inverse of
/// <see cref="Store.SupplierEligibilityRule"/> for a supplier with a relationship (the two give the same set; a test binds
/// them). Onboarding approval and <c>purchasingEnabled</c> do not enter it (S-1).
/// </para>
/// </summary>
public static class SupplierTransactionGuard
{
    /// <summary>The refusal code (422), distinct from the endpoints' other 422 codes.</summary>
    public const string ErrorCode = "SUPPLIER_NOT_TRANSACTABLE";

    /// <summary>The refusal status.</summary>
    public const int StatusCode = 422;

    /// <summary>True when a new transaction may be opened with this (known, caller-company) supplier record.</summary>
    public static bool IsTransactable(SupplierEntity supplier) => supplier.Status == SupplierStatus.Active;

    /// <summary>
    /// The refusal for the whole request when ANY of the given known supplier records is not transactable (an RFx with one
    /// closed invitee writes nothing); null when every record passes.
    /// </summary>
    public static Response<T>? RejectIfAnyNotTransactable<T>(IEnumerable<SupplierEntity> knownSuppliers)
        => knownSuppliers.All(IsTransactable) ? null : Response<T>.Fail(ErrorCode, StatusCode);
}
