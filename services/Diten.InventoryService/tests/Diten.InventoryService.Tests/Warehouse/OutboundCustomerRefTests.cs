using System.Text.Json;
using MongoDB.Bson;
using Xunit;
using static Diten.InventoryService.Tests.Warehouse.WarehouseScenario;

namespace Diten.InventoryService.Tests.Warehouse;

/// <summary>
/// MOD-0178-FU01 DL-2 AC-14 … AC-22 (pack §8.5) through the REAL outbound API: the PRODUCTION <c>WarehouseCustomerDirectory</c> calls a fake
/// CRM-ACCOUNT-LOOKUP U-1 (<see cref="FakeCrmLookup"/>) with the caller's forwarded token; every answer is checked against the frozen WMS-BUNDLE
/// 1.3.0 as it is (the CT contract step, AC-21, defines the DL-2 members — nothing is taken out).
/// </summary>
public sealed class OutboundCustomerRefTests : IClassFixture<CustomerWarehouseApiFactory>
{
    private readonly CustomerWarehouseApiFactory _factory;

    public OutboundCustomerRefTests(CustomerWarehouseApiFactory factory) => _factory = factory;

    private FakeCrmLookup Crm => _factory.Crm;

    /// <summary>The DL-2 members of an outbound object and of its <c>shipTo</c> (WMS-BUNDLE 1.3.0 / WAREHOUSE-OUTBOUND 1.1.0).</summary>
    private static readonly string[] OutboundMembers = ["customerRef", "customerAddressId"];

    private static readonly string[] AddressMembers = ["countryName", "cityRef", "district", "districtRef"];

    private async Task<OutboundScenario> StockedAsync()
    {
        var s = await new OutboundScenario(_factory).ReadyAsync();
        var lot = s.Lot("2027-01-31");
        await s.ReceiveAsync(60, s.A01, lot);
        return s;
    }

    /// <summary>The ship-to the user confirmed: CRM's name / address EDITED (Q-3) + the code / name members (pack §4.1a).</summary>
    private static Dictionary<string, object?> EditedShipTo(string district = "Kadıköy", string districtRef = "34-KDK")
        => new()
        {
            ["name"] = "Ada Hastanesi — Depo Girişi", ["country"] = "tr", ["countryName"] = "Türkiye", ["city"] = "İstanbul", ["cityRef"] = "34",
            ["district"] = district, ["districtRef"] = districtRef, ["postalCode"] = "34710", ["line1"] = "Rıhtım Cd. 7 (düzenlendi)"
        };

    private static Dictionary<string, object?> Linked(OutboundScenario s, Guid account, string? addressId = "primary", string? accountText = null)
    {
        var body = s.Body(s.Line(10));
        body["customerRef"] = accountText ?? account.ToString("D");
        if (addressId is not null) body["customerAddressId"] = addressId;
        body["shipTo"] = EditedShipTo();
        return body;
    }

    private static string? Str(JsonElement e, string name) => e.TryGetProperty(name, out var v) ? v.GetString() : null;

    /// <summary>Nothing of the refused request exists: no outbound, no timeline row, no reservation, no central record, no FU03 batch (0 / 0 / 0).</summary>
    private void NothingWritten(OutboundScenario s)
    {
        Assert.Empty(s.StoredOutbounds());
        Assert.Empty(s.OutboundEvents());
        Assert.Empty(s.Reservations());
        Assert.Equal((0, 0), s.Central("CreateOutboundShipmentCommand"));
        Assert.Equal(0, _factory.BatchCalls.GetValueOrDefault(s.Tenant));
    }

