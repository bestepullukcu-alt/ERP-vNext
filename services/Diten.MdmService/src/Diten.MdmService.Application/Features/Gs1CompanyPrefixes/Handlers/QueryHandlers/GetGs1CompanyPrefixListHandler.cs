using Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Queries;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Handlers.QueryHandlers;

/// <summary>The active prefixes, tenant-wide (no legal-entity filter); the door's own key guards it.</summary>
public sealed class GetGs1CompanyPrefixListHandler(IGs1CompanyPrefixRepository prefixes)
    : IRequestHandler<GetGs1CompanyPrefixListQuery, Response<IReadOnlyList<Gs1CompanyPrefixView>>>
{
    public async Task<Response<IReadOnlyList<Gs1CompanyPrefixView>>> Handle(
        GetGs1CompanyPrefixListQuery query, CancellationToken cancellationToken)
    {
        var active = (await prefixes.GetAllAsync(cancellationToken))
            .Where(prefix => prefix.Status == Gs1CompanyPrefixStatus.Active)
            .Select(prefix => Gs1CompanyPrefixView.Of(prefix))
            .ToList();
        return Response<IReadOnlyList<Gs1CompanyPrefixView>>.Success(active, 200);
    }
}
