namespace Diten.AuthService.Application.Common.Interfaces;

/// <summary>
/// MOD-0360-FU01 — what the supplier eligibility read (MOD-0140 <c>GET /api/suppliers/{supplierId}/eligibility</c>,
/// contract <c>supplier.openapi.yaml</c> 1.3.0) answered, reduced to the four things a binding command can do with it.
/// Anything the contract does not name is <see cref="Unavailable"/> — closed, never "eligible".
/// </summary>
public enum SupplierEligibilityOutcome
{
    /// <summary>200 with a complete <c>SupplierEligibility</c> body whose <c>supplierId</c> is a canonical SUP- code.</summary>
    Found = 1,

    /// <summary>404 whose <c>error.code</c> is UNKNOWN_SUPPLIER or UNKNOWN_LEGAL_ENTITY.</summary>
    UnknownSupplier = 2,

    /// <summary>403 — the administrator may not read the supplier (or the legal entity) there.</summary>
    Forbidden = 3,

    /// <summary>Everything else: unreachable, timeout, 5xx, 401, a 404 without a contract error code, an incomplete or
    /// non-canonical 200 body, a 200 that says the relationship does not exist.</summary>
    Unavailable = 4
}

/// <summary>The contract's <c>SupplierEligibility</c> body. Nullable members are null when the contract sent null.</summary>
public sealed record SupplierEligibilityFacts(
    string SupplierId,
    Guid? SupplierMasterId,
    bool RelationshipExists,
    string? Status,
    string? OnboardingStatus,
    bool? PurchasingEnabled,
    bool EligibleForTransactions);

/// <summary><see cref="Facts"/> is set only for <see cref="SupplierEligibilityOutcome.Found"/>.</summary>
public sealed record SupplierEligibilityReading(SupplierEligibilityOutcome Outcome, SupplierEligibilityFacts? Facts)
{
    public static SupplierEligibilityReading Found(SupplierEligibilityFacts facts) => new(SupplierEligibilityOutcome.Found, facts);
    public static readonly SupplierEligibilityReading UnknownSupplier = new(SupplierEligibilityOutcome.UnknownSupplier, null);
    public static readonly SupplierEligibilityReading Forbidden = new(SupplierEligibilityOutcome.Forbidden, null);
    public static readonly SupplierEligibilityReading Unavailable = new(SupplierEligibilityOutcome.Unavailable, null);
}

/// <summary>
/// MOD-0360-FU01 (D6) — reads one supplier's eligibility in one legal entity, through the Gateway, AS THE ADMINISTRATOR
/// making the current request (their bearer token is forwarded; <c>X-Legal-Entity-Id</c> is the binding's legal entity).
/// Never throws for an unreachable or misbehaving Procurement: that is <see cref="SupplierEligibilityOutcome.Unavailable"/>.
/// Only the caller's own cancellation passes through.
/// </summary>
public interface ISupplierEligibilityClient
{
    /// <param name="legalEntityId">The legal entity the binding is for.</param>
    /// <param name="supplierCode">Canonical code, the company's legacy code, or the supplier master id (uuid).</param>
    Task<SupplierEligibilityReading> GetAsync(Guid legalEntityId, string supplierCode, CancellationToken ct);
}
