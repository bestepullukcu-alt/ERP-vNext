using System.Globalization;
using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.Web.Controllers;
using Diten.Web.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.Web.Tests.Controllers;

// MOD-0187 Claims — same-origin adapter contract (pack §32.4/§32.8; CU-01, CU-02, CU-07…CU-09, CU-14, CU-18, CU-23).
// Built and run by R-4c.
public sealed class SupplyChainClaimsControllerTests
{
    private static readonly Guid Tenant = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly Guid LegalEntity = Guid.Parse("22222222-2222-4222-8222-222222222222");
    private static readonly Guid Trace = Guid.Parse("33333333-3333-4333-8333-333333333333");
    private static readonly Guid Shipment = Guid.Parse("44444444-4444-4444-8444-444444444444");
    private static readonly Guid Root = Guid.Parse("55555555-5555-4555-8555-555555555555");
    private static readonly Guid ClaimIdValue = Guid.Parse("66666666-6666-4666-8666-666666666666");
    private static readonly Guid Carrier = Guid.Parse("77777777-7777-4777-8777-777777777777");

    private const string Read = "supplychain.claims.read";
    private const string Create = "supplychain.claims.create";
    private const string Investigate = "supplychain.claims.investigate";
    private const string Decide = "supplychain.claims.decide";
    private const string Settle = "supplychain.claims.settle";
    private const string ShipmentRead = "supplychain.shipments.read";

