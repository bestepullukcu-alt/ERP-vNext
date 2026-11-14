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
/// <c>activateThirdPartyPartner</c> (pack §8.2, §8.6; AC-3, AC-4) — Suspended → Active with a reason (10..500; missing → 400). Any other
/// state → 409. A warehouse that another partner took while this one was suspended refuses the activation (409 <c>TPL_WAREHOUSE_TAKEN</c>).
/// Activation processes no held message by itself (DL-2).
/// </summary>
public sealed class ActivateThirdPartyPartnerHandler : ThirdPartyPartnerCommandHandler, IRequestHandler<ActivateThirdPartyPartnerCommand, Response<ThirdPartyPartnerDto>>
{
    public ActivateThirdPartyPartnerHandler(IThirdPartyRepository repository, ThirdPartySupport support, ThirdPartyChecks checks) : base(repository, support, checks)
    {
    }

    public async Task<Response<ThirdPartyPartnerDto>> Handle(ActivateThirdPartyPartnerCommand request, CancellationToken ct)
    {
        const string op = ThirdPartyContract.OpActivatePartner;
        if (ThirdPartyPartnerRules.Reason(request.Reason) is not { } reason)
            return Support.Invalid<ThirdPartyPartnerDto>($"reason must be {ThirdPartyPartnerRules.MinReasonLength}-{ThirdPartyPartnerRules.MaxReasonLength} characters.");
        var fingerprint = ThirdPartySupport.Fingerprint(("op", op), ("partnerId", request.PartnerId.ToString("D")), ("reason", reason));

        try
        {
            if (await Support.ReplayAsync<ThirdPartyPartnerDto>(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var partner = await Repository.FindPartnerAsync(request.PartnerId, ct);
            if (partner is null) return Support.NotFound<ThirdPartyPartnerDto>();
            if (partner.Version != request.ExpectedVersion) return Support.Conflict<ThirdPartyPartnerDto>();
            if (!ThirdPartyPartnerRules.CanActivate(partner.Status)) return Support.InvalidState<ThirdPartyPartnerDto>(partner.Status.ToString());
            if (await Repository.WarehouseOfAnotherActivePartnerAsync(partner.WarehouseIds, partner.Id, ct) is { } taken) return WarehouseTaken(taken);

            var now = Support.Now();
            var expected = partner.Version;
            partner.Status = ThirdPartyPartnerStatus.Active;
            partner.StatusReason = reason;
            partner.StatusChangedAt = now;
            partner.StatusChangedBy = Support.UserId;
            partner.UpdatedAt = now;
            partner.Version = expected + 1;
            return await SaveChangeAsync(op, request.IdempotencyKey, fingerprint, partner, expected, ct);
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return Support.Unavailable<ThirdPartyPartnerDto>();
        }
    }
}
