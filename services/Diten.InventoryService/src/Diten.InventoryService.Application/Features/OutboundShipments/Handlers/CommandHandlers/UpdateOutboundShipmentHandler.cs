using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.OutboundShipments.Commands;
using Diten.InventoryService.Application.Features.OutboundShipments.Services;
using Diten.InventoryService.Application.Features.Warehouse;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Application.Features.Warehouse.Services;
using Diten.InventoryService.Domain.Warehouse.Entities;
using Diten.InventoryService.Domain.Warehouse.Enums;
using Diten.InventoryService.Domain.Warehouse.Repositories;
using Diten.InventoryService.Domain.Warehouse.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.OutboundShipments.Handlers.CommandHandlers;

/// <summary>
/// <c>updateOutboundShipment</c> (pack §8.18 state × command table, §12, §21; AC-73). Order: the request shape (400); the caller's key on this
/// outbound + operation (replay 200 + the current outbound / 400 another body) BEFORE If-Match (WMS draft §1 rule 5–6); the outbound (an
/// internal state, another company or tenant → 404 <c>UNKNOWN_OUTBOUND</c>); <c>ReadyToShip</c> / <c>Shipped</c> → 409
/// <c>WMS_OUTBOUND_IMMUTABLE</c>; <c>Cancelled</c> → 409 <c>WMS_INVALID_TRANSITION</c>; a stale If-Match → 409 <c>WMS_CONFLICT</c>; then one CAS
/// write with the <c>Updated</c> key event (before / after of order ref and note; the ship-to only as a "changed" mark — KVKK).
/// <para>MOD-0178-FU01 DL-2 (pack §8.5, r3 F-7 / F-8): the CRM link is checked AFTER every local check above (a locally refused update never
/// calls CRM) and only when the sent <c>customerRef</c> differs from the stored one (GUID equality — a letter-case difference is no change);
/// the event carries only a <c>customerRefChanged</c> mark, never the id.</para>
/// </summary>
public sealed class UpdateOutboundShipmentHandler : IRequestHandler<UpdateOutboundShipmentCommand, Response<OutboundShipmentViewDto>>
{
    private readonly IOutboundShipmentRepository _outbounds;
    private readonly OutboundShipmentReads _reads;
    private readonly WarehouseSupport _support;
    private readonly IWarehouseCustomerDirectory _customers;

    public UpdateOutboundShipmentHandler(IOutboundShipmentRepository outbounds, OutboundShipmentReads reads, WarehouseSupport support,
        IWarehouseCustomerDirectory customers)
    {
        _customers = customers;
        _outbounds = outbounds;
        _reads = reads;
        _support = support;
    }

