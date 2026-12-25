namespace Diten.MdmService.Domain.Entities;

/*
 * MOD-0290-FU07 DL-1 — the tenant's identifier ledger (mdm_product_identifiers, pack §4). One row per GTIN: a GTIN-14
 * bound to one record and one packaging level, Active → Retired (terminal) or withdrawn (soft-deleted, only while its
 * target is a draft). A retired GTIN is never handed out again (AK-3); a withdrawn one is free. Status is the
 * identifier's own life cycle only — the target's status is read apart (targetLifecycleStatus) and never moves it.
 * The enums live here on purpose (Domain/Enums is not this slice's).
 */
public sealed class ProductIdentifier : EntityBase
{
    /// <summary>Always GTIN-14 (8 / 12 / 13 digits are left-padded with zeros at the door).</summary>
    public string Gtin { get; set; } = string.Empty;

    public ProductIdentifierPackagingLevel PackagingLevel { get; set; }

    public ProductIdentifierTargetKind TargetKind { get; set; }

    public Guid TargetId { get; set; }

    /// <summary>The target's canonical code, copied at assignment (a code never changes, RCS); its name is never copied.</summary>
    public string TargetCode { get; set; } = string.Empty;

    /// <summary>The P9 packaging-level record; null until P9 (AK-1: a case / pallet GTIN is bound to the Finished Good + level).</summary>
    public Guid? PackagingLevelId { get; set; }

    public ProductIdentifierOrigin Origin { get; set; }

    /// <summary>The active GS1 company prefix the GTIN starts with (Own only).</summary>
    public Guid? Gs1CompanyPrefixId { get; set; }

    public ProductIdentifierStatus Status { get; set; } = ProductIdentifierStatus.Active;

    public DateTimeOffset AssignedAt { get; set; }

    public DateTimeOffset? RetiredAt { get; set; }

    public string? RetirementReason { get; set; }

    /// <summary>Only on a row the GTIN migration wrote (K-11).</summary>
    public string? MigrationNote { get; set; }

    /// <summary>Set with the soft delete: when and why the row was withdrawn (its target was a draft), and by which operation.</summary>
    public DateTimeOffset? WithdrawnAt { get; set; }

    public string? WithdrawalReasonCode { get; set; }

    public Guid? WithdrawalOperationId { get; set; }

    /// <summary>The assignment (or migration) that created the row — kept for good, so its replay is found after later commands.</summary>
    public ProductIdentifierCommandMark? AssignCommand { get; set; }

    /// <summary>The last command that moved the row (FU04 pattern): the same operation again is a replay, never a second write.</summary>
    public ProductIdentifierCommandMark? LastCommand { get; set; }
}

/// <summary>The Idempotency-Key (operation id) of a command, the fingerprint of what it asked and the version it left.</summary>
public sealed record ProductIdentifierCommandMark(Guid OperationId, string Fingerprint, int ResultVersion);

public enum ProductIdentifierPackagingLevel
{
    Item = 1,
    Lsku = 2,
    SalesBox = 3,
    Case = 4,
    Pallet = 5
}

public enum ProductIdentifierTargetKind
{
    Item = 1,
    Lsku = 2,
    FinishedGood = 3
}

public enum ProductIdentifierOrigin
{
    Own = 1,
    External = 2
}

public enum ProductIdentifierStatus
{
    Active = 1,
    Retired = 2
}
