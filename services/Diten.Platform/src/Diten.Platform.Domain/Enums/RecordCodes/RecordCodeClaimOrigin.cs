namespace Diten.Platform.Domain.Enums.RecordCodes;

/// <summary>MOD-0040-FU02 DL-3 §4.5 — where an İKİSİ DE code came from. On the wire the NAME is used.</summary>
public enum RecordCodeClaimOrigin
{
    /// <summary>The system code: a DL-1 allocation (<c>AllocateRecordCodeCommand</c>).</summary>
    System = 1,

    /// <summary>A code the user typed, with a reason (RCS-001 §2, §5.9, §5.10).</summary>
    Manual = 2,

    /// <summary>
    /// DL-4 (F-1 c) — a code given before the engine existed, taken into the ledger afterwards. In DL-4 only when a
    /// subscription plan's stored code is changed: written and retired in that change's transaction.
    /// </summary>
    Legacy = 3
}