    public async Task<Response<OutboundShipmentViewDto>> Handle(UpdateOutboundShipmentCommand request, CancellationToken ct)
    {
        var change = request.Change;
        if (!change.HasOrderRef && !change.HasShipTo && !change.HasNote && change.CustomerRef is null && !change.RemoveCustomerRef && change.CustomerAddressId is null)
            return WarehouseSupport.Invalid<OutboundShipmentViewDto>("Send at least one of orderRef, shipTo, note, customerRef, removeCustomerRef.");
        if (change.CustomerRef is not null && change.RemoveCustomerRef)
            return WarehouseSupport.Invalid<OutboundShipmentViewDto>("Send either customerRef or removeCustomerRef, not both.");
        if (OutboundAllocationPlanner.CustomerLinkError(change.CustomerRef, change.CustomerAddressId) is { } link)
            return WarehouseSupport.Invalid<OutboundShipmentViewDto>(link);
        if (change.OrderRef is { Length: > OutboundAllocationRules.MaxOrderRefLength }) return WarehouseSupport.Invalid<OutboundShipmentViewDto>("orderRef must be at most 100 characters.");
        if (change.Note is { Length: > OutboundAllocationRules.MaxNoteLength }) return WarehouseSupport.Invalid<OutboundShipmentViewDto>("note must be at most 1000 characters.");
        if (change.HasShipTo)
        {
            if (change.ShipTo is null) return WarehouseSupport.Invalid<OutboundShipmentViewDto>("shipTo cannot be removed.");
            if (OutboundAllocationPlanner.AddressError(change.ShipTo) is { } address) return WarehouseSupport.Invalid<OutboundShipmentViewDto>(address);
        }

        var s = change.ShipTo;
        var fingerprint = Fingerprint(request.OutboundId, change);
        if (await ReplayAsync(request, fingerprint, ct) is { } replay) return replay;

        var outbound = await _reads.FindVisibleAsync(request.OutboundId, ct);
        if (outbound is null) return OutboundShipmentReads.UnknownOutbound<OutboundShipmentViewDto>();
        if (outbound.Status is OutboundStatus.ReadyToShip or OutboundStatus.Shipped)
        {
            return WarehouseSupport.Fail<OutboundShipmentViewDto>(WarehouseErrorCodes.OutboundImmutable,
                "A ready-to-ship outbound does not change any more.", 409, new Dictionary<string, object?> { ["status"] = outbound.Status.ToString() });
        }

        if (outbound.Status == OutboundStatus.Cancelled)
        {
            return WarehouseSupport.Fail<OutboundShipmentViewDto>(WarehouseErrorCodes.InvalidTransition, "A cancelled outbound cannot be edited.", 409);
        }

        if (outbound.Version != request.ExpectedVersion) return WarehouseSupport.Conflict<OutboundShipmentViewDto>();

        // ── FU01 DL-2: only a NEW account is checked (F-8: the stored one, in any letter case, is not asked again — an address change inside a
        //    deactivated account still saves); removeCustomerRef and an update without customerRef never call CRM
        if (change.CustomerRef is { } customerRef && customerRef != outbound.CustomerRef
            && CreateOutboundShipmentHandler.CustomerRefusal<OutboundShipmentViewDto>(await _customers.ValidateAsync(customerRef, ct)) is { } customer)
            return customer;

        var now = _support.Now();
        var copy = outbound.Copy();
        if (change.HasOrderRef) copy.OrderRef = WarehouseSupport.Trimmed(change.OrderRef);
        if (change.HasNote) copy.Note = WarehouseSupport.Trimmed(change.Note);
        if (change.HasShipTo) copy.ShipTo = CreateOutboundShipmentHandler.Address(s!);
        if (change.CustomerRef is { } linked)
        {
            // the pair: a sent customerRef replaces both — an absent customerAddressId clears the stored one (pack §8.5 item 1)
            copy.CustomerRef = linked;
            copy.CustomerAddressId = WarehouseSupport.Trimmed(change.CustomerAddressId);
        }
        else if (change.RemoveCustomerRef)
        {
            copy.CustomerRef = null;
            copy.CustomerAddressId = null;
        }

        copy.Version = outbound.Version + 1;
        copy.UpdatedAt = now;
        copy.UpdatedBy = _support.UserId;
        copy.UpdatedByName = _support.ActorName;
        var data = new Dictionary<string, string?>
        {
            ["orderRefBefore"] = outbound.OrderRef, ["orderRefAfter"] = copy.OrderRef,
            ["noteBefore"] = outbound.Note, ["noteAfter"] = copy.Note,
            ["shipToChanged"] = outbound.ShipTo.SameAs(copy.ShipTo) ? "false" : "true"
        };
        // FU01 DL-2 (pack §8.5 item 5): a mark only when the account or its address id changed — never the value (AC-20)
        if (copy.CustomerRef != outbound.CustomerRef || copy.CustomerAddressId != outbound.CustomerAddressId) data["customerRefChanged"] = "true";
        var updated = _reads.NewEvent(copy, OutboundEventKind.Updated, now, data, request.IdempotencyKey, WarehouseContract.OpUpdateOutboundShipment, fingerprint);

        WarehouseWriteOutcome outcome;
        try
        {
            outcome = await _outbounds.InTransactionAsync(async (session, tx) =>
            {
                if (!await session.ReplaceOutboundAsync(copy, outbound.Version, tx)) return WarehouseWriteOutcome.None;
                await session.InsertEventsAsync([updated], tx);
                return new WarehouseWriteOutcome(1, copy.Id);
            }, ct);
        }
        catch (OutboundDuplicateException)
        {
            outcome = WarehouseWriteOutcome.None; // a concurrent twin committed its key event
        }

        if (outcome.Affected > 0) return Response<OutboundShipmentViewDto>.Success(await _reads.ViewAsync(copy, ct));
        return await ReplayAsync(request, fingerprint, ct) ?? WarehouseSupport.Conflict<OutboundShipmentViewDto>();
    }

    /// <summary>
    /// §8.1: operation + outbound + the sent members. The FU01 DL-2 members (the CRM link, its removal, the ship-to code / name members) enter
    /// only when sent, so a body without them keeps its pre-FU01 fingerprint.
    /// </summary>
    public static string Fingerprint(Guid outboundId, UpdateOutboundShipmentInput change)
    {
        var fields = new List<(string Name, string? Value)>
        {
            ("op", WarehouseContract.OpUpdateOutboundShipment), ("outboundId", outboundId.ToString("D")),
            ("orderRef", change.HasOrderRef ? "1:" + WarehouseSupport.Trimmed(change.OrderRef) : null), ("note", change.HasNote ? "1:" + WarehouseSupport.Trimmed(change.Note) : null),
            ("shipTo", CreateOutboundShipmentHandler.ShipToPrint(change.ShipTo))
        };
        if (change.CustomerRef is { } customerRef) fields.Add(("customerRef", customerRef.ToString("D")));
        if (change.CustomerAddressId is { } addressId) fields.Add(("customerAddressId", addressId.Trim()));
        if (change.RemoveCustomerRef) fields.Add(("removeCustomerRef", "true"));
        return WarehouseSupport.Fingerprint([.. fields]);
    }

    private async Task<Response<OutboundShipmentViewDto>?> ReplayAsync(UpdateOutboundShipmentCommand request, string fingerprint, CancellationToken ct)
    {
        var earlier = await _outbounds.FindKeyEventAsync(request.OutboundId, _support.UserId, WarehouseContract.OpUpdateOutboundShipment, request.IdempotencyKey, ct);
        if (earlier is null) return null;
        if (earlier.RequestFingerprint != fingerprint) return WarehouseSupport.KeyReused<OutboundShipmentViewDto>();
        var current = await _reads.FindVisibleAsync(request.OutboundId, ct);
        return current is null
            ? OutboundShipmentReads.UnknownOutbound<OutboundShipmentViewDto>()
            : Response<OutboundShipmentViewDto>.Success(await _reads.ViewAsync(current, ct));
    }
}
