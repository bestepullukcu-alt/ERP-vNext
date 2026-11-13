using Diten.MdmService.Application.Features.BusinessPartner.Commands;
using FluentValidation;

namespace Diten.MdmService.Application.Features.BusinessPartner.Validators;

public sealed class UpdateBusinessPartnerValidator : AbstractValidator<UpdateBusinessPartnerCommand>
{
    public UpdateBusinessPartnerValidator()
    {
        RuleFor(x => x.Request).NotNull().WithMessage(VersionedRequestRules.BodyRequiredMessage);
        When(x => x.Request is not null, () =>
        {
            RuleFor(x => x.Request).SetValidator(new BusinessPartnerWriteRequestValidator());
            // AC-5 — an edit says which read it was made on.
            RuleFor(x => x.Request.ExpectedVersion)
                .Must(VersionedRequestRules.IsExpectedVersion)
                .WithMessage(VersionedRequestRules.ExpectedVersionMessage);
        });
    }
}

/// <summary>The rules every versioned request shares (update, deactivate, activate).</summary>
internal static class VersionedRequestRules
{
    public const int MinReasonLength = 10;
    public const int MaxReasonLength = 500;

    public static readonly string BodyRequiredMessage =
        BusinessPartnerRefusal.Rule(BusinessPartnerErrorCodes.ValidationFailed, "A request body is required.");

    public static readonly string ExpectedVersionMessage = BusinessPartnerRefusal.Rule(
        BusinessPartnerErrorCodes.ExpectedVersionRequired,
        BusinessPartnerErrorCodes.Describe(BusinessPartnerErrorCodes.ExpectedVersionRequired));

    public static readonly string ReasonMessage = BusinessPartnerRefusal.Rule(
        BusinessPartnerErrorCodes.ReasonRequired, BusinessPartnerErrorCodes.Describe(BusinessPartnerErrorCodes.ReasonRequired));

    public static bool IsExpectedVersion(int? version) => version is >= 0;

    /// <summary>AC-6 — a status change says why: 10 to 500 characters once trimmed.</summary>
    public static bool IsReason(string? reason)
        => reason is not null && reason.Trim().Length is >= MinReasonLength and <= MaxReasonLength;
}
