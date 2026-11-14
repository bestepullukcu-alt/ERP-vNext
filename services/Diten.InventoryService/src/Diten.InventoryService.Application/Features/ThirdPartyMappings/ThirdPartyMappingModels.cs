using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;

namespace Diten.InventoryService.Application.Features.ThirdPartyMappings;

// 3PL-BUNDLE v1 draft §3.3, §3.4 — every DTO of the DL-1 mapping surface (Golden Slim: one models file).

/// <summary>Draft §3.3 <c>ThirdPartyMapping</c>.</summary>
public sealed record ThirdPartyMappingDto
{
    public required string MappingId { get; init; }
    public required string PartnerId { get; init; }
    public required string Kind { get; init; }
    public required string OurRef { get; init; }
    public string? OurDisplay { get; init; }
    public required string PartnerValue { get; init; }
    public required string Status { get; init; }
    public required string CreatedBy { get; init; }
    public required string CreatedByName { get; init; }
    public required string CreatedAt { get; init; }
    public string? UpdatedAt { get; init; }
    public required int Version { get; init; }
    public string ContractVersion { get; init; } = ThirdPartyContract.ContractVersion;
}

/// <summary>Draft §3.4 page of mappings.</summary>
public sealed record ThirdPartyMappingPageDto(IReadOnlyList<ThirdPartyMappingDto> Items, long Total, int Page, int PageSize)
{
    public string ContractVersion { get; init; } = ThirdPartyContract.ContractVersion;
}

/// <summary>The mapping form as it arrived (draft §4.1 <c>createThirdPartyMapping</c>).</summary>
public sealed record ThirdPartyMappingFormInput(Guid? PartnerId, string? Kind, string? OurRef, string? PartnerValue);

/// <summary>Stored mapping → wire.</summary>
public static class ThirdPartyMappingReads
{
    public static ThirdPartyMappingDto Dto(ThirdPartyMapping m) => new()
    {
        MappingId = m.Id.ToString("D"),
        PartnerId = m.PartnerId.ToString("D"),
        Kind = m.Kind.ToString(),
        OurRef = m.OurRef,
        OurDisplay = m.OurDisplay,
        PartnerValue = m.PartnerValue,
        Status = m.Status.ToString(),
        CreatedBy = m.CreatedBy.ToString("D"),
        CreatedByName = m.CreatedByName,
        CreatedAt = ThirdPartySupport.Wire(m.CreatedAt),
        UpdatedAt = ThirdPartySupport.Wire(m.UpdatedAt),
        Version = m.Version
    };
}
