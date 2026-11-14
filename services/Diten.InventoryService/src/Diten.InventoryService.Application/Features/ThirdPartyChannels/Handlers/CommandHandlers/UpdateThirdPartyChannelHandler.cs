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
/// <c>updateThirdPartyChannel</c> (pack §4.2, §12; AC-8, AC-9): name, warehouses and the secret-free API settings. The key answers first;
/// then existence (404), If-Match (409), the warehouses inside the partner's and the name (409). The type, the inbound key id, the secret
/// references and the technical signal members are not written here.
/// </summary>
public sealed class UpdateThirdPartyChannelHandler : ThirdPartyChannelCommandHandler, IRequestHandler<UpdateThirdPartyChannelCommand, Response<ThirdPartyChannelDto>>
{
    public UpdateThirdPartyChannelHandler(IThirdPartyRepository repository, ThirdPartySupport support, IThirdPartySecretResolver secrets)
        : base(repository, support, secrets)
    {
    }

    public async Task<Response<ThirdPartyChannelDto>> Handle(UpdateThirdPartyChannelCommand request, CancellationToken ct)
    {
        const string op = ThirdPartyContract.OpUpdateChannel;
        var form = request.Form;
        var name = ThirdPartyChannelRules.Name(form.Name)!;
        var warehouseIds = form.WarehouseIds!;
        var api = form.Api!;
        var fingerprint = ThirdPartySupport.Fingerprint(("op", op), ("channelId", request.ChannelId.ToString("D")), ("name", name),
            ("warehouseIds", ThirdPartySupport.Ids(warehouseIds)), ("outboundBaseUrl", api.OutboundBaseUrl!.Trim()), ("authType", api.AuthType),
            ("timeoutSeconds", ThirdPartySupport.Int(api.TimeoutSeconds!.Value)));

        try
        {
            if (await Support.ReplayAsync<ThirdPartyChannelDto>(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var channel = await Repository.FindChannelAsync(request.ChannelId, ct);
            if (channel is null) return Support.NotFound<ThirdPartyChannelDto>();
            if (channel.Version != request.ExpectedVersion) return Support.Conflict<ThirdPartyChannelDto>();
            if (channel.Api is null) return Support.InvalidState<ThirdPartyChannelDto>(channel.Type.ToString());

            var partner = await Repository.FindPartnerAsync(channel.PartnerId, ct);
            if (partner is null) return Support.NotFound<ThirdPartyChannelDto>();
            if (OutsidePartner(warehouseIds, partner) is { } outside)
                return Support.Invalid<ThirdPartyChannelDto>($"warehouseIds must be warehouses of the partner; {outside:D} is not.");

            var expected = channel.Version;
            channel.Name = name;
            channel.WarehouseIds = [.. warehouseIds];
            channel.Api.OutboundBaseUrl = api.OutboundBaseUrl.Trim();
            channel.Api.AuthType = Enum.Parse<ThirdPartyAuthType>(api.AuthType!);
            channel.Api.TimeoutSeconds = api.TimeoutSeconds.Value;
            channel.UpdatedAt = Support.Now();
            channel.Version = expected + 1;
            return await SaveChangeAsync(op, request.IdempotencyKey, fingerprint, channel, expected, ct);
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return Support.Unavailable<ThirdPartyChannelDto>();
        }
    }
}
