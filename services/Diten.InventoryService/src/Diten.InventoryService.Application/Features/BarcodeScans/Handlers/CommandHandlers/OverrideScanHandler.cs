using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeScans.Commands;
using Diten.InventoryService.Application.Features.BarcodeScans.Validators;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Handlers.CommandHandlers;

/// <summary>
/// <c>overrideScan</c> (pack §8.5 — the check order is BINDING; AC-18, AC-19): (1) the device identity (403); (2) shape (400); (3) the key —
/// a successful override's replay is its first answer, not a 409, and no PIN is evaluated; (4) the event is the CALLER's own (else 404);
/// (5) its result can be overridden at all (else 422 <c>BARCODE_OVERRIDE_NOT_ALLOWED</c>, even with a right PIN); (6) the supervisor is not
/// the user who scanned (422); (7) it is not overridden yet (409); (8) the supervisor has a valid PIN (422); (9) the PIN is not locked (423);
/// (10) the PIN — a wrong one raises the counter atomically and answers 422, the one reaching the limit sets the lock and answers 423;
/// (11) a right one writes the override, the idempotency record and the central record in ONE transaction. Every check that needs no PIN
/// comes before the PIN, so a PIN can only be tried — and a supervisor only be locked — on the caller's own, overridable, not yet overridden
/// event. The counter and the attempt trail are written OUTSIDE the transaction: they stay although the command answers 422 / 423. The
/// answers carry no attempt count and no remaining tries; the PIN is in no fingerprint, record, log or trace.
/// </summary>
public sealed class OverrideScanHandler : IRequestHandler<OverrideScanCommand, Response<ScanOverrideResultDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;
    private readonly DeviceGate _gate;

    public OverrideScanHandler(IBarcodeRepository repository, BarcodeSupport support, DeviceGate gate)
    {
        _repository = repository;
        _support = support;
        _gate = gate;
    }

    public async Task<Response<ScanOverrideResultDto>> Handle(OverrideScanCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpOverrideScan;
        try
        {
            // (1) the device
            var device = await _gate.AuthenticateAsync(request.Credentials, ct);
            if (device is null) return _support.DeviceKeyInvalid<ScanOverrideResultDto>();

            // (2) shape
            if (request.BodyError is not null || request.Override is null || request.IdempotencyKey is null)
                return _support.Invalid<ScanOverrideResultDto>(request.BodyError ?? "The body is required.");
            if (OverrideScanValidator.Error(request.Override) is { } shape) return _support.Invalid<ScanOverrideResultDto>(shape);

            var supervisorId = request.Override.SupervisorUserId!.Value;
            var note = BarcodeSupport.Trimmed(request.Override.Note);
            // the fingerprint's fields — the PIN is not one of them (pack §8.1, r4 F-3)
            var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("scanId", request.ScanId.ToString("D")), ("supervisorUserId", supervisorId.ToString("D")),
                ("note", note));

            // (3) the key, before existence and uniqueness
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            // (4) the caller's own event
            var scan = await _repository.FindScanAsync(request.ScanId, ct);
            if (scan is null || scan.UserId != _support.UserId) return _support.Fail<ScanOverrideResultDto>(BarcodeErrorCodes.ScanNotFound, 404);

            // (5) a result that can be overridden — the event carries the matrix's verdict of its own time; the matrix is asked again
            if (!scan.Overridable || !ScanContextRules.IsOverridable(scan.Context.Kind, scan.Outcome, scan.ReasonCode))
                return _support.Fail<ScanOverrideResultDto>(BarcodeErrorCodes.OverrideNotAllowed, 422);

            // (6) not one's own supervisor
            if (supervisorId == scan.UserId) return _support.Fail<ScanOverrideResultDto>(BarcodeErrorCodes.OverrideSelf, 422);

            // (7) not overridden yet
            if (await _repository.FindOverrideAsync(scan.Id, ct) is not null) return _support.Fail<ScanOverrideResultDto>(BarcodeErrorCodes.AlreadyOverridden, 409);

            // (8) the supervisor's PIN exists and has not expired
            var now = _support.Now();
            var pin = await _repository.FindPinAsync(supervisorId, ct);
            if (pin is null || !SupervisorPinRules.IsValidAt(pin.ExpiresAt, now)) return _support.Fail<ScanOverrideResultDto>(BarcodeErrorCodes.PinNotSet, 422);

            // (9) the lock — before the PIN is looked at (a right PIN is also refused while locked)
            if (SupervisorPinRules.IsLockedAt(pin.LockedUntil, now))
            {
                await _repository.InsertAttemptAsync(Attempt(scan, device, pin, OverrideAttemptResult.Locked, pin.FailedAttempts, pin.LockedUntil, now), ct);
                return Locked(pin.LockedUntil!.Value);
            }

            // (10) the PIN. A try is RESERVED first — atomically, against the record as it is NOW, not as it was read above: only while
            // it is not locked and a try is left. So N concurrent requests get at most PinMaxAttempts evaluations (CT FIX-01 O-1).
            var settings = await _repository.FindSettingsAsync(ct) ?? BarcodeSettingsRules.Defaults();
            var reserved = await _repository.ReservePinAttemptAsync(supervisorId, settings.PinMaxAttempts, now, ct);
            if (reserved is not { } failures)
            {
                // locked since the read above, or every try is taken by requests in flight: no evaluation — the lock stands (or is set now)
                return await LockAsync(scan, device, pin, settings, settings.PinMaxAttempts, now, ct);
            }

            if (!SupervisorPinHasher.Verify(pin, request.Override.Pin!))
            {
                if (failures < settings.PinMaxAttempts)
                {
                    await _repository.InsertAttemptAsync(Attempt(scan, device, pin, OverrideAttemptResult.PinInvalid, failures, null, now), ct);
                    return _support.Fail<ScanOverrideResultDto>(BarcodeErrorCodes.PinInvalid, 422);
                }

                return await LockAsync(scan, device, pin, settings, failures, now, ct);
            }

            // (11) the override
            var scanOverride = new ScanOverride
            {
                Id = Guid.NewGuid(),
                CreatedAt = now,
                ScanId = scan.Id,
                OverriddenReasonCode = scan.ReasonCode!,
                SupervisorUserId = supervisorId,
                SupervisorName = pin.UserName,
                DeviceId = device.Id,
                ApprovedAt = now,
                Note = note,
                RequestedBy = _support.UserId
            };
            var answer = new ScanOverrideResultDto
            {
                ScanId = scan.Id.ToString("D"),
                Override = BarcodeScanReads.Override(scanOverride),
                Message = _support.Text("Scan.Overridden", pin.UserName)
            };
            var record = _support.Request(op, request.IdempotencyKey, fingerprint, scan.Id, 201, answer, now);

            try
            {
                var outcome = await _repository.InTransactionAsync(async (session, tx) =>
                {
                    // the lock is verified AGAIN, in the override's own transaction: a lock set since the try was reserved refuses the write
                    if (!await session.ClearPinAttemptsIfUnlockedAsync(supervisorId, now, tx)) return new BarcodeWriteOutcome(0, scan.Id);
                    await session.InsertOverrideAsync(scanOverride, tx);
                    await session.InsertRequestAsync(record, tx);
                    return new BarcodeWriteOutcome(1, scan.Id);
                }, ct);
                if (outcome.Affected == 0) return await LockAsync(scan, device, pin, settings, settings.PinMaxAttempts, now, ct);
            }
            catch (BarcodeDuplicateException ex)
            {
                // the twin of this request stored the key first → its answer; another request overrode the event first → 409
                if (ex.Index == BarcodeUniqueIndex.CommandRequest && await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } twin) return twin;
                return _support.Fail<ScanOverrideResultDto>(BarcodeErrorCodes.AlreadyOverridden, 409);
            }

            return Response<ScanOverrideResultDto>.Success(answer, 201);
        }
        catch (BarcodeStoreUnavailableException)
        {
            // also: an attempt trail that could not be written — no try without its trail
            return _support.Unavailable<ScanOverrideResultDto>();
        }
    }

    private async Task<Response<ScanOverrideResultDto>?> ReplayAsync(string op, string key, string fingerprint, CancellationToken ct)
    {
        var (earlier, reused) = await _support.EarlierAsync<ScanOverrideResultDto>(_repository, op, key, fingerprint, ct);
        if (reused is not null) return reused;
        if (earlier is null) return null;
        // the first answer; its message is produced again in the language of THIS request (CT decision 2026-11-13)
        var stored = BarcodeSupport.FromStored<ScanOverrideResultDto>(earlier.ResponseBody);
        return Response<ScanOverrideResultDto>.Success(stored with { Message = _support.Text("Scan.Overridden", stored.Override.SupervisorName) }, earlier.ResponseStatus);
    }

    /// <summary>
    /// No try is left: the lock is set by ONE conditional write (it matches only while the counter stands at the limit) — or it already
    /// stands. The try is trailed (<c>LockSet</c> when this request set the lock, <c>Locked</c> otherwise) and answered 423.
    /// </summary>
    private async Task<Response<ScanOverrideResultDto>> LockAsync(ScanEvent scan, ScanDevice device, SupervisorPin pin, Domain.Barcode.Entities.BarcodeSettings settings,
        int failures, DateTimeOffset now, CancellationToken ct)
    {
        var lockedUntil = now.AddMinutes(settings.PinLockMinutes);
        var set = await _repository.LockPinAsync(pin.UserId, settings.PinMaxAttempts, lockedUntil, ct);
        if (!set) lockedUntil = (await _repository.FindPinAsync(pin.UserId, ct))?.LockedUntil ?? lockedUntil; // a concurrent try set it
        await _repository.InsertAttemptAsync(Attempt(scan, device, pin, set ? OverrideAttemptResult.LockSet : OverrideAttemptResult.Locked, failures, lockedUntil, now), ct);
        return Locked(lockedUntil);
    }

    /// <summary>423: the body says until when — and nothing about how many tries there were or are left.</summary>
    private Response<ScanOverrideResultDto> Locked(DateTimeOffset lockedUntil)
        => _support.Fail<ScanOverrideResultDto>(BarcodeErrorCodes.PinLocked, 423,
            new Dictionary<string, object?> { ["lockedUntil"] = BarcodeSupport.Wire(lockedUntil) });

    private ScanOverrideAttempt Attempt(ScanEvent scan, ScanDevice device, SupervisorPin pin, OverrideAttemptResult result, int failedAttemptsAfter,
        DateTimeOffset? lockedUntil, DateTimeOffset at) => new()
    {
        Id = Guid.NewGuid(),
        CreatedAt = at,
        ScanId = scan.Id,
        DeviceId = device.Id,
        DeviceNumber = device.Number,
        AttemptedBy = _support.UserId,
        AttemptedByName = _support.UserName,
        SupervisorUserId = pin.UserId,
        SupervisorName = pin.UserName,
        Result = result,
        FailedAttemptsAfter = failedAttemptsAfter,
        LockedUntil = lockedUntil,
        At = at
    };
}
