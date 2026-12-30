using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Domain.Repositories;

/// <summary>
/// The only way to change a stored record without a new version, and a history row at all: it replaces encrypted values and the
/// names of their key versions, nothing else. Deleted records are included, because they hold the values too.
/// </summary>
public interface IEmployeeProtectionRenewalRepository
{
    /// <summary>
    /// Records of any tenant whose values were not made with the current keys, ordered by tenant, after the given one. A record
    /// that holds values and names no key version is one of them.
    /// </summary>
    Task<IReadOnlyList<EmployeeProtectedRecordReference>> FindOutdatedAsync(
        EmployeeProtectedCollection collection,
        string encryptionKeyVersion,
        string digestKeyVersion,
        EmployeeProtectedRecordReference? after,
        int limit,
        CancellationToken cancellationToken);

    /// <summary>Such records that cannot be renewed, because they name no tenant or their own id is not one of ours: their stored ids.</summary>
    Task<IReadOnlyList<string>> FindWithoutTenantAsync(
        EmployeeProtectedCollection collection,
        string encryptionKeyVersion,
        string digestKeyVersion,
        CancellationToken cancellationToken);

    /// <summary>How many records still hold values that were not made with the current keys.</summary>
    Task<long> CountOutdatedAsync(
        EmployeeProtectedCollection collection,
        string encryptionKeyVersion,
        string digestKeyVersion,
        CancellationToken cancellationToken);

    /// <summary>The stored values of a draft or an employee and their two key versions, without the digests; nothing when it holds none.</summary>
    Task<EmployeeProtectedFields?> ReadFieldsAsync(EmployeeProtectedCollection collection, EmployeeProtectedRecordReference record, CancellationToken cancellationToken);

    /// <summary>Stores the renewed values if the record still holds exactly the ones that were read. Needs a unit of work.</summary>
    Task<bool> ReplaceFieldsAsync(
        EmployeeProtectedCollection collection,
        EmployeeProtectedRecordReference record,
        EmployeeProtectedFields read,
        EmployeeProtectedFields renewed,
        CancellationToken cancellationToken);

    /// <summary>The tenant, the id, the changes and the key version of a history row; the rest of it is not read.</summary>
    Task<EmployeeChangeHistory?> ReadHistoryAsync(EmployeeProtectedRecordReference record, CancellationToken cancellationToken);

    /// <summary>Stores the renewed values of a history row if it still holds exactly what was read. Needs a unit of work.</summary>
    Task<bool> ReplaceHistoryValuesAsync(
        EmployeeChangeHistory read,
        IReadOnlyList<EmployeeFieldChange> renewed,
        string encryptionKeyVersion,
        CancellationToken cancellationToken);

    /// <summary>The record of the first use of a key version.</summary>
    Task<Guid?> FindKeyCheckIdAsync(EmployeeProtectionKeyKind kind, string keyVersion, CancellationToken cancellationToken);
}
