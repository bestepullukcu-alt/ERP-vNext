using System.Security.Cryptography;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyChannels.Commands;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Handlers.CommandHandlers;

/// <summary>
/// <c>createThirdPartyChannel</c> (pack §4.2, §8.2, §12; AC-4, AC-8, AC-9). Order: the caller's key FIRST; the partner (404); the v1.0 type
/// gate (File / Edi → 422 <c>TPL_CHANNEL_TYPE_NOT_ENABLED</c>); the warehouses inside the partner's; then ONE transaction (channel +
/// idempotency record + central record). A new channel is Open; its inbound key id is generated here and never changes. The command has no
/// member for a secret or a reference — the channel starts with none.
/// </summary>
public sealed class CreateThirdPartyChannelHandler : ThirdPartyChannelCommandHandler, IRequestHandler<CreateThirdPartyChannelCommand, Response<ThirdPartyChannelDto>>
{
    public CreateThirdPartyChannelHandler(IThirdPartyRepository repository, ThirdPartySupport support, IThirdPartySecretResolver secrets)
        : base(repository, support, secrets)
    {
    }

    public async Task<Response<ThirdPartyChannelDto>> Handle(CreateThirdPartyChannelCommand request, CancellationToken ct)
    {
        const string op = ThirdPartyContract.OpCreateChannel;
        var form = request.Form;
        var partnerId = form.PartnerId!.Value;
        var type = Enum.Parse<ThirdPartyChannelType>(form.Type!);
        var name = ThirdPartyChannelRules.Name(form.Name)!;
        var warehouseIds = form.WarehouseIds!;
        var fingerprint = ThirdPartySupport.Fingerprint(("op", op), ("partnerId", partnerId.ToString("D")), ("type", type.ToString()), ("name", name),
            ("warehouseIds", ThirdPartySupport.Ids(warehouseIds)), ("outboundBaseUrl", form.Api?.OutboundBaseUrl?.Trim()), ("authType", form.Api?.AuthType),
            ("timeoutSeconds", form.Api?.TimeoutSeconds is { } seconds ? ThirdPartySupport.Int(seconds) : null));

        try
        {
            if (await Support.ReplayAsync<ThirdPartyChannelDto>(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var partner = await Repository.FindPartnerAsync(partnerId, ct);
            if (partner is null) return Support.NotFound<ThirdPartyChannelDto>();
            if (!ThirdPartyChannelRules.IsEnabled(type))
                return Support.Fail<ThirdPartyChannelDto>(ThirdPartyErrorCodes.ChannelTypeNotEnabled, 422, new Dictionary<string, object?> { ["type"] = type.ToString() });
            if (OutsidePartner(warehouseIds, partner) is { } outside)
                return Support.Invalid<ThirdPartyChannelDto>($"warehouseIds must be warehouses of the partner; {outside:D} is not.");

            var now = Support.Now();
            var channel = new ThirdPartyChannel
            {
                Id = Guid.NewGuid(),
                CreatedAt = now,
                Version = 1,
                PartnerId = partner.Id,
                PartnerCode = partner.PartnerCode,
                Type = type,
                Name = name,
                WarehouseIds = [.. warehouseIds],
                Status = ThirdPartyChannelStatus.Open,
                Api = form.Api is null ? null : new ThirdPartyApiSettings
                {
                    OutboundBaseUrl = form.Api.OutboundBaseUrl!.Trim(),
                    AuthType = Enum.Parse<ThirdPartyAuthType>(form.Api.AuthType!),
                    InboundKeyId = NewInboundKeyId(),
                    TimeoutSeconds = form.Api.TimeoutSeconds!.Value
                },
                CreatedBy = Support.UserId,
                CreatedByName = Support.UserName
            };
            var dto = await DtoAsync(channel, ct);

            try
            {
                if (await Support.SaveAsync(op, request.IdempotencyKey, fingerprint, channel.Id, 201, dto, async (session, tx) =>
                    {
                        await session.InsertChannelAsync(channel, tx);
                        return true;
                    }, ct))
                {
                    return Response<ThirdPartyChannelDto>.Success(dto, 201);
                }
            }
            catch (ThirdPartyDuplicateException ex)
            {
                // the partner already has a channel of that name; a clash of two random inbound key ids is answered as a failed write
                return ex.Index == ThirdPartyUniqueIndex.ChannelName ? NameTaken() : Support.Unavailable<ThirdPartyChannelDto>();
            }

            return await Support.ReplayAsync<ThirdPartyChannelDto>(op, request.IdempotencyKey, fingerprint, ct) ?? Support.Conflict<ThirdPartyChannelDto>();
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return Support.Unavailable<ThirdPartyChannelDto>();
        }
    }
}
