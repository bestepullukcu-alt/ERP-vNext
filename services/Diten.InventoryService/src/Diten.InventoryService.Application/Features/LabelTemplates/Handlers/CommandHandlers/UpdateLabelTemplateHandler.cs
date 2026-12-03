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
/// <c>updateLabelTemplate</c> (pack §4.6, §12, §21; AC-9, AC-47): name, size, fields, default and note — the whole editable form; the kind is
/// written once. The key answers first (a successful edit's replay with its now-stale If-Match is the first answer); then existence (404),
/// If-Match (409), the fields against the stored kind (400), the default on an inactive template (409 state) and the name (409). Becoming
/// the default takes the kind's default over in the same transaction (CT F-8).
/// </summary>
public sealed class UpdateLabelTemplateHandler : LabelTemplateCommandHandler, IRequestHandler<UpdateLabelTemplateCommand, Response<LabelTemplateDto>>
{
    public UpdateLabelTemplateHandler(IBarcodeRepository repository, BarcodeSupport support) : base(repository, support)
    {
    }

    public async Task<Response<LabelTemplateDto>> Handle(UpdateLabelTemplateCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpUpdateLabelTemplate;
        var input = request.Template;
        var name = LabelRules.Name(input.Name)!;
        var size = LabelRules.Size(input.Size)!;
        var fields = input.HumanReadableFields!.ToList();
        LabelRules.Note(input.Note, out var note);
        string? defaultField = input.IsDefault is null ? null : input.IsDefault.Value ? "true" : "false";
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("templateId", request.TemplateId.ToString("D")), ("name", name), ("size", size.Name),
            ("fields", string.Join(",", fields)), ("isDefault", defaultField), ("note", note));

        try
        {
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var stored = await Repository.FindLabelTemplateAsync(request.TemplateId, ct);
            if (stored is null) return NotFound();
            if (stored.Version != request.ExpectedVersion) return Support.Conflict<LabelTemplateDto>();
            if (LabelRules.FieldsProblem(stored.LabelType, fields) is { } problem) return Support.Invalid<LabelTemplateDto>(problem);

            var isDefault = input.IsDefault ?? stored.IsDefault;
            if (isDefault && stored.Status != LabelTemplateStatus.Active) return InvalidState(stored);
            if (await Repository.LabelTemplateNameTakenAsync(LabelRules.NormalizeName(name), stored.Id, ct)) return NameTaken();

            var now = Support.Now();
            var copy = Copy(stored);
            copy.Name = name;
            copy.NameNormalized = LabelRules.NormalizeName(name);
            copy.Size = size.Name;
            copy.HumanReadableFields = fields;
            copy.IsDefault = isDefault;
            copy.Note = note;
            copy.UpdatedAt = now;
            copy.UpdatedBy = Support.UserId;
            copy.Version = stored.Version + 1;

            var dto = LabelTemplateReads.Dto(copy);
            bool written;
            try
            {
                var record = Record(op, request.IdempotencyKey, fingerprint, dto, 200, now);
                written = await SaveKeyedAsync(copy, stored.Version, isDefault && !stored.IsDefault, record, ct);
            }
            catch (BarcodeDuplicateException ex) when (ex.Index == BarcodeUniqueIndex.LabelTemplateName)
            {
                return NameTaken();
            }
            catch (BarcodeDuplicateException ex) when (ex.Index == BarcodeUniqueIndex.LabelTemplateDefault)
            {
                return Support.Conflict<LabelTemplateDto>();
            }

            if (written) return Response<LabelTemplateDto>.Success(dto);
            return await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) ?? Support.Conflict<LabelTemplateDto>();
        }
        catch (BarcodeStoreUnavailableException)
        {
            return Support.Unavailable<LabelTemplateDto>();
        }
    }
}
