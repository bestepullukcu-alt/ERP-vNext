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
/// The shared skeleton of the partner commands (draft §1 rules 6–7; pack §8.1): the caller's idempotency record of the operation answers
/// first — before existence, If-Match, state and uniqueness; a keyed write that loses its compare-and-set or hits the request index re-reads
/// the key before answering 409.
/// </summary>
public abstract class ThirdPartyPartnerCommandHandler
{
    protected ThirdPartyPartnerCommandHandler(IThirdPartyRepository repository, ThirdPartySupport support, ThirdPartyChecks checks)
    {
        Repository = repository;
        Support = support;
        Checks = checks;
    }

    protected IThirdPartyRepository Repository { get; }

    protected ThirdPartySupport Support { get; }

    protected ThirdPartyChecks Checks { get; }

    protected async Task<ThirdPartyPartnerDto> DtoAsync(ThirdPartyPartner partner, CancellationToken ct)
        => ThirdPartyPartnerReads.Dto(partner, await Checks.WarehouseViewsAsync(partner.WarehouseIds, ct));

    /// <summary>The responsible user's name: the form's, or — when the responsible user is the caller — the token's.</summary>
    protected string? ResponsibleName(ThirdPartyPartnerFormInput form)
    {
        ThirdPartyPartnerRules.PersonName(form.ResponsibleUserName, out var name);
        return name ?? (form.ResponsibleUserId == Support.UserId ? Support.TokenName : null);
    }

    protected Response<ThirdPartyPartnerDto> WarehouseTaken(Guid? warehouseId = null)
        => Support.Fail<ThirdPartyPartnerDto>(ThirdPartyErrorCodes.WarehouseTaken, 409,
            warehouseId is { } id ? new Dictionary<string, object?> { ["warehouseId"] = id.ToString("D") } : null);

    /// <summary>
    /// Writes the changed partner (compare-and-set on <paramref name="expectedVersion"/>) with the idempotency record in ONE transaction and
    /// answers it; a lost write re-reads the key (a concurrent twin → its answer) before 409.
    /// </summary>
    protected async Task<Response<ThirdPartyPartnerDto>> SaveChangeAsync(string op, string key, string fingerprint, ThirdPartyPartner changed, int expectedVersion,
        CancellationToken ct)
    {
        var dto = await DtoAsync(changed, ct);
        bool written;
        try
        {
            written = await Support.SaveAsync(op, key, fingerprint, changed.Id, 200, dto, (session, tx) => session.UpdatePartnerAsync(changed, expectedVersion, tx), ct);
        }
        catch (ThirdPartyDuplicateException ex) when (ex.Index == ThirdPartyUniqueIndex.PartnerWarehouse)
        {
            // the index is the last word on "a warehouse belongs to one ACTIVE partner" (a concurrent link or activation won)
            return WarehouseTaken();
        }

        if (written) return Response<ThirdPartyPartnerDto>.Success(dto);
        return await Support.ReplayAsync<ThirdPartyPartnerDto>(op, key, fingerprint, ct) ?? Support.Conflict<ThirdPartyPartnerDto>();
    }
}
