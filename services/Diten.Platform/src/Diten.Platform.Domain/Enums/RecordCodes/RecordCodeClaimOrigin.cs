namespace Diten.Platform.Domain.Enums.RecordCodes;

/// <summary>MOD-0040-FU02 DL-3 §4.5 — where an İKİSİ DE code came from. On the wire the NAME is used.</summary>
public enum RecordCodeClaimOrigin
{
    /// <summary>The system code: a DL-1 allocation (<c>AllocateRecordCodeCommand</c>).</summary>
    System = 1,

    /// <summary>A code the user typed, with a reason (RCS-001 §2, §5.9, §5.10).</summary>
    Manual = 2
}
