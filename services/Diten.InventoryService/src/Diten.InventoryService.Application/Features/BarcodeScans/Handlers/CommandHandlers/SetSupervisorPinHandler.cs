using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeScans.Commands;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Handlers.CommandHandlers;

/// <summary>
/// <c>setSupervisorPin</c> (pack §4.3, §8.5; Q-4 = A; AC-19): the CALLER's own PIN — the record's user is the token's user, no other can be
/// named. Only the PBKDF2-SHA256 hash, its salt and its iteration count are stored; a new PIN clears the counter and the lock and is valid
/// for the company's <c>PinValidityDays</c>. The fingerprint has no PIN field: the same key with another PIN is a replay of the first answer
/// (the PIN is not evaluated). The answer and the idempotency record carry the two dates only.
/// </summary>
public sealed class SetSupervisorPinHandler : IRequestHandler<SetSupervisorPinCommand, Response<SupervisorPinDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public SetSupervisorPinHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<SupervisorPinDto>> Handle(SetSupervisorPinCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpSetSupervisorPin;
        // the fingerprint's fields — the PIN is not one of them (pack §8.1, r4 F-3)
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("userId", _support.UserId.ToString("D")));

        try
        {
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var now = _support.Now();
            var settings = await _repository.FindSettingsAsync(ct) ?? BarcodeSettingsRules.Defaults();
            var existing = await _repository.FindPinAsync(_support.UserId, ct);
            var hash = SupervisorPinHasher.Hash(request.Pin!);
            var pin = new SupervisorPin
            {
                Id = existing?.Id ?? Guid.NewGuid(),
                UserId = _support.UserId,
                UserName = _support.UserName,
                PinHash = hash.Hash,
                Salt = hash.Salt,
                Iterations = hash.Iterations,
                SetAt = now,
                ExpiresAt = now.AddDays(settings.PinValidityDays)
            };
            var answer = new SupervisorPinDto { SetAt = BarcodeSupport.Wire(pin.SetAt), ExpiresAt = BarcodeSupport.Wire(pin.ExpiresAt) };
            var record = _support.Request(op, request.IdempotencyKey, fingerprint, pin.Id, 200, answer, now);

            try
            {
                await _repository.InTransactionAsync(async (session, tx) =>
                {
                    await session.SavePinAsync(pin, tx);
                    await session.InsertRequestAsync(record, tx);
                    return new BarcodeWriteOutcome(1, pin.Id);
                }, ct);
            }
            catch (BarcodeDuplicateException)
            {
                // the twin of this request stored the key first, or a concurrent first PIN of the same user won
                return await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) ?? _support.Conflict<SupervisorPinDto>();
            }

            return Response<SupervisorPinDto>.Success(answer);
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<SupervisorPinDto>();
        }
    }

    private async Task<Response<SupervisorPinDto>?> ReplayAsync(string op, string key, string fingerprint, CancellationToken ct)
    {
        var (earlier, reused) = await _support.EarlierAsync<SupervisorPinDto>(_repository, op, key, fingerprint, ct);
        if (reused is not null) return reused;
        return earlier is null ? null : Response<SupervisorPinDto>.Success(BarcodeSupport.FromStored<SupervisorPinDto>(earlier.ResponseBody), earlier.ResponseStatus);
    }
}
