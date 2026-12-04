using Diten.InventoryService.Api.Expiry;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Application.Features.Barcode.Services;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using ZXing;
using ZXing.OneD;

namespace Diten.InventoryService.Api.Barcode;

/// <summary>
/// The label renderer (pack §7, §8.9; owner decisions Q-5 = A, Q-6 = ZXing.Net, Q-17; CT F-1, F-2) — the Api-layer implementation of
/// <see cref="ILabelRenderer"/>, next to the service's other renderers.
/// <list type="bullet">
/// <item>The barcode: ZXing.Net's Code 128 writer encodes the content (the bin code, exactly as given) into modules; <see cref="BarcodePng"/>
/// writes them as a greyscale PNG, 2 px per module with a 10-module quiet zone. The preview's image and the PDF's image are the same picture.</item>
/// <item>The PDF (PDFsharp 6.1.1): one page of the label's size per printed label, copies one after the other; the barcode image on top,
/// drawn without interpolation (crisp bars), the template's lines below, the first one bold. Fonts only from the package's embedded bytes
/// through MOD-0176's <see cref="ExpiryEvidencePdfFontResolver"/> (called, not changed — the MOD-0181 precedent): Latin incl. Turkish and
/// Cyrillic; a zh / ar job's words are drawn in English (<see cref="CanDraw"/>, <see cref="DrawnLanguage"/> — the preview shows the same
/// language and both answers carry it as <c>pdfLanguage</c>; WP-0182-DL4-FIX-01).</item>
/// <item>It only draws: no printer, no socket, no HTTP call (AC-51). The PDF goes back to the caller, the browser prints it.</item>
/// </list>
/// </summary>
public sealed class LabelRenderer : ILabelRenderer
{
    private const int ModuleWidthPx = 2;
    private const int BarHeightPx = 120;
    private const int QuietZoneModules = 10;
    private const double MarginShare = 0.06;
    private const double MaxBarHeightMm = 30;
    private const double MaxFontPt = 28;
    private const double MinFontPt = 4;

    private static readonly string[] DrawableLanguages = ["en", "tr", "fr", "es", "ru"];

    public bool CanDraw(string language) => DrawableLanguages.Contains(language, StringComparer.Ordinal);

    // WP-0182-DL4-FIX-01 (RR-1 = B): the preview and the print ask this one place which language the words are drawn in
    public string DrawnLanguage(string requested) => CanDraw(requested) ? requested : BarcodeText.Default;

    public byte[] Code128Png(string content)
    {
        var hints = new Dictionary<EncodeHintType, object> { [EncodeHintType.MARGIN] = QuietZoneModules };
        var matrix = new Code128Writer().encode(content, BarcodeFormat.CODE_128, 0, 1, hints);
        return BarcodePng.FromRow(matrix, ModuleWidthPx, BarHeightPx);
    }

    public byte[] Pdf(LabelDocument document)
    {
        ExpiryEvidencePdfFontResolver.EnsureInstalled();
        var size = document.Size;
        var streams = new List<MemoryStream>();
        try
        {
            using var pdf = new PdfDocument();
            pdf.Info.Title = document.Title;
            pdf.Info.Author = "Diten Inventory Service (MOD-0182)";

            foreach (var face in document.Faces)
            {
                // one image per label, shared by its copies
                // PDFsharp reads the buffer directly (GetBuffer), so the stream must expose it
                var png = Code128Png(face.BarcodeContent);
                var stream = new MemoryStream(png, 0, png.Length, writable: false, publiclyVisible: true);
                streams.Add(stream);
                var image = XImage.FromStream(stream);
                image.Interpolate = false;
                for (var copy = 0; copy < document.Copies; copy++) DrawPage(pdf, size.WidthMm, size.HeightMm, image, face.Lines);
            }

            using var output = new MemoryStream();
            pdf.Save(output, false);
            return output.ToArray();
        }
        finally
        {
            foreach (var stream in streams) stream.Dispose();
        }
    }

    private static void DrawPage(PdfDocument pdf, double widthMm, double heightMm, XImage barcode, IReadOnlyList<LabelLine> lines)
    {
        var page = pdf.AddPage();
        page.Width = XUnit.FromMillimeter(widthMm);
        page.Height = XUnit.FromMillimeter(heightMm);
        using var g = XGraphics.FromPdfPage(page);

        var margin = Math.Min(widthMm, heightMm) * MarginShare;
        var innerWidth = widthMm - 2 * margin;
        var barHeight = Math.Min(heightMm * 0.45, MaxBarHeightMm);
        g.DrawImage(barcode, Mm(margin), Mm(margin), Mm(innerWidth), Mm(barHeight));

        if (lines.Count == 0) return;
        var top = margin * 2 + barHeight;
        var available = heightMm - top - margin;
        var lineHeight = available / lines.Count;
        var fontPt = Math.Clamp(Mm(lineHeight) / 1.3, MinFontPt, MaxFontPt);
        for (var i = 0; i < lines.Count; i++)
        {
            var font = Fit(g, lines[i].Value, fontPt, i == 0, Mm(innerWidth));
            g.DrawString(lines[i].Value, font, XBrushes.Black, new XRect(Mm(margin), Mm(top + i * lineHeight), Mm(innerWidth), Mm(lineHeight)),
                XStringFormats.TopLeft);
        }
    }

    /// <summary>The largest font up to <paramref name="pt"/> in which the text fits the width (never below the minimum).</summary>
    private static XFont Fit(XGraphics g, string text, double pt, bool bold, double width)
    {
        var style = bold ? XFontStyleEx.Bold : XFontStyleEx.Regular;
        var font = new XFont(ExpiryEvidencePdfFontResolver.FamilyName, pt, style);
        while (pt > MinFontPt && g.MeasureString(text, font).Width > width)
        {
            pt = Math.Max(MinFontPt, pt * 0.9);
            font = new XFont(ExpiryEvidencePdfFontResolver.FamilyName, pt, style);
        }

        return font;
    }

    private static double Mm(double millimetres) => XUnit.FromMillimeter(millimetres).Point;
}
