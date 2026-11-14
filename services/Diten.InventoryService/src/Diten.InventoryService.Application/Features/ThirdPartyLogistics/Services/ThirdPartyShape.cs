using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.ThirdPartyPartners;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;
using FluentValidation.Results;

namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;

/// <summary>
/// The shape failures of the MOD-0179 forms: a 400 with nothing written. The service's validation behaviour files them under its own
/// generic code; the MOD-0179 controllers answer them as <c>VALIDATION_FAILED</c> (pack §8.15).
/// </summary>
public static class ThirdPartyShape
{
    public static void Fail<T>(ValidationContext<T> context, string message)
        => context.AddFailure(new ValidationFailure("request", message) { ErrorCode = InventoryErrorCodes.InvalidRequest });

    public static void Target<T>(Guid id, string name, ValidationContext<T> context)
    {
        if (id == Guid.Empty) Fail(context, $"{name} must be a non-empty UUID.");
    }

    /// <summary>The members a partner link form shares between create and update (pack §12).</summary>
    public static void PartnerForm<T>(ThirdPartyPartnerFormInput form, ValidationContext<T> context)
    {
        if (!ThirdPartyPartnerRules.AreWarehouseIds(form.WarehouseIds))
            Fail(context, $"warehouseIds must be {ThirdPartyPartnerRules.MinWarehouses}-{ThirdPartyPartnerRules.MaxWarehouses} distinct non-empty UUIDs.");
        if (form.ResponsibleUserId is null || form.ResponsibleUserId == Guid.Empty) Fail(context, "responsibleUserId is required and must be a non-empty UUID.");
        if (!ThirdPartyPartnerRules.PersonName(form.ResponsibleUserName, out _))
            Fail(context, $"responsibleUserName must be at most {ThirdPartyPartnerRules.MaxPersonNameLength} characters.");
        if (!ThirdPartyPartnerRules.ContractNote(form.ContractNote, out _))
            Fail(context, $"contractNote must be at most {ThirdPartyPartnerRules.MaxContractNoteLength} characters.");
    }
}
