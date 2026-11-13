using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeScans.Queries;
using Diten.InventoryService.Domain.Barcode.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Handlers.QueryHandlers;

/// <summary>
/// <c>getScanEventDashboard</c> (pack §8.14 — the monitor's cards): scans, reject rate, most frequent reject reason and manual-entry rate of
/// one warehouse over the last 24 hours — counted at read time, nothing of it stored.
/// </summary>
public sealed class GetScanEventDashboardHandler : IRequestHandler<GetScanEventDashboardQuery, Response<ScanEventDashboardDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetScanEventDashboardHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<ScanEventDashboardDto>> Handle(GetScanEventDashboardQuery request, CancellationToken ct)
    {
        if (!BarcodeSupport.TryParseId(request.WarehouseId, out var warehouseId))
            return _support.Invalid<ScanEventDashboardDto>("warehouseId is required and must be a canonical UUID.");

        try
        {
            var to = _support.Now();
            var from = to.AddHours(-BarcodeContract.DefaultScanListHours);
            var counters = await _repository.CountScansAsync(warehouseId, from, to, ct);
            return Response<ScanEventDashboardDto>.Success(new ScanEventDashboardDto
            {
                WarehouseId = warehouseId.ToString("D"),
                From = BarcodeSupport.Wire(from),
                To = BarcodeSupport.Wire(to),
                ScanCount = counters.ScanCount,
                RejectedCount = counters.RejectedCount,
                RejectRatePercent = BarcodeScanReads.Rate(counters.RejectedCount, counters.ScanCount),
                TopRejectReason = counters.TopRejectReason,
                ManualCount = counters.ManualCount,
                ManualRatePercent = BarcodeScanReads.Rate(counters.ManualCount, counters.ScanCount)
            });
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<ScanEventDashboardDto>();
        }
    }
}
