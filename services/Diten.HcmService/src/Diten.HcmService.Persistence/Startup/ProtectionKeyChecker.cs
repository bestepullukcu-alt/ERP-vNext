using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Domain.Entities;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence.Startup;

/// <summary>
/// Refuses keys the stored records were not written with: a version that is missing from the settings, and a version whose bytes
/// are not the ones it was first used with. The first use of a version is recorded here, before anything is written with it.
/// </summary>
public sealed class ProtectionKeyChecker(IMongoDatabase database, ProtectedDataInspector inspector)
{
    /// <summary>Read from the primary whatever the settings say: a check another copy just wrote may not be anywhere else yet.</summary>
    private readonly IMongoCollection<EmployeeProtectionKeyCheck> _checks = database
        .GetCollection<EmployeeProtectionKeyCheck>(HcmCollections.ProtectionKeys)
        .WithReadPreference(ReadPreference.Primary);

    public async Task CheckAsync(EmployeeProtectionKeys keys, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(keys);

        // The records are read before the checks: a copy of the service that starts at the same moment writes its check first and
        // its records after, so a version seen here always has a check there.
        await CheckAsync(
            EmployeeProtectionKeyKind.Encryption,
            EmployeeProtectionSettings.EncryptionKeys,
            keys.EncryptionKeyVersions,
            await inspector.EncryptionKeyVersionsInUseAsync(cancellationToken),
            keys,
            cancellationToken);
        await CheckAsync(
            EmployeeProtectionKeyKind.Digest,
            EmployeeProtectionSettings.DigestKeys,
            keys.DigestKeyVersions,
            await inspector.DigestKeyVersionsInUseAsync(cancellationToken),
            keys,
            cancellationToken);
    }

    private async Task CheckAsync(
        EmployeeProtectionKeyKind kind,
        string setting,
        IReadOnlyList<string> configured,
        IReadOnlySet<string> used,
        EmployeeProtectionKeys keys,
        CancellationToken cancellationToken)
    {
        if (used.Order(StringComparer.Ordinal).FirstOrDefault(version => !configured.Contains(version, StringComparer.Ordinal)) is { } missing)
        {
            throw new HcmStartupException($"Records were written with a key version that is not configured: '{setting}:{missing}'.");
        }

        foreach (var version in configured)
        {
            var digest = keys.CheckDigest(kind, version);
            var recorded = await FindAsync(kind, version, cancellationToken);
            if (recorded is null)
            {
                if (used.Contains(version))
                {
                    throw new HcmStartupException($"Records were written with '{setting}:{version}', but its first use is not recorded.");
                }

                recorded = await RecordAsync(kind, version, digest, cancellationToken)
                    ?? throw new HcmStartupException($"The first use of '{setting}:{version}' can neither be recorded nor read.");
            }

            if (!string.Equals(recorded.CheckDigest, digest, StringComparison.Ordinal))
            {
                throw new HcmStartupException($"The key '{setting}:{version}' is not the key that was first used under this version.");
            }
        }
    }

    /// <summary>The check that counts for this version; nothing when it was refused as a duplicate and the other one is not found.</summary>
    private async Task<EmployeeProtectionKeyCheck?> RecordAsync(
        EmployeeProtectionKeyKind kind,
        string version,
        string digest,
        CancellationToken cancellationToken)
    {
        var check = new EmployeeProtectionKeyCheck { KeyKind = kind, KeyVersion = version, CheckDigest = digest };
        try
        {
            await _checks.InsertOneAsync(check, cancellationToken: cancellationToken);
            return check;
        }
        catch (MongoWriteException exception) when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            // Another copy of the service recorded this version first; its key is the one to compare with.
            return await FindAsync(kind, version, cancellationToken);
        }
    }

    private async Task<EmployeeProtectionKeyCheck?> FindAsync(EmployeeProtectionKeyKind kind, string version, CancellationToken cancellationToken)
        => await _checks.Find(check => check.KeyKind == kind && check.KeyVersion == version).FirstOrDefaultAsync(cancellationToken);
}
