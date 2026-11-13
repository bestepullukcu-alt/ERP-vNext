using System.Globalization;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeScans.Queries;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Handlers.QueryHandlers;

/// <summary>
/// <c>listScanEvents</c> (pack §8.14 Scan Event Monitor; AC-4, AC-8, AC-17): the events of ONE warehouse of the caller's company, newest
/// first, within at most 31 days (without a range: the last 24 hours). The "overridden" view is joined from the override records — the
/// events themselves are never changed. No row carries a quantity or an expected value.
/// </summary>
public sealed class GetScanEventListHandler : IRequestHandler<GetScanEventListQuery, Response<ScanEventPageDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetScanEventListHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<ScanEventPageDto>> Handle(GetScanEventListQuery request, CancellationToken ct)
    {
        if (!BarcodeSupport.TryParseId(request.WarehouseId, out var warehouseId)) return Invalid("warehouseId is required and must be a canonical UUID.");
        if (BarcodePaging.Parse(request.Page, request.PageSize) is not var (page, pageSize)) return Invalid("page / pageSize are not valid.");

        var now = _support.Now();
        if (!Instant(request.To, now, out var to)) return Invalid("to must be an ISO-8601 UTC date-time.");
        if (!Instant(request.From, to.AddHours(-BarcodeContract.DefaultScanListHours), out var from)) return Invalid("from must be an ISO-8601 UTC date-time.");
        if (from > to || to - from > TimeSpan.FromDays(BarcodeContract.MaxScanListDays))
            return Invalid($"from must not be after to, and the range is at most {BarcodeContract.MaxScanListDays} days.");

        Guid? userId = null;
        if (request.UserId is not null)
        {
            if (!BarcodeSupport.TryParseId(request.UserId, out var parsed)) return Invalid("userId must be a canonical UUID.");
            userId = parsed;
        }

        Guid? deviceId = null;
        if (request.DeviceId is not null)
        {
            if (!BarcodeSupport.TryParseId(request.DeviceId, out var parsed)) return Invalid("deviceId must be a canonical UUID.");
            deviceId = parsed;
        }

        var outcomes = new List<ScanOutcome>();
        foreach (var raw in request.Outcome)
        {
            if (!Enum.TryParse<ScanOutcome>(raw, false, out var outcome) || raw != outcome.ToString()) return Invalid("outcome is not a scan outcome.");
            outcomes.Add(outcome);
        }

        var kinds = new List<ScanContextKind>();
        foreach (var raw in request.ContextKind)
        {
            if (!Enum.TryParse<ScanContextKind>(raw, false, out var kind) || raw != kind.ToString()) return Invalid("contextKind is not a scan context.");
            kinds.Add(kind);
        }

        if (!Flag(request.Overridden, out var overridden)) return Invalid("overridden must be true or false.");
        if (!Flag(request.Manual, out var manual)) return Invalid("manual must be true or false.");

        try
        {
            var found = await _repository.ListScansAsync(
                new ScanEventQuery(warehouseId, from, to, userId, deviceId, outcomes, kinds, overridden, manual, page, pageSize), ct);
            var overrides = await _repository.OverridesAsync(found.Items.Select(s => s.Id).ToList(), ct);
            var items = found.Items.Select(s => BarcodeScanReads.Event(s, overrides.GetValueOrDefault(s.Id))).ToList();
            return Response<ScanEventPageDto>.Success(new ScanEventPageDto(items, found.Total, page, pageSize));
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<ScanEventPageDto>();
        }
    }

    private Response<ScanEventPageDto> Invalid(string detail) => _support.Invalid<ScanEventPageDto>(detail);

    private static bool Instant(string? raw, DateTimeOffset fallback, out DateTimeOffset value)
    {
        value = fallback;
        return raw is null || (raw.EndsWith('Z') && DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out value));
    }

    private static bool Flag(string? raw, out bool? value)
    {
        value = raw switch { "true" => true, "false" => false, _ => null };
        return raw is null || value is not null;
    }
}
