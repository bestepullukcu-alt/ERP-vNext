using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeSettings.Commands;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeSettings.Handlers.CommandHandlers;

/// <summary>
/// <c>updateBarcodeSettings</c> (pack §4.4, §12; AC-22, AC-27; its own Tier-3 key <c>settings.configure</c>). The key answers first; then
/// If-Match — the first write creates the record with <c>W/"0"</c>, a later one is a compare-and-set on the setting's version (stale → 409
/// <c>BARCODE_CONFLICT</c>). The setting and the idempotency record are one transaction. The thresholds take effect at the next read: device
/// health, the PIN limits and the PIN validity are computed from the setting, never stored on the records they judge (AC-21).
/// <para>DL-3 (pack §4.4, Q-9 = A; draft §3.9): <c>scanRequiredWarehouseIds</c> is optional — not sent keeps the stored list, sent writes the
/// whole list (distinct, sorted). Each must be the company's ACTIVE warehouse in LOCATION (read only, after If-Match) — otherwise 422
/// <c>UNKNOWN_LOCATION</c> (<c>details.locationId</c>, the first one that fails) and nothing is written; LOCATION unreadable → 503.</para>
/// </summary>
public sealed class UpdateBarcodeSettingsHandler : IRequestHandler<UpdateBarcodeSettingsCommand, Response<BarcodeSettingsDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;
    private readonly BarcodeChecks _checks;

    public UpdateBarcodeSettingsHandler(IBarcodeRepository repository, BarcodeSupport support, BarcodeChecks checks)
    {
        _repository = repository;
        _support = support;
        _checks = checks;
    }

    public async Task<Response<BarcodeSettingsDto>> Handle(UpdateBarcodeSettingsCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpUpdateBarcodeSettings;
        var input = request.Settings;
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("silentDeviceHours", BarcodeSupport.Int(input.SilentDeviceHours)),
            ("lowBatteryPercent", BarcodeSupport.Int(input.LowBatteryPercent)), ("pinMaxAttempts", BarcodeSupport.Int(input.PinMaxAttempts)),
            ("pinLockMinutes", BarcodeSupport.Int(input.PinLockMinutes)), ("pinValidityDays", BarcodeSupport.Int(input.PinValidityDays)),
            ("scanSessionMaxMinutes", BarcodeSupport.Int(input.ScanSessionMaxMinutes)),
            ("scanRequiredWarehouseIds", input.ScanRequiredWarehouseIds is { } sent
                ? string.Join(',', BarcodeSettingsRules.NormalWarehouseList(sent).Select(id => id.ToString("D")))
                : null));

        try
        {
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var stored = await _repository.FindSettingsAsync(ct);
            if ((stored?.Version ?? 0) != request.ExpectedVersion) return _support.Conflict<BarcodeSettingsDto>();

            // DL-3: every scan-required warehouse is the company's ACTIVE warehouse (LOCATION, read only)
            var scanRequired = input.ScanRequiredWarehouseIds is { } list
                ? BarcodeSettingsRules.NormalWarehouseList(list)
                : BarcodeSettingsRules.NormalWarehouseList(stored?.ScanRequiredWarehouseIds ?? []);
            if (input.ScanRequiredWarehouseIds is not null)
            {
                foreach (var warehouseId in scanRequired)
                {
                    if ((await _checks.WarehouseAsync<BarcodeSettingsDto>(warehouseId, ct)).Refusal is { } refusal) return refusal;
                }
            }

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
                ScanSessionMaxMinutes = input.ScanSessionMaxMinutes,
                ScanRequiredWarehouseIds = scanRequired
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
