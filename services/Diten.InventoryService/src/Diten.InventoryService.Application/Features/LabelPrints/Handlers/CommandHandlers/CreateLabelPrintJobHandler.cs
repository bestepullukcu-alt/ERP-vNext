using System.Security.Cryptography;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.LabelPrints.Commands;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.LabelPrints.Handlers.CommandHandlers;

/// <summary>
/// <c>createLabelPrintJob</c> (pack §4.6, §8.9, §8.13, §21; AC-9, AC-49, AC-50). Order: the caller's key FIRST (a replay answers the first
/// status and job — no second job, PDF, number or central record); a reprint without a reason → 422; the template, the kind and the sources
/// (422 <c>LABEL_SOURCE_INVALID</c>); the earlier job of a reprint (same company, same kind; a reprint of a reprint is allowed — CT F-6); the
/// company prefix; the PDF (drawn here, never sent to a printer — Q-5 = A); THEN the number from MOD-0178's counter (type LBL, X-4) and ONE
/// transaction: the job + its PDF file + the idempotency record + the central record. The job and the file are never changed afterwards.
/// </summary>
public sealed class CreateLabelPrintJobHandler : IRequestHandler<CreateLabelPrintJobCommand, Response<LabelPrintJobDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;
    private readonly BarcodeChecks _checks;
    private readonly LabelComposer _composer;
    private readonly ILabelRenderer _renderer;

    public CreateLabelPrintJobHandler(IBarcodeRepository repository, BarcodeSupport support, BarcodeChecks checks, LabelComposer composer, ILabelRenderer renderer)
    {
        _repository = repository;
        _support = support;
        _checks = checks;
        _composer = composer;
        _renderer = renderer;
    }

    private async Task<Response<LabelPrintJobDto>?> ReplayAsync(string op, string key, string fingerprint, CancellationToken ct)
    {
        var (earlier, reused) = await _support.EarlierAsync<LabelPrintJobDto>(_repository, op, key, fingerprint, ct);
        if (reused is not null) return reused;
        return earlier is null ? null : Response<LabelPrintJobDto>.Success(BarcodeSupport.FromStored<LabelPrintJobDto>(earlier.ResponseBody), earlier.ResponseStatus);
    }

    public async Task<Response<LabelPrintJobDto>> Handle(CreateLabelPrintJobCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpCreateLabelPrintJob;
        var input = request.Print;
        var type = Enum.Parse<LabelType>(input.LabelType!);
        var templateId = input.TemplateId!.Value;
        var copies = input.Copies ?? LabelRules.MinCopies;
        var isReprint = input.IsReprint == true;
        LabelReprintReason? reason = input.ReprintReasonCode is null ? null : Enum.Parse<LabelReprintReason>(input.ReprintReasonCode);
        string? reprintNote = null;
        if (reason is { } r) LabelRules.ReprintNote(r, input.ReprintNote, out reprintNote);
        var sources = input.Sources!.Select(s => $"{s.LocationId!.Value:D}:{s.Scope ?? nameof(LabelSourceScope.Single)}");
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("labelType", type.ToString()), ("templateId", templateId.ToString("D")),
            ("sources", string.Join(";", sources)), ("copies", BarcodeSupport.Int(copies)), ("language", input.Language),
            ("isReprint", isReprint ? "true" : "false"), ("reprintOfJobId", input.ReprintOfJobId?.ToString("D")), ("reprintReasonCode", reason?.ToString()),
            ("reprintNote", reprintNote));

        try
        {
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            // AC-50: a reprint says why
            if (isReprint && reason is null) return _support.Fail<LabelPrintJobDto>(BarcodeErrorCodes.LabelReprintReasonRequired, 422);

            var (labels, refusal) = await _composer.ComposeAsync<LabelPrintJobDto>(type, templateId, input.Sources!, copies, ct);
            if (refusal is not null) return refusal;

            LabelPrintJob? earlierJob = null;
            if (isReprint)
            {
                earlierJob = await _repository.FindLabelPrintJobAsync(input.ReprintOfJobId!.Value, ct);
                if (earlierJob is null) return _composer.Refuse<LabelPrintJobDto>(LabelComposer.ReasonReprintOfNotFound, input.ReprintOfJobId);
                if (earlierJob.LabelType != type) return _composer.Refuse<LabelPrintJobDto>(LabelComposer.ReasonReprintOfOtherType, earlierJob.Id);
            }

            var (companyCode, companyRefusal) = await _checks.CompanyCodeAsync<LabelPrintJobDto>(ct);
            if (companyRefusal is not null) return companyRefusal;

            var language = input.Language ?? _support.Language;
            var template = labels!.Template;
            var drawn = _renderer.DrawnLanguage(language); // the preview's decision too (WP-0182-DL4-FIX-01)
            var pdf = _renderer.Pdf(new LabelDocument(LabelRules.Size(template.Size)!, template.Name, LabelComposer.Faces(template, labels.Shelves, drawn), copies));

            var (number, numberRefusal) = await _checks.LabelNumberAsync<LabelPrintJobDto>(companyCode!, ct);
            if (numberRefusal is not null) return numberRefusal;

            var now = _support.Now();
            var file = new LabelFile { Id = Guid.NewGuid(), CreatedAt = now, Version = 1, Content = pdf };
            var job = new LabelPrintJob
            {
                Id = Guid.NewGuid(),
                CreatedAt = now,
                Version = 1,
                Number = number!,
                CompanyCodePrefix = companyCode!,
                LabelType = type,
                TemplateId = template.Id,
                TemplateVersion = template.Version,
                TemplateName = template.Name,
                Size = template.Size,
                Sources = labels.Sources.ToList(),
                Copies = copies,
                LabelCount = labels.LabelCount,
                Language = language,
                PdfLanguage = drawn,
                IsReprint = isReprint,
                ReprintOfJobId = earlierJob?.Id,
                ReprintOfNumber = earlierJob?.Number,
                ReprintReasonCode = reason,
                ReprintNote = reprintNote,
                FileId = file.Id,
                FileSha256 = Convert.ToHexString(SHA256.HashData(pdf)).ToLowerInvariant(),
                FileSize = pdf.LongLength,
                CreatedBy = _support.UserId,
                CreatedByName = _support.UserName
            };
            file.JobId = job.Id;

            var dto = LabelPrintReads.Dto(job);
            var record = _support.Request(op, request.IdempotencyKey, fingerprint, job.Id, 201, dto, now);
            try
            {
                await _repository.InTransactionAsync(async (session, tx) =>
                {
                    await session.InsertLabelFileAsync(file, tx);
                    await session.InsertLabelPrintJobAsync(job, tx);
                    await session.InsertRequestAsync(record, tx);
                    return new BarcodeWriteOutcome(1, job.Id);
                }, ct);
            }
            catch (BarcodeDuplicateException)
            {
                // a concurrent twin of this request stored the key first → its answer; otherwise the number was taken (503, nothing written)
                return await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct)
                       ?? _support.Fail<LabelPrintJobDto>(BarcodeErrorCodes.RecordCodeUnavailable, 503);
            }

            return Response<LabelPrintJobDto>.Success(dto, 201);
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<LabelPrintJobDto>();
        }
    }
}
