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
/// The shared skeleton of the channel commands (draft §1 rules 6–8; pack §8.1, §8.5): the caller's idempotency record answers first; a
/// keyed write that loses its compare-and-set or hits the request index re-reads the key before answering 409. No command here reads,
/// writes or answers a secret value — a channel answer says only whether a secret is set.
/// </summary>
public abstract class ThirdPartyChannelCommandHandler
{
    protected ThirdPartyChannelCommandHandler(IThirdPartyRepository repository, ThirdPartySupport support, IThirdPartySecretResolver secrets)
    {
        Repository = repository;
        Support = support;
        Secrets = secrets;
    }

    protected IThirdPartyRepository Repository { get; }

    protected ThirdPartySupport Support { get; }

    protected IThirdPartySecretResolver Secrets { get; }

    protected Task<ThirdPartyChannelDto> DtoAsync(ThirdPartyChannel channel, CancellationToken ct) => ThirdPartyChannelReads.DtoAsync(channel, Secrets, ct);

    /// <summary>A new inbound key id: 26 random characters of the Crockford alphabet (pack §4.2 — server-generated, immutable; not a secret).</summary>
    protected static string NewInboundKeyId()
        => string.Create(ThirdPartyChannelRules.InboundKeyIdLength, 0, static (span, _) =>
        {
            for (var i = 0; i < span.Length; i++)
                span[i] = ThirdPartyChannelRules.InboundKeyIdAlphabet[RandomNumberGenerator.GetInt32(ThirdPartyChannelRules.InboundKeyIdAlphabet.Length)];
        });

    protected Response<ThirdPartyChannelDto> NameTaken() => Support.Fail<ThirdPartyChannelDto>(ThirdPartyErrorCodes.ChannelNameTaken, 409);

    /// <summary>A channel serves a subset of its partner's warehouses (pack §4.2); the first id outside it, or null.</summary>
    protected static Guid? OutsidePartner(IReadOnlyList<Guid> warehouseIds, ThirdPartyPartner partner)
    {
        foreach (var id in warehouseIds)
        {
            if (!partner.WarehouseIds.Contains(id)) return id;
        }

        return null;
    }

    /// <summary>Writes the changed channel (compare-and-set) with the idempotency record in ONE transaction and answers it.</summary>
    protected async Task<Response<ThirdPartyChannelDto>> SaveChangeAsync(string op, string key, string fingerprint, ThirdPartyChannel changed, int expectedVersion,
        CancellationToken ct)
    {
        var dto = await DtoAsync(changed, ct);
        bool written;
        try
        {
            written = await Support.SaveAsync(op, key, fingerprint, changed.Id, 200, dto, (session, tx) => session.UpdateChannelAsync(changed, expectedVersion, tx), ct);
        }
        catch (ThirdPartyDuplicateException ex) when (ex.Index == ThirdPartyUniqueIndex.ChannelName)
        {
            return NameTaken();
        }

        if (written) return Response<ThirdPartyChannelDto>.Success(dto);
        return await Support.ReplayAsync<ThirdPartyChannelDto>(op, key, fingerprint, ct) ?? Support.Conflict<ThirdPartyChannelDto>();
    }

    /// <summary>The shared body of close / open: the reason first (400), the key, existence, If-Match, the state machine, the write.</summary>
    protected async Task<Response<ThirdPartyChannelDto>> TransitionAsync(string op, Guid channelId, string? rawReason, string key, int expectedVersion,
        Func<ThirdPartyChannelStatus, bool> allowed, ThirdPartyChannelStatus target, CancellationToken ct)
    {
        if (ThirdPartyPartnerRules.Reason(rawReason) is not { } reason)
            return Support.Invalid<ThirdPartyChannelDto>($"reason must be {ThirdPartyPartnerRules.MinReasonLength}-{ThirdPartyPartnerRules.MaxReasonLength} characters.");
        var fingerprint = ThirdPartySupport.Fingerprint(("op", op), ("channelId", channelId.ToString("D")), ("reason", reason));

        try
        {
            if (await Support.ReplayAsync<ThirdPartyChannelDto>(op, key, fingerprint, ct) is { } replay) return replay;

            var channel = await Repository.FindChannelAsync(channelId, ct);
            if (channel is null) return Support.NotFound<ThirdPartyChannelDto>();
            if (channel.Version != expectedVersion) return Support.Conflict<ThirdPartyChannelDto>();
            if (!allowed(channel.Status)) return Support.InvalidState<ThirdPartyChannelDto>(channel.Status.ToString());

            var now = Support.Now();
            channel.Status = target;
            channel.StatusReason = reason;
            channel.StatusChangedAt = now;
            channel.StatusChangedBy = Support.UserId;
            channel.UpdatedAt = now;
            channel.Version = expectedVersion + 1;
            return await SaveChangeAsync(op, key, fingerprint, channel, expectedVersion, ct);
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return Support.Unavailable<ThirdPartyChannelDto>();
        }
    }
}
