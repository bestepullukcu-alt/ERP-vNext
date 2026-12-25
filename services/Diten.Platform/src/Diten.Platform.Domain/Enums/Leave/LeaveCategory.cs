namespace Diten.Platform.Domain.Enums.Leave;

/// <summary>
/// MOD-0280-FU02 — the category of a leave type, fixed at creation. The stored numbers never change.
/// <para><see cref="Health"/> is LOCKED: no API, seed or screen can set it, and <c>LeaveType.Create</c> refuses it.</para>
/// </summary>
public enum LeaveCategory
{
    Annual = 0,
    Excuse = 1,
    Unpaid = 2,
    Other = 3,
    Health = 4
}
