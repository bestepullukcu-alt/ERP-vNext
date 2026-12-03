using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.LabelTemplates.Commands;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Handlers.CommandHandlers;

/// <summary>
/// <c>createLabelTemplate</c> (pack §4.6, §8.9, §12, §21; AC-9, AC-47). Order: the caller's key FIRST (a replay answers the first status and
/// template); the name's uniqueness in the company; then ONE transaction: (the kind's earlier default loses it, when this one is the default)
/// + the template + the idempotency record + the central record. A new template is Active.
/// </summary>
public sealed class CreateLabelTemplateHandler : LabelTemplateCommandHandler, IRequestHandler<CreateLabelTemplateCommand, Response<LabelTemplateDto>>
{
    public CreateLabelTemplateHandler(IBarcodeRepository repository, BarcodeSupport support) : base(repository, support)
    {
    }

    public async Task<Response<LabelTemplateDto>> Handle(CreateLabelTemplateCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpCreateLabelTemplate;
        var input = request.Template;
        var name = LabelRules.Name(input.Name)!;
        var type = Enum.Parse<LabelType>(input.LabelType!);
        var size = LabelRules.Size(input.Size)!;
        var fields = input.HumanReadableFields!.ToList();
        var isDefault = input.IsDefault ?? false;
        LabelRules.Note(input.Note, out var note);
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("name", name), ("labelType", type.ToString()), ("size", size.Name),
            ("fields", string.Join(",", fields)), ("isDefault", isDefault ? "true" : "false"), ("note", note));

        try
        {
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;
            if (await Repository.LabelTemplateNameTakenAsync(LabelRules.NormalizeName(name), null, ct)) return NameTaken();

            var now = Support.Now();
            var template = new LabelTemplate
            {
                Id = Guid.NewGuid(),
                CreatedAt = now,
                Version = 1,
                Name = name,
                NameNormalized = LabelRules.NormalizeName(name),
                LabelType = type,
                Size = size.Name,
                HumanReadableFields = fields,
                IsDefault = isDefault,
                Status = LabelTemplateStatus.Active,
                Note = note,
                CreatedBy = Support.UserId,
                CreatedByName = Support.UserName
            };
            var dto = LabelTemplateReads.Dto(template);
            var record = Record(op, request.IdempotencyKey, fingerprint, dto, 201, now);

            try
            {
                await Repository.InTransactionAsync(async (session, tx) =>
                {
                    // the default handover (CT F-8): the kind's earlier default loses it in this same transaction
                    if (template.IsDefault) await session.ClearLabelDefaultAsync(template.LabelType, template.Id, now, Support.UserId, tx);
                    await session.InsertLabelTemplateAsync(template, tx);
                    await session.InsertRequestAsync(record, tx);
                    return new BarcodeWriteOutcome(1, template.Id);
                }, ct);
            }
            catch (BarcodeDuplicateException ex)
            {
                if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } twin) return twin;
                return ex.Index == BarcodeUniqueIndex.LabelTemplateName ? NameTaken() : Support.Conflict<LabelTemplateDto>();
            }

            return Response<LabelTemplateDto>.Success(dto, 201);
        }
        catch (BarcodeStoreUnavailableException)
        {
            return Support.Unavailable<LabelTemplateDto>();
        }
    }
}
