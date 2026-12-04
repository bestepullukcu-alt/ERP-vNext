using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Domain.Barcode.Entities;

namespace Diten.InventoryService.Application.Features.LabelPrints;

// SCAN-BUNDLE v1 draft §3.15–§3.17 — the DTOs of the DL-4 print surface (Golden Slim: one models file). Empty optional members are not
// written (draft §1 rule 4). No DTO carries the PDF bytes — the file is its own GET.

/// <summary>Draft §3.15 <c>LabelPrintJob.sources[]</c> — a source as it was resolved.</summary>
public sealed record LabelPrintSourceDto(string LocationId, string LocationCode, string Scope, int BinCount);

/// <summary>Draft §3.15 <c>LabelPrintJob</c>.</summary>
public sealed record LabelPrintJobDto
{
    public required string JobId { get; init; }
    public required string Number { get; init; }
    public required string LabelType { get; init; }
    public required string TemplateId { get; init; }
    public required int TemplateVersion { get; init; }
    public required string TemplateName { get; init; }
    public required string Size { get; init; }
    public required IReadOnlyList<LabelPrintSourceDto> Sources { get; init; }
    public required int Copies { get; init; }
    public required int LabelCount { get; init; }
    public required string Language { get; init; }
    /// <summary>The language the PDF's words are drawn in (draft §3.15, WP-0182-DL4-FIX-01): <c>language</c>, or English for zh / ar.</summary>
    public required string PdfLanguage { get; init; }
    public required bool IsReprint { get; init; }
    public string? ReprintOfJobId { get; init; }
    public string? ReprintOfNumber { get; init; }
    public string? ReprintReasonCode { get; init; }
    public string? ReprintNote { get; init; }
    public required string FileSha256 { get; init; }
    public required long FileSize { get; init; }
    public required string CreatedBy { get; init; }
    public required string CreatedByName { get; init; }
    public required string CreatedAt { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>Draft §3.12 page of print jobs.</summary>
public sealed record LabelPrintJobPageDto(IReadOnlyList<LabelPrintJobDto> Items, long Total, int Page, int PageSize)
{
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>Draft §3.16 <c>LabelPreview.fields[]</c> — one printed line: the field, its caption in the label's language and its value.</summary>
public sealed record LabelPreviewFieldDto(string Field, string Label, string Value);

/// <summary>Draft §3.16 <c>LabelPreview</c> (CT F-7) — the FIRST label: its barcode as a PNG (base64) and its lines. Nothing is written.</summary>
public sealed record LabelPreviewDto
{
    public required string LabelType { get; init; }
    public required string TemplateId { get; init; }
    public required int TemplateVersion { get; init; }
    public required string Size { get; init; }
    public required int LabelCount { get; init; }
    public required string BarcodeContent { get; init; }
    public required string ImagePng { get; init; }
    public required IReadOnlyList<LabelPreviewFieldDto> Fields { get; init; }
    public required string Language { get; init; }
    /// <summary>The language the print's PDF draws the words in — the lines above are in it (draft §3.16, WP-0182-DL4-FIX-01).</summary>
    public required string PdfLanguage { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>The PDF of a job: the stored bytes, their SHA-256 and the download name.</summary>
public sealed record LabelPrintFileDto(byte[] Content, string Sha256, string FileName);

/// <summary>One source row as it arrived: a LOCATION node and <c>Single</c> (the shelf itself) or <c>Below</c> (every shelf under it).</summary>
public sealed record LabelSourceInput(Guid? LocationId, string? Scope);

/// <summary>The preview form as it arrived (draft §4.4 <c>previewLabel</c>).</summary>
public sealed record LabelPreviewInput(string? LabelType, Guid? TemplateId, IReadOnlyList<LabelSourceInput>? Sources, int? Copies, string? Language);

/// <summary>The print form as it arrived (draft §4.4 <c>createLabelPrintJob</c>).</summary>
public sealed record LabelPrintInput(string? LabelType, Guid? TemplateId, IReadOnlyList<LabelSourceInput>? Sources, int? Copies, string? Language,
    bool? IsReprint, Guid? ReprintOfJobId, string? ReprintReasonCode, string? ReprintNote);

/// <summary>Entity → wire.</summary>
public static class LabelPrintReads
{
    public static LabelPrintJobDto Dto(LabelPrintJob j) => new()
    {
        JobId = j.Id.ToString("D"),
        Number = j.Number,
        LabelType = j.LabelType.ToString(),
        TemplateId = j.TemplateId.ToString("D"),
        TemplateVersion = j.TemplateVersion,
        TemplateName = j.TemplateName,
        Size = j.Size,
        Sources = j.Sources.Select(s => new LabelPrintSourceDto(s.LocationId.ToString("D"), s.LocationCode, s.Scope.ToString(), s.BinCount)).ToList(),
        Copies = j.Copies,
        LabelCount = j.LabelCount,
        Language = j.Language,
        PdfLanguage = PdfLanguageOf(j),
        IsReprint = j.IsReprint,
        ReprintOfJobId = j.ReprintOfJobId?.ToString("D"),
        ReprintOfNumber = j.ReprintOfNumber,
        ReprintReasonCode = j.ReprintReasonCode?.ToString(),
        ReprintNote = j.ReprintNote,
        FileSha256 = j.FileSha256,
        FileSize = j.FileSize,
        CreatedBy = j.CreatedBy.ToString("D"),
        CreatedByName = j.CreatedByName,
        CreatedAt = BarcodeSupport.Wire(j.CreatedAt)
    };

    /// <summary>
    /// The job's drawn language: the stored one; a job stored before WP-0182-DL4-FIX-01 has none and is read by the rule its PDF was drawn
    /// with at DL-4 (<c>4b4704dd0</c>): zh / ar → English, every other language itself. The only place the old jobs are derived.
    /// </summary>
    public static string PdfLanguageOf(LabelPrintJob j) => j.PdfLanguage ?? (Dl4UndrawnLanguages.Contains(j.Language, StringComparer.Ordinal) ? BarcodeText.Default : j.Language);

    private static readonly string[] Dl4UndrawnLanguages = ["zh", "ar"];
}