    private void NoGuidInTimelineOrCentral(OutboundScenario s, Guid account)
    {
        var lower = account.ToString("D");
        foreach (var e in s.OutboundEvents())
        {
            Assert.DoesNotContain(e["Data"].AsBsonDocument.Elements, d => d.Value.ToString()!.Contains(lower, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var type in new[] { "CreateOutboundShipmentCommand", "UpdateOutboundShipmentCommand" })
        {
            Assert.All(s.CentralRows(type), r => Assert.DoesNotContain(lower, r.ToJson(), StringComparison.OrdinalIgnoreCase));
        }
    }

    // ── AC-14 ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-14: CRM U-1 200 + active → 201; the link is written canonical lower-case (sent upper-case), <c>customerAddressId</c> is kept, the ship-to
    /// is the request's EDITED copy byte for byte (never CRM's name), the code / name members are read back. Sabotages: S-FU01-14 (no
    /// <c>CustomerRef</c> assignment), S-FU01-14b (<c>ShipTo.Name</c> overwritten with the U-1 name), S-FU01-14c (no <c>CustomerAddressId</c>).
    /// </summary>
    [Fact]
    public async Task AC14_a_linked_create_writes_the_link_and_keeps_the_users_edited_ship_to()
    {
        var s = await StockedAsync();
        var account = Crm.Active(s.Tenant);
        var created = await Expect(s.CreateAsync(Linked(s, account, accountText: account.ToString("D").ToUpperInvariant())), 201);
        var id = OutboundScenario.Id(created);

        foreach (var view in new[] { created, await Expect(s.ViewAsync(id), 200) })
        {
            Assert.Equal(account.ToString("D"), Str(view, "customerRef"));
            Assert.Equal("primary", Str(view, "customerAddressId"));
            var shipTo = view.GetProperty("shipTo");
            foreach (var (name, value) in EditedShipTo()) Assert.Equal((string)value!, Str(shipTo, name));
            Assert.NotEqual(FakeCrmLookup.Name, Str(shipTo, "name"));
        }

        var stored = s.StoredOutbound(id);
        Assert.Equal(account.ToString("D"), stored["CustomerRef"].AsString);
        Assert.Equal("primary", stored["CustomerAddressId"].AsString);
        Assert.Equal("Ada Hastanesi — Depo Girişi", stored["ShipTo"]["Name"].AsString);
        Assert.Equal(1, Crm.CallsFor(account));
        var createdEvent = Assert.Single(s.OutboundEvents(id), e => e["Kind"].AsString == "Created");
        Assert.Equal("true", createdEvent["Data"]["customerRefEntered"].AsString);
        NoGuidInTimelineOrCentral(s, account);
    }

    /// <summary>
    /// AC-14 / AC-21 (service part): the frozen <c>getOutboundShipment</c> carries the link and the address code / name members only when set —
    /// a hand-entered outbound's view and frozen detail have none of the DL-2 members and no JSON null anywhere. Sabotage S-FU01-21: the frozen body
    /// writes an absent <c>customerRef</c> as null → the frozen contract (rule 4) turns this test red.
    /// </summary>
    [Fact]
    public async Task AC14_AC21_the_frozen_detail_writes_the_DL2_members_only_when_set_and_never_null()
    {
        var s = await StockedAsync();
        var f = new OutboundFlow(s);
        var manual = await f.ReadyAsync(s.Line(10));
        var account = Crm.Active(s.Tenant);
        var linked = OutboundScenario.Id(await Expect(s.CreateAsync(Linked(s, account)), 201));
        await f.PickAllAsync(linked);
        await f.PackAllAsync(linked);
        await Expect(f.ReleaseAsync(linked), 200);

        var manualFrozen = await f.FrozenTextAsync(manual);
        var manualView = await Expect(s.ViewAsync(manual), 200);
        foreach (var member in OutboundMembers)
        {
            Assert.DoesNotContain($"\"{member}\"", manualFrozen, StringComparison.Ordinal);
            Assert.False(manualView.TryGetProperty(member, out _), member);
        }

        foreach (var member in AddressMembers)
        {
            Assert.DoesNotContain($"\"{member}\"", manualFrozen, StringComparison.Ordinal);
            Assert.False(manualView.GetProperty("shipTo").TryGetProperty(member, out _), member);
        }

        Assert.DoesNotContain("null", manualFrozen, StringComparison.Ordinal);
        var frozen = JsonDocument.Parse(await f.FrozenTextAsync(linked)).RootElement;
        Assert.Equal(account.ToString("D"), Str(frozen, "customerRef"));
        Assert.Equal("primary", Str(frozen, "customerAddressId"));
        Assert.Equal("Türkiye", Str(frozen.GetProperty("shipTo"), "countryName"));
        Assert.Equal("34-KDK", Str(frozen.GetProperty("shipTo"), "districtRef"));
    }

    // ── AC-15 / AC-16 / AC-17 / AC-22 (refusals) ──────────────────────────────────────────────────────────

    /// <summary>
    /// AC-15 + AC-22 (tenant): CRM 404 — an unknown account, and another tenant's account (CRM answers both alike) → 422 WMS_CUSTOMER_NOT_FOUND,
    /// 0 / 0 / 0. Sabotage S-FU01-15: the 404 branch taken as valid → red.
    /// </summary>
    [Fact]
    public async Task AC15_AC22_an_unknown_or_another_tenants_account_is_not_found_and_nothing_is_written()
    {
        var s = await StockedAsync();
        var foreign = Crm.Active(Guid.NewGuid());
        Assert.Equal("WMS_CUSTOMER_NOT_FOUND", await ErrorCode(s.CreateAsync(Linked(s, Guid.NewGuid())), 422));
        Assert.Equal("WMS_CUSTOMER_NOT_FOUND", await ErrorCode(s.CreateAsync(Linked(s, foreign)), 422));
        Assert.Equal(1, Crm.CallsFor(foreign));
        NothingWritten(s);
    }

    /// <summary>AC-16 / AC-17 through the API: F-NE → 422 WMS_CUSTOMER_NOT_ACTIVE; F-C1 and F-403 → 503 WMS_CUSTOMER_DIRECTORY_UNAVAILABLE; 0 / 0 / 0.</summary>
    [Fact]
    public async Task AC16_AC17_a_passive_account_is_not_active_and_a_contradiction_or_403_is_unavailable()
    {
        var s = await StockedAsync();
        var suspended = Crm.Account(s.Tenant, a => new CrmAnswer(200, FakeCrmLookup.Body(a, "suspended", false)));
        var contradictory = Crm.Account(s.Tenant, a => new CrmAnswer(200, FakeCrmLookup.Body(a, "suspended", true)));
        var forbidden = Crm.Account(s.Tenant, _ => new CrmAnswer(403, """{"error":"forbidden"}"""));
        Assert.Equal("WMS_CUSTOMER_NOT_ACTIVE", await ErrorCode(s.CreateAsync(Linked(s, suspended)), 422));
        Assert.Equal("WMS_CUSTOMER_DIRECTORY_UNAVAILABLE", await ErrorCode(s.CreateAsync(Linked(s, contradictory)), 503));
        Assert.Equal("WMS_CUSTOMER_DIRECTORY_UNAVAILABLE", await ErrorCode(s.CreateAsync(Linked(s, forbidden)), 503));
        NothingWritten(s);
    }

    // ── AC-18 ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-18 (D-2 "hand entry always works"): with a CRM that throws on every call, a create and an update without <c>customerRef</c>, a
    /// <c>removeCustomerRef</c> and a preview WITH <c>customerRef</c> (the preview never calls CRM) all succeed and CRM is called 0 times.
    /// Sabotage S-FU01-18: the check outside its <c>customerRef</c> condition → red.
    /// </summary>
    [Fact]
    public async Task AC18_without_customerRef_CRM_is_never_called()
    {
        var s = await StockedAsync();
        Crm.ThrowAlways = true;
        try
        {
            var created = await Expect(s.CreateAsync(s.Body(s.Line(10))), 201);
            var edited = await Expect(s.UpdateAsync(OutboundScenario.Id(created), new() { ["note"] = "elle" }, ETag(created)), 200);
            await Expect(s.UpdateAsync(OutboundScenario.Id(created), new() { ["removeCustomerRef"] = true }, ETag(edited)), 200);
            await Expect(s.PreviewAsync(Linked(s, Guid.NewGuid())), 200);
            Assert.Equal(0, Crm.CallsWith(s.Planner));
        }
        finally
        {
            Crm.ThrowAlways = false;
        }
    }

    // ── AC-19 ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-19: the key is looked up BEFORE CRM — the same key + body replays 200 with no second CRM call; the same key with another
    /// <c>customerRef</c>, only another <c>customerAddressId</c> or only another <c>shipTo.district</c> → 400 IDEMPOTENCY_KEY_REUSED (create and
    /// update). Sabotages: S-FU01-19 (CRM before the key lookup → a replay calls CRM), S-FU01-19b (customerAddressId and the four address members
    /// out of the fingerprint → counted as a replay).
    /// </summary>
    [Fact]
    public async Task AC19_the_key_is_looked_up_before_CRM_and_the_link_and_address_members_are_in_the_fingerprint()
    {
        var s = await StockedAsync();
        var account = Crm.Active(s.Tenant);
        var other = Crm.Active(s.Tenant);
        var body = Linked(s, account);
        var created = await Expect(s.CreateAsync(body), 201);
        Assert.Equal(OutboundScenario.Id(created), OutboundScenario.Id(await Expect(s.CreateAsync(body), 200)));
        Assert.Equal(1, Crm.CallsFor(account));
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await ErrorCode(s.CreateAsync(new Dictionary<string, object?>(body) { ["customerRef"] = other.ToString("D") }), 400));
        Assert.Equal(0, Crm.CallsFor(other));
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await ErrorCode(s.CreateAsync(new Dictionary<string, object?>(body) { ["customerAddressId"] = "branch-2" }), 400));
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await ErrorCode(s.CreateAsync(new Dictionary<string, object?>(body) { ["shipTo"] = EditedShipTo(district: "Moda") }), 400));
        Assert.Single(s.StoredOutbounds());

