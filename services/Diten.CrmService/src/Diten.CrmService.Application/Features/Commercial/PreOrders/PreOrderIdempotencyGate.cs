using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using MediatR;

namespace Diten.CrmService.Application.Features.Commercial.PreOrders;

/// <summary><see cref="Replayed"/> = the answer is an order made by an earlier request with the same key.</summary>
public sealed record PreOrderIdempotentResult(Response<PreOrderDto> Response, bool Replayed);

/// <summary>
/// MOD-0168-FU01 §4.3 (K-FC-10, K-PO-5) — the ONE order of the retry-key steps for create and copy: no key → the plain command;
/// a malformed key → 400 and nothing is sent; a known key → a read answers (no command, so no second audit row and no number);
/// a new key → the command with its stamp. Not a MediatR request on purpose: the central audit records every successful command.
/// </summary>
public sealed class PreOrderIdempotencyGate
{
    private readonly IMediator _mediator;

    public PreOrderIdempotencyGate(IMediator mediator) => _mediator = mediator;

    public Task<PreOrderIdempotentResult> CreateAsync(string? key, PreOrderInput input, CancellationToken ct)
        => RunAsync(key, k => PreOrderIdempotencyStamp.ForCreate(k, input), stamp => new CreatePreOrderCommand(input, stamp), ct);

    public Task<PreOrderIdempotentResult> CopyAsync(string? key, Guid sourceId, CancellationToken ct)
        => RunAsync(key, k => PreOrderIdempotencyStamp.ForCopy(k, sourceId), stamp => new CopyPreOrderCommand(sourceId, stamp?.Key), ct);

    private async Task<PreOrderIdempotentResult> RunAsync(string? key, Func<string, PreOrderIdempotencyStamp> stampOf,
        Func<PreOrderIdempotencyStamp?, IRequest<Response<PreOrderDto>>> command, CancellationToken ct)
    {
        if (key is null)
        {
            return new PreOrderIdempotentResult(await _mediator.Send(command(null), ct), false);
        }

        if (!PreOrderIdempotencyKeys.IsValid(key))
        {
            return new PreOrderIdempotentResult(PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.IdempotencyKeyInvalid,
                "Idempotency-Key is 1 to 128 characters of A-Z, a-z, 0-9 and . _ : -", 400), false);
        }

        var stamp = stampOf(key);
        if (await FindAsync(stamp, ct) is { } known)
        {
            return known;
        }

        var response = await _mediator.Send(command(stamp), ct);
        if (response.StatusCode == 409 && response.Errors?.FirstOrDefault() == PreOrderErrors.IdempotencyInProgress
            && await FindAsync(stamp, ct) is { } winner)
        {
            return winner; // the twin that won is already readable
        }

        return new PreOrderIdempotentResult(response, false);
    }

    /// <summary>Null = the key is new.</summary>
    private async Task<PreOrderIdempotentResult?> FindAsync(PreOrderIdempotencyStamp stamp, CancellationToken ct)
    {
        var found = await _mediator.Send(new FindPreOrderIdempotentReplayQuery(stamp.Endpoint, stamp.Key, stamp.Fingerprint), ct);
        return found.StatusCode == 404 ? null : new PreOrderIdempotentResult(found, found.IsSuccessful);
    }
}
