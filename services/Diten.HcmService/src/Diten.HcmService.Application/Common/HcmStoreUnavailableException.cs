namespace Diten.HcmService.Application.Common;

/// <summary>
/// The database did not answer in time or could not be reached; the same work can succeed later. Only the type name of the
/// database's own error is kept: its text can hold an address or a value.
/// </summary>
public sealed class HcmStoreUnavailableException(string causeType) : Exception("The database cannot be used right now.")
{
    public string CauseType { get; } = causeType;
}
