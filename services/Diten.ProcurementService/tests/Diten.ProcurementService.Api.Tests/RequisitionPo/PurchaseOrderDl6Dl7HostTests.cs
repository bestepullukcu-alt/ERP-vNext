using System.Net;
using System.Text.Json;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.RequisitionPo;

/// <summary>
/// MOD-0141 DL-6 (purchase-order update; empty currency 422 on create and update — R-4) + DL-7 (purchase-order approval
/// without a fake workflow id — R-3, audited — R-5) on the REAL host + real Mongo — pack §16 AC-2, AC-3, AC-4, AC-5, AC-11,
/// the R-3 / R-4 criteria, V-5 and F-5.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class PurchaseOrderDl6Dl7HostTests(ProcurementMongoReplicaSet mongo) : RequisitionPoDl67HostBase(mongo)
{
    private static object Line(string item, string qty, string price, string? poLineId = null) =>
        poLineId is null
            ? new { itemId = item, quantity = qty, uomId = "EA", unitPrice = price }
            : new { poLineId, itemId = item, quantity = qty, uomId = "EA", unitPrice = price };

    private static object UpdateBody(params object[] lines) => new { currency = "EUR", lines, sourceSystem = "ERP-X", externalRef = "EXT-1" };

    // ================================================================================================ DL-6 — AC-2, AC-3, F-5
    [Fact]
    public async Task A_new_draft_is_version_0_If_Match_0_replaces_it_keeps_line_ids_recomputes_amounts_and_keeps_supplier_and_requisition()
    {
        var supplier = await SeedSupplierAsync();
        var created = await Data(await Send(A(), "POST", "/api/purchase-orders",
            new { supplierId = supplier, currency = "TRY", lines = new[] { Line("ITEM-1", "1", "10"), Line("ITEM-2", "3", "2") } }, key: Next("po")),
            HttpStatusCode.Created);
        var code = created.GetProperty("poId").GetString()!;
        Assert.Equal(0, created.GetProperty("version").GetInt32());
        var keep = created.GetProperty("lines")[0].GetProperty("poLineId").GetString()!;
        var dropped = created.GetProperty("lines")[1].GetProperty("poLineId").GetString()!;

        var updated = await Data(await Send(A(), "PATCH", $"/api/purchase-orders/{code}",
            UpdateBody(Line("ITEM-1", "4", "2.5", keep), Line("ITEM-3", "2", "0.25")), ifMatch: "0"));
        Assert.Equal(1, updated.GetProperty("version").GetInt32());
        var lines = updated.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal(2, lines.Count);
        Assert.Equal(keep, lines[0].GetProperty("poLineId").GetString());
        Assert.NotEqual(dropped, lines[1].GetProperty("poLineId").GetString());
        Assert.StartsWith("POL-", lines[1].GetProperty("poLineId").GetString());
        Assert.Equal(10m, decimal.Parse(lines[0].GetProperty("lineAmount").GetString()!, System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(0.5m, decimal.Parse(lines[1].GetProperty("lineAmount").GetString()!, System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(10.5m, decimal.Parse(updated.GetProperty("totalAmount").GetString()!, System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(("EUR", supplier), (updated.GetProperty("currency").GetString(), updated.GetProperty("supplierId").GetString()));

        var stored = await StoredPurchaseOrderAsync(code);
        Assert.Equal((1, "EUR", "ERP-X", "EXT-1", supplier, PoStatus.Draft), (stored.Version, stored.Currency, stored.SourceSystem, stored.ExternalRef, stored.SupplierId, stored.Status));
        Assert.DoesNotContain(stored.Lines, l => l.PoLineId == dropped);

        await AssertOutcome(await Send(A(), "PATCH", $"/api/purchase-orders/{code}", UpdateBody(Line("ITEM-1", "9", "9")), ifMatch: "0"), "409 CONCURRENCY_CONFLICT", "stale 0");
        Assert.Equal(1, (await StoredPurchaseOrderAsync(code)).Version);

        var rows = await AuditRowsAsync("UpdatePurchaseOrderCommand");
        Assert.Single(rows);
        Assert.Equal(("Update", "PurchaseOrder", "procurement-requisition-po", stored.Id), (rows[0].Operation, rows[0].EntityType, rows[0].SourceModule, rows[0].EntityId));
    }

    [Fact]
    public async Task A_body_without_requisitionId_keeps_the_link_and_the_same_supplier_and_requisition_are_accepted()
    {
        var order = await SeedPurchaseOrderAsync(requisitionId: "REQ-LINKED");
        await Data(await Send(A(), "PATCH", $"/api/purchase-orders/{order.PoId}", UpdateBody(Line("ITEM-1", "1", "1", "POL-KEEP")), ifMatch: "0"));
        Assert.Equal(("REQ-LINKED", "SUP-SEEDED"), ((await StoredAsync<PurchaseOrder>(PurchaseOrders, order.Id)).RequisitionId, (await StoredAsync<PurchaseOrder>(PurchaseOrders, order.Id)).SupplierId));

        await Data(await Send(A(), "PATCH", $"/api/purchase-orders/{order.PoId}",
            new { supplierId = " SUP-SEEDED ", requisitionId = "REQ-LINKED", currency = "TRY", lines = new[] { Line("ITEM-1", "2", "1") } }, ifMatch: "1"));
        await Data(await Send(A(), "PATCH", $"/api/purchase-orders/{order.PoId}",
            new { supplierId = (string?)null, requisitionId = "  ", currency = "TRY", lines = new[] { Line("ITEM-1", "3", "1") } }, ifMatch: "2"));
        var stored = await StoredAsync<PurchaseOrder>(PurchaseOrders, order.Id);
        Assert.Equal(("REQ-LINKED", "SUP-SEEDED", 3), (stored.RequisitionId, stored.SupplierId, stored.Version));
    }

    public static TheoryData<string, object> Refused => new()
    {
        { "different supplierId", new { supplierId = "SUP-OTHER", currency = "TRY", lines = new[] { Line("ITEM-1", "1", "1") } } },
        { "different requisitionId", new { requisitionId = "REQ-OTHER", currency = "TRY", lines = new[] { Line("ITEM-1", "1", "1") } } },
        { "currency absent", new { lines = new[] { Line("ITEM-1", "1", "1") } } },
        { "currency empty", new { currency = "", lines = new[] { Line("ITEM-1", "1", "1") } } },
        { "currency spaces", new { currency = "   ", lines = new[] { Line("ITEM-1", "1", "1") } } },
        { "no lines", new { currency = "TRY", lines = Array.Empty<object>() } },
        { "zero quantity", new { currency = "TRY", lines = new[] { Line("ITEM-1", "0", "1") } } },
        { "float quantity", new { currency = "TRY", lines = new[] { Line("ITEM-1", "1.0e3", "1") } } },
        { "negative price", new { currency = "TRY", lines = new[] { Line("ITEM-1", "1", "-1") } } },
        { "missing itemId", new { currency = "TRY", lines = new[] { new { quantity = "1", uomId = "EA", unitPrice = "1" } } } },
        { "missing uomId", new { currency = "TRY", lines = new[] { new { itemId = "ITEM-1", quantity = "1", unitPrice = "1" } } } },
        { "poLineId not on the record", new { currency = "TRY", lines = new[] { Line("ITEM-1", "1", "1", "POL-NOPE") } } },
        { "poLineId twice", new { currency = "TRY", lines = new[] { Line("ITEM-1", "1", "1", "POL-KEEP"), Line("ITEM-2", "1", "1", "POL-KEEP") } } }
    };

    [Theory]
    [MemberData(nameof(Refused))]
    public async Task Body_rules_V5_R4_and_F5_answer_422_never_400_and_nothing_changes(string what, object body)
    {
        var order = await SeedPurchaseOrderAsync(requisitionId: "REQ-LINKED");
        await AssertOutcome(await Send(A(), "PATCH", $"/api/purchase-orders/{order.PoId}", body, ifMatch: "0"), "422 VALIDATION_FAILED", what);
        var stored = await StoredAsync<PurchaseOrder>(PurchaseOrders, order.Id);
        Assert.Equal((0, "TRY", "SUP-SEEDED", "REQ-LINKED", 2, "16"), (stored.Version, stored.Currency, stored.SupplierId, stored.RequisitionId, stored.Lines.Count, stored.TotalAmount));
        Assert.Empty(await AuditRowsAsync("UpdatePurchaseOrderCommand"));
    }

    [Theory]
    [InlineData(PoStatus.Approved)]
    [InlineData(PoStatus.Received)]
    [InlineData(PoStatus.Cancelled)]
    public async Task Updating_an_order_that_is_not_a_draft_is_409_INVALID_STATE(PoStatus status)
    {
        var order = await SeedPurchaseOrderAsync(status);
        await AssertOutcome(await Send(A(), "PATCH", $"/api/purchase-orders/{order.PoId}", UpdateBody(Line("ITEM-1", "1", "1")), ifMatch: "0"), "409 INVALID_STATE", status.ToString());
        Assert.Equal((status, 0, "TRY"), ((await StoredAsync<PurchaseOrder>(PurchaseOrders, order.Id)).Status, (await StoredAsync<PurchaseOrder>(PurchaseOrders, order.Id)).Version, (await StoredAsync<PurchaseOrder>(PurchaseOrders, order.Id)).Currency));
    }

    [Fact]
    public async Task If_Match_missing_is_422_stale_is_409_and_order_is_403_404_409_422()
    {
        var order = await SeedPurchaseOrderAsync();
        var path = $"/api/purchase-orders/{order.PoId}";
        await AssertOutcome(await Send(A(), "PATCH", path, UpdateBody(Line("ITEM-1", "1", "1"))), "422 VALIDATION_FAILED", "no If-Match");
        await AssertOutcome(await Send(A(), "PATCH", path, UpdateBody(Line("ITEM-1", "1", "1")), ifMatch: "x1"), "422 VALIDATION_FAILED", "If-Match not an integer");
        await AssertOutcome(await Send(A(), "PATCH", path, UpdateBody(Line("ITEM-1", "1", "1")), ifMatch: "3"), "409 CONCURRENCY_CONFLICT", "stale");

        var invalid = new { currency = "", lines = Array.Empty<object>() };
        await AssertOutcome(await Send(As(UserA, "procurement.purchase-orders.read"), "PATCH", "/api/purchase-orders/PO-NOPE", invalid), "403", "no permission, no record");
        await AssertOutcome(await Send(A(), "PATCH", "/api/purchase-orders/PO-NOPE", invalid), "404 NOT_FOUND", "no record, invalid body");
        var approved = await SeedPurchaseOrderAsync(PoStatus.Approved);
        await AssertOutcome(await Send(A(), "PATCH", $"/api/purchase-orders/{approved.PoId}", invalid), "409 INVALID_STATE", "not draft, invalid body, no If-Match");
        await AssertOutcome(await Send(A(), "PATCH", path, invalid, ifMatch: "0"), "422 VALIDATION_FAILED", "draft, invalid body");
        Assert.Equal(0, (await StoredAsync<PurchaseOrder>(PurchaseOrders, order.Id)).Version);
    }

    [Fact]
    public async Task Update_needs_its_permission_and_another_tenant_company_or_a_deleted_order_is_404()
    {
        var order = await SeedPurchaseOrderAsync();
        var withoutUpdate = As(UserA, PurchaseOrderPermissions.Where(p => p != "procurement.purchase-orders.update").ToArray());
        await AssertOutcome(await Send(withoutUpdate, "PATCH", $"/api/purchase-orders/{order.PoId}", UpdateBody(Line("ITEM-1", "1", "1")), ifMatch: "0"), "403", "without update");
        foreach (var (who, client) in Strangers())
        {
            await AssertOutcome(await Send(client, "PATCH", $"/api/purchase-orders/{order.PoId}", UpdateBody(Line("ITEM-1", "1", "1")), ifMatch: "0"), "404 NOT_FOUND", who);
        }

        Assert.Equal(0, (await StoredAsync<PurchaseOrder>(PurchaseOrders, order.Id)).Version);
        var deleted = await SeedPurchaseOrderAsync(deleted: true);
        await AssertOutcome(await Send(A(), "PATCH", $"/api/purchase-orders/{deleted.PoId}", UpdateBody(Line("ITEM-1", "1", "1")), ifMatch: "0"), "404 NOT_FOUND", "deleted");
        Assert.True((await StoredAsync<PurchaseOrder>(PurchaseOrders, deleted.Id)).IsDeleted);
    }

    // ================================================================================================ DL-6 — R-4 on create
    [Theory]
    [InlineData("absent")]
    [InlineData("empty")]
    [InlineData("spaces")]
    public async Task Creating_an_order_with_an_empty_currency_is_422_VALIDATION_FAILED_not_400_and_writes_nothing(string form)
    {
        var supplier = await SeedSupplierAsync();
        var lines = new[] { Line("ITEM-1", "1", "1") };
        object body = form switch
        {
            "absent" => new { supplierId = supplier, lines },
            "empty" => new { supplierId = supplier, currency = "", lines },
            _ => new { supplierId = supplier, currency = "   ", lines }
        };
        await AssertOutcome(await Send(A(), "POST", "/api/purchase-orders", body, key: Next("po")), "422 VALIDATION_FAILED", form);
        Assert.Equal(0, (await Data(await A().GetAsync("/api/purchase-orders"))).GetProperty("items").GetArrayLength());

        // vacuity: the same request with a currency is created
        await Data(await Send(A(), "POST", "/api/purchase-orders", new { supplierId = supplier, currency = "TRY", lines }, key: Next("po")), HttpStatusCode.Created);
    }

    // ================================================================================================ DL-7 — R-3, R-5
    [Fact]
    public async Task Approving_an_order_writes_no_workflow_id_files_one_audit_row_and_keeps_todays_rules()
    {
        var order = await SeedPurchaseOrderAsync();
        var key = Next("approve");
        var approved = await Data(await Send(A(), "POST", $"/api/purchase-orders/{order.PoId}/approve", key: key));
        Assert.Equal("Approved", approved.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, approved.GetProperty("workflowInstanceId").ValueKind);
        var stored = await StoredAsync<PurchaseOrder>(PurchaseOrders, order.Id);
        Assert.Equal((PoStatus.Approved, (string?)null), (stored.Status, stored.WorkflowInstanceId));

        // consumer slice unchanged (getPurchaseOrder → poId / poLineId / status)
        var read = await Data(await A().GetAsync($"/api/purchase-orders/{order.PoId}"));
        Assert.Equal((order.PoId, "POL-KEEP", "Approved"), (read.GetProperty("poId").GetString(), read.GetProperty("lines")[0].GetProperty("poLineId").GetString(), read.GetProperty("status").GetString()));

        await Data(await Send(A(), "POST", $"/api/purchase-orders/{order.PoId}/approve", key: key));   // replay → as it is
        await AssertOutcome(await Send(A(), "POST", $"/api/purchase-orders/{order.PoId}/approve", key: Next("approve")), "409 INVALID_STATE", "approve again");
        var rows = await AuditRowsAsync("ApprovePurchaseOrderCommand");
        Assert.Single(rows);
        Assert.Equal(("LifecycleTransition", "PurchaseOrder", "procurement-requisition-po", order.Id), (rows[0].Operation, rows[0].EntityType, rows[0].SourceModule, rows[0].EntityId));

        var draft = await SeedPurchaseOrderAsync();
        await AssertOutcome(await Send(As(UserA, "procurement.purchase-orders.read"), "POST", $"/api/purchase-orders/{draft.PoId}/approve"), "403", "no approve permission");
        foreach (var (who, client) in Strangers())
        {
            await AssertOutcome(await Send(client, "POST", $"/api/purchase-orders/{draft.PoId}/approve"), "404 NOT_FOUND", who);
        }

        var deleted = await SeedPurchaseOrderAsync(deleted: true);
        await AssertOutcome(await Send(A(), "POST", $"/api/purchase-orders/{deleted.PoId}/approve"), "404 NOT_FOUND", "deleted");
        var stillDeleted = await StoredAsync<PurchaseOrder>(PurchaseOrders, deleted.Id);
        Assert.Equal((true, PoStatus.Draft), (stillDeleted.IsDeleted, stillDeleted.Status));
    }
}
