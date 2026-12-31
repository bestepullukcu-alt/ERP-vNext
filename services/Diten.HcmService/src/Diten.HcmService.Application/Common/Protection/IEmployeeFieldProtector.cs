using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Application.Common.Protection;

/// <summary>Encrypts the three sensitive values, opens them again and makes the digests that equal values are found by.</summary>
public interface IEmployeeFieldProtector
{
    /// <summary>The key version new values are encrypted with.</summary>
    string CurrentEncryptionKeyVersion { get; }

    /// <summary>What the store holds for these values, all under the current keys; nothing at all when every value is empty.</summary>
    EmployeeProtectedFields? Seal(EmployeeProtectedRecord record, EmployeeSensitiveValues values);

    /// <exception cref="EmployeeProtectedFieldUnreadableException">A value does not open; no value is returned then.</exception>
    EmployeeSensitiveValues Open(EmployeeProtectedRecord record, EmployeeProtectedFields? fields);

    /// <summary>Encrypts one old or new value of a history row under the current key.</summary>
    string SealHistoryValue(EmployeeProtectedRecord history, string field, EmployeeHistorySlot slot, string value);

    /// <exception cref="EmployeeProtectedFieldUnreadableException">The value does not open.</exception>
    string OpenHistoryValue(EmployeeProtectedRecord history, string field, EmployeeHistorySlot slot, string? keyVersion, string sealedValue);

    /// <summary>
    /// The digests an equal value can be stored under, one for every configured digest key: while the keys are being renewed,
    /// records of the older version must still be found.
    /// </summary>
    IReadOnlyList<string> MatchDigests(Guid tenantId, EmployeeMatchKind kind, string value);
}