    // ── List ────────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task List_forwards_only_the_two_published_query_keys_and_the_legal_entity_header()
    {
        var handler = new CaptureHandler(_ => Json(HttpStatusCode.OK, "{\"items\":[],\"total\":0,\"contractVersion\":\"v1\"}"));
        var controller = CreateController(handler, [Read]);

        var result = await controller.List(Shipment.ToString("D"), "Open", CancellationToken.None);

        Assert.Equal(StatusCodes.Status200OK, Assert.IsType<ContentResult>(result).StatusCode);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal($"http://localhost:5000/api/shipment-bundle/claims?shipmentId={Shipment:D}&status=Open", request.Uri);
        Assert.Equal("Bearer test-token", request.Headers["Authorization"]);
        Assert.Equal(Trace.ToString("D"), request.Headers["X-Correlation-Id"]);
        Assert.False(request.Headers.ContainsKey("X-Tenant-Id"));
        // R-2 (SHIPMENT-BUNDLE 3.2.0): ClaimContextMiddleware now REQUIRES X-Legal-Entity-Id. Before R-2 the
        // header was optional there because it defaulted to the legal_entity_id claim, which is why this
        // adapter deliberately sent no scope headers at all. With the claim gone it must send this one.
        // X-Tenant-Id stays absent: the middleware still defaults it from the token.
        Assert.Equal(LegalEntity.ToString("D"), request.Headers["X-Legal-Entity-Id"]);
        Assert.DoesNotContain("tenant", request.Uri, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("page", request.Uri, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task List_omits_absent_parameters()
    {
        var handler = new CaptureHandler(_ => Json(HttpStatusCode.OK, "{\"items\":[],\"total\":0}"));
        await CreateController(handler, [Read]).List(null, null, CancellationToken.None);
        Assert.Equal("http://localhost:5000/api/shipment-bundle/claims", Assert.Single(handler.Requests).Uri);
    }

    [Fact]
    public async Task List_without_read_is_403_FORBIDDEN_with_zero_gateway_calls()
    {
        var handler = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        var result = await CreateController(handler, [Create, ShipmentRead]).List(null, null, CancellationToken.None);
        AssertFailure(result, StatusCodes.Status403Forbidden, "FORBIDDEN");
        Assert.Empty(handler.Requests);
    }

    // ── Shipment resolve ────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Resolve_returns_number_status_and_carrier_only_never_the_root()
    {
        var handler = new CaptureHandler(_ => Json(HttpStatusCode.OK, ShipmentDetail("\"" + Root.ToString("D") + "\"", Carrier)));
        var controller = CreateController(handler, [Create, ShipmentRead]);

        var result = await controller.ResolveShipment(Shipment, CancellationToken.None);

        var json = JsonSerializer.Serialize(Assert.IsType<JsonResult>(result).Value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Contains("\"shipmentNumber\":\"SHP-2026-000001\"", json);
        Assert.Contains("\"status\":\"Dispatched\"", json);
        Assert.Contains($"\"carrierId\":\"{Carrier:D}\"", json);
        Assert.DoesNotContain(Root.ToString("D"), json);
        Assert.DoesNotContain("lifecycleCorrelationId", json);
        Assert.DoesNotContain("lines", json);
        var request = Assert.Single(handler.Requests);
        Assert.Equal($"http://localhost:5000/api/shipment-bundle/shipments/{Shipment:D}", request.Uri);
        // Shipment adapter header policy (A12): scope headers from the caller's claims.
        Assert.Equal(Tenant.ToString("D"), request.Headers["X-Tenant-Id"]);
        Assert.Equal(LegalEntity.ToString("D"), request.Headers["X-Legal-Entity-Id"]);
    }

    [Fact]
    public async Task Resolve_maps_a_shipment_404_to_the_single_safe_not_found()
    {
        var handler = new CaptureHandler(_ => Json(HttpStatusCode.NotFound,
            "{\"error\":{\"code\":\"SHIPMENT_NOT_FOUND\",\"message\":\"secret detail\"}}"));
        var result = await CreateController(handler, [Create, ShipmentRead]).ResolveShipment(Shipment, CancellationToken.None);
        var body = AssertFailure(result, StatusCodes.Status404NotFound, "CLAIM_NOT_FOUND");
        Assert.DoesNotContain("secret detail", body);
    }

    [Theory]
    [InlineData(Create)]        // missing G-SHIPREAD
    [InlineData(ShipmentRead)]  // missing create
    public async Task Resolve_needs_create_and_shipments_read(string onlyPermission)
    {
        var handler = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        var result = await CreateController(handler, [onlyPermission]).ResolveShipment(Shipment, CancellationToken.None);
        AssertFailure(result, StatusCodes.Status403Forbidden, "FORBIDDEN");
        Assert.Empty(handler.Requests);
    }

    // ── Create ──────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_forwards_the_exact_body_text_with_root_correlation_and_the_intent_key()
    {
        const string body = "{\"shipmentId\":\"44444444-4444-4444-8444-444444444444\",\"reasonCode\":\"\",\"claimedAmount\":\"000250.00\",\"currency\":\"usd\",\"evidenceReferenceIds\":[\"\",\"A\",\"A\"]}";
        var handler = new CaptureHandler(request => request.Uri.EndsWith("/claims", StringComparison.Ordinal)
            ? Json(HttpStatusCode.Created, $"{{\"claimId\":\"{ClaimIdValue:D}\",\"claimNumber\":\"CLM-1\",\"shipmentId\":\"{Shipment:D}\",\"status\":\"Open\",\"approvedAmount\":null,\"idempotentReplay\":false,\"contractVersion\":\"v1\"}}", Root)
            : Json(HttpStatusCode.OK, ShipmentDetail("\"" + Root.ToString("D") + "\"", null)));
        var controller = CreateController(handler, [Create, ShipmentRead], body, idempotencyKey: "intent-key-1");

        var result = await controller.Create(CancellationToken.None);

        Assert.Equal(StatusCodes.Status201Created, Assert.IsType<ContentResult>(result).StatusCode);
        Assert.Equal(2, handler.Requests.Count);
        var post = handler.Requests[1];
        Assert.Equal(HttpMethod.Post, post.Method);
        Assert.Equal("http://localhost:5000/api/shipment-bundle/claims", post.Uri);
        Assert.Equal(body, post.Body); // byte-exact: no trim, no uppercase, no number conversion
        Assert.Equal(Root.ToString("D"), post.Headers["X-Correlation-Id"]);
        Assert.Equal("intent-key-1", post.Headers["Idempotency-Key"]);
        Assert.False(post.Headers.ContainsKey("X-Tenant-Id"));
        // R-2 (SHIPMENT-BUNDLE 3.2.0): ClaimContextMiddleware now REQUIRES X-Legal-Entity-Id. Before R-2 the
        // header was optional there because it defaulted to the legal_entity_id claim, which is why this
        // adapter deliberately sent no scope headers at all. With the claim gone it must send this one.
        // X-Tenant-Id stays absent: the middleware still defaults it from the token.
        Assert.Equal(LegalEntity.ToString("D"), post.Headers["X-Legal-Entity-Id"]);
        // The browser gets its own trace back, never the root.
        Assert.Equal(Trace.ToString("D"), controller.Response.Headers["X-Correlation-Id"].ToString());
    }

    [Fact]
    public async Task Create_without_shipments_read_is_403_with_zero_gateway_calls()
    {
        var handler = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        var result = await CreateController(handler, [Create], "{\"shipmentId\":\"" + Shipment + "\"}", "k").Create(CancellationToken.None);
        AssertFailure(result, StatusCodes.Status403Forbidden, "FORBIDDEN");
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("null", StatusCodes.Status503ServiceUnavailable, "CLAIM_REFERENCE_INCOMPLETE")]
    [InlineData("\"\"", StatusCodes.Status503ServiceUnavailable, "CLAIM_REFERENCE_INCOMPLETE")]
    [InlineData(null, StatusCodes.Status503ServiceUnavailable, "CLAIM_REFERENCE_INCOMPLETE")]
    [InlineData("\"not-a-uuid\"", StatusCodes.Status502BadGateway, "CLAIM_REFERENCE_INVALID")]
    [InlineData("42", StatusCodes.Status502BadGateway, "CLAIM_REFERENCE_INVALID")]
    public async Task Create_with_an_unusable_root_never_calls_claims(string? rootJson, int status, string code)
    {
        var handler = new CaptureHandler(_ => Json(HttpStatusCode.OK, ShipmentDetail(rootJson, null)));
        var result = await CreateController(handler, [Create, ShipmentRead], "{\"shipmentId\":\"" + Shipment + "\"}", "k")
            .Create(CancellationToken.None);
        AssertFailure(result, status, code);
        Assert.Single(handler.Requests); // the Shipment lookup only
    }

    [Fact]
    public async Task Create_with_a_non_json_content_type_is_415()
    {
        var handler = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        var result = await CreateController(handler, [Create, ShipmentRead], "shipmentId=x", "k", contentType: "text/plain")
            .Create(CancellationToken.None);
        AssertFailure(result, StatusCodes.Status415UnsupportedMediaType, "UNSUPPORTED_MEDIA_TYPE");
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Create_without_an_idempotency_key_is_400_before_any_gateway_call()
    {
        var handler = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        var result = await CreateController(handler, [Create, ShipmentRead], "{\"shipmentId\":\"" + Shipment + "\"}", idempotencyKey: null)
            .Create(CancellationToken.None);
        AssertFailure(result, StatusCodes.Status400BadRequest, "INVALID_REQUEST");
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Create_error_envelope_keeps_the_backend_code_and_replaces_the_root_with_the_trace()
    {
        var handler = new CaptureHandler(request => request.Uri.EndsWith("/claims", StringComparison.Ordinal)
            ? Json(HttpStatusCode.UnprocessableEntity, $"{{\"error\":{{\"code\":\"CLAIM_CARRIER_MISMATCH\",\"message\":\"m\",\"correlationId\":\"{Root:D}\"}},\"contractVersion\":\"v1\"}}", Root)
            : Json(HttpStatusCode.OK, ShipmentDetail("\"" + Root.ToString("D") + "\"", Carrier)));
        var controller = CreateController(handler, [Create, ShipmentRead], "{\"shipmentId\":\"" + Shipment + "\"}", "k");

        var result = await controller.Create(CancellationToken.None);

        var text = AssertFailure(result, StatusCodes.Status422UnprocessableEntity, "CLAIM_CARRIER_MISMATCH");
        Assert.DoesNotContain(Root.ToString("D"), text);
        Assert.Contains(Trace.ToString("D"), text);
        Assert.Equal(Trace.ToString("D"), controller.Response.Headers["X-Correlation-Id"].ToString());
    }

    // MODULE-RECIPE 2.1 (R-4c): service down = a Gateway 5xx with no contract envelope. The page must keep the outcome open
    // (503 CLAIM_STORAGE_UNAVAILABLE, same-key retry), never relay a raw 502 or call it INTERNAL_ERROR.
    [Theory]
    [InlineData(HttpStatusCode.BadGateway, "")]
    [InlineData(HttpStatusCode.ServiceUnavailable, "")]
    [InlineData(HttpStatusCode.GatewayTimeout, "<html>gateway timeout</html>")]
    public async Task Upstream_server_failure_without_a_contract_body_becomes_storage_unavailable(HttpStatusCode upstream, string body)
    {
        var listHandler = new CaptureHandler(_ => new HttpResponseMessage(upstream) { Content = new StringContent(body) });
        var list = await CreateController(listHandler, [Read]).List(null, null, CancellationToken.None);
        AssertFailure(list, StatusCodes.Status503ServiceUnavailable, "CLAIM_STORAGE_UNAVAILABLE");

        var createHandler = new CaptureHandler(request => request.Uri.EndsWith("/claims", StringComparison.Ordinal)
            ? new HttpResponseMessage(upstream) { Content = new StringContent(body) }
            : Json(HttpStatusCode.OK, ShipmentDetail("\"" + Root.ToString("D") + "\"", Carrier)));
        var create = await CreateController(createHandler, [Create, ShipmentRead], "{\"shipmentId\":\"" + Shipment + "\"}", "k")
            .Create(CancellationToken.None);
        var text = AssertFailure(create, StatusCodes.Status503ServiceUnavailable, "CLAIM_STORAGE_UNAVAILABLE");
        Assert.Contains(Trace.ToString("D"), text);
    }

    [Fact]
    public async Task A_published_server_code_passes_through_with_its_status()
    {
        var handler = new CaptureHandler(_ => Json(HttpStatusCode.ServiceUnavailable,
            $"{{\"error\":{{\"code\":\"CLAIM_REFERENCE_UNAVAILABLE\",\"message\":\"m\",\"correlationId\":\"{Trace:D}\"}},\"contractVersion\":\"v1\"}}"));
        var result = await CreateController(handler, [Read]).List(null, null, CancellationToken.None);
        AssertFailure(result, StatusCodes.Status503ServiceUnavailable, "CLAIM_REFERENCE_UNAVAILABLE");
    }

    // ── Transition ──────────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("Withdrawn", new[] { Create, ShipmentRead })]     // create-only cannot withdraw
    [InlineData("Closed", new[] { Settle, ShipmentRead })]        // settle-only cannot close
    [InlineData("Approved", new[] { Investigate, ShipmentRead })] // decide needed
    [InlineData("Settled", new[] { Decide, ShipmentRead })]       // settle needed
    [InlineData("Investigating", new[] { Investigate })]          // G-SHIPREAD missing
    public async Task Transition_denies_without_the_exact_target_key_and_calls_nothing(string target, string[] permissions)
    {
        var handler = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        var body = $"{{\"targetStatus\":\"{target}\",\"occurredAt\":\"2026-09-26T10:00:00+03:00\"}}";
        var result = await CreateController(handler, permissions, body, "k").Transition(ClaimIdValue, Shipment, CancellationToken.None);
        AssertFailure(result, StatusCodes.Status403Forbidden, "FORBIDDEN");
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("Investigating", Investigate)]
    [InlineData("Withdrawn", Investigate)]
    [InlineData("Approved", Decide)]
    [InlineData("Rejected", Decide)]
    [InlineData("Settled", Settle)]
    [InlineData("Closed", Decide)]
    public async Task Transition_forwards_body_text_with_root_and_no_shipment_hint(string target, string key)
    {
        var body = $"{{\"targetStatus\":\"{target}\",\"occurredAt\":\"2026-09-26T10:00:00.5+03:00\",\"note\":\"\"}}";
        var handler = new CaptureHandler(request => request.Uri.EndsWith("/transition", StringComparison.Ordinal)
            ? Json(HttpStatusCode.OK, $"{{\"claimId\":\"{ClaimIdValue:D}\",\"claimNumber\":\"CLM-1\",\"shipmentId\":\"{Shipment:D}\",\"status\":\"{target}\",\"idempotentReplay\":true,\"contractVersion\":\"v1\"}}", Root)
            : Json(HttpStatusCode.OK, ShipmentDetail("\"" + Root.ToString("D") + "\"", null)));

        var result = await CreateController(handler, [key, ShipmentRead], body, "k-2").Transition(ClaimIdValue, Shipment, CancellationToken.None);

        Assert.Equal(StatusCodes.Status200OK, Assert.IsType<ContentResult>(result).StatusCode);
        var post = handler.Requests[1];
        Assert.Equal($"http://localhost:5000/api/shipment-bundle/claims/{ClaimIdValue:D}/transition", post.Uri);
        Assert.Equal(body, post.Body);
        Assert.DoesNotContain("shipmentId", post.Body);
        Assert.Equal(Root.ToString("D"), post.Headers["X-Correlation-Id"]);
        Assert.Equal("k-2", post.Headers["Idempotency-Key"]);
    }

    [Fact]
    public async Task Transition_without_a_shipment_hint_is_400()
    {
        var handler = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        var body = "{\"targetStatus\":\"Investigating\",\"occurredAt\":\"2026-09-26T10:00:00Z\"}";
        var result = await CreateController(handler, [Investigate, ShipmentRead], body, "k").Transition(ClaimIdValue, null, CancellationToken.None);
        AssertFailure(result, StatusCodes.Status400BadRequest, "INVALID_REQUEST");
        Assert.Empty(handler.Requests);
    }

    // ── WP-0187-PICK-01 eligible-shipment picker (§2.1; K-AC-1…K-AC-4) ──────────────────────────────────────────

    private const string CrmRead = "crm.account.read";
    private const string ShipmentPath = "http://localhost:5000/api/shipment-bundle/shipments?";
    private const string CrmPath = "http://localhost:5000/api/crm/accounts/";
    private const string CustomerA = "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa";
    private const string CustomerB = "bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb";
    private const string CustomerC = "cccccccc-cccc-4ccc-8ccc-cccccccccccc";

    // T-3: the five claim-eligible statuses as a fixed array — the single source itself is a sabotage target (PS-4/PS-5).
    private static readonly string[] ClaimEligibleStatuses = ["Dispatched", "InTransit", "Delivered", "Exception", "Closed"];

    private static string Page(int filteredTotal, params string[] rows) =>
        $"{{\"items\":[{string.Join(',', rows)}],\"total\":{filteredTotal},\"filteredTotal\":{filteredTotal},\"contractVersion\":\"v1\"}}";

    private static string Row(string shipmentId, string? customerRef = null, string number = "SHP-1", string status = "Delivered") =>
        $"{{\"shipmentId\":\"{shipmentId}\",\"shipmentNumber\":\"{number}\",\"status\":\"{status}\",\"plannedShipAt\":\"2026-12-01T08:00:00Z\","
        + $"\"plannedDeliverAt\":\"2026-12-02T08:00:00Z\",\"carrierId\":\"{Carrier:D}\",\"lifecycleCorrelationId\":\"{Root:D}\""
        + (customerRef is null ? string.Empty : $",\"customerRef\":\"{customerRef}\"") + "}";

    private static JsonElement Body(IActionResult result)
    {
        var content = Assert.IsType<ContentResult>(result);
        Assert.Equal(StatusCodes.Status200OK, content.StatusCode);
        return JsonDocument.Parse(content.Content!).RootElement.Clone();
    }

    private static Dictionary<string, string> QueryOf(string uri) =>
        new Uri(uri).Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair => pair.Split('=', 2))
            .ToDictionary(pair => pair[0], pair => Uri.UnescapeDataString(pair.Length > 1 ? pair[1] : string.Empty), StringComparer.Ordinal);

    [Theory] // T-1 (K-AC-2; PS-1, PS-2)
    [InlineData(false, new[] { Create })]
    [InlineData(false, new[] { ShipmentRead })]
    [InlineData(false, new string[0])]
    [InlineData(false, new[] { Read, ShipmentRead })]   // the create picker needs .create, not .read
    [InlineData(true, new[] { Read })]
    [InlineData(true, new[] { ShipmentRead })]
    [InlineData(true, new[] { Create, ShipmentRead })]   // the filter picker needs .read
    public async Task Eligible_shipments_needs_create_and_shipments_read(bool any, string[] permissions)
    {
        var handler = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        var result = await CreateController(handler, permissions).EligibleShipments(null, 1, any, CancellationToken.None);
        AssertFailure(result, StatusCodes.Status403Forbidden, "FORBIDDEN");
        Assert.Empty(handler.Requests);
    }

    [Fact] // T-2 (K-AC-1; PS-3)
    public async Task Eligible_shipments_scope_rides_headers_only()
    {
        var handler = new CaptureHandler(request => request.Uri.StartsWith(CrmPath, StringComparison.Ordinal)
            ? Json(HttpStatusCode.OK, "{\"data\":{\"accountName\":\"Acme\",\"accountCode\":\"C-1\"}}")
            : Json(HttpStatusCode.OK, Page(1, Row(Shipment.ToString("D"), CustomerA))));
        var result = await CreateController(handler, [Read, ShipmentRead, CrmRead]).EligibleShipments(null, 1, true, CancellationToken.None);

        Body(result);
        Assert.Equal(2, handler.Requests.Count);
        Assert.Contains(handler.Requests, r => r.Uri.StartsWith(ShipmentPath, StringComparison.Ordinal));
        Assert.Contains(handler.Requests, r => r.Uri == CrmPath + CustomerA);
        Assert.All(handler.Requests, request =>
        {
            Assert.DoesNotContain("legalEntityId", request.Uri, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("tenantId", request.Uri, StringComparison.OrdinalIgnoreCase);
            Assert.Equal("Bearer test-token", request.Headers["Authorization"]);
            Assert.Equal(Tenant.ToString("D"), request.Headers["X-Tenant-Id"]);
            Assert.Equal(LegalEntity.ToString("D"), request.Headers["X-Legal-Entity-Id"]);
            Assert.Equal(Trace.ToString("D"), request.Headers["X-Correlation-Id"]);
        });

        var noCompany = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        AssertFailure(await CreateController(noCompany, [Create, ShipmentRead], withLegalEntity: false)
            .EligibleShipments(null, 1, false, CancellationToken.None), StatusCodes.Status400BadRequest, "INVALID_REQUEST");
        Assert.Empty(noCompany.Requests);

        var noTenant = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        AssertFailure(await CreateController(noTenant, [Create, ShipmentRead], withTenant: false)
            .EligibleShipments(null, 1, false, CancellationToken.None), StatusCodes.Status403Forbidden, "FORBIDDEN");
        Assert.Empty(noTenant.Requests);
    }

    [Fact] // T-3 (K-AC-3; PS-4, PS-5, PS-6)
    public async Task Eligible_shipments_queries_each_claim_eligible_status_once()
    {
        var create = new CaptureHandler(_ => Json(HttpStatusCode.OK, Page(0)));
        Body(await CreateController(create, [Create, ShipmentRead]).EligibleShipments(" 0042 ", 2, false, CancellationToken.None));
        Assert.Equal(ClaimEligibleStatuses.Length, create.Requests.Count);
        Assert.Equal(ClaimEligibleStatuses, create.Requests.Select(r => QueryOf(r.Uri)["status"]).ToArray());
        Assert.All(create.Requests, request =>
        {
            Assert.StartsWith(ShipmentPath, request.Uri, StringComparison.Ordinal);
            var query = QueryOf(request.Uri);
            Assert.Equal("2", query["page"]);
            Assert.Equal("20", query["pageSize"]);
            Assert.Equal("plannedShipAt", query["orderBy"]);
            Assert.Equal("desc", query["orderDir"]);
            Assert.Equal("0042", query["search"]);
            Assert.Equal(new[] { "page", "pageSize", "orderBy", "orderDir", "status", "search" }, query.Keys.ToArray());
        });

        var filter = new CaptureHandler(_ => Json(HttpStatusCode.OK, Page(0)));
        Body(await CreateController(filter, [Read, ShipmentRead]).EligibleShipments("a&b", 1, true, CancellationToken.None));
        var only = Assert.Single(filter.Requests);
        Assert.False(QueryOf(only.Uri).ContainsKey("status"));
        Assert.Contains("search=a%26b", only.Uri, StringComparison.Ordinal);

        var blank = new CaptureHandler(_ => Json(HttpStatusCode.OK, Page(0)));
        Body(await CreateController(blank, [Read, ShipmentRead]).EligibleShipments("   ", 1, true, CancellationToken.None));
        Assert.False(QueryOf(Assert.Single(blank.Requests).Uri).ContainsKey("search"));

        foreach (var (search, page) in new (string?, int)[] { (null, 0), (null, 51), (new string('9', 101), 1) })
        {
            var refused = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
            AssertFailure(await CreateController(refused, [Create, ShipmentRead]).EligibleShipments(search, page, false, CancellationToken.None),
                StatusCodes.Status400BadRequest, "INVALID_REQUEST");
            Assert.Empty(refused.Requests);
        }
    }

    [Fact] // T-4 (K-AC-4; PS-7)
    public async Task Eligible_shipments_projects_five_fields_and_never_the_root()
    {
        var handler = new CaptureHandler(_ => Json(HttpStatusCode.OK,
            Page(25, Row(Shipment.ToString("D"), CustomerA), Row("not-a-uuid", CustomerA, "SHP-X"))));
        var body = Body(await CreateController(handler, [Read, ShipmentRead]).EligibleShipments(null, 1, true, CancellationToken.None));

        Assert.Equal(new[] { "items", "hasMore" }, body.EnumerateObject().Select(p => p.Name).ToArray());
        Assert.True(body.GetProperty("hasMore").GetBoolean()); // 1 × 20 < 25
        var item = Assert.Single(body.GetProperty("items").EnumerateArray());
        Assert.Equal(new[] { "id", "number", "date", "status", "customer" }, item.EnumerateObject().Select(p => p.Name).ToArray());
        Assert.Equal(Shipment.ToString("D"), item.GetProperty("id").GetString());
        Assert.Equal("SHP-1", item.GetProperty("number").GetString());
        Assert.Equal("2026-12-02T08:00:00Z", item.GetProperty("date").GetString());
        Assert.Equal("Delivered", item.GetProperty("status").GetString());
        var text = body.GetRawText();
        foreach (var leak in new[] { Root.ToString("D"), Carrier.ToString("D"), CustomerA, "lifecycleCorrelationId", "carrierId", "customerRef", "SHP-X" })
        {
            Assert.DoesNotContain(leak, text);
        }

        var down = new CaptureHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway) { Content = new StringContent(string.Empty) });
        AssertFailure(await CreateController(down, [Read, ShipmentRead]).EligibleShipments(null, 1, true, CancellationToken.None),
            StatusCodes.Status503ServiceUnavailable, "CLAIM_REFERENCE_UNAVAILABLE");
        var broken = new CaptureHandler(_ => Json(HttpStatusCode.OK, "{\"items\":{}}"));
        AssertFailure(await CreateController(broken, [Read, ShipmentRead]).EligibleShipments(null, 1, true, CancellationToken.None),
            StatusCodes.Status503ServiceUnavailable, "CLAIM_REFERENCE_UNAVAILABLE");
        var denied = new CaptureHandler(_ => Json(HttpStatusCode.Forbidden, "{\"error\":{\"code\":\"SECRET\"}}"));
        var deniedBody = AssertFailure(await CreateController(denied, [Read, ShipmentRead]).EligibleShipments(null, 1, true, CancellationToken.None),
            StatusCodes.Status403Forbidden, "FORBIDDEN");
        Assert.DoesNotContain("SECRET", deniedBody);
    }

    [Fact] // T-8 (K-AC-2 CRM half; PS-8, PS-9, PS-10, PS-11)
    public async Task Eligible_shipments_customer_follows_crm_permission_and_states()
    {
        const string upper = "DDDDDDDD-DDDD-4DDD-8DDD-DDDDDDDDDDDD";
        var ids = Enumerable.Range(1, 7).Select(i => new Guid(i, 0, 0, new byte[8]).ToString("D")).ToArray();
        var page = Page(7,
            Row(ids[0]),                     // no customerRef → oldRecord
            Row(ids[1], upper),              // upper case → notFound, no CRM call
            Row(ids[2], "broken"),           // malformed → notFound, no CRM call
            Row(ids[3], CustomerA),          // CRM 404 → notFound
            Row(ids[4], CustomerB),          // CRM 200 → resolved
            Row(ids[5], CustomerC),          // CRM 503 → unavailable, the row stays
            Row(ids[6], CustomerB));         // same customerRef → one CRM read
        HttpResponseMessage Respond(CapturedRequest request) => request.Uri switch
        {
            CrmPath + CustomerA => Json(HttpStatusCode.NotFound, "{}"),
            CrmPath + CustomerB => Json(HttpStatusCode.OK, "{\"data\":{\"accountName\":\"Acme Ltd\",\"accountCode\":\"C-042\"}}"),
            CrmPath + CustomerC => Json(HttpStatusCode.ServiceUnavailable, "{}"),
            _ when request.Uri.StartsWith(CrmPath, StringComparison.Ordinal) => throw new InvalidOperationException("unexpected CRM read " + request.Uri),
            _ => Json(HttpStatusCode.OK, page)
        };

        var withoutCrm = new CaptureHandler(Respond);
        var plain = Body(await CreateController(withoutCrm, [Read, ShipmentRead]).EligibleShipments(null, 1, true, CancellationToken.None));
        Assert.All(plain.GetProperty("items").EnumerateArray(), item => Assert.Equal(JsonValueKind.Null, item.GetProperty("customer").ValueKind));
        Assert.DoesNotContain(withoutCrm.Requests, r => r.Uri.StartsWith(CrmPath, StringComparison.Ordinal));

        var withCrm = new CaptureHandler(Respond);
        var body = Body(await CreateController(withCrm, [Read, ShipmentRead, CrmRead]).EligibleShipments(null, 1, true, CancellationToken.None));
        var customers = body.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("customer")).ToArray();
        Assert.Equal(7, customers.Length);
        Assert.Equal(new[] { "oldRecord", "notFound", "notFound", "notFound", "resolved", "unavailable", "resolved" },
            customers.Select(c => c.GetProperty("state").GetString()).ToArray());
        Assert.Equal("Acme Ltd", customers[4].GetProperty("name").GetString());
        Assert.Equal("C-042", customers[4].GetProperty("code").GetString());
        Assert.Equal(customers[4].GetRawText(), customers[6].GetRawText());
        var crmReads = withCrm.Requests.Where(r => r.Uri.StartsWith(CrmPath, StringComparison.Ordinal)).Select(r => r.Uri).OrderBy(u => u, StringComparer.Ordinal).ToArray();
        Assert.Equal(new[] { CrmPath + CustomerA, CrmPath + CustomerB, CrmPath + CustomerC }, crmReads);
    }

    // ── WP-0187-BRD-01 (CCC-4, CCC-8): GET api/create-options — reason and currency from Reference Data ───────────

    private const string ReasonSetUrl = "http://localhost:5000/api/lookups/reference-data/consumable-sets/logistics-claim-reason/published-values";
    private const string CurrencySetUrl = "http://localhost:5000/api/lookups/reference-data/consumable-sets/currency-minor-units/published-values";

    private static string Published(string setCode, params string[] items) =>
        $"{{\"data\":{{\"setCode\":\"{setCode}\",\"versionNumber\":3,\"publishedAt\":null,\"items\":[{string.Join(',', items)}]}},\"statusCode\":200,\"isSuccess\":true}}";

    private static string Item(string code, string label, int sort, bool active = true, string? attributes = null) =>
        $"{{\"code\":\"{code}\",\"label\":\"{label}\",\"description\":\"secret description\",\"isActive\":{(active ? "true" : "false")},\"sortOrder\":{sort},\"attributes\":{attributes ?? "null"}}}";

    private static async Task<JsonElement> CreateOptionsBody(CaptureHandler handler, string culture = "en")
    {
        var previous = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = new CultureInfo(culture);
        try
        {
            var result = await CreateController(handler, [Create]).CreateOptions(CancellationToken.None);
            return Body(result);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Theory] // T-1 (AC-1; PS-1, PS-2)
    [InlineData("")]
    [InlineData(Read)]
    [InlineData(Read + "," + ShipmentRead)]
    public async Task Create_options_needs_create_permission(string held)
    {
        var permissions = held.Split(',', StringSplitOptions.RemoveEmptyEntries);
        var handler = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        AssertFailure(await CreateController(handler, permissions).CreateOptions(CancellationToken.None),
            StatusCodes.Status403Forbidden, "FORBIDDEN");
        Assert.Empty(handler.Requests);

        var anonymous = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        AssertFailure(await CreateController(anonymous, [Create], withToken: false).CreateOptions(CancellationToken.None),
            StatusCodes.Status401Unauthorized, "UNAUTHENTICATED");
        Assert.Empty(anonymous.Requests);

        var tenantless = new CaptureHandler(_ => throw new InvalidOperationException("must not be called"));
        AssertFailure(await CreateController(tenantless, [Create], withTenant: false).CreateOptions(CancellationToken.None),
            StatusCodes.Status403Forbidden, "FORBIDDEN");
        Assert.Empty(tenantless.Requests);
    }

    [Fact] // T-2 (AC-2, D-2; PS-3)
    public async Task Create_options_reads_the_two_sets_by_tenant_header_only()
    {
        var handler = new CaptureHandler(request => Json(HttpStatusCode.OK,
            Published(request.Uri.Contains("currency", StringComparison.Ordinal) ? "currency-minor-units" : "logistics-claim-reason")));
        await CreateOptionsBody(handler);

        Assert.Equal(new[] { CurrencySetUrl, ReasonSetUrl }, handler.Requests.Select(r => r.Uri).OrderBy(u => u, StringComparer.Ordinal).ToArray());
        Assert.All(handler.Requests, request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal(Tenant.ToString("D"), request.Headers["X-Tenant-Id"]);
            Assert.Equal("Bearer test-token", request.Headers["Authorization"]);
            Assert.False(request.Headers.ContainsKey("X-Legal-Entity-Id"));
            Assert.DoesNotContain("?", request.Uri, StringComparison.Ordinal);
            foreach (var key in new[] { "scope_key", "legalEntityId", "tenantId" })
            {
                Assert.DoesNotContain(key, request.Uri, StringComparison.OrdinalIgnoreCase);
            }
        });
    }

    [Fact] // T-3 (AC-3; PS-4, PS-5)
    public async Task Create_options_projects_code_and_label_only()
    {
        var handler = new CaptureHandler(request => Json(HttpStatusCode.OK, request.Uri == ReasonSetUrl
            ? Published("logistics-claim-reason",
                Item("OTHER", "Other", 90),
                Item("LOST", "Lost shipment", 60, attributes: "{\"label_tr\":\"Kayıp gönderi\"}"),
                Item("RETIRED", "Retired", 5, active: false),
                Item("  ", "Blank", 1),
                Item("lost", "Lost again", 61),
                Item("TRANSIT_DAMAGE", "Damaged in transit", 10))
            : Published("currency-minor-units",
                Item("USD", "US Dollar", 0),
                Item("usd", "lower", 0),
                Item("EURO", "Euro text", 0),
                Item("EUR", "Euro", 0),
                Item("TRY", "Turkish Lira", 0, active: false))));

        var body = await CreateOptionsBody(handler);

        Assert.Equal(new[] { "reasons", "currencies" }, body.EnumerateObject().Select(p => p.Name).ToArray());
        var reasons = body.GetProperty("reasons");
        Assert.Equal(new[] { "state", "items" }, reasons.EnumerateObject().Select(p => p.Name).ToArray());
        Assert.Equal("ok", reasons.GetProperty("state").GetString());
        Assert.Equal(new[] { "TRANSIT_DAMAGE", "LOST", "OTHER" }, Codes(reasons));
        Assert.Equal(new[] { "Damaged in transit", "Lost shipment", "Other" },
            reasons.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("label").GetString()).ToArray());
        Assert.All(reasons.GetProperty("items").EnumerateArray(),
            item => Assert.Equal(new[] { "code", "label" }, item.EnumerateObject().Select(p => p.Name).ToArray()));

        var currencies = body.GetProperty("currencies");
        Assert.Equal("ok", currencies.GetProperty("state").GetString());
        Assert.Equal(new[] { "EUR", "USD" }, Codes(currencies));
        var text = body.GetRawText();
        foreach (var leak in new[] { "secret description", "attributes", "versionNumber", "RETIRED", "EURO", "\"usd\"", "TRY", "Blank" })
        {
            Assert.DoesNotContain(leak, text);
        }

        static string?[] Codes(JsonElement list) => list.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("code").GetString()).ToArray();
    }

    [Fact] // T-4 (AC-4; PS-7)
    public async Task One_unreadable_set_does_not_hide_the_other()
    {
        var notPublished = new CaptureHandler(request => request.Uri == ReasonSetUrl
            ? Json(HttpStatusCode.NotFound, "{\"errors\":[\"reference_set_not_published secret-body\"],\"statusCode\":404}")
            : Json(HttpStatusCode.OK, Published("currency-minor-units", Item("EUR", "Euro", 0))));
        var body = await CreateOptionsBody(notPublished);
        Assert.Equal("unavailable", body.GetProperty("reasons").GetProperty("state").GetString());
        Assert.Empty(body.GetProperty("reasons").GetProperty("items").EnumerateArray());
        Assert.Equal("ok", body.GetProperty("currencies").GetProperty("state").GetString());
        Assert.DoesNotContain("secret-body", body.GetRawText());

        // A Gateway 502 with an empty body (the shared reader then tries the consumer path once, which fails the same way).
        var down = new CaptureHandler(request => request.Uri.Contains("logistics-claim-reason", StringComparison.Ordinal)
            ? new HttpResponseMessage(HttpStatusCode.BadGateway) { Content = new StringContent(string.Empty) }
            : Json(HttpStatusCode.OK, Published("currency-minor-units", Item("EUR", "Euro", 0))));
        body = await CreateOptionsBody(down);
        Assert.Equal("unavailable", body.GetProperty("reasons").GetProperty("state").GetString());
        Assert.Equal("ok", body.GetProperty("currencies").GetProperty("state").GetString());

        var broken = new CaptureHandler(request => request.Uri == CurrencySetUrl
            ? Json(HttpStatusCode.OK, "{\"data\":{\"items\":{}}}")
            : Json(HttpStatusCode.OK, Published("logistics-claim-reason", Item("OTHER", "Other", 90))));
        body = await CreateOptionsBody(broken);
        Assert.Equal("ok", body.GetProperty("reasons").GetProperty("state").GetString());
        Assert.Equal("unavailable", body.GetProperty("currencies").GetProperty("state").GetString());

        var garbage = new CaptureHandler(_ => Json(HttpStatusCode.OK, "<html>not json"));
        body = await CreateOptionsBody(garbage);
        Assert.Equal("unavailable", body.GetProperty("reasons").GetProperty("state").GetString());
        Assert.Equal("unavailable", body.GetProperty("currencies").GetProperty("state").GetString());
        Assert.DoesNotContain("html", body.GetRawText());
    }

    // ── Route surface (W-01 frontend half; CU-SCR-02/03; §32.3) ─────────────────────────────────────────────────

    [Fact]
    public void View_routes_are_exactly_the_manifest_page()
    {
        var prefix = "/" + typeof(SupplyChainClaimsController).GetCustomAttribute<RouteAttribute>()!.Template;
        var viewRoutes = Actions()
            .SelectMany(m => m.GetCustomAttributes<HttpGetAttribute>())
            .Select(a => a.Template ?? string.Empty)
            .Where(template => !template.StartsWith("api", StringComparison.Ordinal))
            .Select(template => template.Length == 0 ? prefix : $"{prefix}/{template}")
            .ToHashSet(StringComparer.Ordinal);
        Assert.Equal(new HashSet<string>(StringComparer.Ordinal) { "/SupplyChain/Claims" }, viewRoutes);
    }

    [Fact]
    public void Adapter_surface_is_exactly_the_four_bound_operations_the_shipment_picker_and_the_create_options()
    {
        var routes = Actions()
            .SelectMany(m => m.GetCustomAttributes<HttpMethodAttribute>().Select(a => $"{string.Join(',', a.HttpMethods)} {a.Template}"))
            .Where(route => route.Contains(" api", StringComparison.Ordinal))
            .OrderBy(route => route, StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(new[]
        {
            "GET api",
            "GET api/create-options",
            "GET api/eligible-shipments",
            "GET api/shipments/{shipmentId:guid}",
            "POST api",
            "POST api/{claimId:guid}/transition"
        }, routes);
        Assert.DoesNotContain(Actions(), m => m.GetCustomAttributes<HttpDeleteAttribute>().Any()
                                             || m.GetCustomAttributes<HttpPutAttribute>().Any()
                                             || m.GetCustomAttributes<HttpPatchAttribute>().Any());
    }

    [Fact]
    public void Every_adapter_is_a_json_endpoint_and_every_post_validates_antiforgery()
    {
        foreach (var method in Actions().Where(m => m.GetCustomAttributes<HttpMethodAttribute>()
                     .Any(a => (a.Template ?? string.Empty).StartsWith("api", StringComparison.Ordinal))))
        {
            Assert.NotNull(method.GetCustomAttribute<JsonAdapterEndpointAttribute>());
            if (method.GetCustomAttributes<HttpPostAttribute>().Any())
            {
                Assert.NotNull(method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
            }
        }
    }

    // ── helpers ─────────────────────────────────────────────────────────────────────────────────────────────────

    private static IEnumerable<MethodInfo> Actions() => typeof(SupplyChainClaimsController)
        .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

    private static string ShipmentDetail(string? rootJson, Guid? carrier)
    {
        var carrierJson = carrier is null ? "null" : $"\"{carrier:D}\"";
        var root = rootJson is null ? string.Empty : $",\"lifecycleCorrelationId\":{rootJson}";
        return $"{{\"shipmentId\":\"{Shipment:D}\",\"shipmentNumber\":\"SHP-2026-000001\",\"status\":\"Dispatched\",\"carrierId\":{carrierJson},"
               + $"\"lines\":[{{\"lineNumber\":\"1\"}}],\"contractVersion\":\"v1\"{root}}}";
    }

    private static string AssertFailure(IActionResult result, int status, string code)
    {
        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(status, objectResult.StatusCode);
        var json = JsonSerializer.Serialize(objectResult.Value);
        Assert.Contains($"\"code\":\"{code}\"", json);
        Assert.Contains("\"contractVersion\":\"v1\"", json);
        return json;
    }

    private static SupplyChainClaimsController CreateController(CaptureHandler handler, string[] permissions,
        string? body = null, string? idempotencyKey = null, string contentType = "application/json",
        bool withLegalEntity = true, bool withTenant = true, bool withToken = true)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            { ["GatewayUrl"] = "http://localhost:5000" }).Build();
        var controller = new SupplyChainClaimsController(new HttpClient(handler), configuration,
            NullLogger<SupplyChainClaimsController>.Instance);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "claims-tester"),
            new("legal_entity_id", LegalEntity.ToString("D"))
        };
        if (withTenant) claims.Add(new Claim("tenant_id", Tenant.ToString("D")));
        claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));
        var context = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
        // R-2 (SHIPMENT-BUNDLE 3.2.0): the adapter reads LegalEntityId from the query, not the token, so the
        // harness sends what the page sends. The adapter builds the downstream query from bound action
        // parameters only, so this key never reaches the gateway.
        if (withLegalEntity) context.Request.QueryString = new QueryString("?legalEntityId=" + LegalEntity.ToString("D"));
        if (withToken) context.Request.Headers.Cookie = "access_token=test-token";
        context.Request.Headers["X-Correlation-Id"] = Trace.ToString("D");
        if (idempotencyKey is not null) context.Request.Headers["Idempotency-Key"] = idempotencyKey;
        if (body is not null)
        {
            context.Request.ContentType = contentType;
            context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(body));
        }

        controller.ControllerContext = new ControllerContext { HttpContext = context };
        return controller;
    }

    private static HttpResponseMessage Json(HttpStatusCode status, string body, Guid? correlation = null)
    {
        var response = new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        response.Headers.TryAddWithoutValidation("X-Correlation-Id", (correlation ?? Trace).ToString("D"));
        return response;
    }

    private sealed record CapturedRequest(HttpMethod Method, string Uri, Dictionary<string, string> Headers, string Body);

    private sealed class CaptureHandler(Func<CapturedRequest, HttpResponseMessage> responder) : HttpMessageHandler
    {
        public List<CapturedRequest> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in request.Headers) headers[header.Key] = string.Join(',', header.Value);
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            var captured = new CapturedRequest(request.Method, request.RequestUri?.ToString() ?? string.Empty, headers, body);
            lock (Requests) Requests.Add(captured); // the picker's customer reads run concurrently
            return responder(captured);
        }
    }
}
