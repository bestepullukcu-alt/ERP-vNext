namespace Diten.AuthService.Domain.Enums;

/// <summary>
/// MOD-0360-FU01 — the state of a supplier actor binding. Persisted as its number (Auth serializes enums as Int32).
/// <see cref="Active"/> starts at 1 so a document that somehow lacks the field reads as "not a state", never as active.
/// </summary>
public enum SupplierActorBindingStatus
{
    /// <summary>The person may act for the supplier in this legal entity.</summary>
    Active = 1,

    /// <summary>Removed by an administrator. The record stays (soft delete) with its reason and history.</summary>
    Revoked = 2
}
