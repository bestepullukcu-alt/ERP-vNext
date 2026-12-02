using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Infrastructure.Clients;
using Diten.ProcurementService.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Grn.Fu01;

/// <summary>
/// The REAL Procurement host (<c>Program.cs</c>) in <c>Inventory:Mode = Http</c> over the test replica set, with the three
/// typed clients' transport replaced by <see cref="FakeUpstream"/> — everything else (DI, pipeline, authorization, tenant
/// middleware, BL-501) is production. A GRN-only twin of <c>ProcurementApiFactory</c> (which stays MOD-0140's, with
/// <c>Inventory:Mode = Mock</c>).
/// </summary>
public sealed class GrnApiFactory(ProcurementMongoReplicaSet mongo, FakeUpstream upstream) : WebApplicationFactory<Program>
{
    private const string Issuer = "procurement-grn-tests";
    private static readonly string Secret = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    private Dictionary<string, string?> Settings => new()
    {
        ["Mongo:ConnectionString"] = mongo.ConnectionString,
        ["Mongo:DatabaseName"] = ProcurementMongoReplicaSet.DatabaseName,
        ["JwtSettings:Secret"] = Secret,
        ["JwtSettings:Issuer"] = Issuer,
        ["JwtSettings:Audience"] = Issuer,
        ["CentralAudit:DispatcherEnabled"] = "false",
        ["PlatformRegistration:InternalApiKey"] = "",
        ["PlatformRegistration:BaseUrl"] = "",
        ["TenantResolution:DevBypassEnabled"] = "false",
        ["Inventory:Mode"] = "Http",
        ["Inventory:ReferenceBaseUrl"] = "http://gateway.test/"
    };

    public IMongoDatabase Database => mongo.Client.GetDatabase(ProcurementMongoReplicaSet.DatabaseName);

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(c => c.AddInMemoryCollection(Settings));
        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(Settings));
        builder.ConfigureTestServices(services =>
        {
            services.AddHttpClient<IInventoryPostingClient, HttpInventoryPostingClient>().ConfigurePrimaryHttpMessageHandler(() => upstream);
            services.AddHttpClient<ITraceLotClient, HttpTraceLotClient>().ConfigurePrimaryHttpMessageHandler(() => upstream);
            services.AddHttpClient<ILocationReferenceClient, HttpLocationReferenceClient>().ConfigurePrimaryHttpMessageHandler(() => upstream);
        });
    }

    public HttpClient ClientFor(Guid tenant, Guid company, Guid user, params string[] permissions)
    {
        var claims = new List<Claim> { new("tenant_id", tenant.ToString()), new("sub", user.ToString()), new("name", "GRN Tester") };
        claims.AddRange(permissions.Select(p => new Claim("permission", p)));
        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(Issuer, Issuer, claims, expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)), SecurityAlgorithms.HmacSha256)));

        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenant.ToString());
        client.DefaultRequestHeaders.Add("X-Legal-Entity-Id", company.ToString());
        return client;
    }
}

