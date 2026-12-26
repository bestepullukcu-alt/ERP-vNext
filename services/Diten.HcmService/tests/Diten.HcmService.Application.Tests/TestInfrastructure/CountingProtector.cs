using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>The real protector, counting how often a value is opened.</summary>
internal sealed class CountingProtector(IEmployeeFieldProtector inner) : IEmployeeFieldProtector
{
    public int Opened { get; private set; }

    /// <summary>Runs before the next sensitive values are opened, once. A test uses it to change something in between.</summary>
    public Action? BeforeNextOpen { get; set; }

    public string CurrentEncryptionKeyVersion => inner.CurrentEncryptionKeyVersion;

    public EmployeeProtectedFields? Seal(EmployeeProtectedRecord record, EmployeeSensitiveValues values) => inner.Seal(record, values);

    public EmployeeSensitiveValues Open(EmployeeProtectedRecord record, EmployeeProtectedFields? fields)
    {
        Opened++;
        if (BeforeNextOpen is { } before)
        {
            BeforeNextOpen = null;
            before();
        }

        return inner.Open(record, fields);
    }

    public string SealHistoryValue(EmployeeProtectedRecord history, string field, EmployeeHistorySlot slot, string value)
        => inner.SealHistoryValue(history, field, slot, value);

    public string OpenHistoryValue(EmployeeProtectedRecord history, string field, EmployeeHistorySlot slot, string? keyVersion, string sealedValue)
    {
        Opened++;
        return inner.OpenHistoryValue(history, field, slot, keyVersion, sealedValue);
    }

    public IReadOnlyList<string> MatchDigests(Guid tenantId, EmployeeMatchKind kind, string value) => inner.MatchDigests(tenantId, kind, value);
}
