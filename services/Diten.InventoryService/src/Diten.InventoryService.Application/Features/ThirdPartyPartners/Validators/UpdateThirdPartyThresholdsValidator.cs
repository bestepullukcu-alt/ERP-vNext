using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Validators;

/// <summary>Pack §4.1.1 (AC-19) — every threshold inside its range; out of range is a 400 with nothing written.</summary>
public sealed class UpdateThirdPartyThresholdsValidator : AbstractValidator<UpdateThirdPartyThresholdsCommand>
{
    public UpdateThirdPartyThresholdsValidator() => RuleFor(x => x).Custom((command, context) =>
    {
        ThirdPartyShape.Target(command.PartnerId, "partnerId", context);
        var t = command.Thresholds;
        if (ThirdPartyThresholdRules.Error(t.ShipmentConfirmMaxMinutes, t.ReceiptConfirmMaxMinutes, t.StockReportMaxAgeHours, t.StockReportExpectedLocalTime,
                t.ErrorRateTargetPercent) is { } error)
        {
            ThirdPartyShape.Fail(context, error);
        }
    });
}
