using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using Diten.InventoryService.Application.Features.ScanDevices.Validators;
using Diten.InventoryService.Domain.Barcode.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.ScanDevices.Handlers.CommandHandlers;

/// <summary>
/// <c>recordDeviceHeartbeat</c> (pack §8.2, §21 İ2; AC-20). The device identity gate first (403), then the body's shape (400). The write is
/// ONE atomic <c>$set</c> of the heartbeat members on the device — no transaction, no version change, no If-Match (a header that arrives is
/// ignored), no idempotency record, and therefore no central record (nothing is enlisted). The path's device must be the header's device.
/// </summary>
public sealed class RecordDeviceHeartbeatHandler : IRequestHandler<RecordDeviceHeartbeatCommand, Response<DeviceHeartbeatDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;
    private readonly DeviceGate _gate;

    public RecordDeviceHeartbeatHandler(IBarcodeRepository repository, BarcodeSupport support, DeviceGate gate)
    {
        _repository = repository;
        _support = support;
        _gate = gate;
    }

    public async Task<Response<DeviceHeartbeatDto>> Handle(RecordDeviceHeartbeatCommand request, CancellationToken ct)
    {
        try
        {
            var device = await _gate.AuthenticateAsync(request.Credentials, ct);
            if (device is null || device.Id != request.DeviceId) return _support.DeviceKeyInvalid<DeviceHeartbeatDto>();

            if (request.BodyError is not null || request.Heartbeat is null) return _support.Invalid<DeviceHeartbeatDto>(request.BodyError ?? "The body is required.");
            if (RecordDeviceHeartbeatValidator.Error(request.Heartbeat) is { } shape) return _support.Invalid<DeviceHeartbeatDto>(shape);

            var now = _support.Now();
            var after = await _repository.TouchDeviceAsync(device.Id,
                new ScanDeviceHeartbeat(now, _support.UserId, _support.UserName, request.Heartbeat.AppVersion!.Trim(), request.Heartbeat.BatteryPercent), ct);
            if (after is null) return _support.DeviceKeyInvalid<DeviceHeartbeatDto>();

            return Response<DeviceHeartbeatDto>.Success(new DeviceHeartbeatDto
            {
                DeviceId = after.Id.ToString("D"),
                Status = after.Status.ToString(),
                LastSeenAt = BarcodeSupport.Wire(after.LastSeenAt ?? now)
            });
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<DeviceHeartbeatDto>();
        }
    }
}
