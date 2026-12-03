using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Repositories;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Handlers.CommandHandlers;

/// <summary>
/// The shared skeleton of the template commands (draft §1 rules 6–7; pack §4.6, §4.11; AC-9, AC-47): the caller's idempotency record answers
/// first — the FIRST answer's status and template — before existence, If-Match, state and uniqueness. A write is the template's
/// compare-and-set, the default handover (the kind's other default loses it in the SAME transaction — CT F-8) and the idempotency record.
/// </summary>
public abstract class LabelTemplateCommandHandler
{
    protected LabelTemplateCommandHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        Repository = repository;
        Support = support;
    }

    protected IBarcodeRepository Repository { get; }

    protected BarcodeSupport Support { get; }

    /// <summary>null = not a replay; otherwise the first answer, or 400 for a reused key.</summary>
    protected async Task<Response<LabelTemplateDto>?> ReplayAsync(string op, string key, string fingerprint, CancellationToken ct)
    {
        var (earlier, reused) = await Support.EarlierAsync<LabelTemplateDto>(Repository, op, key, fingerprint, ct);
        if (reused is not null) return reused;
        if (earlier is null) return null;
        return Response<LabelTemplateDto>.Success(BarcodeSupport.FromStored<LabelTemplateDto>(earlier.ResponseBody), earlier.ResponseStatus);
    }

    protected BarcodeCommandRequest Record(string op, string key, string fingerprint, LabelTemplateDto dto, int status, DateTimeOffset at)
        => Support.Request(op, key, fingerprint, Guid.Parse(dto.TemplateId), status, dto, at);

    /// <summary>
    /// The keyed write of an existing template: (the default handover when <paramref name="copy"/> becomes the default) + the compare-and-set
    /// on <paramref name="expectedVersion"/> + the idempotency record, in ONE transaction. True = written; false = lost (the version moved or a
    /// concurrent twin stored the key first).
    /// </summary>
    protected async Task<bool> SaveKeyedAsync(LabelTemplate copy, int expectedVersion, bool takesDefault, BarcodeCommandRequest record, CancellationToken ct)
    {
        try
        {
            var outcome = await Repository.InTransactionAsync(async (session, tx) =>
            {
                if (takesDefault) await session.ClearLabelDefaultAsync(copy.LabelType, copy.Id, copy.UpdatedAt ?? copy.CreatedAt, Support.UserId, tx);
                if (!await session.UpdateLabelTemplateAsync(copy, expectedVersion, tx)) return new BarcodeWriteOutcome(0, copy.Id);
                await session.InsertRequestAsync(record, tx);
                return new BarcodeWriteOutcome(1, copy.Id);
            }, ct);
            return outcome.Affected == 1;
        }
        catch (BarcodeDuplicateException ex) when (ex.Index == BarcodeUniqueIndex.CommandRequest)
        {
            return false;
        }
    }

    /// <summary>A working copy of the stored template (the stored instance stays as read for the compare-and-set).</summary>
    protected static LabelTemplate Copy(LabelTemplate t) => new()
    {
        Id = t.Id, TenantId = t.TenantId, LegalEntityId = t.LegalEntityId, CreatedAt = t.CreatedAt, UpdatedAt = t.UpdatedAt, Version = t.Version,
        IsDeleted = t.IsDeleted, DeletedAt = t.DeletedAt, Name = t.Name, NameNormalized = t.NameNormalized, LabelType = t.LabelType, Size = t.Size,
        HumanReadableFields = t.HumanReadableFields.ToList(), IsDefault = t.IsDefault, Status = t.Status, Note = t.Note, CreatedBy = t.CreatedBy,
        CreatedByName = t.CreatedByName, UpdatedBy = t.UpdatedBy
    };

    protected Response<LabelTemplateDto> NotFound() => Support.Fail<LabelTemplateDto>(BarcodeErrorCodes.LabelTemplateNotFound, 404);

    protected Response<LabelTemplateDto> NameTaken() => Support.Fail<LabelTemplateDto>(BarcodeErrorCodes.LabelTemplateNameTaken, 409);

    /// <summary>409 <c>BARCODE_INVALID_STATE</c> with the template's own message (not the device's).</summary>
    protected Response<LabelTemplateDto> InvalidState(LabelTemplate template)
        => Response<LabelTemplateDto>.Fail(BarcodeErrorCodes.InvalidState, Support.Text(BarcodeText.ErrorKey(BarcodeErrorCodes.InvalidState) + ".LabelTemplate"), 409,
            new Dictionary<string, object?> { ["status"] = template.Status.ToString() });

    /// <summary>A state change (activate / deactivate): key → 404 → If-Match → state → the keyed write.</summary>
    protected async Task<Response<LabelTemplateDto>> TransitionAsync(string op, Guid templateId, string key, int expectedVersion,
        Func<LabelTemplate, bool> allowed, Action<LabelTemplate> change, CancellationToken ct)
    {
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("templateId", templateId.ToString("D")));
        try
        {
            if (await ReplayAsync(op, key, fingerprint, ct) is { } replay) return replay;

            var stored = await Repository.FindLabelTemplateAsync(templateId, ct);
            if (stored is null) return NotFound();
            if (stored.Version != expectedVersion) return Support.Conflict<LabelTemplateDto>();
            if (!allowed(stored)) return InvalidState(stored);

            var now = Support.Now();
            var copy = Copy(stored);
            change(copy);
            copy.UpdatedAt = now;
            copy.UpdatedBy = Support.UserId;
            copy.Version = stored.Version + 1;

            var dto = LabelTemplateReads.Dto(copy);
            if (await SaveKeyedAsync(copy, stored.Version, false, Record(op, key, fingerprint, dto, 200, now), ct))
                return Response<LabelTemplateDto>.Success(dto);
            return await ReplayAsync(op, key, fingerprint, ct) ?? Support.Conflict<LabelTemplateDto>();
        }
        catch (BarcodeStoreUnavailableException)
        {
            return Support.Unavailable<LabelTemplateDto>();
        }
    }
}
