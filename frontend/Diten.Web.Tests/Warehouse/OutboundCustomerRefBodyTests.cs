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
/// and serialized as the Gateway call does (<see cref="InventoryGatewayClient.Json"/>). Each body is checked, as it is, against the frozen
/// WMS-BUNDLE 1.3.0 request schema that defines these members (the CT contract step, AC-21).
/// </summary>
public sealed class OutboundCustomerRefBodyTests
{
    private static readonly WebContractSchemas.ContractFile Wms = new("wms-bundle.openapi.yaml", _ => new Dictionary<string, JsonNode>());

    /// <summary>The DL-2 request members (WMS-BUNDLE 1.3.0).</summary>
    private static readonly string[] LinkMembers = ["customerRef", "customerAddressId", "removeCustomerRef"];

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

    private static void AssertFrozenValid(string schema, JsonObject wire)
    {
        var errors = Wms.Validate(schema, wire.ToJsonString());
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
        AssertFrozenValid("CreateOutboundShipmentRequest", wire);

        var preview = Wire(OutboundShipmentsController.CreateBody(Model(Account), requireShipTo: false)!);
        Assert.Equal(Account, preview["customerRef"]!.GetValue<string>());
        Assert.False(preview.ContainsKey("customerAddressId"));
        AssertFrozenValid("PreviewOutboundAllocationRequest", preview);
    }

    [Fact]
    public void A_hand_entered_recipient_sends_no_link_member_at_all()
    {
        var wire = Wire(OutboundShipmentsController.CreateBody(Model(" ", ""), requireShipTo: true)!);
        Assert.All(LinkMembers, m => Assert.False(wire.ContainsKey(m), m));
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
        AssertFrozenValid("UpdateOutboundShipmentRequest", linkWire);

        var remove = Wire(Edit("""{"removeCustomerRef":true}""")!);
        Assert.True(remove["removeCustomerRef"]!.GetValue<bool>());
        Assert.Single(remove);
        remove["idempotencyKey"] = "6f1c2a8e-1b7d-4c55-9a43-0d6b8f1e2c3a";
        AssertFrozenValid("UpdateOutboundShipmentRequest", remove);

        Assert.Null(Edit($$"""{"customerRef":"{{Account}}","removeCustomerRef":true}"""));
        Assert.Null(Edit("""{"customerAddressId":"primary"}"""));
        Assert.Null(Edit("""{"removeCustomerRef":false}"""));
        Assert.Null(Edit("""{"customerRef":null}"""));
    }

    /// <summary>
    /// WMS-BUNDLE 1.3.0 (AC-21) names the link members on the request schemas: a body valid but for one member is accepted with a well-formed
    /// value and refused with JSON null (rule 4), a wrong type or an empty / over-long address id — so the full-body checks above are not vacuous.
    /// </summary>
    [Fact]
    public void The_contract_names_the_link_members_and_refuses_null()
    {
        var create = OutboundShipmentsController.CreateBody(Model(), requireShipTo: true)!;
        create["idempotencyKey"] = "6f1c2a8e-1b7d-4c55-9a43-0d6b8f1e2c3a";
        var update = new JsonObject { ["idempotencyKey"] = "6f1c2a8e-1b7d-4c55-9a43-0d6b8f1e2c3a", ["note"] = "x" };
        Assert.Empty(Wms.Validate("CreateOutboundShipmentRequest", Wire(create).ToJsonString()));
        Assert.Empty(Wms.Validate("UpdateOutboundShipmentRequest", update.ToJsonString()));

        var cases = new (string Schema, string Member, JsonNode Good, JsonNode?[] Bad)[]
        {
            ("CreateOutboundShipmentRequest", "customerRef", JsonValue.Create(Account), [null, JsonValue.Create("not-a-uuid"), JsonValue.Create(1)]),
            ("CreateOutboundShipmentRequest", "customerAddressId", JsonValue.Create("primary"), [null, JsonValue.Create(""), JsonValue.Create(new string('a', 101))]),
            ("PreviewOutboundAllocationRequest", "customerRef", JsonValue.Create(Account), [null, JsonValue.Create("not-a-uuid")]),
            ("PreviewOutboundAllocationRequest", "customerAddressId", JsonValue.Create("primary"), [null]),
            ("UpdateOutboundShipmentRequest", "customerRef", JsonValue.Create(Account), [null, JsonValue.Create("not-a-uuid")]),
            ("UpdateOutboundShipmentRequest", "customerAddressId", JsonValue.Create("branch-2"), [null, JsonValue.Create("")]),
            ("UpdateOutboundShipmentRequest", "removeCustomerRef", JsonValue.Create(true), [null, JsonValue.Create("true")])
        };
        foreach (var (schema, member, good, bad) in cases)
        {
            JsonObject Body()
            {
                if (schema == "UpdateOutboundShipmentRequest") return JsonNode.Parse(update.ToJsonString())!.AsObject();
                var body = Wire(create);
                if (schema == "PreviewOutboundAllocationRequest") body.Remove("idempotencyKey");
                return body;
            }

            var ok = Body();
            ok[member] = good.DeepClone();
            Assert.True(Wms.Validate(schema, ok.ToJsonString()).Count == 0, $"{schema}.{member} = {good.ToJsonString()} refused");
            foreach (var value in bad)
            {
                var wire = Body();
                wire[member] = value?.DeepClone();
                Assert.True(Wms.Validate(schema, wire.ToJsonString()).Count > 0, $"{schema}.{member} = {value?.ToJsonString() ?? "null"} accepted");
            }
        }
    }
}
