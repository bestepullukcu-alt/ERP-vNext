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
/// <c>createThirdPartyPartner</c> (pack §4.1, §4.10, §8.10.1, §12; AC-2, AC-3, AC-8, AC-61). Order: the caller's key FIRST (a replay answers
/// the first status and body); the business partner in MDM (404 / 422 / 503); the warehouses in LOCATION (external-integrated, exactly one
/// active stockable location — 422); uniqueness (the business partner once per company, a warehouse with one ACTIVE partner — 409); then
/// ONE transaction (partner + idempotency record + central record). The partner code is copied once; no name, address or contact is stored.
/// </summary>
public sealed class CreateThirdPartyPartnerHandler : ThirdPartyPartnerCommandHandler, IRequestHandler<CreateThirdPartyPartnerCommand, Response<ThirdPartyPartnerDto>>
{
    public CreateThirdPartyPartnerHandler(IThirdPartyRepository repository, ThirdPartySupport support, ThirdPartyChecks checks) : base(repository, support, checks)
    {
    }

    public async Task<Response<ThirdPartyPartnerDto>> Handle(CreateThirdPartyPartnerCommand request, CancellationToken ct)
    {
        const string op = ThirdPartyContract.OpCreatePartner;
        var form = request.Form;
        var businessPartnerId = form.BusinessPartnerId!.Value;
        var warehouseIds = form.WarehouseIds!;
        var responsibleName = ResponsibleName(form);
        ThirdPartyPartnerRules.ContractNote(form.ContractNote, out var note);
        var fingerprint = ThirdPartySupport.Fingerprint(("op", op), ("businessPartnerId", businessPartnerId.ToString("D")),
            ("warehouseIds", ThirdPartySupport.Ids(warehouseIds)), ("responsibleUserId", form.ResponsibleUserId!.Value.ToString("D")),
            ("responsibleUserName", responsibleName), ("contractNote", note));

        try
        {
            if (await Support.ReplayAsync<ThirdPartyPartnerDto>(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var (master, masterRefusal) = await Checks.LinkablePartnerAsync<ThirdPartyPartnerDto>(businessPartnerId, ct);
            if (masterRefusal is not null) return masterRefusal;
            var (warehouses, warehouseRefusal) = await Checks.LinkableWarehousesAsync<ThirdPartyPartnerDto>(warehouseIds, ct);
            if (warehouseRefusal is not null) return warehouseRefusal;

            if (await Repository.FindPartnerByBusinessPartnerAsync(businessPartnerId, ct) is not null)
                return Support.Fail<ThirdPartyPartnerDto>(ThirdPartyErrorCodes.PartnerAlreadyLinked, 409);
            if (await Repository.WarehouseOfAnotherActivePartnerAsync(warehouseIds, null, ct) is { } taken) return WarehouseTaken(taken);

            var now = Support.Now();
            var partner = new ThirdPartyPartner
            {
                Id = Guid.NewGuid(),
                CreatedAt = now,
                Version = 1,
                BusinessPartnerId = businessPartnerId,
                PartnerCode = master!.Code,
                WarehouseIds = [.. warehouseIds],
                ResponsibleUserId = form.ResponsibleUserId.Value,
                ResponsibleUserName = responsibleName,
                ContractNote = note,
                Status = ThirdPartyPartnerStatus.Active,
                Thresholds = ThirdPartyThresholdRules.Defaults(),
                CreatedBy = Support.UserId,
                CreatedByName = Support.UserName
            };
            var dto = ThirdPartyPartnerReads.Dto(partner, warehouses!);

            try
            {
                if (await Support.SaveAsync(op, request.IdempotencyKey, fingerprint, partner.Id, 201, dto, async (session, tx) =>
                    {
                        await session.InsertPartnerAsync(partner, tx);
                        return true;
                    }, ct))
                {
                    return Response<ThirdPartyPartnerDto>.Success(dto, 201);
                }
            }
            catch (ThirdPartyDuplicateException ex)
            {
                // a concurrent link won the index: the same business partner, or one of the warehouses
                return ex.Index == ThirdPartyUniqueIndex.PartnerBusinessPartner
                    ? Support.Fail<ThirdPartyPartnerDto>(ThirdPartyErrorCodes.PartnerAlreadyLinked, 409)
                    : WarehouseTaken();
            }

            // a concurrent twin of this request stored the key first → its answer
            return await Support.ReplayAsync<ThirdPartyPartnerDto>(op, request.IdempotencyKey, fingerprint, ct) ?? Support.Conflict<ThirdPartyPartnerDto>();
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return Support.Unavailable<ThirdPartyPartnerDto>();
        }
    }
}
