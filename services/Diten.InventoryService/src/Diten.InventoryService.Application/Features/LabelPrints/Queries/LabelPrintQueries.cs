using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.LabelPrints.Queries;

/// <summary>SCAN-BUNDLE §4.4 <c>listLabelPrintJobs</c> — the company's print jobs, newest first.</summary>
public sealed record GetLabelPrintJobListQuery(IReadOnlyList<string> LabelType, string? Reprint, string? Search, string? Page, string? PageSize)
    : IRequest<Response<LabelPrintJobPageDto>>;

/// <summary>SCAN-BUNDLE §4.4 <c>getLabelPrintJob</c> — one job of the caller's company (another company's → 404).</summary>
public sealed record GetLabelPrintJobByIdQuery(Guid JobId) : IRequest<Response<LabelPrintJobDto>>;

/// <summary>SCAN-BUNDLE §4.4 <c>getLabelPrintJobFile</c> — the job's stored PDF (a read: no central record).</summary>
public sealed record GetLabelPrintJobFileQuery(Guid JobId) : IRequest<Response<LabelPrintFileDto>>;

/// <summary>
/// SCAN-BUNDLE §4.4 <c>previewLabel</c> (pack §8.9 E-1; AC-48; CT F-7) — the first label's barcode PNG and its lines. A READ: no job, no
/// number, no file, no central record (it is not an <c>ICentralAuditDeclaration</c>).
/// </summary>
public sealed record PreviewLabelQuery(LabelPreviewInput Preview) : IRequest<Response<LabelPreviewDto>>;
