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
/// <c>updateThirdPartyMapping</c> (pack §4.3; AC-8, AC-11): the partner value of an ACTIVE mapping. The key answers first; then existence
/// (404), If-Match (409), the state (an inactive mapping is final — 409) and the store's uniqueness (409 <c>TPL_MAPPING_TAKEN</c>).
/// </summary>
public sealed class UpdateThirdPartyMappingHandler : ThirdPartyMappingCommandHandler, IRequestHandler<UpdateThirdPartyMappingCommand, Response<ThirdPartyMappingDto>>
{
    public UpdateThirdPartyMappingHandler(IThirdPartyRepository repository, ThirdPartySupport support) : base(repository, support)
    {
    }

    public async Task<Response<ThirdPartyMappingDto>> Handle(UpdateThirdPartyMappingCommand request, CancellationToken ct)
    {
        const string op = ThirdPartyContract.OpUpdateMapping;
        var partnerValue = ThirdPartyMappingRules.PartnerValue(request.PartnerValue)!;
        var fingerprint = ThirdPartySupport.Fingerprint(("op", op), ("mappingId", request.MappingId.ToString("D")), ("partnerValue", partnerValue));

        try
        {
            if (await Support.ReplayAsync<ThirdPartyMappingDto>(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var mapping = await Repository.FindMappingAsync(request.MappingId, ct);
            if (mapping is null) return Support.NotFound<ThirdPartyMappingDto>();
            if (mapping.Version != request.ExpectedVersion) return Support.Conflict<ThirdPartyMappingDto>();
            if (!ThirdPartyMappingRules.CanChange(mapping.Status)) return Support.InvalidState<ThirdPartyMappingDto>(mapping.Status.ToString());

            var expected = mapping.Version;
            mapping.PartnerValue = partnerValue;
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
