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
/// The shared skeleton of the mapping commands (draft §1 rules 6–7; pack §8.1): the caller's idempotency record answers first; uniqueness
/// among the ACTIVE mappings of a partner and kind — both directions — is the store's two partial unique indexes (pack §4.9; AC-11).
/// </summary>
public abstract class ThirdPartyMappingCommandHandler
{
    protected ThirdPartyMappingCommandHandler(IThirdPartyRepository repository, ThirdPartySupport support)
    {
        Repository = repository;
        Support = support;
    }

    protected IThirdPartyRepository Repository { get; }

    protected ThirdPartySupport Support { get; }

    protected Response<ThirdPartyMappingDto> Taken() => Support.Fail<ThirdPartyMappingDto>(ThirdPartyErrorCodes.MappingTaken, 409);

    protected static bool IsMappingIndex(ThirdPartyDuplicateException ex)
        => ex.Index is ThirdPartyUniqueIndex.MappingPartnerValue or ThirdPartyUniqueIndex.MappingOurRef;

    /// <summary>Writes the changed mapping (compare-and-set) with the idempotency record in ONE transaction and answers it.</summary>
    protected async Task<Response<ThirdPartyMappingDto>> SaveChangeAsync(string op, string key, string fingerprint, ThirdPartyMapping changed, int expectedVersion,
        CancellationToken ct)
    {
        var dto = ThirdPartyMappingReads.Dto(changed);
        bool written;
        try
        {
            written = await Support.SaveAsync(op, key, fingerprint, changed.Id, 200, dto, (session, tx) => session.UpdateMappingAsync(changed, expectedVersion, tx), ct);
        }
        catch (ThirdPartyDuplicateException ex) when (IsMappingIndex(ex))
        {
            return Taken();
        }

        if (written) return Response<ThirdPartyMappingDto>.Success(dto);
        return await Support.ReplayAsync<ThirdPartyMappingDto>(op, key, fingerprint, ct) ?? Support.Conflict<ThirdPartyMappingDto>();
    }
}
