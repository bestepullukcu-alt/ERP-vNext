using System.Net;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.RequisitionPo;

/// <summary>
/// MOD-0141 DL-6 (requisition update) + DL-7 (requisition approve / reject, submit trail) on the REAL host + real Mongo —
/// pack §16 AC-1, AC-3, AC-4, AC-5, AC-6…AC-11, R-2, M-2 and the 403 → 404 → 409 → 422 order (§8, CT kararı 2026-11-30).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class RequisitionDl6Dl7HostTests(ProcurementMongoReplicaSet mongo) : RequisitionPoDl67HostBase(mongo)
{
    private static object Lines(params (string Item, string Qty, string Uom)[] lines) =>
        lines.Select(l => new { itemId = l.Item, quantity = l.Qty, uomId = l.Uom }).ToArray();

    private static object UpdateBody(string justification = "updated") => new
    {
        lines = Lines(("ITEM-9", "7.5", "KG"), ("ITEM-8", "2", "EA")),
        justification
    };

    private async Task<string> CreateViaApiAsync()
    {
        var created = await Data(await Send(A(), "POST", "/api/requisitions",
            new { lines = Lines(("ITEM-1", "1", "EA")), justification = "new" }, key: Next("create")), HttpStatusCode.Created);
        return created.GetProperty("requisitionId").GetString()!;
    }

    // ================================================================================================ DL-6 — AC-1, AC-3
    [Fact]
    public async Task A_new_draft_is_born_with_version_0_If_Match_0_updates_it_to_1_and_the_same_version_again_is_409()
    {
        var code = await CreateViaApiAsync();
        Assert.Equal(0, (await Data(await A().GetAsync($"/api/requisitions/{code}"))).GetProperty("version").GetInt32());

        var updated = await Data(await Send(A(), "PATCH", $"/api/requisitions/{code}", UpdateBody(), ifMatch: "0"));
        Assert.Equal(1, updated.GetProperty("version").GetInt32());
        Assert.Equal("updated", updated.GetProperty("justification").GetString());
        Assert.Equal(["ITEM-9", "ITEM-8"], updated.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("itemId").GetString()).ToArray());

        var stored = await StoredRequisitionAsync(code);
        Assert.Equal(1, stored.Version);
        Assert.Equal("7.5", stored.Lines[0].Quantity);
        Assert.Equal(RequisitionStatus.Draft, stored.Status);

        // the same (now stale) version → 409 CONCURRENCY_CONFLICT, nothing written
        await AssertOutcome(await Send(A(), "PATCH", $"/api/requisitions/{code}", UpdateBody("second"), ifMatch: "0"), "409 CONCURRENCY_CONFLICT", "stale 0");
        Assert.Equal("updated", (await StoredRequisitionAsync(code)).Justification);
        Assert.Equal(1, (await StoredRequisitionAsync(code)).Version);

        // the current version (quoted form tolerated) → 200 and 2
        var again = await Data(await Send(A(), "PATCH", $"/api/requisitions/{code}", UpdateBody("third"), ifMatch: "\"1\""));
        Assert.Equal(2, again.GetProperty("version").GetInt32());

        // AC-11: one central-audit row per successful update, none for the refused one
        Assert.Equal(2, (await AuditRowsAsync("UpdateRequisitionCommand")).Count);
        var row = (await AuditRowsAsync("UpdateRequisitionCommand"))[0];
        Assert.Equal(("Update", "Requisition", "procurement-requisition-po", "MasterData"), (row.Operation, row.EntityType, row.SourceModule, row.Category));
        Assert.Equal(stored.Id, row.EntityId);
    }

    [Theory]
    [InlineData(RequisitionStatus.Submitted)]
    [InlineData(RequisitionStatus.Approved)]
    [InlineData(RequisitionStatus.Rejected)]
    public async Task Updating_a_requisition_that_is_not_a_draft_is_409_INVALID_STATE_and_changes_nothing(RequisitionStatus status)
    {
        var record = await SeedRequisitionAsync(status, submittedBy: UserB.ToString("D"));
        await AssertOutcome(await Send(A(), "PATCH", $"/api/requisitions/{record.RequisitionId}", UpdateBody(), ifMatch: "0"), "409 INVALID_STATE", status.ToString());
        var stored = await StoredAsync<Requisition>(Requisitions, record.Id);
        Assert.Equal((0, "seeded", status), (stored.Version, stored.Justification, stored.Status));
        Assert.Empty(await AuditRowsAsync("UpdateRequisitionCommand"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("1.5")]
    public async Task A_missing_or_non_integer_If_Match_is_422_VALIDATION_FAILED(string? ifMatch)
    {
        var record = await SeedRequisitionAsync();
        await AssertOutcome(await Send(A(), "PATCH", $"/api/requisitions/{record.RequisitionId}", UpdateBody(), ifMatch: ifMatch), "422 VALIDATION_FAILED", $"If-Match '{ifMatch}'");
        Assert.Equal(0, (await StoredAsync<Requisition>(Requisitions, record.Id)).Version);
    }

    [Fact]
    public async Task A_stale_If_Match_is_409_CONCURRENCY_CONFLICT_and_the_record_is_unchanged()
    {
        var record = await SeedRequisitionAsync();
        await AssertOutcome(await Send(A(), "PATCH", $"/api/requisitions/{record.RequisitionId}", UpdateBody(), ifMatch: "5"), "409 CONCURRENCY_CONFLICT", "stale 5");
        var stored = await StoredAsync<Requisition>(Requisitions, record.Id);
        Assert.Equal((0, "seeded"), (stored.Version, stored.Justification));
    }

    // ================================================================================================ DL-6 — AC-4
    public static TheoryData<string, object> InvalidBodies => new()
    {
        { "no lines", new { lines = Array.Empty<object>(), justification = "x" } },
        { "lines null", new { justification = "x" } },
        { "zero quantity", new { lines = Lines(("ITEM-1", "0", "EA")) } },
        { "negative quantity", new { lines = Lines(("ITEM-1", "-2", "EA")) } },
        { "float quantity", new { lines = Lines(("ITEM-1", "1.0e3", "EA")) } },
        { "missing itemId", new { lines = new[] { new { quantity = "1", uomId = "EA" } } } },
        { "missing uomId", new { lines = new[] { new { itemId = "ITEM-1", quantity = "1" } } } },
        { "missing quantity", new { lines = new[] { new { itemId = "ITEM-1", uomId = "EA" } } } }
    };

    [Theory]
    [MemberData(nameof(InvalidBodies))]
    public async Task The_create_body_rules_answer_422_on_update_never_400_and_nothing_is_written(string what, object body)
    {
        var record = await SeedRequisitionAsync();
        await AssertOutcome(await Send(A(), "PATCH", $"/api/requisitions/{record.RequisitionId}", body, ifMatch: "0"), "422 VALIDATION_FAILED", what);
        var stored = await StoredAsync<Requisition>(Requisitions, record.Id);
        Assert.Equal((0, "seeded", "ITEM-1"), (stored.Version, stored.Justification, stored.Lines.Single().ItemId));
    }

    // ================================================================================================ DL-6 — AC-5
    [Fact]
    public async Task Update_needs_its_permission_and_another_tenant_company_or_a_deleted_record_is_404()
    {
        var record = await SeedRequisitionAsync();
        var withoutUpdate = As(UserA, RequisitionPermissions.Where(p => p != "procurement.requisitions.update").ToArray());
        await AssertOutcome(await Send(withoutUpdate, "PATCH", $"/api/requisitions/{record.RequisitionId}", UpdateBody(), ifMatch: "0"), "403", "without update");

        foreach (var (who, client) in Strangers())
        {
            await AssertOutcome(await Send(client, "PATCH", $"/api/requisitions/{record.RequisitionId}", UpdateBody(), ifMatch: "0"), "404 NOT_FOUND", who);
        }

        Assert.Equal((0, "seeded"), ((await StoredAsync<Requisition>(Requisitions, record.Id)).Version, (await StoredAsync<Requisition>(Requisitions, record.Id)).Justification));

        var deleted = await SeedRequisitionAsync(deleted: true);
        await AssertOutcome(await Send(A(), "PATCH", $"/api/requisitions/{deleted.RequisitionId}", UpdateBody(), ifMatch: "0"), "404 NOT_FOUND", "deleted");
        var stillDeleted = await StoredAsync<Requisition>(Requisitions, deleted.Id);
        Assert.True(stillDeleted.IsDeleted);
        Assert.Equal("seeded", stillDeleted.Justification);
    }

    // ============================================================================== DL-6 / DL-7 — order 403 → 404 → 409 → 422
    [Fact]
    public async Task Update_order_is_403_then_404_then_409_then_422()
    {
        var none = As(UserA, "procurement.requisitions.read");
        var invalid = new { lines = Array.Empty<object>() };
        await AssertOutcome(await Send(none, "PATCH", "/api/requisitions/REQ-NOPE", invalid), "403", "no permission, no record");
        await AssertOutcome(await Send(A(), "PATCH", "/api/requisitions/REQ-NOPE", invalid), "404 NOT_FOUND", "no record, invalid body, no If-Match");
        var submitted = await SeedRequisitionAsync(RequisitionStatus.Submitted, UserB.ToString("D"));
        await AssertOutcome(await Send(A(), "PATCH", $"/api/requisitions/{submitted.RequisitionId}", invalid), "409 INVALID_STATE", "not draft, invalid body, no If-Match");
        var draft = await SeedRequisitionAsync();
        await AssertOutcome(await Send(A(), "PATCH", $"/api/requisitions/{draft.RequisitionId}", invalid, ifMatch: "4"), "409 CONCURRENCY_CONFLICT", "stale If-Match, invalid body");
        await AssertOutcome(await Send(A(), "PATCH", $"/api/requisitions/{draft.RequisitionId}", invalid, ifMatch: "0"), "422 VALIDATION_FAILED", "draft, invalid body");
    }

    [Fact]
    public async Task Decision_order_is_403_then_404_then_409_then_422()
    {
        var submitOnly = As(UserA, "procurement.requisitions.read", "procurement.requisitions.submit");
        await AssertOutcome(await Send(submitOnly, "POST", "/api/requisitions/REQ-NOPE/reject", NoBody), "403", "no approve permission, no record");
        await AssertOutcome(await Send(A(), "POST", "/api/requisitions/REQ-NOPE/reject", NoBody), "404 NOT_FOUND", "no record, no key, no reason");
        await AssertOutcome(await Send(A(), "POST", "/api/requisitions/REQ-NOPE/approve", NoBody), "404 NOT_FOUND", "approve: no record, no key");

        var draft = await SeedRequisitionAsync();
        await AssertOutcome(await Send(A(), "POST", $"/api/requisitions/{draft.RequisitionId}/reject", NoBody), "409 INVALID_STATE", "draft, no key, no reason");
        await AssertOutcome(await Send(A(), "POST", $"/api/requisitions/{draft.RequisitionId}/approve", NoBody), "409 INVALID_STATE", "approve draft, no key");

        var submitted = await SeedRequisitionAsync(RequisitionStatus.Submitted, UserB.ToString("D"));
        await AssertOutcome(await Send(A(), "POST", $"/api/requisitions/{submitted.RequisitionId}/reject", NoBody, key: Next("k")), "422 VALIDATION_FAILED", "submitted, no reason");
        await AssertOutcome(await Send(A(), "POST", $"/api/requisitions/{submitted.RequisitionId}/approve", NoBody), "422 VALIDATION_FAILED", "submitted, no key");
        await AssertOutcome(await Send(A(), "POST", $"/api/requisitions/{submitted.RequisitionId}/approve", new { reason = "ok" }, key: "  "), "422 VALIDATION_FAILED", "submitted, blank key");
        Assert.Equal((RequisitionStatus.Submitted, 0), ((await StoredAsync<Requisition>(Requisitions, submitted.Id)).Status, (await StoredAsync<Requisition>(Requisitions, submitted.Id)).Version));
    }

    // ================================================================================================ DL-7 — AC-6, AC-9
    [Fact]
    public async Task Submit_writes_SubmittedBy_without_a_fake_workflow_id_and_another_user_approves_with_the_trail()
    {
        var code = await CreateViaApiAsync();
        var submitted = await Data(await Send(A(), "POST", $"/api/requisitions/{code}/submit", key: Next("submit")));
        Assert.Equal("Submitted", submitted.GetProperty("status").GetString());
        Assert.Equal(UserA.ToString("D"), submitted.GetProperty("submittedBy").GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, submitted.GetProperty("workflowInstanceId").ValueKind);

        var stored = await StoredRequisitionAsync(code);
        Assert.Equal(UserA.ToString("D"), stored.SubmittedBy);
        Assert.NotNull(stored.SubmittedAt);
        Assert.Null(stored.WorkflowInstanceId);
        Assert.Single(await AuditRowsAsync("SubmitRequisitionCommand"));

        // body-less approve (Content-Length: 0) by user B → 200, reason empty
        var key = Next("decide");
        var approved = await Data(await Send(B(), "POST", $"/api/requisitions/{code}/approve", NoBody, key: key));
        Assert.Equal("Approved", approved.GetProperty("status").GetString());
        Assert.Equal(UserB.ToString("D"), approved.GetProperty("decidedBy").GetString());
        Assert.False(approved.TryGetProperty("decisionIdempotencyKey", out _));

        stored = await StoredRequisitionAsync(code);
        Assert.Equal((RequisitionStatus.Approved, UserB.ToString("D"), (string?)null, key), (stored.Status, stored.DecidedBy, stored.DecisionReason, stored.DecisionIdempotencyKey));
        Assert.NotNull(stored.DecidedAt);
        Assert.Null(stored.WorkflowInstanceId);
        var versionAfterApprove = stored.Version;

        // the same key + the same action → the record as it is: no second transition, no second audit row
        var replay = await Data(await Send(B(), "POST", $"/api/requisitions/{code}/approve", new { reason = "different body" }, key: key));
        Assert.Equal("Approved", replay.GetProperty("status").GetString());
        Assert.Equal(versionAfterApprove, (await StoredRequisitionAsync(code)).Version);
        Assert.Single(await AuditRowsAsync("ApproveRequisitionCommand"));
        var row = (await AuditRowsAsync("ApproveRequisitionCommand"))[0];
        Assert.Equal(("LifecycleTransition", "Requisition", "procurement-requisition-po"), (row.Operation, row.EntityType, row.SourceModule));

        // the same key with the OTHER action is not a replay → 409 (not Submitted)
        await AssertOutcome(await Send(B(), "POST", $"/api/requisitions/{code}/reject", new { reason = "no" }, key: key), "409 INVALID_STATE", "same key, other action");
        // a second approval with a new key → 409
        await AssertOutcome(await Send(B(), "POST", $"/api/requisitions/{code}/approve", NoBody, key: Next("decide")), "409 INVALID_STATE", "approve again");
        Assert.Empty(await AuditRowsAsync("RejectRequisitionCommand"));
    }

    [Fact]
    public async Task Reject_needs_a_reason_of_at_most_1000_characters_and_records_it()
    {
        var requisition = await SeedRequisitionAsync(RequisitionStatus.Submitted, UserA.ToString("D"));
        var path = $"/api/requisitions/{requisition.RequisitionId}/reject";
        await AssertOutcome(await Send(B(), "POST", path, NoBody, key: Next("k")), "422 VALIDATION_FAILED", "body-less reject");
        await AssertOutcome(await Send(B(), "POST", path, new { reason = "   " }, key: Next("k")), "422 VALIDATION_FAILED", "blank reason");
        await AssertOutcome(await Send(B(), "POST", path, new { reason = new string('x', 1001) }, key: Next("k")), "422 VALIDATION_FAILED", "1001 characters");
        Assert.Equal((RequisitionStatus.Submitted, 0), ((await StoredAsync<Requisition>(Requisitions, requisition.Id)).Status, (await StoredAsync<Requisition>(Requisitions, requisition.Id)).Version));

        var reason = new string('r', 1000);
        var rejected = await Data(await Send(B(), "POST", path, new { reason = "  " + reason + "  " }, key: Next("k")));
        Assert.Equal("Rejected", rejected.GetProperty("status").GetString());
        var stored = await StoredAsync<Requisition>(Requisitions, requisition.Id);
        Assert.Equal((RequisitionStatus.Rejected, reason, UserB.ToString("D")), (stored.Status, stored.DecisionReason, stored.DecidedBy));
        Assert.Single(await AuditRowsAsync("RejectRequisitionCommand"));
    }

    [Fact]
    public async Task An_approval_reason_over_1000_characters_is_422_and_exactly_1000_is_accepted()
    {
        var requisition = await SeedRequisitionAsync(RequisitionStatus.Submitted, UserA.ToString("D"));
        var path = $"/api/requisitions/{requisition.RequisitionId}/approve";
        await AssertOutcome(await Send(B(), "POST", path, new { reason = new string('a', 1001) }, key: Next("k")), "422 VALIDATION_FAILED", "1001 characters");
        Assert.Equal(RequisitionStatus.Submitted, (await StoredAsync<Requisition>(Requisitions, requisition.Id)).Status);
        await Data(await Send(B(), "POST", path, new { reason = new string('a', 1000) }, key: Next("k")));
        Assert.Equal(RequisitionStatus.Approved, (await StoredAsync<Requisition>(Requisitions, requisition.Id)).Status);
    }

    [Theory]
    [InlineData(RequisitionStatus.Draft)]
    [InlineData(RequisitionStatus.Approved)]
    [InlineData(RequisitionStatus.Rejected)]
    public async Task A_decision_on_a_requisition_that_is_not_Submitted_is_409_and_writes_nothing(RequisitionStatus status)
    {
        var requisition = await SeedRequisitionAsync(status, UserA.ToString("D"));
        await AssertOutcome(await Send(B(), "POST", $"/api/requisitions/{requisition.RequisitionId}/approve", NoBody, key: Next("k")), "409 INVALID_STATE", $"approve {status}");
        await AssertOutcome(await Send(B(), "POST", $"/api/requisitions/{requisition.RequisitionId}/reject", new { reason = "x" }, key: Next("k")), "409 INVALID_STATE", $"reject {status}");
        var stored = await StoredAsync<Requisition>(Requisitions, requisition.Id);
        Assert.Equal((status, 0, (string?)null), (stored.Status, stored.Version, stored.DecidedBy));
        Assert.Empty(await AuditRowsAsync("ApproveRequisitionCommand"));
        Assert.Empty(await AuditRowsAsync("RejectRequisitionCommand"));
    }

    // ================================================================================================ DL-7 — AC-8 (V-4)
    [Fact]
    public async Task The_submitter_cannot_decide_their_own_requisition_not_even_a_tenant_admin_and_another_user_can()
    {
        var code = await CreateViaApiAsync();
        await Data(await Send(A(), "POST", $"/api/requisitions/{code}/submit"));

        var admin = Factory.ClientFor(Tenant, Company, UserA, AllPermissions, superAdmin: true);
        foreach (var (who, client) in new[] { ("submitter", A()), ("submitter as tenant admin", admin) })
        {
            await AssertOutcome(await Send(client, "POST", $"/api/requisitions/{code}/approve", NoBody, key: Next("k")), "403 REQUISITION_SELF_APPROVAL_FORBIDDEN", $"{who} approves");
            await AssertOutcome(await Send(client, "POST", $"/api/requisitions/{code}/reject", new { reason = "x" }, key: Next("k")), "403 REQUISITION_SELF_APPROVAL_FORBIDDEN", $"{who} rejects");
        }

        var stored = await StoredRequisitionAsync(code);
        Assert.Equal((RequisitionStatus.Submitted, (string?)null), (stored.Status, stored.DecidedBy));
        Assert.Empty(await AuditRowsAsync("ApproveRequisitionCommand"));

        await Data(await Send(B(), "POST", $"/api/requisitions/{code}/approve", NoBody, key: Next("k")));
        Assert.Equal(RequisitionStatus.Approved, (await StoredRequisitionAsync(code)).Status);
    }

    [Fact]
    public async Task The_submit_permission_alone_does_not_decide()
    {
        var requisition = await SeedRequisitionAsync(RequisitionStatus.Submitted, UserA.ToString("D"));
        var submitter = As(UserB, RequisitionPermissions.Where(p => p != "procurement.requisitions.approve").ToArray());
        await AssertOutcome(await Send(submitter, "POST", $"/api/requisitions/{requisition.RequisitionId}/approve", NoBody, key: Next("k")), "403", "approve");
        await AssertOutcome(await Send(submitter, "POST", $"/api/requisitions/{requisition.RequisitionId}/reject", new { reason = "x" }, key: Next("k")), "403", "reject");
        Assert.Equal(RequisitionStatus.Submitted, (await StoredAsync<Requisition>(Requisitions, requisition.Id)).Status);
    }

    // ================================================================================================ DL-7 — R-2
    [Fact]
    public async Task A_requisition_submitted_before_DL7_without_SubmittedBy_cannot_be_decided_409_after_403_and_404()
    {
        var legacy = await SeedRequisitionAsync(RequisitionStatus.Submitted, submittedBy: null);
        await AssertOutcome(await Send(B(), "POST", $"/api/requisitions/{legacy.RequisitionId}/approve", NoBody, key: Next("k")), "409 INVALID_STATE", "approve");
        await AssertOutcome(await Send(B(), "POST", $"/api/requisitions/{legacy.RequisitionId}/reject", new { reason = "x" }, key: Next("k")), "409 INVALID_STATE", "reject");
        await AssertOutcome(await Send(As(UserB, "procurement.requisitions.read"), "POST", $"/api/requisitions/{legacy.RequisitionId}/approve", NoBody, key: Next("k")), "403", "no permission");
        foreach (var (who, client) in Strangers())
        {
            await AssertOutcome(await Send(client, "POST", $"/api/requisitions/{legacy.RequisitionId}/approve", NoBody, key: Next("k")), "404 NOT_FOUND", who);
        }

        var stored = await StoredAsync<Requisition>(Requisitions, legacy.Id);
        Assert.Equal((RequisitionStatus.Submitted, 0), (stored.Status, stored.Version));
        Assert.Empty(await AuditRowsAsync("ApproveRequisitionCommand"));
        Assert.Empty(await AuditRowsAsync("RejectRequisitionCommand"));
    }

    // ================================================================================================ DL-7 — AC-10
    [Fact]
    public async Task Another_tenant_another_company_or_a_deleted_requisition_is_404_for_every_new_endpoint()
    {
        var submitted = await SeedRequisitionAsync(RequisitionStatus.Submitted, UserA.ToString("D"));
        var draft = await SeedRequisitionAsync();
        foreach (var (who, client) in Strangers())
        {
            await AssertOutcome(await Send(client, "POST", $"/api/requisitions/{submitted.RequisitionId}/approve", NoBody, key: Next("k")), "404 NOT_FOUND", $"{who} approve");
            await AssertOutcome(await Send(client, "POST", $"/api/requisitions/{submitted.RequisitionId}/reject", new { reason = "x" }, key: Next("k")), "404 NOT_FOUND", $"{who} reject");
            await AssertOutcome(await Send(client, "PATCH", $"/api/requisitions/{draft.RequisitionId}", UpdateBody(), ifMatch: "0"), "404 NOT_FOUND", $"{who} update");
        }

        Assert.Equal((RequisitionStatus.Submitted, 0), ((await StoredAsync<Requisition>(Requisitions, submitted.Id)).Status, (await StoredAsync<Requisition>(Requisitions, submitted.Id)).Version));
        Assert.Equal(0, (await StoredAsync<Requisition>(Requisitions, draft.Id)).Version);

        var deleted = await SeedRequisitionAsync(RequisitionStatus.Submitted, UserA.ToString("D"));
        await Database.GetCollection<Requisition>(Requisitions).UpdateOneAsync(x => x.Id == deleted.Id,
            Builders<Requisition>.Update.Set(x => x.IsDeleted, true).Set(x => x.DeletedAt, DateTimeOffset.UtcNow));
        await AssertOutcome(await Send(B(), "POST", $"/api/requisitions/{deleted.RequisitionId}/approve", NoBody, key: Next("k")), "404 NOT_FOUND", "deleted approve");
        await AssertOutcome(await Send(B(), "POST", $"/api/requisitions/{deleted.RequisitionId}/reject", new { reason = "x" }, key: Next("k")), "404 NOT_FOUND", "deleted reject");
        Assert.True((await StoredAsync<Requisition>(Requisitions, deleted.Id)).IsDeleted);
    }

    // ================================================================================================ DL-7 — M-2
    [Fact]
    public async Task A_rejected_requisition_is_closed_update_submit_and_delete_are_409()
    {
        var rejected = await SeedRequisitionAsync(RequisitionStatus.Rejected, UserA.ToString("D"));
        await AssertOutcome(await Send(A(), "PATCH", $"/api/requisitions/{rejected.RequisitionId}", UpdateBody(), ifMatch: "0"), "409 INVALID_STATE", "update");
        await AssertOutcome(await Send(A(), "POST", $"/api/requisitions/{rejected.RequisitionId}/submit"), "409 INVALID_STATE", "submit");
        await AssertOutcome(await Send(A(), "DELETE", $"/api/requisitions/{rejected.RequisitionId}"), "409 INVALID_STATE", "delete");
        var stored = await StoredAsync<Requisition>(Requisitions, rejected.Id);
        Assert.Equal((RequisitionStatus.Rejected, 0, false), (stored.Status, stored.Version, stored.IsDeleted));
    }

    // ================================================================================================ DL-7 — AC-7
    [Fact]
    public async Task Only_an_approved_requisition_is_a_purchase_order_source_submitted_and_rejected_are_422()
    {
        var supplier = await SeedSupplierAsync();
        object Body(string requisitionId) => new
        {
            supplierId = supplier,
            requisitionId,
            currency = "TRY",
            lines = new[] { new { itemId = "ITEM-1", quantity = "1", uomId = "EA", unitPrice = "5" } }
        };

        var code = await CreateViaApiAsync();
        await Data(await Send(A(), "POST", $"/api/requisitions/{code}/submit"));
        await AssertOutcome(await Send(A(), "POST", "/api/purchase-orders", Body(code), key: Next("po")), "422 VALIDATION_FAILED", "submitted, not approved");
        await Data(await Send(B(), "POST", $"/api/requisitions/{code}/approve", NoBody, key: Next("k")));
        var po = await Data(await Send(A(), "POST", "/api/purchase-orders", Body(code), key: Next("po")), HttpStatusCode.Created);
        Assert.Equal(code, po.GetProperty("requisitionId").GetString());

        var other = await CreateViaApiAsync();
        await Data(await Send(A(), "POST", $"/api/requisitions/{other}/submit"));
        await Data(await Send(B(), "POST", $"/api/requisitions/{other}/reject", new { reason = "no budget" }, key: Next("k")));
        await AssertOutcome(await Send(A(), "POST", "/api/purchase-orders", Body(other), key: Next("po")), "422 VALIDATION_FAILED", "rejected");
    }
}
