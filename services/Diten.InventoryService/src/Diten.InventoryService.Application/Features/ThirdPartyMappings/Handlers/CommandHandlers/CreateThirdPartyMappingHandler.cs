using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyMappings.Commands;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyMappings.Handlers.CommandHandlers;

/// <summary>
/// <c>createThirdPartyMapping</c> (pack §4.3, §12; AC-8, AC-11; CT decision B-8). Order: the caller's key FIRST; the partner (404); our
/// reference (an SKU of PRODUCT-MASTER; a warehouse of the partner; a stock status of the fixed list — else 422
/// <c>TPL_MAPPING_REF_UNKNOWN</c>); then ONE transaction (mapping + idempotency record + central record). A second active mapping of the
/// same partner value or the same reference is refused by the store's unique indexes (409 <c>TPL_MAPPING_TAKEN</c>).
/// </summary>
public sealed class CreateThirdPartyMappingHandler : ThirdPartyMappingCommandHandler, IRequestHandler<CreateThirdPartyMappingCommand, Response<ThirdPartyMappingDto>>
{
    private readonly ThirdPartyChecks _checks;

    public CreateThirdPartyMappingHandler(IThirdPartyRepository repository, ThirdPartySupport support, ThirdPartyChecks checks) : base(repository, support)
        => _checks = checks;

    public async Task<Response<ThirdPartyMappingDto>> Handle(CreateThirdPartyMappingCommand request, CancellationToken ct)
    {
        const string op = ThirdPartyContract.OpCreateMapping;
        var form = request.Form;
        var partnerId = form.PartnerId!.Value;
        var kind = Enum.Parse<ThirdPartyMappingKind>(form.Kind!);
        var ourRef = form.OurRef!.Trim();
        var partnerValue = ThirdPartyMappingRules.PartnerValue(form.PartnerValue)!;
        var fingerprint = ThirdPartySupport.Fingerprint(("op", op), ("partnerId", partnerId.ToString("D")), ("kind", kind.ToString()), ("ourRef", ourRef),
            ("partnerValue", partnerValue));

        try
        {
            if (await Support.ReplayAsync<ThirdPartyMappingDto>(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var partner = await Repository.FindPartnerAsync(partnerId, ct);
            if (partner is null) return Support.NotFound<ThirdPartyMappingDto>();

            var (display, refusal) = await OurDisplayAsync(kind, ourRef, partner, ct);
            if (refusal is not null) return refusal;

            var mapping = new ThirdPartyMapping
            {
                Id = Guid.NewGuid(),
                CreatedAt = Support.Now(),
                Version = 1,
                PartnerId = partner.Id,
                Kind = kind,
                OurRef = ourRef,
                OurDisplay = display,
                PartnerValue = partnerValue,
                Status = ThirdPartyMappingStatus.Active,
                CreatedBy = Support.UserId,
                CreatedByName = Support.UserName
            };
            var dto = ThirdPartyMappingReads.Dto(mapping);

            try
            {
                if (await Support.SaveAsync(op, request.IdempotencyKey, fingerprint, mapping.Id, 201, dto, async (session, tx) =>
                    {
                        await session.InsertMappingAsync(mapping, tx);
                        return true;
                    }, ct))
                {
                    return Response<ThirdPartyMappingDto>.Success(dto, 201);
                }
            }
            catch (ThirdPartyDuplicateException ex) when (IsMappingIndex(ex))
            {
                return Taken();
            }

            return await Support.ReplayAsync<ThirdPartyMappingDto>(op, request.IdempotencyKey, fingerprint, ct) ?? Support.Conflict<ThirdPartyMappingDto>();
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return Support.Unavailable<ThirdPartyMappingDto>();
        }
    }

    /// <summary>What a screen shows for our reference — or the refusal when the reference is unknown.</summary>
    private async Task<(string? Display, Response<ThirdPartyMappingDto>? Refusal)> OurDisplayAsync(ThirdPartyMappingKind kind, string ourRef, ThirdPartyPartner partner,
        CancellationToken ct)
    {
        Response<ThirdPartyMappingDto> Unknown() => Support.Fail<ThirdPartyMappingDto>(ThirdPartyErrorCodes.MappingRefUnknown, 422);

        if (ThirdPartyMappingKinds.IsSku(kind)) return await _checks.SkuAsync<ThirdPartyMappingDto>(Guid.Parse(ourRef), ct);
        if (ThirdPartyMappingKinds.IsWarehouse(kind))
        {
            var warehouseId = Guid.Parse(ourRef);
            if (!partner.WarehouseIds.Contains(warehouseId)) return (null, Unknown());
            var views = await _checks.WarehouseViewsAsync([warehouseId], ct);
            return (views.TryGetValue(warehouseId, out var view) ? view.Code : null, null);
        }

        return ThirdPartyMappingRules.IsStockStatus(ourRef) ? (ourRef, null) : (null, Unknown());
    }
}
