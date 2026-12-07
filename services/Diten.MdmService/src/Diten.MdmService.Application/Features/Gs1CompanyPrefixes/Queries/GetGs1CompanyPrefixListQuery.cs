using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Queries;

/// <summary>MOD-0290-FU07 DL-1 — the tenant's ACTIVE prefixes (the warehouse reads them for SSCCs; S-3).</summary>
public sealed record GetGs1CompanyPrefixListQuery : IRequest<Response<IReadOnlyList<Gs1CompanyPrefixView>>>;
