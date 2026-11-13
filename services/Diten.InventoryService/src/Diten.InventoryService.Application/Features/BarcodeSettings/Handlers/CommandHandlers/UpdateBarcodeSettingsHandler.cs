using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeSettings.Commands;
using Diten.InventoryService.Domain.Barcode.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeSettings.Handlers.CommandHandlers;

/// <summary>
/// <c>updateBarcodeSettings</c> (pack §4.4, §12; AC-22, AC-27; its own Tier-3 key <c>settings.configure</c>). The key answers first; then
/// If-Match — the first write creates the record with <c>W/"0"</c>, a later one is a compare-and-set on the setting's version (stale → 409
/// <c>BARCODE_CONFLICT</c>). The setting and the idempotency record are one transaction. The thresholds take effect at the next read: device
/// health, the PIN limits and the PIN validity are computed from the setting, never stored on the records they judge (AC-21).
/// </summary>
public sealed class UpdateBarcodeSettingsHandler : IRequestHandler<UpdateBarcodeSettingsCommand, Response<BarcodeSettingsDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public UpdateBarcodeSettingsHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<BarcodeSettingsDto>> Handle(UpdateBarcodeSettingsCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpUpdateBarcodeSettings;
        var input = request.Settings;
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("silentDeviceHours", BarcodeSupport.Int(input.SilentDeviceHours)),
            ("lowBatteryPercent", BarcodeSupport.Int(input.LowBatteryPercent)), ("pinMaxAttempts", BarcodeSupport.Int(input.PinMaxAttempts)),
            ("pinLockMinutes", BarcodeSupport.Int(input.PinLockMinutes)), ("pinValidityDays", BarcodeSupport.Int(input.PinValidityDays)),
            ("scanSessionMaxMinutes", BarcodeSupport.Int(input.ScanSessionMaxMinutes)));

        try
        {
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var stored = await _repository.FindSettingsAsync(ct);
            if ((stored?.Version ?? 0) != request.ExpectedVersion) return _support.Conflict<BarcodeSettingsDto>();

            var now = _support.Now();
            var next = new Domain.Barcode.Entities.BarcodeSettings
            {
                Id = stored?.Id ?? Guid.NewGuid(),
                CreatedAt = stored?.CreatedAt ?? now,
                UpdatedAt = stored is null ? null : now,
                Version = (stored?.Version ?? 0) + 1,
                SilentDeviceHours = input.SilentDeviceHours,
                LowBatteryPercent = input.LowBatteryPercent,
                PinMaxAttempts = input.PinMaxAttempts,
                PinLockMinutes = input.PinLockMinutes,
                PinValidityDays = input.PinValidityDays,
                ScanSessionMaxMinutes = input.ScanSessionMaxMinutes
            };
            var answer = BarcodeSettingsReads.Dto(next);
            var record = _support.Request(op, request.IdempotencyKey, fingerprint, next.Id, 200, answer, now);

            var written = false;
            try
            {
                var outcome = await _repository.InTransactionAsync(async (session, tx) =>
                {
                    if (stored is null) await session.InsertSettingsAsync(next, tx);
                    else if (!await session.UpdateSettingsAsync(next, stored.Version, tx)) return new BarcodeWriteOutcome(0, next.Id);
                    await session.InsertRequestAsync(record, tx);
                    return new BarcodeWriteOutcome(1, next.Id);
                }, ct);
                written = outcome.Affected == 1;
            }
            catch (BarcodeDuplicateException ex) when (ex.Index is BarcodeUniqueIndex.Settings or BarcodeUniqueIndex.CommandRequest)
            {
                // a concurrent first write created the record, or a concurrent twin stored the key first
            }

            if (written) return Response<BarcodeSettingsDto>.Success(answer);
            return await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) ?? _support.Conflict<BarcodeSettingsDto>();
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<BarcodeSettingsDto>();
        }
    }

    private async Task<Response<BarcodeSettingsDto>?> ReplayAsync(string op, string key, string fingerprint, CancellationToken ct)
    {
        var (earlier, reused) = await _support.EarlierAsync<BarcodeSettingsDto>(_repository, op, key, fingerprint, ct);
        if (reused is not null) return reused;
        return earlier is null
            ? null
            : Response<BarcodeSettingsDto>.Success(BarcodeSupport.FromStored<BarcodeSettingsDto>(earlier.ResponseBody), earlier.ResponseStatus);
    }
}
