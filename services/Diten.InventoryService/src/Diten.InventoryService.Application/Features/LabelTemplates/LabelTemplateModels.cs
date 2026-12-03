using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Domain.Barcode.Entities;

namespace Diten.InventoryService.Application.Features.LabelTemplates;

// SCAN-BUNDLE v1 draft §3.14 — the DTOs of the DL-4 label-template surface (Golden Slim: one models file). Empty optional members are not
// written (draft §1 rule 4).

/// <summary>Draft §3.14 <c>LabelTemplate</c>.</summary>
public sealed record LabelTemplateDto
{
    public required string TemplateId { get; init; }
    public required string Name { get; init; }
    public required string LabelType { get; init; }
    public required string Size { get; init; }
    public required IReadOnlyList<string> HumanReadableFields { get; init; }
    public required bool IsDefault { get; init; }
    public required string Status { get; init; }
    public string? Note { get; init; }
    public required string CreatedBy { get; init; }
    public required string CreatedByName { get; init; }
    public required string CreatedAt { get; init; }
    public string? UpdatedBy { get; init; }
    public string? UpdatedAt { get; init; }
    public required int Version { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>Draft §3.12 page of label templates.</summary>
public sealed record LabelTemplatePageDto(IReadOnlyList<LabelTemplateDto> Items, long Total, int Page, int PageSize)
{
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>The creation form as it arrived (draft §4.4 <c>createLabelTemplate</c>).</summary>
public sealed record LabelTemplateInput(string? Name, string? LabelType, string? Size, IReadOnlyList<string>? HumanReadableFields, bool? IsDefault, string? Note);

/// <summary>The editable members as they arrived (draft §4.4 <c>updateLabelTemplate</c>) — the kind is written once.</summary>
public sealed record LabelTemplateUpdateInput(string? Name, string? Size, IReadOnlyList<string>? HumanReadableFields, bool? IsDefault, string? Note);

/// <summary>Entity → wire.</summary>
public static class LabelTemplateReads
{
    public static LabelTemplateDto Dto(LabelTemplate t) => new()
    {
        TemplateId = t.Id.ToString("D"),
        Name = t.Name,
        LabelType = t.LabelType.ToString(),
        Size = t.Size,
        HumanReadableFields = t.HumanReadableFields.ToList(),
        IsDefault = t.IsDefault,
        Status = t.Status.ToString(),
        Note = t.Note,
        CreatedBy = t.CreatedBy.ToString("D"),
        CreatedByName = t.CreatedByName,
        CreatedAt = BarcodeSupport.Wire(t.CreatedAt),
        UpdatedBy = t.UpdatedBy?.ToString("D"),
        UpdatedAt = BarcodeSupport.Wire(t.UpdatedAt),
        Version = t.Version
    };
}
