using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>Makes the history row of one change of a draft. A sensitive old or new value is encrypted for this row alone.</summary>
internal static class EmployeeDraftHistory
{
    public static EmployeeChangeHistory Row(
        EmployeeDraftSession draft,
        string eventCode,
        IReadOnlyList<EmployeeFieldChange> changes,
        Guid actorUserId,
        IEmployeeFieldProtector protector)
    {
        var row = new EmployeeChangeHistory
        {
            TenantId = draft.TenantId,
            DraftSessionId = draft.Id,
            EventCode = eventCode,
            // The version the request has after this write: it orders two rows of the same instant.
            Version = draft.Version,
            ActorUserId = actorUserId,
            CreatedBy = actorUserId,
            UpdatedBy = actorUserId
        };
        var record = EmployeeProtectedRecord.History(row.TenantId, row.Id);

        foreach (var change in changes)
        {
            if (!EmployeeSensitiveFieldNames.Contains(change.Field))
            {
                row.Changes.Add(change);
                continue;
            }

            row.EncryptionKeyVersion = protector.CurrentEncryptionKeyVersion;
            row.Changes.Add(new EmployeeFieldChange
            {
                Field = change.Field,
                OldValue = Seal(record, change.Field, EmployeeHistorySlot.Old, change.OldValue, protector),
                NewValue = Seal(record, change.Field, EmployeeHistorySlot.New, change.NewValue, protector)
            });
        }

        return row;
    }

    private static string? Seal(EmployeeProtectedRecord record, string field, EmployeeHistorySlot slot, string? value, IEmployeeFieldProtector protector)
        => string.IsNullOrEmpty(value) ? null : protector.SealHistoryValue(record, field, slot, value);
}
