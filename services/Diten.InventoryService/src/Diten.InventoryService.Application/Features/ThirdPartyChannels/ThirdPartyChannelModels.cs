using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels;

// 3PL-BUNDLE v1 draft §3.2, §3.4 — every DTO of the DL-1 channel surface (Golden Slim: one models file). A channel answer says of a secret
// ONLY its name, whether it is set and when its reference was set (pack §8.5, AC-9): no DTO here has a member for a secret value, a
// reference string or anything a reference resolves to.

/// <summary>Draft §3.2 <c>api</c> — the secret-free API settings.</summary>
public sealed record ThirdPartyChannelApiDto
{
    public required string OutboundBaseUrl { get; init; }
    public required string AuthType { get; init; }
    public required string InboundKeyId { get; init; }
    public required int TimeoutSeconds { get; init; }
}

/// <summary>Draft §3.2 <c>ThirdPartyChannelSecret</c> — name, "is it set", and the date its reference was set. Nothing else.</summary>
public sealed record ThirdPartyChannelSecretDto
{
    public required string Name { get; init; }
    public required bool IsSet { get; init; }
    public string? RefSetAt { get; init; }
}

/// <summary>Draft §3.2 <c>ThirdPartyChannel</c>.</summary>
public sealed record ThirdPartyChannelDto
{
    public required string ChannelId { get; init; }
    public required string PartnerId { get; init; }
    public required string PartnerCode { get; init; }
    public required string Type { get; init; }
    public required string Name { get; init; }
    public required IReadOnlyList<string> WarehouseIds { get; init; }
    public required string Status { get; init; }
    public string? StatusReason { get; init; }
    public string? StatusChangedAt { get; init; }
    public string? StatusChangedBy { get; init; }
    public ThirdPartyChannelApiDto? Api { get; init; }
    public required IReadOnlyList<ThirdPartyChannelSecretDto> Secrets { get; init; }
    public string? LastSuccessAt { get; init; }
    public string? LastErrorAt { get; init; }
    public string? LastErrorCode { get; init; }
    public string? LastTestAt { get; init; }
    public string? LastTestResult { get; init; }
    public required string CreatedBy { get; init; }
    public required string CreatedByName { get; init; }
    public required string CreatedAt { get; init; }
    public string? UpdatedAt { get; init; }
    public required int Version { get; init; }
    public string ContractVersion { get; init; } = ThirdPartyContract.ContractVersion;
}

/// <summary>Draft §3.4 page of channels.</summary>
public sealed record ThirdPartyChannelPageDto(IReadOnlyList<ThirdPartyChannelDto> Items, long Total, int Page, int PageSize)
{
    public string ContractVersion { get; init; } = ThirdPartyContract.ContractVersion;
}

/// <summary>The API settings as they arrived — no secret, no reference and no inbound key id can arrive (the reader refuses them).</summary>
public sealed record ThirdPartyApiInput(string? OutboundBaseUrl, string? AuthType, int? TimeoutSeconds);

/// <summary>The channel form as it arrived (draft §4.1 <c>createThirdPartyChannel</c> / <c>updateThirdPartyChannel</c>).</summary>
public sealed record ThirdPartyChannelFormInput(Guid? PartnerId, string? Type, string? Name, IReadOnlyList<Guid>? WarehouseIds, ThirdPartyApiInput? Api);

/// <summary>Stored channel → wire.</summary>
public static class ThirdPartyChannelReads
{
    /// <summary>
    /// The channel's answer. For each secret name its type allows: is a reference stored AND does it resolve — the resolved value is looked
    /// at only for "is it there" and goes nowhere (pack §8.5: the screen shows "set" / "not set", never a value).
    /// </summary>
    public static async Task<ThirdPartyChannelDto> DtoAsync(ThirdPartyChannel c, IThirdPartySecretResolver secrets, CancellationToken ct)
    {
        var rows = new List<ThirdPartyChannelSecretDto>();
        foreach (var name in ThirdPartyChannelRules.SecretNames(c.Type, c.Api?.AuthType))
        {
            var stored = c.SecretRefs.FirstOrDefault(r => string.Equals(r.Name, name, StringComparison.Ordinal));
            var resolved = stored is null ? null : await secrets.ResolveAsync(c, name, ct);
            rows.Add(new ThirdPartyChannelSecretDto { Name = name, IsSet = resolved is not null, RefSetAt = stored is null ? null : ThirdPartySupport.Wire(stored.RefSetAt) });
        }

        return new ThirdPartyChannelDto
        {
            ChannelId = c.Id.ToString("D"),
            PartnerId = c.PartnerId.ToString("D"),
            PartnerCode = c.PartnerCode,
            Type = c.Type.ToString(),
            Name = c.Name,
            WarehouseIds = c.WarehouseIds.Select(id => id.ToString("D")).ToList(),
            Status = c.Status.ToString(),
            StatusReason = c.StatusReason,
            StatusChangedAt = ThirdPartySupport.Wire(c.StatusChangedAt),
            StatusChangedBy = c.StatusChangedBy?.ToString("D"),
            Api = c.Api is null ? null : new ThirdPartyChannelApiDto
            {
                OutboundBaseUrl = c.Api.OutboundBaseUrl, AuthType = c.Api.AuthType.ToString(), InboundKeyId = c.Api.InboundKeyId, TimeoutSeconds = c.Api.TimeoutSeconds
            },
            Secrets = rows,
            LastSuccessAt = ThirdPartySupport.Wire(c.LastSuccessAt),
            LastErrorAt = ThirdPartySupport.Wire(c.LastErrorAt),
            LastErrorCode = c.LastErrorCode,
            LastTestAt = ThirdPartySupport.Wire(c.LastTestAt),
            LastTestResult = c.LastTestResult,
            CreatedBy = c.CreatedBy.ToString("D"),
            CreatedByName = c.CreatedByName,
            CreatedAt = ThirdPartySupport.Wire(c.CreatedAt),
            UpdatedAt = ThirdPartySupport.Wire(c.UpdatedAt),
            Version = c.Version
        };
    }
}
