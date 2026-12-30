namespace Diten.HcmService.Application.Common;

/// <summary>
/// The database never answered whether the last commit was stored, so the work may be done or not. It is not the same as a
/// database that cannot be used: nothing may be said of the work, neither that it failed nor that nothing happened. Only the type
/// name of the database's own error is kept: its text can hold an address or a value.
/// </summary>
public sealed class HcmCommitResultUnknownException(string causeType) : Exception("It is not known whether the change was stored.")
{
    public string CauseType { get; } = causeType;
}
