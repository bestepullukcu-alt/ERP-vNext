using Diten.ProcurementService.Application.Features.Grn.PoLink;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Grn.Queries;

/// <summary>MOD-0142 DL-6 (Y-1; §8 (f)) — the PO-line picker of the GRN Create form: the lines of one purchase order.</summary>
public sealed record GetGrnPoLinesQuery(string PoId) : IRequest<Response<GrnPoLinesDto>>;
