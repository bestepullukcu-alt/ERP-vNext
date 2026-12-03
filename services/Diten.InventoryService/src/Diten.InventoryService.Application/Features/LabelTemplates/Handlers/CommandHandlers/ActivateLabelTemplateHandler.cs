using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.LabelTemplates.Commands;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Handlers.CommandHandlers;

/// <summary><c>activateLabelTemplate</c> (pack §4.6, §21; AC-47): Inactive → Active; an Active template → 409 <c>BARCODE_INVALID_STATE</c>.</summary>
public sealed class ActivateLabelTemplateHandler : LabelTemplateCommandHandler, IRequestHandler<ActivateLabelTemplateCommand, Response<LabelTemplateDto>>
{
    public ActivateLabelTemplateHandler(IBarcodeRepository repository, BarcodeSupport support) : base(repository, support)
    {
    }

    public Task<Response<LabelTemplateDto>> Handle(ActivateLabelTemplateCommand request, CancellationToken ct)
        => TransitionAsync(BarcodeContract.OpActivateLabelTemplate, request.TemplateId, request.IdempotencyKey, request.ExpectedVersion,
            t => LabelRules.CanActivate(t.Status), t => t.Status = LabelTemplateStatus.Active, ct);
}
