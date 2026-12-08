using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings;
using Diten.AuthService.Application.Tests.Testing;
using Diten.AuthService.Persistence.Repositories;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-9 — K2 over HTTP, and the trail's read endpoint (rule AUD-001 §5.c-3, §7).
/// <list type="bullet">
/// <item>Each of the three commands writes its ATTEMPT row before the business write and its outcome row with it; the
/// history endpoint returns the binding's attempts in order, each with how it ended.</item>
/// <item>If the attempt row cannot be written the command is 503 <c>SUPPLIER_BINDING_AUDIT_UNAVAILABLE</c> and no
/// account, no binding, no change exists.</item>
/// <item>An attempt with no outcome row reads as <c>Unresolved</c>.</item>
/// <item>Reading the history is recorded in the central audit log (meta-audit); if that record cannot be delivered the
/// history is 503 and no rows are returned.</item>
/// </list>
/// Sabotage: swallow the writer's failure in a handler (continue to the write) → the 503 cases go red.
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class SupplierBindingHistoryHttpTests(SupplierBindingTestHost host)
{
    private const string AppendPath = "/api/internal/audit/append";
    private static readonly string[] Both = [SupplierBindingTestHost.Manage, SupplierBindingTestHost.Read];

    [Fact]
    public async Task The_history_lists_the_bindings_attempts_in_order_each_with_its_outcome()
    {
        var tenantId = Guid.NewGuid();
        var (actorId, token) = await host.ActorAsync(tenantId, Both);
        var (code, canonical) = host.EligibleSupplier();
        var (newCode, newCanonical) = host.EligibleSupplier();
        var email = SupplierBindingTestHost.NewEmail();
        using var client = host.Client(token, tenantId);

        var bindingId = (await host.CreateBindingAsync(client, email, Guid.NewGuid(), code)).GetProperty("binding").GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync($"api/users/supplier-bindings/{bindingId}/correct-code",
            new { expectedRevision = 1, supplierCode = newCode, reason = "Code changed." })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync($"api/users/supplier-bindings/{bindingId}/revoke",
            new { expectedRevision = 2, reason = "Contract ended." })).StatusCode);

        var response = await client.GetAsync($"api/users/supplier-bindings/{bindingId}/history");
        var entries = (await SupplierBindingTestHost.JsonAsync(response)).GetProperty("data").EnumerateArray().ToArray();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            new[] { "auth.supplier-binding.created", "auth.supplier-binding.code-corrected", "auth.supplier-binding.revoked" },
            entries.Select(entry => entry.GetProperty("eventName").GetString()).ToArray());
        Assert.All(entries, entry =>
        {
            Assert.Equal("Succeeded", entry.GetProperty("outcome").GetString());
            Assert.Equal(actorId, entry.GetProperty("actorUserId").GetGuid());
            Assert.True(entry.GetProperty("completedAt").GetDateTimeOffset() >= entry.GetProperty("attemptedAt").GetDateTimeOffset());
        });

        // Created: the binding row AND the account row (the account was opened by this command), with the pack's fields.
        var createdRows = entries[0].GetProperty("results").EnumerateArray().ToArray();
        Assert.Equal(new[] { "auth.supplier-binding.created", "auth.supplier-account.created" },
            createdRows.Select(row => row.GetProperty("eventName").GetString()).ToArray());
        var bindingRow = createdRows[0].GetProperty("details");
        Assert.Equal(canonical, bindingRow.GetProperty("supplierCode").GetString());
        Assert.Equal(code, bindingRow.GetProperty("requestedSupplierCode").GetString());
        Assert.Equal("Active", bindingRow.GetProperty("status").GetString());
        Assert.Equal(1, bindingRow.GetProperty("revision").GetInt64());
        var accountRow = createdRows[1];
        Assert.Equal("User", accountRow.GetProperty("entityType").GetString());
        Assert.Equal(email, accountRow.GetProperty("details").GetProperty("email").GetString());

        // Code corrected: before / after.
        var corrected = Assert.Single(entries[1].GetProperty("results").EnumerateArray().ToArray()).GetProperty("details");
        Assert.Equal((canonical, newCanonical), (corrected.GetProperty("supplierCodeBefore").GetString(), corrected.GetProperty("supplierCodeAfter").GetString()));
        Assert.Equal((1L, 2L), (corrected.GetProperty("revisionBefore").GetInt64(), corrected.GetProperty("revisionAfter").GetInt64()));
        Assert.Equal("Code changed.", corrected.GetProperty("reason").GetString());

        // Revoked: before / after and the reason.
        var revoked = Assert.Single(entries[2].GetProperty("results").EnumerateArray().ToArray()).GetProperty("details");
        Assert.Equal(("Active", "Revoked"), (revoked.GetProperty("statusBefore").GetString(), revoked.GetProperty("statusAfter").GetString()));
        Assert.Equal((2L, 3L), (revoked.GetProperty("revisionBefore").GetInt64(), revoked.GetProperty("revisionAfter").GetInt64()));
        Assert.False(revoked.GetProperty("isDeletedBefore").GetBoolean());
        Assert.True(revoked.GetProperty("isDeletedAfter").GetBoolean());
        Assert.Equal("Contract ended.", revoked.GetProperty("reason").GetString());

        // Stored order: every attempt row precedes the rows of its outcome.
        var stored = await host.AuditRowsOfAsync(tenantId);
        Assert.Equal(
            new[] { "attempt", "outcome", "outcome", "attempt", "outcome", "attempt", "outcome" },
            stored.Select(row => row["Phase"].AsString).ToArray());
    }

    [Fact]
    public async Task When_the_attempt_row_cannot_be_written_create_is_503_and_nothing_exists()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        var (code, _) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);
        host.Faults.FailAttemptsOf(tenantId);

        var response = await SupplierBindingTestHost.PostCreateAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("SUPPLIER_BINDING_AUDIT_UNAVAILABLE", SupplierBindingTestHost.ErrorCode(await SupplierBindingTestHost.JsonAsync(response)));
        Assert.Equal(0, await host.BindingCountAsync(tenantId));
        Assert.Equal(1, await host.AccountCountAsync(tenantId)); // the administrator only: no supplier account
        Assert.Empty(await host.AuditRowsOfAsync(tenantId));
    }

    [Theory]
    [InlineData("revoke")]
    [InlineData("correct-code")]
    public async Task When_the_attempt_row_cannot_be_written_a_change_is_503_and_the_binding_is_unchanged(string command)
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        var (code, canonical) = host.EligibleSupplier();
        var (other, _) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);
        var bindingId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code)).GetProperty("binding").GetProperty("id").GetGuid();
        host.Faults.FailAttemptsOf(tenantId);

        var response = command == "revoke"
            ? await client.PostAsJsonAsync($"api/users/supplier-bindings/{bindingId}/revoke", new { expectedRevision = 1, reason = "audit down" })
            : await client.PostAsJsonAsync($"api/users/supplier-bindings/{bindingId}/correct-code", new { expectedRevision = 1, supplierCode = other, reason = "audit down" });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("SUPPLIER_BINDING_AUDIT_UNAVAILABLE", SupplierBindingTestHost.ErrorCode(await SupplierBindingTestHost.JsonAsync(response)));
        var stored = await host.Bindings.Find(x => x.Id == bindingId).SingleAsync();
        Assert.Equal((canonical, 1, false), (stored.SupplierCode, stored.Revision, stored.IsDeleted));
    }

    [Fact]
    public async Task An_attempt_without_an_outcome_row_reads_as_Unresolved()
    {
        var tenantId = Guid.NewGuid();
        var (actorId, token) = await host.ActorAsync(tenantId, Both);
        var (code, _) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);
        var bindingId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code)).GetProperty("binding").GetProperty("id").GetGuid();

        // An attempt whose write never completed (the process stopped between the attempt row and the transaction).
        var attemptId = Guid.NewGuid();
        await new SupplierAccessAuditWriter(host.Database).WriteAttemptOnceAsync(new SupplierAccessAuditEntry(
            attemptId, attemptId, SupplierAccessAuditEvents.BindingRevoked, tenantId, actorId,
            SupplierAccessAuditEvents.BindingEntityType, bindingId, bindingId,
            new Dictionary<string, object?> { ["expectedRevision"] = 1, ["reason"] = "never finished" }), CancellationToken.None);

        var entries = (await SupplierBindingTestHost.JsonAsync(await client.GetAsync($"api/users/supplier-bindings/{bindingId}/history")))
            .GetProperty("data").EnumerateArray().ToArray();

        Assert.Equal(2, entries.Length);
        Assert.Equal(("auth.supplier-binding.created", "Succeeded"), (entries[0].GetProperty("eventName").GetString(), entries[0].GetProperty("outcome").GetString()));
        Assert.Equal(("auth.supplier-binding.revoked", "Unresolved"), (entries[1].GetProperty("eventName").GetString(), entries[1].GetProperty("outcome").GetString()));
        Assert.Equal(JsonValueKind.Null, entries[1].GetProperty("completedAt").ValueKind);
        Assert.Empty(entries[1].GetProperty("results").EnumerateArray());
    }

    [Fact]
    public async Task A_refused_attempt_reads_as_Refused_with_its_code()
    {
        var rows = new[]
        {
            Record("attempt", Guid.Parse("11111111-1111-1111-1111-111111111111"), "auth.supplier-binding.revoked", 1),
            Record("refusal", Guid.Parse("11111111-1111-1111-1111-111111111111"), "auth.supplier-binding.revoked", 2,
                new Dictionary<string, object?> { ["code"] = "SUPPLIER_BINDING_REVISION_CONFLICT" })
        };

        var entry = Assert.Single(Features.SupplierActorBindings.Handlers.QueryHandlers.GetSupplierActorBindingHistoryHandler.Group(rows));

        Assert.Equal("Refused", entry.Outcome);
        Assert.Equal("SUPPLIER_BINDING_REVISION_CONFLICT", Assert.Single(entry.Results).Details["code"]);
        await Task.CompletedTask;
    }

    [Fact]
    public async Task Reading_the_history_is_recorded_in_the_central_audit_log_as_a_meta_audit_row()
    {
        var tenantId = Guid.NewGuid();
        var (actorId, token) = await host.ActorAsync(tenantId, Both);
        var (code, _) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);
        var bindingId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code)).GetProperty("binding").GetProperty("id").GetGuid();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"api/users/supplier-bindings/{bindingId}/history")).StatusCode);

        var call = Assert.Single(host.Platform.CallsTo(AppendPath), c =>
            c.Body.TryGetProperty("entityId", out var entity) && entity.ValueKind == JsonValueKind.String && entity.GetGuid() == bindingId);
        Assert.True(call.HasInternalKey);
        Assert.True(call.Body.GetProperty("isMetaAudit").GetBoolean());
        Assert.Equal("auth.supplier-binding.history-read", call.Body.GetProperty("requestType").GetString());
        Assert.Equal("SupplierActorBinding", call.Body.GetProperty("entityType").GetString());
        Assert.Equal(tenantId, call.Body.GetProperty("targetTenantId").GetGuid());
        Assert.Equal(actorId, call.Body.GetProperty("actorId").GetGuid());
    }

    [Theory]
    [InlineData("down")]
    [InlineData("refused")]
    public async Task When_the_read_cannot_be_recorded_the_history_is_503_and_no_rows_are_returned(string fault)
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        var (code, canonical) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);
        var bindingId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code)).GetProperty("binding").GetProperty("id").GetGuid();

        HttpResponseMessage response;
        try
        {
            if (fault == "down") host.Platform.Down = true;
            else host.Platform.Responder = _ => FakePlatformEdge.Json(HttpStatusCode.InternalServerError, new { error = "boom" });
            response = await client.GetAsync($"api/users/supplier-bindings/{bindingId}/history");
        }
        finally
        {
            host.Platform.Down = false;
            host.Platform.Responder = null;
        }

        var raw = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("SUPPLIER_BINDING_HISTORY_AUDIT_UNAVAILABLE", SupplierBindingTestHost.ErrorCode(await SupplierBindingTestHost.JsonAsync(response)));
        Assert.DoesNotContain(canonical, raw, StringComparison.Ordinal);
        Assert.DoesNotContain("auth.supplier-binding.created", raw, StringComparison.Ordinal);

        // With Platform back the same read answers.
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"api/users/supplier-bindings/{bindingId}/history")).StatusCode);
    }

    private static SupplierAccessAuditRecord Record(string phase, Guid attemptId, string eventName, int second, IReadOnlyDictionary<string, object?>? details = null) =>
        new(phase == "attempt" ? attemptId : Guid.NewGuid(), attemptId, eventName, phase, Guid.Empty, Guid.Empty,
            SupplierAccessAuditEvents.BindingEntityType, Guid.Empty, Guid.Empty,
            new DateTimeOffset(2026, 11, 14, 9, 0, second, TimeSpan.Zero), details ?? new Dictionary<string, object?>());
}
