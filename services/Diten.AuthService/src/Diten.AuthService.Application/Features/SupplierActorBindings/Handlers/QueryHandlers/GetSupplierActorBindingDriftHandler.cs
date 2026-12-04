using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings.Queries;
using MediatR;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Handlers.QueryHandlers;

/// <summary>
/// MOD-0360-FU01 (AC-10, optional) — which active bindings store a code that is no longer the canonical one. Each
/// binding is read with its own stored code in its own legal entity. If ANY read is not available (or is forbidden to
/// the caller) the whole answer is a refusal — an empty or partial list would read as "nothing drifted".
/// </summary>
public sealed class GetSupplierActorBindingDriftHandler
    : IRequestHandler<GetSupplierActorBindingDriftQuery, Response<IReadOnlyList<SupplierActorBindingDriftDto>>>
{
    private readonly ISupplierActorBindingRepository _bindings;
    private readonly ISupplierEligibilityClient _eligibility;

    public GetSupplierActorBindingDriftHandler(ISupplierActorBindingRepository bindings, ISupplierEligibilityClient eligibility)
    {
        _bindings = bindings;
        _eligibility = eligibility;
    }

    public async Task<Response<IReadOnlyList<SupplierActorBindingDriftDto>>> Handle(GetSupplierActorBindingDriftQuery request, CancellationToken ct)
    {
        var active = await _bindings.ListActiveAsync(request.TenantId, ct);
        var drifted = new List<SupplierActorBindingDriftDto>();

        foreach (var binding in active)
        {
            var reading = await _eligibility.GetAsync(binding.LegalEntityId, binding.SupplierCode, ct);
            switch (reading.Outcome)
            {
                case SupplierEligibilityOutcome.Found when reading.Facts is not null:
                    if (!string.Equals(reading.Facts.SupplierId, binding.SupplierCode, StringComparison.Ordinal))
                    {
                        drifted.Add(new SupplierActorBindingDriftDto(
                            binding.Id, binding.LegalEntityId, binding.UserId, binding.SupplierCode, reading.Facts.SupplierId, binding.Revision));
                    }

                    break;

                case SupplierEligibilityOutcome.UnknownSupplier:
                    // MOD-0140 no longer knows the stored code in this legal entity: that IS a drift, with no current code.
                    drifted.Add(new SupplierActorBindingDriftDto(
                        binding.Id, binding.LegalEntityId, binding.UserId, binding.SupplierCode, null, binding.Revision));
                    break;

                case SupplierEligibilityOutcome.Forbidden:
                    return SupplierBindingErrorCodes.Refuse<IReadOnlyList<SupplierActorBindingDriftDto>>(
                        SupplierBindingErrorCodes.EligibilityForbidden, "The caller may not read the supplier's eligibility.", 403);

                default:
                    return SupplierBindingErrorCodes.Refuse<IReadOnlyList<SupplierActorBindingDriftDto>>(
                        SupplierBindingErrorCodes.EligibilityUnavailable, "The supplier's eligibility could not be read.", 503);
            }
        }

        return Response<IReadOnlyList<SupplierActorBindingDriftDto>>.Success(drifted);
    }
}
