using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Ports;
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
/// <c>recordScan</c> (pack §8.3 — the order is binding; AC-7, AC-9 … AC-17, AC-30): (1) the device IDENTITY gate (403, nothing written);
/// (2) the body's shape (400); (3) the caller's key — a replay returns the first answer and writes nothing, BEFORE the device's state is
/// looked at (a device blocked after the first request does not turn its replay into a new <c>DEVICE_BLOCKED</c> event); (4) the device's
/// state — a Pending / Blocked / wrong-warehouse device's scan IS written, rejected; (5) the session belongs to its first event's user (422);
/// (6) the work exists for the company and is of the scan's warehouse (404, nothing written); (7) parse → resolve → compare; (8) the event
/// and the central record in ONE transaction. A scan result is never an HTTP error: the answer is 201 with the outcome in the body. A
/// dependency that cannot be read → 503, no event, no central record.
/// </summary>
public sealed class RecordScanHandler : IRequestHandler<RecordScanCommand, Response<ScanResultDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;
    private readonly DeviceGate _gate;
    private readonly IScanContextReader _reader;
    private readonly ScanVerifier _verifier;
    private readonly BarcodeChecks _checks;

    public RecordScanHandler(IBarcodeRepository repository, BarcodeSupport support, DeviceGate gate, IScanContextReader reader, ScanVerifier verifier,
        BarcodeChecks checks)
    {
        _repository = repository;
        _support = support;
        _gate = gate;
        _reader = reader;
        _verifier = verifier;
        _checks = checks;
    }

    public async Task<Response<ScanResultDto>> Handle(RecordScanCommand request, CancellationToken ct)
    {
        try
        {
            // (1) who is the device
            var device = await _gate.AuthenticateAsync(request.Credentials, ct);
            if (device is null) return _support.DeviceKeyInvalid<ScanResultDto>();

            // (2) shape
            if (request.BodyError is not null || request.Scan is null || request.IdempotencyKey is null)
                return _support.Invalid<ScanResultDto>(request.BodyError ?? "The body is required.");
            if (RecordScanValidator.Error(request.Scan) is { } shape) return _support.Invalid<ScanResultDto>(shape);

            var input = request.Scan;
            var warehouseId = input.WarehouseId!.Value;
            var context = new ScanContext
            {
                Kind = Enum.Parse<ScanContextKind>(input.ContextKind!),
                RefId = input.RefId,
                LineRef = BarcodeSupport.Trimmed(input.LineRef),
                Step = Enum.Parse<ScanStep>(input.Step!)
            };
            var source = Enum.Parse<ScanSource>(input.Source!);
            var manual = source == ScanSource.Manual
                ? new ScanManual { ReasonCode = Enum.Parse<ManualReasonCode>(input.ManualReasonCode!), Note = BarcodeSupport.Trimmed(input.ManualNote) }
                : null;
            var capturedAt = RecordScanValidator.CapturedAt(input.CapturedAt);
            var fingerprint = BarcodeSupport.Fingerprint(("op", BarcodeContract.OpRecordScan), ("sessionId", input.SessionId?.ToString("D")),
                ("warehouseId", warehouseId.ToString("D")), ("source", source.ToString()), ("rawValue", input.RawValue), ("kind", context.Kind.ToString()),
                ("refId", context.RefId?.ToString("D")), ("lineRef", context.LineRef), ("step", context.Step.ToString()),
                ("manualReason", manual?.ReasonCode.ToString()), ("manualNote", manual?.Note), ("capturedAt", BarcodeSupport.Wire(capturedAt)));

            // (3) the key — before the device's state
            if (await ReplayAsync(request.IdempotencyKey, fingerprint, warehouseId, ct) is { } replay) return replay;

            var now = _support.Now();
            ScanVerification verification;
            if (ScanContextRules.Device(context.Kind, device.Status, device.WarehouseId, warehouseId) is { } deviceVerdict)
            {
                // (4) the device may not scan here: the scan is written as a rejected event (the trail of a blocked device's attempts)
                verification = new ScanVerification(deviceVerdict, ScanVerifier.Parse(input.RawValue!, now), new ScanResolved(), false, null);
            }
            else
            {
                // (5) the session's owner
                if (input.SessionId is { } sessionId && await _repository.SessionHasOtherUserAsync(sessionId, _support.UserId, ct))
                    return _support.Fail<ScanResultDto>(BarcodeErrorCodes.SessionInvalid, 422);

                // (6) the work (a Query's "work" is its warehouse)
                ScanWork? work = null;
                if (ScanContextRules.NeedsWork(context.Kind))
                {
                    work = await _reader.WorkAsync(context.Kind, context.RefId!.Value, ct);
                    if (work is null || work.WarehouseId != warehouseId) return _support.Fail<ScanResultDto>(BarcodeErrorCodes.ContextNotFound, 404);
                }
                else
                {
                    var (_, warehouseRefusal) = await _checks.WarehouseAsync<ScanResultDto>(warehouseId, ct);
                    // an unknown warehouse, or another company's: 422 UNKNOWN_LOCATION (CT decision 2026-11-13); LOCATION unreadable: 503
                    if (warehouseRefusal is not null) return warehouseRefusal;
                }

                // (7) parse → resolve → compare
                verification = await _verifier.VerifyAsync(work, context, warehouseId, input.SessionId, input.RawValue!, now, ct);
            }

            var scan = new ScanEvent
            {
                Id = Guid.NewGuid(),
                CreatedAt = now,
                SessionId = input.SessionId,
                DeviceId = device.Id,
                DeviceNumber = device.Number,
                DeviceName = device.Name,
                WarehouseId = warehouseId,
                UserId = _support.UserId,
                UserName = _support.UserName,
                Source = source,
                RawValue = input.RawValue!, // unchanged — GS and symbology identifier included (AC-10)
                Parsed = verification.Parsed,
                Resolved = verification.Resolved,
                Context = context,
                Outcome = verification.Verdict.Outcome,
                ReasonCode = verification.Verdict.ReasonCode,
                Overridable = verification.Verdict.Overridable,
                Manual = manual,
                FoundStock = verification.FoundStock,
                ReceivedAt = now,
                CapturedAt = capturedAt,
                IdempotencyKey = request.IdempotencyKey,
                RequestFingerprint = fingerprint,
                CorrelationId = _support.CorrelationId
            };
            var answer = Answer(scan, _support.Text(ScanVerifier.MessageKey(verification.Verdict, verification.FoundStock, context.Kind)), null);
            // the stored answer is what a replay returns: no quantity — a Query's summary is computed again at replay time
            scan.ResponseBody = BarcodeSupport.ToStored(answer);

            try
            {
                // (8) the event and the central record commit together
                await _repository.InTransactionAsync(async (session, tx) =>
                {
                    await session.InsertScanEventAsync(scan, tx);
                    return new BarcodeWriteOutcome(1, scan.Id);
                }, ct);
            }
            catch (BarcodeDuplicateException ex) when (ex.Index == BarcodeUniqueIndex.ScanKey)
            {
                // a concurrent twin of this request committed first
                return await ReplayAsync(request.IdempotencyKey, fingerprint, warehouseId, ct) ?? _support.KeyReused<ScanResultDto>();
            }

            // every scan is also a sign of life: the heartbeat members, never the version
            await _repository.TouchDeviceAsync(device.Id, new ScanDeviceHeartbeat(now, _support.UserId, _support.UserName, null, null), ct);
            return Response<ScanResultDto>.Success(answer with { Query = verification.Query }, 201);
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<ScanResultDto>();
        }
    }

    /// <summary>null = the key was not used; otherwise the first answer (201) — or 400 when the key carried another body.</summary>
    private async Task<Response<ScanResultDto>?> ReplayAsync(string key, string fingerprint, Guid warehouseId, CancellationToken ct)
    {
        var earlier = await _repository.FindScanByKeyAsync(_support.UserId, key, ct);
        if (earlier is null) return null;
        if (earlier.RequestFingerprint != fingerprint) return _support.KeyReused<ScanResultDto>();
        var stored = BarcodeSupport.FromStored<ScanResultDto>(earlier.ResponseBody);
        var query = earlier is { Context.Kind: ScanContextKind.Query, Outcome: ScanOutcome.Accepted }
            ? await _verifier.QuerySummaryAsync(earlier.Resolved, warehouseId, _support.Now(), ct)
            : null;
        // the message is produced again in the language of THIS request (CT decision 2026-11-13): codes and ids are the first answer's
        var message = _support.Text(ScanVerifier.MessageKey(new ScanVerdict(earlier.Outcome, earlier.ReasonCode, earlier.Overridable), earlier.FoundStock,
            earlier.Context.Kind));
        return Response<ScanResultDto>.Success(stored with { Message = message, Query = query }, 201);
    }

    private static ScanResultDto Answer(ScanEvent scan, string message, ScanQuerySummaryDto? query) => new()
    {
        ScanId = scan.Id.ToString("D"),
        Outcome = scan.Outcome.ToString(),
        ReasonCode = scan.ReasonCode,
        Overridable = scan.Overridable,
        Message = message,
        Parsed = BarcodeScanReads.Parsed(scan.Parsed),
        Resolved = BarcodeScanReads.Resolved(scan.Resolved),
        FoundStock = scan.FoundStock ? true : null,
        Query = query
    };
}