        // update: the same rules on the outbound's own key
        var key = NewKey();
        var change = new Dictionary<string, object?> { ["customerRef"] = other.ToString("D"), ["customerAddressId"] = "primary" };
        var edited = await Expect(s.UpdateAsync(OutboundScenario.Id(created), change, ETag(created), key), 200);
        await Expect(s.UpdateAsync(OutboundScenario.Id(created), change, ETag(created), key), 200);
        Assert.Equal(1, Crm.CallsFor(other));
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await ErrorCode(s.UpdateAsync(OutboundScenario.Id(created),
            new Dictionary<string, object?>(change) { ["customerAddressId"] = "branch-2" }, ETag(edited), key), 400));
        var key2 = NewKey();
        var edited2 = await Expect(s.UpdateAsync(OutboundScenario.Id(created), new() { ["shipTo"] = EditedShipTo(district: "Moda") }, ETag(edited), key2), 200);
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await ErrorCode(s.UpdateAsync(OutboundScenario.Id(created), new() { ["shipTo"] = EditedShipTo(district: "Fenerbahçe") }, ETag(edited2), key2), 400));
    }

    // ── AC-20 ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-20: on an Allocated outbound the link is set, changed (an absent <c>customerAddressId</c> clears the stored one) and removed
    /// (<c>removeCustomerRef</c> clears both, no CRM call); <c>customerRef</c> + <c>removeCustomerRef</c> → 400; <c>customerAddressId</c> without
    /// <c>customerRef</c> → 400 (update and create), nothing written; the timeline carries only <c>customerRefChanged: true</c>, the id is in
    /// neither the timeline nor the central record. Sabotages: S-FU01-20 (the id into the event Data), S-FU01-20b (no "customerAddressId only with
    /// customerRef" rule).
    /// </summary>
    [Fact]
    public async Task AC20_the_link_is_set_changed_and_removed_and_only_a_mark_reaches_the_timeline()
    {
        var s = await StockedAsync();
        var first = Crm.Active(s.Tenant);
        var second = Crm.Active(s.Tenant);
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.CreateAsync(new Dictionary<string, object?>(s.Body(s.Line(10))) { ["customerAddressId"] = "primary" }), 400));
        NothingWritten(s);

        var created = await Expect(s.CreateAsync(s.Body(s.Line(10))), 201);
        var id = OutboundScenario.Id(created);
        var linked = await Expect(s.UpdateAsync(id, new() { ["customerRef"] = first.ToString("D"), ["customerAddressId"] = "primary" }, ETag(created)), 200);
        Assert.Equal(first.ToString("D"), Str(linked, "customerRef"));
        Assert.Equal("primary", Str(linked, "customerAddressId"));
        Assert.Equal("true", s.OutboundEvents(id).Last()["Data"]["customerRefChanged"].AsString);

        var changed = await Expect(s.UpdateAsync(id, new() { ["customerRef"] = second.ToString("D") }, ETag(linked)), 200);
        Assert.Equal(second.ToString("D"), Str(changed, "customerRef"));
        Assert.Null(Str(changed, "customerAddressId"));
        Assert.Equal(BsonNull.Value, s.StoredOutbound(id).GetValue("CustomerAddressId", BsonNull.Value));

        var callsBefore = Crm.CallsWith(s.Planner);
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.UpdateAsync(id, new() { ["customerRef"] = first.ToString("D"), ["removeCustomerRef"] = true }, ETag(changed)), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.UpdateAsync(id, new() { ["customerAddressId"] = "primary" }, ETag(changed)), 400));
        Assert.Equal(changed.GetProperty("version").GetInt32(), s.StoredOutbound(id)["Version"].AsInt32);
        var removed = await Expect(s.UpdateAsync(id, new() { ["customerRef"] = second.ToString("D"), ["customerAddressId"] = "primary" }, ETag(changed)), 200);
        removed = await Expect(s.UpdateAsync(id, new() { ["removeCustomerRef"] = true }, ETag(removed)), 200);
        Assert.Null(Str(removed, "customerRef"));
        Assert.Null(Str(removed, "customerAddressId"));
        Assert.Equal(callsBefore, Crm.CallsWith(s.Planner));                  // same account again (F-8) and the removal: no CRM call
        Assert.Equal("true", s.OutboundEvents(id).Last()["Data"]["customerRefChanged"].AsString);
        NoGuidInTimelineOrCentral(s, first);
        NoGuidInTimelineOrCentral(s, second);
    }

    /// <summary>
    /// AC-20 r3 F-7: local checks first — a ReadyToShip outbound → 409 WMS_OUTBOUND_IMMUTABLE and a stale If-Match → 409 WMS_CONFLICT, both with 0
    /// CRM calls. Sabotage S-FU01-20c: the CRM check before the state / If-Match checks → CRM called once, red.
    /// </summary>
    [Fact]
    public async Task AC20_F7_a_locally_refused_update_never_calls_CRM()
    {
        var s = await StockedAsync();
        var f = new OutboundFlow(s);
        var account = Crm.Active(s.Tenant);
        var ready = await f.ReadyAsync(s.Line(10));
        Assert.Equal("WMS_OUTBOUND_IMMUTABLE", await ErrorCode(s.UpdateAsync(ready, new() { ["customerRef"] = account.ToString("D") }, await f.ETagOfOutboundAsync(ready)), 409));

        var created = await Expect(s.CreateAsync(s.Body(s.Line(10))), 201);
        await Expect(s.UpdateAsync(OutboundScenario.Id(created), new() { ["note"] = "yeni" }, ETag(created)), 200);
        Assert.Equal("WMS_CONFLICT", await ErrorCode(s.UpdateAsync(OutboundScenario.Id(created), new() { ["customerRef"] = account.ToString("D") }, ETag(created)), 409));
        Assert.Equal(0, Crm.CallsFor(account));
    }

    /// <summary>
    /// AC-20 r3 F-8: the stored account sent again (upper-case) with a new address id and a new ship-to while CRM now answers "suspended" → 200,
    /// CRM 0 calls, the address and id written, <c>customerRefChanged: true</c> without a value. Sabotage S-FU01-20e: the "same account" short
    /// circuit removed → U-1 asked → 422, red.
    /// </summary>
    [Fact]
    public async Task AC20_F8_the_stored_account_is_not_asked_again()
    {
        var s = await StockedAsync();
        var account = Crm.Active(s.Tenant);
        var created = await Expect(s.CreateAsync(Linked(s, account)), 201);
        Crm.Answer(account, new CrmAnswer(200, FakeCrmLookup.Body(account, "suspended", false)));
        var edited = await Expect(s.UpdateAsync(OutboundScenario.Id(created), new()
        {
            ["customerRef"] = account.ToString("D").ToUpperInvariant(), ["customerAddressId"] = "branch-2", ["shipTo"] = EditedShipTo(district: "Moda", districtRef: "34-MDA")
        }, ETag(created)), 200);
        Assert.Equal(1, Crm.CallsFor(account));
        Assert.Equal(account.ToString("D"), Str(edited, "customerRef"));
        Assert.Equal("branch-2", Str(edited, "customerAddressId"));
        Assert.Equal("Moda", Str(edited.GetProperty("shipTo"), "district"));
        var data = s.OutboundEvents(OutboundScenario.Id(created)).Last()["Data"].AsBsonDocument;
        Assert.Equal("true", data["customerRefChanged"].AsString);
        Assert.Equal("true", data["shipToChanged"].AsString);
        NoGuidInTimelineOrCentral(s, account);
    }

    /// <summary>
    /// AC-20 r3 F-9: an update that changes only <c>shipTo.district</c> (or only <c>districtRef</c>) is a ship-to change (<c>shipToChanged: "true"</c>)
    /// and the timeline holds no address value. Sabotage S-FU01-20d: <c>District</c> out of <c>OutboundAddress.SameAs</c> → red.
    /// </summary>
    [Fact]
    public async Task AC20_F9_a_district_only_change_is_a_ship_to_change_without_its_value()
    {
        var s = await StockedAsync();
        var body = s.Body(s.Line(10));
        body["shipTo"] = EditedShipTo();
        var created = await Expect(s.CreateAsync(body), 201);
        var edited = await Expect(s.UpdateAsync(OutboundScenario.Id(created), new() { ["shipTo"] = EditedShipTo(district: "Moda") }, ETag(created)), 200);
        await Expect(s.UpdateAsync(OutboundScenario.Id(created), new() { ["shipTo"] = EditedShipTo(district: "Moda", districtRef: "34-MDA") }, ETag(edited)), 200);
        var updates = s.OutboundEvents(OutboundScenario.Id(created)).Where(e => e["Kind"].AsString == "Updated").ToList();
        Assert.Equal(2, updates.Count);
        Assert.All(updates, e =>
        {
            Assert.Equal("true", e["Data"]["shipToChanged"].AsString);
            Assert.DoesNotContain(e["Data"].AsBsonDocument.Elements, d => d.Value.ToString()!.Contains("Moda", StringComparison.Ordinal)
                                                                          || d.Value.ToString()!.Contains("34-MDA", StringComparison.Ordinal));
        });
    }

    // ── AC-22 ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-22: CRM is called with the CALLER'S bearer token (no service identity) and the request's correlation id. Log case (r3 F-9): the adapter
    /// runs the 200 (F-OK, F-NE), 404, 503 and invalid-body paths — no log line carries CRM's name, code or body text; each failure line carries
    /// the account id and the correlation id. Sabotages: S-FU01-22 (an empty / fixed Authorization header), S-FU01-22b (CRM's name in the
    /// invalid-body log line).
    /// </summary>
    [Fact]
    public async Task AC22_CRM_gets_the_callers_token_and_correlation_and_the_log_holds_no_CRM_text()
    {
        var s = await StockedAsync();
        var ok = Crm.Active(s.Tenant);
        using (var response = await s.CreateAsync(Linked(s, ok)))
        {
            Assert.Equal(201, (int)response.StatusCode);
            var call = Assert.Single(Crm.Requests, r => r.Account == ok);
            Assert.Equal("Bearer " + s.Planner, call.Authorization);
            Assert.Equal($"/api/crm/accounts/{ok:D}/lookup-validation", call.Path);
            Assert.Equal(response.Headers.GetValues("X-Correlation-Id").Single(), call.Correlation);
        }

        var passive = Crm.Account(s.Tenant, a => new CrmAnswer(200, FakeCrmLookup.Body(a, "suspended", false)));
        var down = Crm.Account(s.Tenant, _ => new CrmAnswer(503, $$"""{"error":"{{FakeCrmLookup.Name}} unavailable"}"""));
        var invalid = Crm.Account(s.Tenant, a => new CrmAnswer(200, FakeCrmLookup.Body(a, "active", true, version: "crm-account-lookup/2.0")));
        var unknown = Guid.NewGuid();
        await ErrorCode(s.CreateAsync(Linked(s, passive)), 422);
        await ErrorCode(s.CreateAsync(Linked(s, down)), 503);
        await ErrorCode(s.CreateAsync(Linked(s, invalid)), 503);
        await ErrorCode(s.CreateAsync(Linked(s, unknown)), 422);

        var lines = _factory.Logs.Lines.ToList();
        foreach (var secret in new[] { FakeCrmLookup.Name, FakeCrmLookup.Code, "crm-account-lookup/2.0", "isSuccessful" })
        {
            Assert.DoesNotContain(lines, l => l.Contains(secret, StringComparison.Ordinal));
        }

        foreach (var account in new[] { passive, down, invalid, unknown })
        {
            var line = Assert.Single(lines, l => l.Contains($"wms.customer.lookup_failed {account}", StringComparison.Ordinal));
            var correlation = Crm.Requests.Single(r => r.Account == account).Correlation;
            Assert.False(string.IsNullOrEmpty(correlation));
            Assert.Contains($"correlation {correlation}", line, StringComparison.Ordinal);
        }
    }
}
