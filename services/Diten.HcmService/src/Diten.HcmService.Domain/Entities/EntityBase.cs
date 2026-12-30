namespace Diten.HcmService.Domain.Entities;

/// <summary>What every tenant-owned HCM record carries: identity, tenant, change trace, soft delete and the concurrency version.</summary>
public abstract class EntityBase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Guid? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    /// <summary>Technical optimistic-concurrency version; never a business version.</summary>
    public int Version { get; set; } = 1;

    /// <summary>The version as the caller sees it in <c>If-Match</c>; derived, not stored.</summary>
    public string ETag => CreateETag(Version);

    public static string CreateETag(int version) => $"\"{version}\"";
}
