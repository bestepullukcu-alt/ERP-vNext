using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Entities;

namespace Diten.InventoryService.Domain.Barcode.Entities;

/// <summary>
/// A MOD-0182 label template (pack §4.6, §8.9; DL-4) — what a label of one kind looks like: its size and the human-readable fields printed
/// next to the barcode. Mutable with a compare-and-set on <see cref="EntityBase.Version"/>; deactivated, never deleted. The name is unique in
/// the company; at most ONE active template per kind is the default (a partial unique index — pack §4.10).
/// </summary>
public sealed class LabelTemplate : EntityBase
{
    /// <summary>Trimmed, 2..80; unique in the company (all statuses).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Upper-invariant <see cref="Name"/>: the unique index's key (a name differing only in case is the same name).</summary>
    public string NameNormalized { get; set; } = string.Empty;

    public LabelType LabelType { get; set; }

    /// <summary>One of the fixed sizes (Q-17): <c>100x150</c>, <c>100x50</c>, <c>50x25</c> (width × height, mm).</summary>
    public string Size { get; set; } = string.Empty;

    /// <summary>1..8 distinct fields from the kind's allowed set (pack §8.9), in print order.</summary>
    public List<string> HumanReadableFields { get; set; } = [];

    public bool IsDefault { get; set; }

    public LabelTemplateStatus Status { get; set; }

    public string? Note { get; set; }

    public Guid CreatedBy { get; set; }

    public string CreatedByName { get; set; } = string.Empty;

    public Guid? UpdatedBy { get; set; }
}

/// <summary>One print source as it was resolved (pack §4.6 <c>Sources[]</c>): the node the user named and how it was expanded.</summary>
public sealed class LabelPrintSource
{
    public Guid LocationId { get; set; }

    public string LocationCode { get; set; } = string.Empty;

    public LabelSourceScope Scope { get; set; }

    /// <summary>How many shelves this source produced (before copies).</summary>
    public int BinCount { get; set; }
}

/// <summary>
/// A MOD-0182 label print job (pack §4.6, §8.9; DL-4) — INSERT-ONLY: the number (<c>{COMPANY}-LBL-{000001}</c>), the template as it was
/// (id + version), the resolved sources, the copies, the language, the reprint reason and the PDF's file id and SHA-256. Nothing of it changes
/// after the insert; a reprint is a new job pointing at the earlier one.
/// </summary>
public sealed class LabelPrintJob : EntityBase
{
    public string Number { get; set; } = string.Empty;

    public string CompanyCodePrefix { get; set; } = string.Empty;

    public LabelType LabelType { get; set; }

    public Guid TemplateId { get; set; }

    public int TemplateVersion { get; set; }

    public string TemplateName { get; set; } = string.Empty;

    public string Size { get; set; } = string.Empty;

    public List<LabelPrintSource> Sources { get; set; } = [];

    /// <summary>1..20 copies of every label.</summary>
    public int Copies { get; set; }

    /// <summary>Pages in the PDF = distinct shelves × copies (≤ 500 — pack §4.6, CT F-4).</summary>
    public int LabelCount { get; set; }

    /// <summary>One of the seven tenant languages — the language the print asked for.</summary>
    public string Language { get; set; } = string.Empty;

    /// <summary>
    /// The language the PDF's words were drawn in (WP-0182-DL4-FIX-01, RR-1 = B; written once with the job). Jobs stored before it have none —
    /// the read derives it by the DL-4 rule (<c>LabelPrintReads.PdfLanguageOf</c>).
    /// </summary>
    public string? PdfLanguage { get; set; }

    public bool IsReprint { get; set; }

    public Guid? ReprintOfJobId { get; set; }

    public string? ReprintOfNumber { get; set; }

    public LabelReprintReason? ReprintReasonCode { get; set; }

    public string? ReprintNote { get; set; }

    public Guid FileId { get; set; }

    /// <summary>SHA-256 (hex, lower case) of the stored PDF bytes — what was hashed is what is downloaded.</summary>
    public string FileSha256 { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public Guid CreatedBy { get; set; }

    public string CreatedByName { get; set; } = string.Empty;
}

/// <summary>The stored PDF of one print job (<c>wms_barcode_label_files</c>, insert-only — the MOD-0181 evidence-file pattern).</summary>
public sealed class LabelFile : EntityBase
{
    public Guid JobId { get; set; }

    public byte[] Content { get; set; } = [];
}
