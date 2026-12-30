namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <param name="KeyCheckId">The record of the first use of the key the batch moved to; nothing when no record was renewed.</param>
/// <param name="Renewed">Records that now hold values of the current keys only.</param>
/// <param name="Changed">Records that somebody else wrote in the meantime; they are looked at again.</param>
/// <param name="Unreadable">Records that hold a value that does not open; they stay as they are.</param>
public sealed record FieldProtectionRenewalResponse(Guid? KeyCheckId, int Renewed, int Changed, IReadOnlyList<Guid> Unreadable);
