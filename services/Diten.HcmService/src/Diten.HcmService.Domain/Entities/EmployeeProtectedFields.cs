namespace Diten.HcmService.Domain.Entities;

/// <summary>
/// The only place the three sensitive values have in the database: encrypted values, match digests and the key versions they
/// were made with. The whole document carries one encryption and one digest version.
/// </summary>
public sealed class EmployeeProtectedFields
{
    public string? DateOfBirth { get; set; }
    public string? PersonalEmail { get; set; }
    public string? MobilePhone { get; set; }
    public string? DateOfBirthDigest { get; set; }
    public string? PersonalEmailDigest { get; set; }

    /// <summary>Only on a draft. Nobody is searched by it, so it has no digest, and a lost text cannot be told from an empty value.</summary>
    public string? EnteredDateOfBirth { get; set; }

    /// <summary>Always written with the values. A stored record can still lack it, and then its values do not open.</summary>
    public string? EncryptionKeyVersion { get; set; }

    public string? DigestKeyVersion { get; set; }
}
