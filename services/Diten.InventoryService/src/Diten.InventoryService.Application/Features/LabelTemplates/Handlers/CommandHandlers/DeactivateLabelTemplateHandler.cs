using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.LabelTemplates.Commands;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Handlers.CommandHandlers;

/// <summary>
/// <c>deactivateLabelTemplate</c> (pack §4.6, §21; AC-47): Active → Inactive, and a default stops being the default (only an active template
/// is a default — pack §4.10). An Inactive template → 409 <c>BARCODE_INVALID_STATE</c>. Nothing is deleted.
/// </summary>
public sealed class DeactivateLabelTemplateHandler : LabelTemplateCommandHandler, IRequestHandler<DeactivateLabelTemplateCommand, Response<LabelTemplateDto>>
{
    public DeactivateLabelTemplateHandler(IBarcodeRepository repository, BarcodeSupport support) : base(repository, support)
    {
    }

    public Task<Response<LabelTemplateDto>> Handle(DeactivateLabelTemplateCommand request, CancellationToken ct)
        => TransitionAsync(BarcodeContract.OpDeactivateLabelTemplate, request.TemplateId, request.IdempotencyKey, request.ExpectedVersion,
            t => LabelRules.CanDeactivate(t.Status), t =>
            {
                t.Status = LabelTemplateStatus.Inactive;
                t.IsDefault = false;
            }, ct);
}