/// <summary>
/// MOD-0142-FU01 DL-1 on the REAL host: AC-1 (the production DI resolves the HTTP clients), AC-2 (the caller's token reaches
/// the Gateway), AC-11 / AC-24 (one central-audit row per successful command, in the final write's transaction; none for a
/// failed command or a replay; the outbox failing takes the state write with it), the two new endpoints' permissions and
/// answers (AC-22, AC-31 (g)).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class GrnApiHostTests(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    private const string Create = "procurement.grn.create";
    private const string Read = "procurement.grn.read";
    private const string Reverse = "procurement.grn.reverse";
    private const string Delete = "procurement.grn.delete";
    private const string BulkDelete = "procurement.grn.bulk-delete";
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _company = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();
    private readonly FakeUpstream _upstream = new();
    private GrnApiFactory _factory = null!;

    public async Task InitializeAsync()
    {
        var database = await mongo.FreshDatabaseAsync();
        await database.GetCollection<GoodsReceipt>(GrnIndexConfiguration.GrnCollectionName).Indexes.CreateManyAsync(GrnIndexConfiguration.BuildGrn());
        _upstream.Locations[GrnHarness.Location] = new FakeUpstream.Location("Active", true, _company, GrnHarness.Warehouse);
        _upstream.LotControlledSkus.Add(GrnHarness.LotSku);
        _factory = new GrnApiFactory(mongo, _upstream);
        _ = _factory.Server;
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();
        return Task.CompletedTask;
    }

    private HttpClient Client(params string[] permissions) => _factory.ClientFor(_tenant, _company, _user, permissions);

    private static object Body(params object[] lines) => new
    {
        warehouseId = GrnHarness.Warehouse,
        locationId = GrnHarness.Location,
        lines = lines.Length == 0 ? [GoodLine()] : lines
    };

    private static object GoodLine(string item = GrnHarness.Item1) => new
    {
        poLineId = "1", itemId = item, skuId = GrnHarness.Sku1, skuLevel = "Lsku", quantity = "5", uomId = "BOX", toStockStatus = "AVAILABLE"
    };

    private static object RejectedLine() => new
    {
        itemId = GrnHarness.Item1, skuId = GrnHarness.LotSku, skuLevel = "Lsku", quantity = "5", uomId = "BOX", toStockStatus = "AVAILABLE"
    };

    private static async Task<HttpResponseMessage> Post(HttpClient client, string url, object? body = null, string? key = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = body is null ? null : JsonContent.Create(body) };
        if (key is not null)
        {
            request.Headers.Add("Idempotency-Key", key);
        }

        return await client.SendAsync(request);
    }

    private static async Task<JsonElement> Json(HttpResponseMessage response) => await response.Content.ReadFromJsonAsync<JsonElement>(Web);

    private static async Task<string> Code(HttpResponseMessage response) => (await Json(response)).GetProperty("errors")[0].GetString()!;

    private async Task<List<CentralAuditOutboxRecord>> Outbox() =>
        await _factory.Database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName).Find(r => r.TenantId == _tenant).ToListAsync();

    /// <summary>Rows a dispatcher would deliver: everything but the abandoned ones (a failed command's row, if its transaction committed).</summary>
    private async Task<List<CentralAuditOutboxRecord>> Deliverable() => (await Outbox()).Where(r => r.Status == CentralAuditOutboxStatus.Pending).ToList();

    private IMongoCollection<GoodsReceipt> Grns => _factory.Database.GetCollection<GoodsReceipt>(GrnIndexConfiguration.GrnCollectionName);

    private async Task<GoodsReceipt> Stored(string key) => await Grns.Find(x => x.TenantId == _tenant && x.IdempotencyKey == key).SingleAsync();

    // ── AC-1 / AC-2 ─────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC1_AC2_the_real_host_posts_through_the_http_clients_with_the_callers_own_token()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            Assert.IsType<HttpInventoryPostingClient>(scope.ServiceProvider.GetRequiredService<IInventoryPostingClient>());
            Assert.IsType<HttpTraceLotClient>(scope.ServiceProvider.GetRequiredService<ITraceLotClient>());
            Assert.IsType<HttpLocationReferenceClient>(scope.ServiceProvider.GetRequiredService<ILocationReferenceClient>());
        }

        var client = Client(Create, Read);
        var correlation = Guid.NewGuid();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/grn") { Content = JsonContent.Create(Body(GoodLine(), GoodLine(GrnHarness.Item2))) };
        request.Headers.Add("Idempotency-Key", "host-1");
        request.Headers.Add("X-Correlation-Id", correlation.ToString());
        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await Json(response)).GetProperty("data");
        Assert.Equal("Posted", data.GetProperty("status").GetString());
        Assert.Equal("Completed", data.GetProperty("postingState").GetString());

        var calls = _upstream.Snapshot();
        Assert.Equal(4, calls.Count);                                                       // 2 LOCATION reads + 2 movements
        Assert.All(calls, c =>
        {
            Assert.Equal(client.DefaultRequestHeaders.Authorization!.ToString(), c.Authorization);   // the incoming token, as it came
            Assert.Equal(_company.ToString("D"), c.LegalEntityId);
            Assert.Equal(correlation.ToString("D"), c.CorrelationId);                       // the caller's UUID, on every call
            Assert.False(c.HasTenantHeader);
        });

        // without a caller correlation id one is generated ONCE for the whole request
        var before = _upstream.CallCount;
        Assert.Equal(HttpStatusCode.Created, (await Post(client, "/api/grn", Body(GoodLine(), GoodLine(GrnHarness.Item2)), "host-2")).StatusCode);
        var generated = _upstream.Since(before).Select(c => c.CorrelationId).Distinct().ToList();
        Assert.True(Guid.TryParse(Assert.Single(generated), out var id) && id != Guid.Empty);

        // the Details read carries the posting state
        var read = await client.GetAsync("/api/grn/" + data.GetProperty("grnId").GetString());
        Assert.Equal("Completed", (await Json(read)).GetProperty("data").GetProperty("postingState").GetString());
    }

    // ── AC-11 / AC-24: one central-audit row per successful command ────────────────────────────────────────────────

    [Fact]
    public async Task AC24_each_successful_command_files_exactly_one_central_audit_row_and_a_failed_one_or_a_replay_files_none()
    {
        var client = Client(Create, Read, Reverse, Delete, BulkDelete);

        // RecordGrn → Posted: one row, written in the final write's transaction
        var posted = await Post(client, "/api/grn", Body(), "audit-posted");
        Assert.Equal(HttpStatusCode.Created, posted.StatusCode);
        var grn = await Stored("audit-posted");
        var create = Assert.Single(await Deliverable());
        Assert.Equal("RecordGrnCommand", create.RequestType);
        Assert.Equal("MasterData", create.Category);
        Assert.Equal("Create", create.Operation);
        Assert.Equal("GoodsReceipt", create.EntityType);
        Assert.Equal("procurement-grn", create.SourceModule);
        Assert.Equal(grn.Id, create.EntityId);
        Assert.Equal(_user, create.ActorId);
        Assert.Equal(_company, create.CompanyId);
        Assert.True(create.WrittenInCommandTransaction);
        var row = create.ToBsonDocumentText();
        Assert.DoesNotContain("audit-posted", row);                                         // not the Idempotency-Key value
        Assert.DoesNotContain(GrnHarness.Warehouse, row);                                   // not the request body
        Assert.DoesNotContain("Bearer", row);                                               // not the token

        // a Completed replay files nothing
        Assert.Equal(HttpStatusCode.Created, (await Post(client, "/api/grn", Body(), "audit-posted")).StatusCode);
        Assert.Single(await Deliverable());

        // a command that ends 422 (Compensated) or 503 (Uncertain) files nothing deliverable
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Post(client, "/api/grn", Body(GoodLine(), RejectedLine()), "audit-422")).StatusCode);
        _upstream.Script(c => c.IsReceipt, _ => FakeUpstream.Error(503, "INVENTORY_UNAVAILABLE"));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await Post(client, "/api/grn", Body(), "audit-503")).StatusCode);
        Assert.Single(await Deliverable());
        Assert.Single(await Outbox());                                                      // no row at all: nothing enlisted

        // RetryGrnPosting → Posted: the GRN's one Create row belongs to the command that finished it
        var uncertain = await Stored("audit-503");
        var retried = await Post(client, $"/api/grn/{uncertain.GrnId}/posting/retry");
        Assert.Equal(HttpStatusCode.OK, retried.StatusCode);
        var retry = Assert.Single(await Deliverable(), r => r.RequestType == "RetryGrnPostingCommand");
        Assert.Equal("Create", retry.Operation);
        Assert.Equal(uncertain.Id, retry.EntityId);
        Assert.DoesNotContain(await Outbox(), r => r.RequestType == "RecordGrnCommand" && r.EntityId == uncertain.Id);

        // DeleteGrn
        var compensated = await Stored("audit-422");
        Assert.Equal(HttpStatusCode.OK, (await client.DeleteAsync("/api/grn/" + compensated.GrnId)).StatusCode);
        var delete = Assert.Single(await Deliverable(), r => r.RequestType == "DeleteGrnCommand");
        Assert.Equal("Delete", delete.Operation);
        Assert.Equal(compensated.Id, delete.EntityId);
        Assert.Equal(HttpStatusCode.Conflict, (await client.DeleteAsync("/api/grn/" + grn.GrnId)).StatusCode);   // a refused delete: no row
        Assert.Single(await Outbox(), r => r.RequestType == "DeleteGrnCommand");

        // ReverseGrn → Reversed (the legacy envelope is DL-2's; INVENTORY's answer is scripted here)
        _upstream.Script(c => c.IsReversal, _ => FakeUpstream.Json(201, new System.Text.Json.Nodes.JsonObject { ["transactionId"] = Guid.NewGuid().ToString("D") }));
        Assert.Equal(HttpStatusCode.OK, (await Post(client, $"/api/grn/{grn.GrnId}/reverse", key: "rev-1")).StatusCode);
        var reverse = Assert.Single(await Deliverable(), r => r.RequestType == "ReverseGrnCommand");
        Assert.Equal("LifecycleTransition", reverse.Operation);
        Assert.Equal(grn.Id, reverse.EntityId);

        Assert.Equal(4, (await Deliverable()).Count);
        Assert.All(await Deliverable(), r => Assert.True(r.WrittenInCommandTransaction));
    }

    [Fact]
    public async Task AC24_bulk_delete_files_one_row_whatever_the_count_and_none_when_nothing_was_deleted()
    {
        var client = Client(Create, BulkDelete);
        var codes = new List<string>();
        foreach (var key in new[] { "bulk-1", "bulk-2", "bulk-3", "bulk-4" })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Post(client, "/api/grn", Body(GoodLine(), RejectedLine()), key)).StatusCode);
            codes.Add((await Stored(key)).GrnId);
        }

        async Task<HttpResponseMessage> Bulk(params string[] ids)
        {
            using var request = new HttpRequestMessage(HttpMethod.Delete, "/api/grn/bulk") { Content = JsonContent.Create(ids) };
            return await client.SendAsync(request);
        }

        // N = 0
        var none = await Bulk("GRN-NONE");
        Assert.Equal(HttpStatusCode.OK, none.StatusCode);
        Assert.Equal(0, (await Json(none)).GetProperty("data").GetInt32());
        Assert.Empty(await Outbox());

        // N = 1
        Assert.Equal(1, (await Json(await Bulk(codes[0]))).GetProperty("data").GetInt32());
        var one = Assert.Single(await Deliverable());
        Assert.Equal("BulkDeleteGrnCommand", one.RequestType);
        Assert.Equal("Delete", one.Operation);
        Assert.Null(one.EntityId);

        // N = 3 → still ONE row for the command
        Assert.Equal(3, (await Json(await Bulk(codes[1], codes[2], codes[3]))).GetProperty("data").GetInt32());
        Assert.Equal(2, (await Deliverable()).Count);
        Assert.All(await Deliverable(), r => Assert.Null(r.EntityId));
    }

    [Fact]
    public async Task AC24_when_the_outbox_row_cannot_be_written_the_grn_is_not_posted_and_the_same_key_completes_it_later()
    {
        // a real failure of the outbox insert: a unique index every row would violate (a row with the same source service exists)
        var outbox = _factory.Database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName);
        await outbox.InsertOneAsync(new CentralAuditOutboxRecord { Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), SourceService = "Diten.ProcurementService" });
        await outbox.Indexes.CreateOneAsync(new CreateIndexModel<CentralAuditOutboxRecord>(
            Builders<CentralAuditOutboxRecord>.IndexKeys.Ascending(x => x.SourceService), new CreateIndexOptions { Name = "ux_test_block", Unique = true }));
        var client = Client(Create);

        var failed = await Post(client, "/api/grn", Body(), "audit-outbox");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, failed.StatusCode);
        Assert.Equal("GRN_POSTING_UNCERTAIN", await Code(failed));
        var stored = await Stored("audit-outbox");
        Assert.Equal(GrnStatus.Draft, stored.Status);                                       // the state write went with the outbox row
        Assert.Equal(GrnPostingState.Uncertain, stored.PostingState);
        Assert.Empty(stored.EmittedEvents);
        Assert.Empty(await Outbox());

        await outbox.Indexes.DropOneAsync("ux_test_block");
        var completed = await Post(client, "/api/grn", Body(), "audit-outbox");
        Assert.Equal(HttpStatusCode.Created, completed.StatusCode);
        Assert.Equal(GrnStatus.Posted, (await Stored("audit-outbox")).Status);
        Assert.Single(await Deliverable());
        Assert.Single(_upstream.Ledger);                                                    // one movement — the second request was a replay
    }

    // ── AC-22 / AC-31: the two new endpoints ───────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC31_g_retry_needs_the_create_permission_and_is_404_for_another_company_or_a_deleted_grn()
    {
        _upstream.Script(c => c.IsReceipt, _ => FakeUpstream.Error(503, "INVENTORY_UNAVAILABLE"));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await Post(Client(Create), "/api/grn", Body(), "retry-1")).StatusCode);
        var draft = await Stored("retry-1");
        var calls = _upstream.CallCount;
        var url = $"/api/grn/{draft.GrnId}/posting/retry";

        Assert.Equal(HttpStatusCode.Forbidden, (await Post(Client(Read, Reverse, Delete), url)).StatusCode);                       // no create permission
        Assert.Equal(HttpStatusCode.NotFound, (await Post(_factory.ClientFor(_tenant, Guid.NewGuid(), _user, Create), url)).StatusCode);   // another company
        Assert.Equal(HttpStatusCode.NotFound, (await Post(_factory.ClientFor(Guid.NewGuid(), _company, _user, Create), url)).StatusCode);   // another tenant
        Assert.Equal(calls, _upstream.CallCount);
        Assert.Equal(draft.Version, (await Stored("retry-1")).Version);

        // another user of the same company with the create permission finishes it
        var other = await Post(_factory.ClientFor(_tenant, _company, Guid.NewGuid(), Create), url);
        Assert.Equal(HttpStatusCode.OK, other.StatusCode);
        Assert.Equal("Posted", (await Json(other)).GetProperty("data").GetProperty("status").GetString());

        // a deleted record → 404
        _upstream.Script(c => c.IsReceipt, _ => FakeUpstream.Error(503, "INVENTORY_UNAVAILABLE"));
        await Post(Client(Create), "/api/grn", Body(), "retry-2");
        var deleted = await Stored("retry-2");
        await Grns.UpdateOneAsync(x => x.Id == deleted.Id, Builders<GoodsReceipt>.Update.Set(x => x.IsDeleted, true));
        var gone = await Post(Client(Create), $"/api/grn/{deleted.GrnId}/posting/retry");
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal("NOT_FOUND", await Code(gone));
    }

    [Fact]
    public async Task AC22_resolve_needs_the_reverse_permission_a_note_and_a_blocked_grn_and_files_one_row_without_the_note()
    {
        _upstream.Script(c => c.IsReversal, _ => FakeUpstream.Error(422, "REVERSAL_QUALITY_RECORD_LOCKED", "QR-9"));
        var blocked = await Post(Client(Create), "/api/grn", Body(GoodLine(), RejectedLine()), "resolve-1");
        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        var body = await Json(blocked);
        Assert.Equal("GRN_COMPENSATION_BLOCKED", body.GetProperty("errors")[0].GetString());
        Assert.Equal("REVERSAL_QUALITY_RECORD_LOCKED", body.GetProperty("errorDetails").GetProperty("blockedLines")[0].GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("errorDetails").GetProperty("message").GetString()));
        var grn = await Stored("resolve-1");
        var url = $"/api/grn/{grn.GrnId}/compensation/resolve";
        var calls = _upstream.CallCount;
        const string note = "kalite kararı verildi — stok kalite süreciyle ele alınacak";

        Assert.Equal(HttpStatusCode.Forbidden, (await Post(Client(Create, Read, Delete), url, new { note })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Post(_factory.ClientFor(_tenant, Guid.NewGuid(), _user, Reverse), url, new { note })).StatusCode);
        var empty = await Post(Client(Reverse), url, new { note = "  " });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal("VALIDATION_FAILED", await Code(empty));
        Assert.Empty(await Outbox());

        var resolved = await Post(Client(Reverse), url, new { note });
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
        Assert.Equal("ManuallyResolved", (await Json(resolved)).GetProperty("data").GetProperty("postingState").GetString());
        Assert.Equal(calls, _upstream.CallCount);                                           // no INVENTORY / TRACE call
        var row = Assert.Single(await Deliverable());
        Assert.Equal("ResolveGrnCompensationCommand", row.RequestType);
        Assert.Equal("LifecycleTransition", row.Operation);
        Assert.Equal(grn.Id, row.EntityId);
        Assert.DoesNotContain("kalite", row.ToBsonDocumentText());                          // the note never enters the central record

        var again = await Post(Client(Reverse), url, new { note });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("INVALID_STATE", await Code(again));
        Assert.Single(await Outbox());
    }

    [Fact]
    public async Task Error_text_follows_the_requests_language()
    {
        var client = Client(Create);
        client.DefaultRequestHeaders.AcceptLanguage.ParseAdd("tr-TR");
        await Post(client, "/api/grn", Body(), "lang-1");

        var reused = await Post(client, "/api/grn", Body(GoodLine(GrnHarness.Item2)), "lang-1");

        Assert.Equal(HttpStatusCode.Conflict, reused.StatusCode);
        var details = (await Json(reused)).GetProperty("errorDetails");
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", details.GetProperty("code").GetString());
        Assert.Contains("istek anahtarı", details.GetProperty("message").GetString());
    }
}

internal static class OutboxRowText
{
    /// <summary>The whole stored row as text — to assert what it does NOT carry.</summary>
    public static string ToBsonDocumentText(this CentralAuditOutboxRecord record)
        => MongoDB.Bson.BsonExtensionMethods.ToJson(record);
}
