namespace Diten.HcmService.Domain.Entities;

/// <summary>
/// The first use of one key version, as a digest the key cannot be found from. A later start with other key bytes under the
/// same version name is refused. It belongs to the service, not to a tenant, so it has no tenant.
/// </summary>
public sealed class EmployeeProtectionKeyCheck
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public EmployeeProtectionKeyKind KeyKind { get; set; }
    public string KeyVersion { get; set; } = string.Empty;
    public string CheckDigest { get; set; } = string.Empty;
    public DateTimeOffset FirstSeenAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
