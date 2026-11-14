using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;

namespace Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;

/// <summary>
/// MOD-0179 channel of a 3PL partner (pack §3, §4.2). Mutable, compare-and-set on <see cref="EntityBase.Version"/>; never deleted (closed).
/// A channel holds NO secret value — only <see cref="SecretRefs"/>, the server-built names of configuration keys (pack §8.5, F-10, F-13).
/// The technical signal members (<c>Last*</c>) never raise the version.
/// </summary>
public sealed class ThirdPartyChannel : EntityBase
{
    public Guid PartnerId { get; set; }

    /// <summary>The partner's code at creation (display; a partner link never changes its code).</summary>
    public string PartnerCode { get; set; } = string.Empty;

    public ThirdPartyChannelType Type { get; set; }

    /// <summary>Trimmed, 2..80; unique within the partner.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>A subset of the partner's warehouses (1..20).</summary>
    public List<Guid> WarehouseIds { get; set; } = [];

    public ThirdPartyChannelStatus Status { get; set; }

    public string? StatusReason { get; set; }

    public DateTimeOffset? StatusChangedAt { get; set; }

    public Guid? StatusChangedBy { get; set; }

    /// <summary>Required while <see cref="Type"/> is Api.</summary>
    public ThirdPartyApiSettings? Api { get; set; }

    /// <summary>References only — never a value. Written by the DL-5 command; the reference is built by the server.</summary>
    public List<ThirdPartySecretRef> SecretRefs { get; set; } = [];

    // ── technical signal members (DL-5): they never raise Version ──
    public DateTimeOffset? LastSuccessAt { get; set; }

    public DateTimeOffset? LastErrorAt { get; set; }

    public string? LastErrorCode { get; set; }

    public DateTimeOffset? LastTestAt { get; set; }

    public string? LastTestResult { get; set; }

    public Guid CreatedBy { get; set; }

    public string CreatedByName { get; set; } = string.Empty;
}

/// <summary>Pack §4.2 <c>Api</c> — the secret-free settings of an API channel.</summary>
public sealed class ThirdPartyApiSettings
{
    /// <summary>Absolute <c>https://</c> URL; never a private or local address.</summary>
    public string OutboundBaseUrl { get; set; } = string.Empty;

    public ThirdPartyAuthType AuthType { get; set; }

    /// <summary>Server-generated, 26 characters, immutable, globally unique — the inbound endpoint's key (not a secret).</summary>
    public string InboundKeyId { get; set; } = string.Empty;

    public int TimeoutSeconds { get; set; }
}

/// <summary>
/// Pack §4.2 <c>SecretRefs[]</c> — WHICH secret and the configuration key name that holds it
/// (<c>ThirdPartyLogistics:{TenantId:D}:{ChannelId:D}:{Name}</c>). There is no member for the value.
/// </summary>
public sealed class ThirdPartySecretRef
{
    public string Name { get; set; } = string.Empty;

    public string Ref { get; set; } = string.Empty;

    public DateTimeOffset RefSetAt { get; set; }

    public Guid RefSetBy { get; set; }
}
