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
/// <c>updateThirdPartyPartner</c> (pack §4.1, §12; AC-3, AC-8, AC-61): the warehouses, the responsible user and the note. The key answers
/// first; then existence (404), If-Match (409), the ADDED warehouses' rules (422) and — for an active partner — "one active partner per
/// warehouse" (409). The business partner and its code never change.
/// </summary>
public sealed class UpdateThirdPartyPartnerHandler : ThirdPartyPartnerCommandHandler, IRequestHandler<UpdateThirdPartyPartnerCommand, Response<ThirdPartyPartnerDto>>
{
    public UpdateThirdPartyPartnerHandler(IThirdPartyRepository repository, ThirdPartySupport support, ThirdPartyChecks checks) : base(repository, support, checks)
    {
    }

    public async Task<Response<ThirdPartyPartnerDto>> Handle(UpdateThirdPartyPartnerCommand request, CancellationToken ct)
    {
        const string op = ThirdPartyContract.OpUpdatePartner;
        var form = request.Form;
        var warehouseIds = form.WarehouseIds!;
        var responsibleName = ResponsibleName(form);
        ThirdPartyPartnerRules.ContractNote(form.ContractNote, out var note);
        var fingerprint = ThirdPartySupport.Fingerprint(("op", op), ("partnerId", request.PartnerId.ToString("D")),
            ("warehouseIds", ThirdPartySupport.Ids(warehouseIds)), ("responsibleUserId", form.ResponsibleUserId!.Value.ToString("D")),
            ("responsibleUserName", responsibleName), ("contractNote", note));

        try
        {
            if (await Support.ReplayAsync<ThirdPartyPartnerDto>(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var partner = await Repository.FindPartnerAsync(request.PartnerId, ct);
            if (partner is null) return Support.NotFound<ThirdPartyPartnerDto>();
            if (partner.Version != request.ExpectedVersion) return Support.Conflict<ThirdPartyPartnerDto>();

            var added = warehouseIds.Where(id => !partner.WarehouseIds.Contains(id)).ToList();
            if (added.Count > 0)
            {
                var (_, warehouseRefusal) = await Checks.LinkableWarehousesAsync<ThirdPartyPartnerDto>(added, ct);
                if (warehouseRefusal is not null) return warehouseRefusal;
            }

            if (partner.Status == ThirdPartyPartnerStatus.Active
                && await Repository.WarehouseOfAnotherActivePartnerAsync(warehouseIds, partner.Id, ct) is { } taken)
            {
                return WarehouseTaken(taken);
            }

            var expected = partner.Version;
            partner.WarehouseIds = [.. warehouseIds];
            partner.ResponsibleUserId = form.ResponsibleUserId.Value;
            partner.ResponsibleUserName = responsibleName;
            partner.ContractNote = note;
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
