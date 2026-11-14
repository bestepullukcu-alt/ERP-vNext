using Diten.AuthService.Domain.Enums;

namespace Diten.AuthService.Domain.Entities;

/// <summary>
/// MOD-0360-FU01 (DC-03, D1) — binds ONE person (a supplier account of this tenant) to ONE supplier in ONE legal entity
/// of the tenant. Tenant-owned: <see cref="EntityBase.TenantId"/> comes from the administrator's token, never from a
/// request body.
///
/// <para><see cref="SupplierCode"/> is the CANONICAL <c>SUP-</c> code the supplier eligibility read answered at binding
/// time (owner decision M2) — never the code the administrator typed. If the canonical code changes, an administrator
/// corrects the binding (<see cref="CorrectCode"/>).</para>
///
/// <para><see cref="Revision"/> starts at 1 and goes up by one on every change (code correction, removal); it is what a
/// supplier token will carry as <c>binding_rev</c>. It is NOT named Version: that name is the concurrency field of the
/// entity base template.</para>
///
/// <para>Removal is a soft delete: <see cref="GlobalEntityBase.IsDeleted"/> + <see cref="GlobalEntityBase.DeletedAt"/>
/// with <see cref="Status"/> = <see cref="SupplierActorBindingStatus.Revoked"/>. A binding is never physically deleted.</para>
/// </summary>
public sealed class SupplierActorBinding : EntityBase
{
    public const int SupplierCodeMaxLength = 32;
    public const int ReasonMinLength = 3;
    public const int ReasonMaxLength = 500;
    public const string CanonicalCodePrefix = "SUP-";

    private SupplierActorBinding() { } // Mongo support

    public SupplierActorBinding(
        Guid id,
        Guid tenantId,
        Guid legalEntityId,
        Guid userId,
        string supplierCode,
        Guid? supplierMasterId,
        Guid boundBy,
        DateTime boundAtUtc)
    {
        if (id == Guid.Empty) throw new ArgumentException("A binding id is required.", nameof(id));
        if (tenantId == Guid.Empty) throw new ArgumentException("A tenant is required.", nameof(tenantId));
        if (legalEntityId == Guid.Empty) throw new ArgumentException("A legal entity is required.", nameof(legalEntityId));
        if (userId == Guid.Empty) throw new ArgumentException("A user is required.", nameof(userId));
        if (boundBy == Guid.Empty) throw new ArgumentException("The binding administrator is required.", nameof(boundBy));

        Id = id;
        TenantId = tenantId;
        LegalEntityId = legalEntityId;
        UserId = userId;
        SupplierCode = RequireCanonicalCode(supplierCode);
        SupplierMasterId = supplierMasterId;
        Status = SupplierActorBindingStatus.Active;
        Revision = 1;
        BoundAt = boundAtUtc;
        BoundBy = boundBy;
        CreatedAt = new DateTimeOffset(DateTime.SpecifyKind(boundAtUtc, DateTimeKind.Utc));
        CreatedBy = boundBy.ToString("D");
    }

    public Guid LegalEntityId { get; private set; }
    public Guid UserId { get; private set; }
    public string SupplierCode { get; private set; } = string.Empty;
    public Guid? SupplierMasterId { get; private set; }
    public SupplierActorBindingStatus Status { get; private set; }
    public int Revision { get; private set; }
    public DateTime BoundAt { get; private set; }
    public Guid BoundBy { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public Guid? RevokedBy { get; private set; }
    public string? RevokeReason { get; private set; }

    /// <summary>
    /// M2 — the canonical code moved: store the new one. One revision up; the status does not change.
    /// </summary>
    public void CorrectCode(string canonicalSupplierCode, Guid? supplierMasterId, Guid correctedBy, DateTime atUtc)
    {
        EnsureActive();
        SupplierCode = RequireCanonicalCode(canonicalSupplierCode);
        SupplierMasterId = supplierMasterId;
        Revision += 1;
        UpdatedAt = new DateTimeOffset(DateTime.SpecifyKind(atUtc, DateTimeKind.Utc));
        UpdatedBy = correctedBy.ToString("D");
    }

    /// <summary>
    /// Removal: soft delete + <see cref="SupplierActorBindingStatus.Revoked"/> + one revision up. The reason is kept.
    /// </summary>
    public void Revoke(Guid revokedBy, string reason, DateTime atUtc)
    {
        EnsureActive();
        var at = DateTime.SpecifyKind(atUtc, DateTimeKind.Utc);
        Status = SupplierActorBindingStatus.Revoked;
        Revision += 1;
        RevokedAt = at;
        RevokedBy = revokedBy;
        RevokeReason = reason;
        IsDeleted = true;
        DeletedAt = new DateTimeOffset(at);
        UpdatedAt = new DateTimeOffset(at);
        UpdatedBy = revokedBy.ToString("D");
    }

    private void EnsureActive()
    {
        if (Status != SupplierActorBindingStatus.Active || IsDeleted)
        {
            throw new InvalidOperationException("Only an active supplier binding can be changed.");
        }
    }

    private static string RequireCanonicalCode(string? code)
    {
        var value = (code ?? string.Empty).Trim();
        if (value.Length == 0 || value.Length > SupplierCodeMaxLength
            || !value.StartsWith(CanonicalCodePrefix, StringComparison.Ordinal))
        {
            throw new ArgumentException("A supplier binding stores a canonical SUP- code only.", nameof(code));
        }

        return value;
    }
}
