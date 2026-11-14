using Diten.InventoryService.Application.Features.ThirdPartyChannels.Commands;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Validators;

/// <summary>The members the channel form shares between create and update (pack §4.2, §12).</summary>
internal static class ThirdPartyChannelShape
{
    public static void NameAndWarehouses<T>(ThirdPartyChannelFormInput form, ValidationContext<T> context)
    {
        if (ThirdPartyChannelRules.Name(form.Name) is null)
            ThirdPartyShape.Fail(context, $"name must be {ThirdPartyChannelRules.MinNameLength}-{ThirdPartyChannelRules.MaxNameLength} characters.");
        if (!ThirdPartyPartnerRules.AreWarehouseIds(form.WarehouseIds))
            ThirdPartyShape.Fail(context, $"warehouseIds must be {ThirdPartyPartnerRules.MinWarehouses}-{ThirdPartyPartnerRules.MaxWarehouses} distinct non-empty UUIDs.");
    }

    /// <summary>The secret-free API settings: an https URL that is no private or local address (SSRF), the authentication type, the timeout.</summary>
    public static void Api<T>(ThirdPartyApiInput? api, ValidationContext<T> context)
    {
        if (api is null)
        {
            ThirdPartyShape.Fail(context, "api is required for an Api channel.");
            return;
        }

        if (ThirdPartyChannelRules.OutboundUrlError(api.OutboundBaseUrl) is { } urlError) ThirdPartyShape.Fail(context, urlError);
        if (!ThirdPartySupport.IsName<ThirdPartyAuthType>(api.AuthType))
            ThirdPartyShape.Fail(context, "api.authType must be one of " + string.Join(", ", Enum.GetNames<ThirdPartyAuthType>()) + ".");
        if (api.TimeoutSeconds is not { } timeout || !ThirdPartyChannelRules.IsTimeout(timeout))
            ThirdPartyShape.Fail(context, $"api.timeoutSeconds must be {ThirdPartyChannelRules.MinTimeoutSeconds}-{ThirdPartyChannelRules.MaxTimeoutSeconds}.");
    }
}

/// <summary>
/// Pack §12 — the channel form's shape. The type must be a channel type of the model; whether v1.0 creates it is the handler's rule (422
/// <c>TPL_CHANNEL_TYPE_NOT_ENABLED</c>), so the API settings are checked here only for an Api channel.
/// </summary>
public sealed class CreateThirdPartyChannelValidator : AbstractValidator<CreateThirdPartyChannelCommand>
{
    public CreateThirdPartyChannelValidator() => RuleFor(x => x.Form).Custom((form, context) =>
    {
        if (form.PartnerId is null || form.PartnerId == Guid.Empty) ThirdPartyShape.Fail(context, "partnerId is required and must be a non-empty UUID.");
        if (!ThirdPartySupport.IsName<ThirdPartyChannelType>(form.Type))
            ThirdPartyShape.Fail(context, "type must be one of " + string.Join(", ", Enum.GetNames<ThirdPartyChannelType>()) + ".");
        ThirdPartyChannelShape.NameAndWarehouses(form, context);
        if (form.Type == nameof(ThirdPartyChannelType.Api)) ThirdPartyChannelShape.Api(form.Api, context);
    });
}
