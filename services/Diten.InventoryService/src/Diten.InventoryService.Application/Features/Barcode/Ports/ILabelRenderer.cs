using Diten.InventoryService.Domain.Barcode.Rules;

namespace Diten.InventoryService.Application.Features.Barcode.Ports;

/// <summary>One printed line of a label: the field and the value printed (already in the label's language).</summary>
public sealed record LabelLine(string Field, string Value);

/// <summary>One distinct label: the barcode's content and the human-readable lines in the template's order.</summary>
public sealed record LabelFace(string BarcodeContent, IReadOnlyList<LabelLine> Lines);

/// <summary>What a print job draws: the page size, the labels (each printed <see cref="Copies"/> times, one after the other) and a title.</summary>
public sealed record LabelDocument(LabelSize Size, string Title, IReadOnlyList<LabelFace> Faces, int Copies);

/// <summary>
/// The label renderer (pack §7 "PDF üretimi" / "Barkod çizim kütüphanesi", §8.9; CT F-1): a port in Application, its implementation in the Api
/// layer next to the other renderers of the service (ZXing.Net and PDFsharp-MigraDoc are the Api project's packages — no package is added to
/// Application). It draws; it never reaches a printer, a socket or another server (Q-5 = A, AC-51).
/// </summary>
public interface ILabelRenderer
{
    /// <summary>A Code 128 symbol of <paramref name="content"/> as a PNG (the preview's image and the PDF's barcode are the same picture).</summary>
    byte[] Code128Png(string content);

    /// <summary>The PDF: one page of the label's size per printed label.</summary>
    byte[] Pdf(LabelDocument document);

    /// <summary>
    /// Whether the PDF's font has the glyphs of <paramref name="language"/>'s words. When it has not, the words on the PDF are drawn in English
    /// (the job still records the requested language; the barcode and the codes do not depend on it).
    /// </summary>
    bool CanDraw(string language);

    /// <summary>
    /// The language the PDF's words are drawn in when <paramref name="requested"/> is asked for: the requested language when the font can draw
    /// it, English otherwise (WP-0182-DL4-FIX-01, KK-12, RR-1 = B). The ONE decision: the preview's lines and the print's PDF both take it, and
    /// both answers carry it as <c>pdfLanguage</c>.
    /// </summary>
    string DrawnLanguage(string requested);
}
