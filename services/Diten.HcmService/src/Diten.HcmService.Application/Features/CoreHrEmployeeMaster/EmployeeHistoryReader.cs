using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>Turns history rows into what a reader may see. The values are opened only for someone who may see them.</summary>
internal static class EmployeeHistoryReader
{
    public static async Task<EmployeeHistoryResponse> ReadAsync(
        EmployeeHistoryPage page,
        bool canViewSensitive,
        IEmployeeFieldProtector protector,
        IUserNameClient userNames,
        CancellationToken cancellationToken)
    {
        var actorIds = page.Items
            .Select(row => row.ActorUserId)
            .OfType<Guid>()
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToArray();

        // Every value is opened before the names are asked for: one that does not open ends the request.
        var changes = page.Items.ToDictionary(row => row.Id, row => Changes(row, canViewSensitive, protector));
        var names = actorIds.Length == 0
            ? new Dictionary<Guid, string>()
            : await userNames.ResolveAsync(actorIds, cancellationToken);

        return new EmployeeHistoryResponse(
            page.Items
                .Select(row => new EmployeeHistoryItemResponse(
                    row.OccurredAtUtc,
                    row.EventCode,
                    Actor(row.ActorUserId, names),
                    row.ReasonText,
                    changes[row.Id]))
                .ToArray(),
            page.Total);
    }

    private static NamedValue Actor(Guid? actor, IReadOnlyDictionary<Guid, string> names)
    {
        if (actor is not { } id || id == Guid.Empty)
        {
            return new NamedValue(NamedValue.None);
        }

        return names.TryGetValue(id, out var name) ? NamedValue.Of(name) : new NamedValue(NamedValue.Unavailable);
    }

    private static IReadOnlyList<EmployeeHistoryChangeResponse> Changes(
        EmployeeChangeHistory row,
        bool canViewSensitive,
        IEmployeeFieldProtector protector)
    {
        var record = EmployeeProtectedRecord.History(row.TenantId, row.Id);
        return row.Changes
            .Select(change =>
            {
                if (!EmployeeSensitiveFieldNames.Contains(change.Field))
                {
                    // An id is a technical value: the reader is told that the field changed, not to what.
                    return change.Field.EndsWith("Id", StringComparison.Ordinal)
                        ? new EmployeeHistoryChangeResponse(change.Field, Hidden: false, Reference: true, null, null)
                        : new EmployeeHistoryChangeResponse(change.Field, false, false, change.OldValue, change.NewValue);
                }

                return canViewSensitive
                    ? new EmployeeHistoryChangeResponse(
                        change.Field,
                        false,
                        false,
                        Open(record, change.Field, EmployeeHistorySlot.Old, row.EncryptionKeyVersion, change.OldValue, protector),
                        Open(record, change.Field, EmployeeHistorySlot.New, row.EncryptionKeyVersion, change.NewValue, protector))
                    : new EmployeeHistoryChangeResponse(change.Field, Hidden: true, Reference: false, null, null);
            })
            .ToArray();
    }

    private static string? Open(
        EmployeeProtectedRecord record,
        string field,
        EmployeeHistorySlot slot,
        string? keyVersion,
        string? sealedValue,
        IEmployeeFieldProtector protector)
        => sealedValue is null ? null : protector.OpenHistoryValue(record, field, slot, keyVersion, sealedValue);
}
