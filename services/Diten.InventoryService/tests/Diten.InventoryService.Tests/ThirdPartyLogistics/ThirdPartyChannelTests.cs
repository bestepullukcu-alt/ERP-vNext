using System.Text.Json;
using Diten.InventoryService.Persistence.ThirdPartyLogistics;
using MongoDB.Bson;
using Xunit;
using static Diten.InventoryService.Tests.ThirdPartyLogistics.ThirdPartyScenario;

namespace Diten.InventoryService.Tests.ThirdPartyLogistics;

/// <summary>
/// MOD-0179 DL-1 — channels through the REAL host: the v1.0 type gate and the state machine (AC-4), the secret-free channel and the sentinel
/// scans (AC-9; WP B-3), the API settings and the SSRF shape check (WP B-7), idempotency (AC-8).
/// </summary>
public sealed class ThirdPartyChannelTests : IClassFixture<ThirdPartyApiFactory>
{
    private readonly ThirdPartyApiFactory _factory;

    public ThirdPartyChannelTests(ThirdPartyApiFactory factory) => _factory = factory;

    private static List<(string Name, bool IsSet, bool HasDate)> Secrets(JsonElement channel)
        => channel.GetProperty("secrets").EnumerateArray()
            .Select(x => (x.GetProperty("name").GetString()!, x.GetProperty("isSet").GetBoolean(), x.TryGetProperty("refSetAt", out _))).ToList();

    // ── AC-4 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("File")]
    [InlineData("Edi")]
    public async Task AC4_v1_0_does_not_create_a_file_or_an_EDI_channel(string type)
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync();

