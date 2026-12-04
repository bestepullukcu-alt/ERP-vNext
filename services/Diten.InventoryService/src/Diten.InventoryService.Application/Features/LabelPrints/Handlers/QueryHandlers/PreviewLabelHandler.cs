using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.LabelPrints.Queries;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.LabelPrints.Handlers.QueryHandlers;

/// <summary>
/// <c>previewLabel</c> (pack §8.9 E-1; AC-48; CT F-7): the same resolution as the print (template, kind, sources, the 500 limit — the same
/// refusals), then the FIRST label's Code 128 symbol as a PNG and its lines in the language the PDF draws (<c>pdfLanguage</c> —
/// <see cref="ILabelRenderer.DrawnLanguage"/>; <c>language</c> stays the requested one — WP-0182-DL4-FIX-01). It WRITES NOTHING: no job, no file, no
/// number (MOD-0178's counter is not called), no idempotency record and no central record.
/// </summary>
public sealed class PreviewLabelHandler : IRequestHandler<PreviewLabelQuery, Response<LabelPreviewDto>>
{
    private readonly BarcodeSupport _support;
    private readonly LabelComposer _composer;
    private readonly ILabelRenderer _renderer;

    public PreviewLabelHandler(BarcodeSupport support, LabelComposer composer, ILabelRenderer renderer)
    {
        _support = support;
        _composer = composer;
        _renderer = renderer;
    }

    public async Task<Response<LabelPreviewDto>> Handle(PreviewLabelQuery request, CancellationToken ct)
    {
        var input = request.Preview;
        var type = Enum.Parse<LabelType>(input.LabelType!);
        var copies = input.Copies ?? LabelRules.MinCopies;
        var language = input.Language ?? _support.Language;
        try
        {
            var (labels, refusal) = await _composer.ComposeAsync<LabelPreviewDto>(type, input.TemplateId!.Value, input.Sources!, copies, ct);
            if (refusal is not null) return refusal;

            var first = labels!.Shelves[0];
            // WP-0182-DL4-FIX-01 (RR-1 = B): the lines in the language the PDF will draw — the print takes the same decision
            var drawn = _renderer.DrawnLanguage(language);
            return Response<LabelPreviewDto>.Success(new LabelPreviewDto
            {
                LabelType = type.ToString(),
                TemplateId = labels.Template.Id.ToString("D"),
                TemplateVersion = labels.Template.Version,
                Size = labels.Template.Size,
                LabelCount = labels.LabelCount,
                BarcodeContent = first.Code,
                ImagePng = Convert.ToBase64String(_renderer.Code128Png(first.Code)),
                Fields = LabelComposer.Lines(labels.Template, first, drawn),
                Language = language,
                PdfLanguage = drawn
            });
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<LabelPreviewDto>();
        }
    }
}
