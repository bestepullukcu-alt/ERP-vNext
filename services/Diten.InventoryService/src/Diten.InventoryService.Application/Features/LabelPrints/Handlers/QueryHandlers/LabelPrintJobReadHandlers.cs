using System.Security.Cryptography;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.LabelPrints.Queries;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.LabelPrints.Handlers.QueryHandlers;

/// <summary><c>listLabelPrintJobs</c> (pack §8.9, §8.14): newest first; filters kind, reprint (the list's "reprint" badge) and number / template search.</summary>
public sealed class GetLabelPrintJobListHandler : IRequestHandler<GetLabelPrintJobListQuery, Response<LabelPrintJobPageDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetLabelPrintJobListHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<LabelPrintJobPageDto>> Handle(GetLabelPrintJobListQuery request, CancellationToken ct)
    {
        if (BarcodePaging.Parse(request.Page, request.PageSize) is not var (page, pageSize))
            return _support.Invalid<LabelPrintJobPageDto>("page / pageSize are not valid.");

        var types = new List<LabelType>();
        foreach (var raw in request.LabelType)
        {
            if (!Enum.TryParse<LabelType>(raw, false, out var type) || raw != type.ToString())
                return _support.Invalid<LabelPrintJobPageDto>("labelType is not a label type.");
            types.Add(type);
        }

        bool? reprint = request.Reprint switch
        {
            null => null,
            "true" => true,
            "false" => false,
            _ => default(bool?)
        };
        if (request.Reprint is not null && reprint is null) return _support.Invalid<LabelPrintJobPageDto>("reprint must be true or false.");

        try
        {
            var found = await _repository.ListLabelPrintJobsAsync(new LabelPrintJobQuery(types, reprint, BarcodeSupport.Trimmed(request.Search), page, pageSize), ct);
            return Response<LabelPrintJobPageDto>.Success(new LabelPrintJobPageDto(found.Items.Select(LabelPrintReads.Dto).ToList(), found.Total, page, pageSize));
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<LabelPrintJobPageDto>();
        }
    }
}

/// <summary><c>getLabelPrintJob</c>: one job of the caller's company; another company's or tenant's → 404.</summary>
public sealed class GetLabelPrintJobByIdHandler : IRequestHandler<GetLabelPrintJobByIdQuery, Response<LabelPrintJobDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetLabelPrintJobByIdHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<LabelPrintJobDto>> Handle(GetLabelPrintJobByIdQuery request, CancellationToken ct)
    {
        try
        {
            var job = await _repository.FindLabelPrintJobAsync(request.JobId, ct);
            return job is null
                ? _support.Fail<LabelPrintJobDto>(BarcodeErrorCodes.LabelPrintNotFound, 404)
                : Response<LabelPrintJobDto>.Success(LabelPrintReads.Dto(job));
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<LabelPrintJobDto>();
        }
    }
}

/// <summary>
/// <c>getLabelPrintJobFile</c>: the job's PDF exactly as stored, with its SHA-256 (the bytes hashed at print time are the bytes downloaded; a
/// stored file that no longer matches is not served — 503). A read: no central record (pack §21 "Yazma olmayan").
/// </summary>
public sealed class GetLabelPrintJobFileHandler : IRequestHandler<GetLabelPrintJobFileQuery, Response<LabelPrintFileDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetLabelPrintJobFileHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<LabelPrintFileDto>> Handle(GetLabelPrintJobFileQuery request, CancellationToken ct)
    {
        try
        {
            var job = await _repository.FindLabelPrintJobAsync(request.JobId, ct);
            if (job is null) return _support.Fail<LabelPrintFileDto>(BarcodeErrorCodes.LabelPrintNotFound, 404);
            var file = await _repository.FindLabelFileAsync(job.FileId, ct);
            if (file is null || file.JobId != job.Id) return _support.Unavailable<LabelPrintFileDto>();
            var sha = Convert.ToHexString(SHA256.HashData(file.Content)).ToLowerInvariant();
            if (!string.Equals(sha, job.FileSha256, StringComparison.Ordinal)) return _support.Unavailable<LabelPrintFileDto>();
            return Response<LabelPrintFileDto>.Success(new LabelPrintFileDto(file.Content, sha, job.Number + ".pdf"));
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<LabelPrintFileDto>();
        }
    }
}
