namespace Diten.Platform.Domain.Enums.Leave;

/// <summary>
/// MOD-0280-FU02 — the unit a leave type is counted in, fixed at creation. Only <see cref="Day"/> is used;
/// <see cref="Hour"/> is reserved and refused.
/// </summary>
public enum LeaveUnit
{
    Day = 0,
    Hour = 1
}