        var refused = await Expect(s.Post("/channels", s.ChannelBody(partner, type: type)), 422);
        Assert.Equal("TPL_CHANNEL_TYPE_NOT_ENABLED", refused.GetProperty("error").GetProperty("code").GetString());
        Assert.Equal(type, refused.GetProperty("error").GetProperty("details").GetProperty("type").GetString());
        // … also when it carries API settings
        Assert.Equal("TPL_CHANNEL_TYPE_NOT_ENABLED", await ErrorCode(s.Post("/channels", s.ChannelBody(partner, type: type, api: s.ApiSettings())), 422));
        // a type the model does not know is a shape error
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/channels", s.ChannelBody(partner, type: "As2", api: s.ApiSettings())), 400));
        Assert.Empty(s.Stored(ThirdPartyLogisticsCollections.Channels));
        Assert.Empty(s.CentralRows("CreateThirdPartyChannelCommand"));
    }

    [Fact]
    public async Task AC4_a_channel_is_closed_and_opened_with_a_reason_and_never_deleted()
    {
        var s = new ThirdPartyScenario(_factory);
        var channel = await s.ChannelAsync(await s.PartnerAsync());
        var id = Id(channel, "channelId");
        Assert.Equal("Open", channel.GetProperty("status").GetString());

        // closing needs a reason (M-16): none / short → 400, the channel stays open
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/channels/{id}/close", [], ifMatch: ETag(channel)), 400));
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/channels/{id}/close", new() { ["reason"] = "  kisa   " }, ifMatch: ETag(channel)), 400));
        Assert.Equal("Open", (await Expect(s.GetAsync($"/channels/{id}"), 200)).GetProperty("status").GetString());
        // an open channel cannot be opened
        Assert.Equal("TPL_INVALID_STATE", await ErrorCode(s.Post($"/channels/{id}/open", new() { ["reason"] = Reason }, ifMatch: ETag(channel)), 409));

        var closed = await Expect(s.Post($"/channels/{id}/close", new() { ["reason"] = Reason }, ifMatch: ETag(channel)), 200);
        Assert.Equal("Closed", closed.GetProperty("status").GetString());
        Assert.Equal(Reason, closed.GetProperty("statusReason").GetString());
        Assert.Equal(s.User.ToString("D"), closed.GetProperty("statusChangedBy").GetString());
        Assert.Equal(2, closed.GetProperty("version").GetInt32());

        // a closed channel cannot be closed again; opening needs a reason too
        var again = await Expect(s.Post($"/channels/{id}/close", new() { ["reason"] = Reason }, ifMatch: ETag(closed)), 409);
        Assert.Equal("Closed", again.GetProperty("error").GetProperty("details").GetProperty("status").GetString());
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/channels/{id}/open", [], ifMatch: ETag(closed)), 400));

        const string opening = "Entegrasyon yeniden acildi - TPL-2026-181";
        var open = await Expect(s.Post($"/channels/{id}/open", new() { ["reason"] = opening }, ifMatch: ETag(closed)), 200);
        Assert.Equal("Open", open.GetProperty("status").GetString());
        Assert.Equal(opening, open.GetProperty("statusReason").GetString());

        // stale If-Match → 409; missing → 400
        Assert.Equal("TPL_CONFLICT", await ErrorCode(s.Post($"/channels/{id}/close", new() { ["reason"] = Reason }, ifMatch: ETag(closed)), 409));
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/channels/{id}/close", new() { ["reason"] = Reason }), 400));

        // no delete: PUT / DELETE match no route and the record is still there
        foreach (var method in new[] { HttpMethod.Delete, HttpMethod.Put })
        {
            using var response = await s.Send(method, $"{Base}/channels/{id}", null, NewKey(), ETag(open));
            Assert.Contains((int)response.StatusCode, new[] { 404, 405 });
        }

        Assert.False(s.StoredChannel(id)["IsDeleted"].AsBoolean);
        Assert.Equal(1, (await Expect(s.GetAsync("/channels?status=Open"), 200)).GetProperty("total").GetInt32());
        Assert.Equal(0, (await Expect(s.GetAsync("/channels?status=Closed"), 200)).GetProperty("total").GetInt32());
    }

    // ── channel rules ────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_channel_is_created_open_with_a_server_made_inbound_key_that_never_changes()
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync(s.Warehouse(), s.Warehouse());
        var warehouses = partner.GetProperty("warehouses").EnumerateArray().Select(w => w.GetProperty("warehouseId").GetString()!).ToArray();

        var key = NewKey();
        var body = s.ChannelBody(partner, "Kuzey API");
        body["warehouseIds"] = new[] { warehouses[0] };
        var channel = await Expect(s.Post("/channels", body, key), 201);
        var id = Id(channel, "channelId");
        Assert.Equal("Api", channel.GetProperty("type").GetString());
        Assert.Equal("Open", channel.GetProperty("status").GetString());
        Assert.Equal(partner.GetProperty("partnerCode").GetString(), channel.GetProperty("partnerCode").GetString());
        Assert.Equal([warehouses[0]], channel.GetProperty("warehouseIds").EnumerateArray().Select(w => w.GetString()));
        var api = channel.GetProperty("api");
        Assert.Equal("https://api.partner.example/tpl", api.GetProperty("outboundBaseUrl").GetString());
        Assert.Equal("ApiKey", api.GetProperty("authType").GetString());
        Assert.Equal(30, api.GetProperty("timeoutSeconds").GetInt32());
        var inboundKey = api.GetProperty("inboundKeyId").GetString()!;
        Assert.Matches("^[0-9A-HJKMNP-TV-Z]{26}$", inboundKey);

        // the replay answers the SAME channel and the same key id — no second channel, no second key
        var replay = await Expect(s.Post("/channels", body, key), 201);
        Assert.Equal(id, Id(replay, "channelId"));
        Assert.Equal(inboundKey, replay.GetProperty("api").GetProperty("inboundKeyId").GetString());
        Assert.Single(s.Stored(ThirdPartyLogisticsCollections.Channels));

        // the name is unique within the partner — and free for another partner
        Assert.Equal("TPL_CHANNEL_NAME_TAKEN", await ErrorCode(s.Post("/channels", s.ChannelBody(partner, "Kuzey API")), 409));
        var otherPartner = await s.PartnerAsync();
        var twin = await s.ChannelAsync(otherPartner, "Kuzey API");
        Assert.NotEqual(inboundKey, twin.GetProperty("api").GetProperty("inboundKeyId").GetString());

        // a warehouse that is not the partner's → 400; an unknown partner → 404
        var outside = s.ChannelBody(partner);
        outside["warehouseIds"] = new[] { warehouses[0], Guid.NewGuid().ToString("D") };
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/channels", outside), 400));
        var unknown = s.ChannelBody(partner);
        unknown["partnerId"] = Guid.NewGuid().ToString("D");
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post("/channels", unknown), 404));
        // an Api channel without API settings → 400
        var bare = s.ChannelBody(partner);
        bare.Remove("api");
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/channels", bare), 400));

        // the edit changes name, warehouses and the secret-free settings; the inbound key id, the type and the partner stay
        var edit = s.ChannelEditBody(channel, "Kuzey API v2", s.ApiSettings("https://edge.partner.example/v2", "OAuthClientCredentials", 120));
        edit["warehouseIds"] = warehouses;
        var edited = await Expect(s.Post($"/channels/{id}/update", edit, ifMatch: ETag(channel)), 200);
        Assert.Equal("Kuzey API v2", edited.GetProperty("name").GetString());
        Assert.Equal(2, edited.GetProperty("warehouseIds").GetArrayLength());
        Assert.Equal("https://edge.partner.example/v2", edited.GetProperty("api").GetProperty("outboundBaseUrl").GetString());
        Assert.Equal("OAuthClientCredentials", edited.GetProperty("api").GetProperty("authType").GetString());
        Assert.Equal(120, edited.GetProperty("api").GetProperty("timeoutSeconds").GetInt32());
        Assert.Equal(inboundKey, edited.GetProperty("api").GetProperty("inboundKeyId").GetString());
        Assert.Equal(inboundKey, s.StoredChannel(id)["Api"]["InboundKeyId"].AsString);
        Assert.Equal(2, edited.GetProperty("version").GetInt32());

        // the secret rows follow the authentication type; none is set (no reference was ever written)
        Assert.Equal([("ApiKey", false, false), ("InboundSigningSecret", false, false)], Secrets(channel));
        Assert.Equal([("OAuthClientSecret", false, false), ("InboundSigningSecret", false, false)], Secrets(edited));

        // renaming onto another channel of the partner → 409
        var second = await s.ChannelAsync(partner, "Yedek API");
        Assert.Equal("TPL_CHANNEL_NAME_TAKEN",
            await ErrorCode(s.Post($"/channels/{Id(second, "channelId")}/update", s.ChannelEditBody(second, "Kuzey API v2"), ifMatch: ETag(second)), 409));

        // list by partner
        var listed = await Expect(s.GetAsync($"/channels?partnerId={Id(partner, "partnerId")}"), 200);
        Assert.Equal(2, listed.GetProperty("total").GetInt32());
        Assert.Equal(["Kuzey API v2", "Yedek API"], listed.GetProperty("items").EnumerateArray().Select(c => c.GetProperty("name").GetString()));
        using var read = await s.GetAsync($"/channels/{id}");
        Assert.Equal("W/\"2\"", read.Headers.ETag!.ToString());
    }

    [Theory]
    [InlineData("http://api.partner.example/tpl")]
    [InlineData("api.partner.example")]
    [InlineData("https://localhost/tpl")]
    [InlineData("https://127.0.0.1:5067/")]
    [InlineData("https://10.20.30.40/")]
    [InlineData("https://192.168.0.10/")]
    [InlineData("https://169.254.169.254/latest/meta-data")]
    [InlineData("https://[::1]/")]
    [InlineData("https://user:pw@api.partner.example/")]
    public async Task B7_an_outbound_url_that_is_not_https_or_points_to_a_private_address_is_400(string url)
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync();
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/channels", s.ChannelBody(partner, api: s.ApiSettings(url))), 400));

        // … on an edit too
        var channel = await s.ChannelAsync(partner);
        Assert.Equal("VALIDATION_FAILED",
            await ErrorCode(s.Post($"/channels/{Id(channel, "channelId")}/update", s.ChannelEditBody(channel, api: s.ApiSettings(url)), ifMatch: ETag(channel)), 400));
        Assert.Equal("https://api.partner.example/tpl", s.StoredChannel(Id(channel, "channelId"))["Api"]["OutboundBaseUrl"].AsString);
        Assert.Single(s.Stored(ThirdPartyLogisticsCollections.Channels));
    }

    [Fact]
    public async Task The_api_settings_have_their_shapes()
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync();
        foreach (var api in new[] { s.ApiSettings(timeout: 4), s.ApiSettings(timeout: 121), s.ApiSettings(authType: "Basic"), s.ApiSettings(authType: "apikey") })
            Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/channels", s.ChannelBody(partner, api: api)), 400));
        foreach (var name in new[] { "a", new string('n', 81) })
            Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/channels", s.ChannelBody(partner, name)), 400));
        Assert.Empty(s.Stored(ThirdPartyLogisticsCollections.Channels));

        await Expect(s.Post("/channels", s.ChannelBody(partner, api: s.ApiSettings(timeout: 5))), 201);
        await Expect(s.Post("/channels", s.ChannelBody(partner, api: s.ApiSettings(timeout: 120))), 201);
    }

    // ── AC-9 ─────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// WP B-3: a reference written straight into the store resolves — through the FAKE resolver — to a sentinel value. The channel then says
    /// "set", and the sentinel is in NO answer, log line, central record, idempotency record or stored document.
    /// </summary>
    [Fact]
    public async Task AC9_a_channel_says_only_whether_a_secret_is_set_and_the_resolved_value_is_nowhere()
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync();
        var channel = await s.ChannelAsync(partner, "Sirli kanal");
        var id = Id(channel, "channelId");
        Assert.Equal([("ApiKey", false, false), ("InboundSigningSecret", false, false)], Secrets(channel));

        s.StoreSecretRef(id, "ApiKey");

        // every channel answer from here on is built with the resolver answering the sentinel for the ApiKey reference
        var read = await Expect(s.GetAsync($"/channels/{id}"), 200);
        Assert.Equal([("ApiKey", true, true), ("InboundSigningSecret", false, false)], Secrets(read));
        var listed = await Expect(s.GetAsync($"/channels?partnerId={Id(partner, "partnerId")}"), 200);
        Assert.Equal([("ApiKey", true, true), ("InboundSigningSecret", false, false)], Secrets(listed.GetProperty("items")[0]));

        var editKey = NewKey();
        var edit = s.ChannelEditBody(read, "Sirli kanal v2");
        var edited = await Expect(s.Post($"/channels/{id}/update", edit, editKey, ETag(read)), 200);
        Assert.Equal(("ApiKey", true, true), Secrets(edited)[0]);
        await Expect(s.Post($"/channels/{id}/update", edit, editKey, ETag(read)), 200); // the replay comes from the idempotency store
        var closed = await Expect(s.Post($"/channels/{id}/close", new() { ["reason"] = Reason }, ifMatch: ETag(edited)), 200);
        var open = await Expect(s.Post($"/channels/{id}/open", new() { ["reason"] = Reason }, ifMatch: ETag(closed)), 200);
        Assert.Equal(("ApiKey", true, true), Secrets(open)[0]);
        // refusals built next to the secret: a stale edit, a taken name, an invalid state
        var other = await s.ChannelAsync(partner, "Diger kanal");
        await Expect(s.Post($"/channels/{id}/update", s.ChannelEditBody(open, "Diger kanal"), ifMatch: ETag(open)), 409);
        await Expect(s.Post($"/channels/{id}/update", edit, ifMatch: ETag(read)), 409);
        await Expect(s.Post($"/channels/{id}/open", new() { ["reason"] = Reason }, ifMatch: ETag(open)), 409);
        Assert.Equal("Diger kanal", other.GetProperty("name").GetString());

        // the scan is not vacuous: the reference IS stored, and the answers were collected
        var sentinel = ThirdPartyApiFactory.SecretSentinel;
        var reference = $"ThirdPartyLogistics:{s.Tenant:D}:{id}:ApiKey";
        Assert.Contains(reference, s.StoredChannel(id).ToJson(), StringComparison.Ordinal);
        Assert.True(s.Bodies.Count >= 12);
        Assert.NotEmpty(_factory.Logs.Lines);

        // (1) no answer — body or header — carries the value or the reference string
        Assert.DoesNotContain(s.Bodies, body => body.Contains(sentinel, StringComparison.Ordinal));
        Assert.DoesNotContain(s.Bodies, body => body.Contains(reference, StringComparison.Ordinal) || body.Contains("ThirdPartyLogistics:", StringComparison.Ordinal));
        // (2) no log line
        Assert.DoesNotContain(_factory.Logs.Lines, line => line.Contains(sentinel, StringComparison.Ordinal));
        // (3) no central audit record, (4) no idempotency record, (5) no stored document of any 3PL collection
        Assert.NotEmpty(s.CentralRows());
        Assert.DoesNotContain(s.CentralRows(), row => row.ToJson().Contains(sentinel, StringComparison.Ordinal) || row.ToJson().Contains("ThirdPartyLogistics:", StringComparison.Ordinal));
        Assert.True(s.Stored(ThirdPartyLogisticsCollections.CommandRequests).Count >= 6);
        foreach (var collection in ThirdPartyLogisticsCollections.All)
            Assert.DoesNotContain(s.Stored(collection), document => document.ToJson().Contains(sentinel, StringComparison.Ordinal));
        // the stored answers (the idempotency records) carry "is set" and nothing of the reference
        Assert.DoesNotContain(s.Stored(ThirdPartyLogisticsCollections.CommandRequests), r => r["ResponseBody"].AsString.Contains("ThirdPartyLogistics:", StringComparison.Ordinal));
        Assert.Contains(s.Stored(ThirdPartyLogisticsCollections.CommandRequests), r => r["ResponseBody"].AsString.Contains("\"isSet\":true", StringComparison.Ordinal));

        // an edit does not touch the stored reference
        Assert.Equal(reference, s.StoredChannel(id)["SecretRefs"][0]["Ref"].AsString);
    }

    /// <summary>WP B-3 / pack §8.5: the client can neither send a secret value nor choose a reference — and not the inbound key id either.</summary>
    [Theory]
    [InlineData("secretRefs", false)]
    [InlineData("ref", false)]
    [InlineData("apiKey", false)]
    [InlineData("inboundSigningSecret", false)]
    [InlineData("secrets", false)]
    [InlineData("inboundKeyId", false)]
    [InlineData("apiKey", true)]
    [InlineData("secret", true)]
    [InlineData("ref", true)]
    [InlineData("clientSecret", true)]
    [InlineData("inboundKeyId", true)]
    public async Task AC9_a_secret_a_reference_or_an_inbound_key_in_a_channel_body_is_400(string member, bool nested)
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync();
        var channel = await s.ChannelAsync(partner);
        object value = member == "secretRefs" || member == "secrets" ? new[] { new { name = "ApiKey", @ref = "ThirdPartyLogistics:x:y:ApiKey" } } : "sk-live-0123456789";

        Dictionary<string, object?> With(Dictionary<string, object?> body)
        {
            if (!nested)
            {
                body[member] = value;
                return body;
            }

            var api = s.ApiSettings();
            api[member] = value;
            body["api"] = api;
            return body;
        }

        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/channels", With(s.ChannelBody(partner))), 400));
        Assert.Equal("VALIDATION_FAILED",
            await ErrorCode(s.Post($"/channels/{Id(channel, "channelId")}/update", With(s.ChannelEditBody(channel)), ifMatch: ETag(channel)), 400));

        // nothing was created, nothing changed, and the offered value is stored nowhere
        Assert.Single(s.Stored(ThirdPartyLogisticsCollections.Channels));
        Assert.Equal(1, s.StoredChannel(Id(channel, "channelId"))["Version"].AsInt32);
        Assert.Empty(s.StoredChannel(Id(channel, "channelId"))["SecretRefs"].AsBsonArray);
        foreach (var collection in ThirdPartyLogisticsCollections.All)
            Assert.DoesNotContain(s.Stored(collection), document => document.ToJson().Contains("sk-live-0123456789", StringComparison.Ordinal));
    }
}
