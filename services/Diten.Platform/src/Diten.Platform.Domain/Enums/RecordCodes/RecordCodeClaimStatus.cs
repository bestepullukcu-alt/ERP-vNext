namespace Diten.Platform.Domain.Enums.RecordCodes;

/// <summary>MOD-0040-FU02 DL-3 §4.5 — <see cref="Active"/> → <see cref="Retired"/>, one way; a retired code is never given again.</summary>
public enum RecordCodeClaimStatus
{
    Active = 1,
    Retired = 2
}
