using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Queries;

/// <summary>SCAN-BUNDLE §4.4 <c>getLabelTemplate</c> — one template of the caller's company (another company's → 404).</summary>
public sealed record GetLabelTemplateByIdQuery(Guid TemplateId) : IRequest<Response<LabelTemplateDto>>;
