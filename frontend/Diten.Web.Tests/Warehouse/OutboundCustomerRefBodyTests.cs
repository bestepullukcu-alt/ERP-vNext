using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.Web.Controllers;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Warehouse;
using Diten.Web.Tests.Contracts;
using Xunit;

namespace Diten.Web.Tests.Warehouse;

/// <summary>
/// MOD-0178-FU01 DL-2 (WP-0178-FU01-DL2 §1 / §4, pack §5 "DL-2" Web line) — the Web proxy only passes the CRM link through (no picker — DL-3):
/// <c>customerRef</c> / <c>customerAddressId</c> on create and preview, <c>customerRef</c> + <c>customerAddressId</c> or <c>removeCustomerRef</c>
/// on edit, built by the PRODUCTION builders (<see cref="OutboundShipmentsController.CreateBody"/>, <see cref="OutboundShipmentsController.EditBody"/>)
/// and serialized as the Gateway call does (<see cref="InventoryGatewayClient.Json"/>). The frozen WMS-BUNDLE does not name these members yet (the
/// CT contract step writes them, AC-21): each body is checked against the frozen request schema with exactly <see cref="Pending"/> taken out, and
/// <see cref="The_contract_does_not_name_the_pending_request_members_yet"/> turns red the day it does — then the list goes.
/// </summary>
public sealed class OutboundCustomerRefBodyTests
{
    private static readonly WebContractSchemas.ContractFile Wms = new("wms-bundle.openapi.yaml", _ => new Dictionary<string, JsonNode>());

    /// <summary>The DL-2 request members the CT step has not published yet.</summary>
    private static readonly string[] Pending = ["customerRef", "customerAddressId", "removeCustomerRef"];

    private const string Account = "3c9a1f2e-7b4d-4e61-9a2c-5d8e0f1a2b3c";

    private static OutboundWriteRequest Model(string? customerRef = null, string? customerAddressId = null) => new()
    {
        IdempotencyKey = "6f1c2a8e-1b7d-4c55-9a43-0d6b8f1e2c3a",
        WarehouseId = "11111111-1111-4111-8111-111111111111",
        ShipTo = new OutboundAddressRequest { Name = "Ada Hastanesi — Depo", Country = "tr", City = "İstanbul" },
        Lines = [new OutboundLineRequest { OrderLineId = "1", ItemId = "33333333-3333-4333-8333-333333333333", SkuId = "44444444-4444-4444-8444-444444444444",
            SkuLevel = "Lsku", UomId = "EA", Quantity = "2" }],
        CustomerRef = customerRef,
        CustomerAddressId = customerAddressId
    };

    private static JsonObject Wire(Dictionary<string, object?> body) => JsonNode.Parse(JsonSerializer.Serialize(body, InventoryGatewayClient.Json))!.AsObject();

    private static void AssertFrozenValidWithoutPending(string schema, JsonObject wire)
    {
        var stripped = JsonNode.Parse(wire.ToJsonString())!.AsObject();
        foreach (var member in Pending)
        {
            if (stripped[member] is JsonValue v && (v.TryGetValue<string>(out _) || v.TryGetValue<bool>(out _))) stripped.Remove(member);
        }

        var errors = Wms.Validate(schema, stripped.ToJsonString());
        Assert.True(errors.Count == 0, $"{schema}: {string.Join("; ", errors)}\n{wire.ToJsonString()}");
    }

    [Fact]
    public void The_create_and_preview_bodies_pass_the_link_through_canonical_and_trimmed()
    {
        var create = OutboundShipmentsController.CreateBody(Model(Account.ToUpperInvariant(), "  primary "), requireShipTo: true);
        Assert.NotNull(create);
        create!["idempotencyKey"] = "6f1c2a8e-1b7d-4c55-9a43-0d6b8f1e2c3a";
        var wire = Wire(create);
        Assert.Equal(Account, wire["customerRef"]!.GetValue<string>());
        Assert.Equal("primary", wire["customerAddressId"]!.GetValue<string>());
        AssertFrozenValidWithoutPending("CreateOutboundShipmentRequest", wire);

        var preview = Wire(OutboundShipmentsController.CreateBody(Model(Account), requireShipTo: false)!);
        Assert.Equal(Account, preview["customerRef"]!.GetValue<string>());
        Assert.False(preview.ContainsKey("customerAddressId"));
        AssertFrozenValidWithoutPending("PreviewOutboundAllocationRequest", preview);
    }

