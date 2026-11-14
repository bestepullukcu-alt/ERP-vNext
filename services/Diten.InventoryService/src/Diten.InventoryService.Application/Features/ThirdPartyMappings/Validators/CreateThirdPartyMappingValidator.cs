using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyMappings.Commands;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ThirdPartyMappings.Validators;

/// <summary>
/// Pack §12 — the mapping form's shape: the partner id, the kind, our reference (a canonical UUID for a product or a warehouse; a text for a
/// stock status) and the partner value (1..64). Whether the reference EXISTS is the handler's read (422).
/// </summary>
public sealed class CreateThirdPartyMappingValidator : AbstractValidator<CreateThirdPartyMappingCommand>
{
    public const int MaxOurRefLength = 64;

    public CreateThirdPartyMappingValidator() => RuleFor(x => x.Form).Custom((form, context) =>
    {
        if (form.PartnerId is null || form.PartnerId == Guid.Empty) ThirdPartyShape.Fail(context, "partnerId is required and must be a non-empty UUID.");
        var kindKnown = ThirdPartySupport.IsName<ThirdPartyMappingKind>(form.Kind);
        if (!kindKnown) ThirdPartyShape.Fail(context, "kind must be one of " + string.Join(", ", Enum.GetNames<ThirdPartyMappingKind>()) + ".");

        var ourRef = form.OurRef?.Trim();
        if (string.IsNullOrEmpty(ourRef) || ourRef.Length > MaxOurRefLength)
            ThirdPartyShape.Fail(context, $"ourRef is required and must be at most {MaxOurRefLength} characters.");
        else if (kindKnown && ThirdPartyMappingKinds.IsIdReference(Enum.Parse<ThirdPartyMappingKind>(form.Kind!))
                 && (!ThirdPartySupport.TryParseId(ourRef, out var id) || id == Guid.Empty))
            ThirdPartyShape.Fail(context, "ourRef must be a canonical UUID unless the kind is StockStatus.");

        if (ThirdPartyMappingRules.PartnerValue(form.PartnerValue) is null)
            ThirdPartyShape.Fail(context, $"partnerValue must be {ThirdPartyMappingRules.MinPartnerValueLength}-{ThirdPartyMappingRules.MaxPartnerValueLength} characters.");
    });
}
