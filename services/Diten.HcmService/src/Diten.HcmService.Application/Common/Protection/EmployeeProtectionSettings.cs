namespace Diten.HcmService.Application.Common.Protection;

/// <summary>The names of the settings the field protection reads. The values are secrets of the environment and are nowhere in the code.</summary>
public static class EmployeeProtectionSettings
{
    public const string Section = "Hcm:EmployeeProtection";
    public const string EncryptionKeys = Section + ":EncryptionKeys";
    public const string DigestKeys = Section + ":DigestKeys";
    public const string CurrentEncryptionKeyVersion = Section + ":CurrentEncryptionKeyVersion";
    public const string CurrentDigestKeyVersion = Section + ":CurrentDigestKeyVersion";
    public const string RenewalEnabled = Section + ":RenewalEnabled";
}