    [Fact]
    public void A_hand_entered_recipient_sends_no_link_member_at_all()
    {
        var wire = Wire(OutboundShipmentsController.CreateBody(Model(" ", ""), requireShipTo: true)!);
        Assert.All(Pending, m => Assert.False(wire.ContainsKey(m), m));
    }

    [Theory]
    [InlineData(null, "primary")]          // an address id without its account (pack §8.5 item 1 → the service's 400 too)
    [InlineData("not-a-uuid", null)]
    public void A_link_outside_the_contract_shape_is_refused_by_the_proxy(string? customerRef, string? customerAddressId)
        => Assert.Null(OutboundShipmentsController.CreateBody(Model(customerRef, customerAddressId), requireShipTo: true));

    [Fact]
    public void A_too_long_address_id_is_refused_by_the_proxy()
        => Assert.Null(OutboundShipmentsController.CreateBody(Model(Account, new string('a', 101)), requireShipTo: true));

    [Fact]
    public void The_edit_body_carries_a_new_link_or_its_removal_never_both()
    {
        static Dictionary<string, object?>? Edit(string json) => OutboundShipmentsController.EditBody(JsonDocument.Parse(json).RootElement);

        var link = Edit($$"""{"customerRef":"{{Account.ToUpperInvariant()}}","customerAddressId":"branch-2","note":"x"}""");
        Assert.NotNull(link);
        var linkWire = Wire(link!);
        Assert.Equal(Account, linkWire["customerRef"]!.GetValue<string>());
        Assert.Equal("branch-2", linkWire["customerAddressId"]!.GetValue<string>());
        linkWire["idempotencyKey"] = "6f1c2a8e-1b7d-4c55-9a43-0d6b8f1e2c3a";
        AssertFrozenValidWithoutPending("UpdateOutboundShipmentRequest", linkWire);

        var remove = Wire(Edit("""{"removeCustomerRef":true}""")!);
        Assert.True(remove["removeCustomerRef"]!.GetValue<bool>());
        Assert.Single(remove);

        Assert.Null(Edit($$"""{"customerRef":"{{Account}}","removeCustomerRef":true}"""));
        Assert.Null(Edit("""{"customerAddressId":"primary"}"""));
        Assert.Null(Edit("""{"removeCustomerRef":false}"""));
        Assert.Null(Edit("""{"customerRef":null}"""));
    }

    /// <summary>The tripwire of <see cref="Pending"/> (same rule as the service suite's <c>WmsContractPendingDl2</c>).</summary>
    [Fact]
    public void The_contract_does_not_name_the_pending_request_members_yet()
    {
        // a body that is valid but for ONE pending member is refused by the frozen schema today (so the strip above is not vacuous); the day the
        // CT step adds the member, the schema accepts it and this test turns red
        var create = OutboundShipmentsController.CreateBody(Model(), requireShipTo: true)!;
        create["idempotencyKey"] = "6f1c2a8e-1b7d-4c55-9a43-0d6b8f1e2c3a";
        Assert.Empty(Wms.Validate("CreateOutboundShipmentRequest", Wire(create).ToJsonString()));
        foreach (var (member, value) in new (string, JsonNode)[] { ("customerRef", JsonValue.Create(Account)), ("customerAddressId", JsonValue.Create("primary")) })
        {
            var wire = Wire(create);
            wire[member] = value;
            Assert.True(Wms.Validate("CreateOutboundShipmentRequest", wire.ToJsonString()).Count > 0, $"the frozen create schema names '{member}' now");
        }

        var update = new JsonObject { ["idempotencyKey"] = "6f1c2a8e-1b7d-4c55-9a43-0d6b8f1e2c3a", ["note"] = "x" };
        Assert.Empty(Wms.Validate("UpdateOutboundShipmentRequest", update.ToJsonString()));
        foreach (var member in Pending)
        {
            var wire = JsonNode.Parse(update.ToJsonString())!.AsObject();
            wire[member] = member == "removeCustomerRef" ? JsonValue.Create(true) : JsonValue.Create(Account);
            Assert.True(Wms.Validate("UpdateOutboundShipmentRequest", wire.ToJsonString()).Count > 0, $"the frozen update schema names '{member}' now");
        }
    }
}
