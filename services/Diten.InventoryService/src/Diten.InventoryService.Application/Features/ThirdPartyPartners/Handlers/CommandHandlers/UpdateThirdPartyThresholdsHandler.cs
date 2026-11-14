using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Handlers.CommandHandlers;

/// <summary>
/// <c>updateThirdPartyThresholds</c> (pack §4.1.1, §8.11, M-2; AC-19): the partner's five thresholds, validated against their ranges before
/// anything is read. The key answers first; then existence (404) and If-Match (409).
/// </summary>
public sealed class UpdateThirdPartyThresholdsHandler : ThirdPartyPartnerCommandHandler, IRequestHandler<UpdateThirdPartyThresholdsCommand, Response<ThirdPartyPartnerDto>>
{
    public UpdateThirdPartyThresholdsHandler(IThirdPartyRepository repository, ThirdPartySupport support, ThirdPartyChecks checks) : base(repository, support, checks)
    {
    }

    public async Task<Response<ThirdPartyPartnerDto>> Handle(UpdateThirdPartyThresholdsCommand request, CancellationToken ct)
    {
        const string op = ThirdPartyContract.OpUpdateThresholds;
        var t = request.Thresholds;
        var fingerprint = ThirdPartySupport.Fingerprint(("op", op), ("partnerId", request.PartnerId.ToString("D")),
            ("shipmentConfirmMaxMinutes", ThirdPartySupport.Int(t.ShipmentConfirmMaxMinutes)),
            ("receiptConfirmMaxMinutes", ThirdPartySupport.Int(t.ReceiptConfirmMaxMinutes)),
            ("stockReportMaxAgeHours", ThirdPartySupport.Int(t.StockReportMaxAgeHours)),
            ("stockReportExpectedLocalTime", t.StockReportExpectedLocalTime),
            ("errorRateTargetPercent", ThirdPartySupport.Number(t.ErrorRateTargetPercent)));

        try
        {
            if (await Support.ReplayAsync<ThirdPartyPartnerDto>(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var partner = await Repository.FindPartnerAsync(request.PartnerId, ct);
            if (partner is null) return Support.NotFound<ThirdPartyPartnerDto>();
            if (partner.Version != request.ExpectedVersion) return Support.Conflict<ThirdPartyPartnerDto>();

            var expected = partner.Version;
            partner.Thresholds = new ThirdPartyThresholds
            {
                ShipmentConfirmMaxMinutes = t.ShipmentConfirmMaxMinutes,
                ReceiptConfirmMaxMinutes = t.ReceiptConfirmMaxMinutes,
                StockReportMaxAgeHours = t.StockReportMaxAgeHours,
                StockReportExpectedLocalTime = t.StockReportExpectedLocalTime,
                ErrorRateTargetPercent = t.ErrorRateTargetPercent
            };
            partner.UpdatedAt = Support.Now();
            partner.Version = expected + 1;
            return await SaveChangeAsync(op, request.IdempotencyKey, fingerprint, partner, expected, ct);
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return Support.Unavailable<ThirdPartyPartnerDto>();
        }
    }
}
