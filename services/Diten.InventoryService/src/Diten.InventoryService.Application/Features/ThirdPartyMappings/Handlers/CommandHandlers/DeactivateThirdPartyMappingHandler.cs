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
/// <c>deactivateThirdPartyMapping</c> (pack §2.3 rule 6, §4.3; AC-11) — Active → Inactive (final). An inactive mapping leaves the unique
/// indexes, so its partner value and reference can be mapped again; it is never deleted and never used.
/// </summary>
public sealed class DeactivateThirdPartyMappingHandler : ThirdPartyMappingCommandHandler, IRequestHandler<DeactivateThirdPartyMappingCommand, Response<ThirdPartyMappingDto>>
{
    public DeactivateThirdPartyMappingHandler(IThirdPartyRepository repository, ThirdPartySupport support) : base(repository, support)
    {
    }

    public async Task<Response<ThirdPartyMappingDto>> Handle(DeactivateThirdPartyMappingCommand request, CancellationToken ct)
    {
        const string op = ThirdPartyContract.OpDeactivateMapping;
        var fingerprint = ThirdPartySupport.Fingerprint(("op", op), ("mappingId", request.MappingId.ToString("D")));

        try
        {
            if (await Support.ReplayAsync<ThirdPartyMappingDto>(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var mapping = await Repository.FindMappingAsync(request.MappingId, ct);
            if (mapping is null) return Support.NotFound<ThirdPartyMappingDto>();
            if (mapping.Version != request.ExpectedVersion) return Support.Conflict<ThirdPartyMappingDto>();
            if (!ThirdPartyMappingRules.CanChange(mapping.Status)) return Support.InvalidState<ThirdPartyMappingDto>(mapping.Status.ToString());

            var expected = mapping.Version;
            mapping.Status = ThirdPartyMappingStatus.Inactive;
            mapping.UpdatedAt = Support.Now();
            mapping.Version = expected + 1;
            return await SaveChangeAsync(op, request.IdempotencyKey, fingerprint, mapping, expected, ct);
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return Support.Unavailable<ThirdPartyMappingDto>();
        }
    }
}
