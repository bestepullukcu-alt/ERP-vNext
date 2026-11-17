using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeScans.Queries;
using Diten.InventoryService.Domain.Barcode.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Handlers.QueryHandlers;

/// <summary>
/// <c>getSupervisorPinStatus</c> (pack §8.5, draft §3.13): the caller's own PIN record — tenant + company + the JWT user, nobody else's — as
/// dates only. A read: no central audit row, no idempotency record, no transaction. No record is not an error: 200 with no member.
/// </summary>
public sealed class GetSupervisorPinStatusHandler : IRequestHandler<GetSupervisorPinStatusQuery, Response<SupervisorPinStatusDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetSupervisorPinStatusHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<SupervisorPinStatusDto>> Handle(GetSupervisorPinStatusQuery request, CancellationToken ct)
    {
        try
        {
            var now = _support.Now();
            var pin = await _repository.FindPinAsync(_support.UserId, ct);
            var trailLock = await _repository.LastPinLockSetAsync(_support.UserId, ct);

            // The last lock ever set: the newest LockSet trail row, or the record's own lock when it is later — the lock is written before
            // its trail row, and a trail write that failed (503) leaves a lock with no row (pack §8.5).
            var recordLock = pin?.LockedUntil;
            var lastLock = recordLock is { } onRecord && (trailLock is null || onRecord > trailLock) ? onRecord : trailLock;

            return Response<SupervisorPinStatusDto>.Success(new SupervisorPinStatusDto
            {
                SetAt = pin is null ? null : BarcodeSupport.Wire(pin.SetAt),
                ExpiresAt = pin is null ? null : BarcodeSupport.Wire(pin.ExpiresAt),
                LockedUntil = recordLock is { } until && until > now ? BarcodeSupport.Wire(until) : null,
                LastLockedUntil = lastLock is { } last ? BarcodeSupport.Wire(last) : null
            });
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<SupervisorPinStatusDto>();
        }
    }
}
