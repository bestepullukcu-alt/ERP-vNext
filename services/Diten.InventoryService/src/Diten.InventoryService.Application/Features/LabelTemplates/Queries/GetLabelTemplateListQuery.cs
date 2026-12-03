using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Queries;

/// <summary>SCAN-BUNDLE §4.4 <c>listLabelTemplates</c> — the company's templates by kind and name.</summary>
public sealed record GetLabelTemplateListQuery(IReadOnlyList<string> LabelType, IReadOnlyList<string> Status, string? Search, string? Page, string? PageSize)
    : IRequest<Response<LabelTemplatePageDto>>;
