using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Xunit;
using Diten.SupplyChainService.Application.Common;
using Diten.SupplyChainService.Application.Features.Returns;
using Diten.SupplyChainService.Application.Features.Claims;
using ReturnDomain = Diten.SupplyChainService.Domain.Features.Returns;
using ClaimDomain = Diten.SupplyChainService.Domain.Features.Claims;
using ReturnInfra = Diten.SupplyChainService.Infrastructure.Features.Returns;
using ClaimInfra = Diten.SupplyChainService.Infrastructure.Features.Claims;

namespace Diten.SupplyChainService.Tests.Common;

/// <summary>
/// The HTTP host for MOD-0186 Returns and MOD-0187 Claims. Gate 18.0 row 13 asks for SERVICE LOGS carrying
/// operation, result, correlation and replay, and that is an HTTP-level observation: the outcome lines live in
/// ReturnsController.cs:26 and ClaimsController.cs:28, which only a request reaches. Both modules' suites drive
/// their repositories directly — <c>ReturnReplayTests</c> and <c>ClaimReplayTests</c> never send a request — and
/// before this host the project had no HTTP seam for either (WebApplicationFactory appeared only for Loads,
/// Carriers, Shipments and the Sandop/Capacity host). So row 13 for these two was measurable only in a live
/// stack session, once, by hand. It is measurable here repeatably.
///
/// Unlike <see cref="SandopCapacityHttpHost"/> this host needs no composition tricks. Program.cs:76-79 already
/// registers AddReturnPersistence and AddClaimPersistence with both controllers, so the production host serves
/// these modules and nothing here changes what it composes. Two seams are replaced, and only because they
/// reach outside the process:
///   * the two reference readers, registered in production as typed HttpClients (Program.cs:77, :79), which
///     would otherwise call a real shipment service;
///   * MDM legal-entity validation, through the same StubLegalEntityValidation() the other hosts use.
///
/// The Returns stub is Gateway-like (MOD-0186 r12 §36.5, DL-6): it answers <see cref="ShipmentRoot"/>, a shipment root
/// fixed when the host is built, never the request's correlation, as a real reader behind the Gateway does (the
/// Gateway mints each call's X-Correlation-Id). The Claims stub still reads the request's own context and echoes its
/// correlation id back as the root: a Claims create is checked against it until the Claims revision (36.4).
/// </summary>
public sealed class ReturnsClaimsHttpHost : WebApplicationFactory<Program>
{
    private const string Secret = "returns-claims-http-host-signing-key-0123456789abcdef";

    public Guid Tenant { get; } = Guid.NewGuid();
    public Guid LegalEntity { get; } = Guid.NewGuid();
    public Guid Actor { get; } = Guid.NewGuid();

    /// <summary>The shipment every fixture body refers to; the stubs report it Delivered.</summary>
    public Guid Shipment { get; } = Guid.NewGuid();

    /// <summary>The shipment's lifecycleCorrelationId the Returns stub answers, fixed when the host is built (RC-6).</summary>
    public Guid ShipmentRoot { get; } = Guid.NewGuid();

    private readonly Dictionary<string, string?> _settings;

    public ReturnsClaimsHttpHost()
    {
        // No default: 27017-27021 is the operational band, so the suite fails closed without a lane URI.
        var mongo = Environment.GetEnvironmentVariable("RETURNS_MONGO_URI")
                    ?? Environment.GetEnvironmentVariable("CLAIMS_TEST_MONGO")
                    ?? throw new InvalidOperationException(
                        "Set RETURNS_MONGO_URI (or CLAIMS_TEST_MONGO) to the lane's loopback replica set; "
                        + "scripts/test-env/mvp6-test-mongo-env.sh prints it. There is no fallback port.");
        _settings = new Dictionary<string, string?>
        {
            ["Mongo:ConnectionString"] = mongo,
            ["Mongo:DatabaseName"] = "DitenSupplyChain_Mod0186_0187_Http_Test"
        };
        foreach (var (key, value) in AuthServiceToken.JwtSettings(Secret)) _settings[key] = value;
        // Each instance invents its own tenant and legal entity, so runs do not collide and the database need
        // not be dropped between them. Nothing outside this host's own database is touched.
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(c => c.AddInMemoryCollection(_settings));
        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(_settings));
        builder.ConfigureServices(s =>
        {
            s.StubLegalEntityValidation();
            // Replace, not add: the production registration is a typed HttpClient and would win otherwise.
            s.RemoveAll<IReturnReferenceReader>();
            s.RemoveAll<IClaimReferenceReader>();
            s.AddScoped<IReturnReferenceReader>(_ => new StubReturnReferenceReader(ShipmentRoot));
            s.AddScoped<IClaimReferenceReader>(p => new StubClaimReferenceReader(
                p.GetRequiredService<ClaimRequestContext>()));
        });
    }

    /// <summary>The service's own database, so a test reads back what the request wrote.</summary>
    public MongoDB.Driver.IMongoDatabase Database => Services.GetRequiredService<MongoDB.Driver.IMongoDatabase>();

    private sealed class StubReturnReferenceReader(Guid root) : IReturnReferenceReader
    {
        public Task<ReturnDomain.ReturnReferenceSnapshot> ObserveAsync(ReturnDomain.ReturnOrder order, CancellationToken ct) =>
            Task.FromResult(new ReturnDomain.ReturnReferenceSnapshot(order.ShipmentId, "Delivered",
                root, DateTimeOffset.UtcNow,
                [new ReturnDomain.ReturnSourceLine("1", "10", "EA", null, null)]));
    }

    private sealed class StubClaimReferenceReader(ClaimRequestContext context) : IClaimReferenceReader
    {
        public Task<ClaimDomain.ClaimReferenceSnapshot> ObserveAsync(ClaimDomain.Claim claim, CancellationToken ct) =>
            Task.FromResult(new ClaimDomain.ClaimReferenceSnapshot(claim.ShipmentId, "Delivered",
                claim.CarrierId, claim.CarrierId is null ? null : "Active",
                context.CorrelationId, DateTimeOffset.UtcNow));
    }

    /// <summary>
    /// AuthService's real token shape (<see cref="AuthServiceToken"/>). <paramref name="legalEntity"/> is kept for the
    /// callers' signature but is not a claim any more: the legal entity is the X-Legal-Entity-Id header (<see cref="Send"/>).
    /// </summary>
    public string Token(Guid? tenant = null, Guid? legalEntity = null, IEnumerable<string>? permissions = null, Guid? actor = null) =>
        AuthServiceToken.Mint(Secret, tenant ?? Tenant, actor ?? Actor, permissions ?? AllPermissions);

    /// <summary>The MDM legal-entity stub every request of this host consults; a test may set its outcome.</summary>
    public StubLegalEntityScopeValidator LegalEntityValidator =>
        (StubLegalEntityScopeValidator)Services.GetRequiredService<ILegalEntityScopeValidator>();

    /// <summary>
    /// Returns gates each transition on a permission of its own, not on the generic transition permission:
    /// ReturnPermissions.ForTarget maps Authorized/Rejected to …authorize, InTransit to …transit, and so on.
    /// Measured by omission — a token holding only …transition answered 403 on a transition to Authorized —
    /// so the per-target keys are enumerated from ForTarget rather than assumed.
    /// </summary>
    private static readonly string[] ReturnTargets =
        ["Authorized", "Rejected", "InTransit", "Cancelled", "Received", "Dispositioned", "Closed"];

    public static IReadOnlyList<string> AllPermissions =>
    [
        ReturnInfra.ReturnPermissions.Read, ReturnInfra.ReturnPermissions.Create,
        ReturnInfra.ReturnPermissions.Transition,
        .. ReturnTargets.Select(ReturnInfra.ReturnPermissions.ForTarget).OfType<string>().Distinct(),
        ClaimInfra.ClaimPermissions.Read, ClaimInfra.ClaimPermissions.Create,
        ClaimInfra.ClaimPermissions.Investigate, ClaimInfra.ClaimPermissions.Decide,
        ClaimInfra.ClaimPermissions.Settle
    ];

    /// <summary>A return create body for <see cref="Shipment"/>, matching ReturnWire.CreateValid.</summary>
    public JsonObject ReturnBody(string quantity = "1") => new()
    {
        ["shipmentId"] = Shipment.ToString(),
        ["reasonCode"] = "damaged",
        ["lines"] = new JsonArray(new JsonObject
        {
            ["shipmentLineNumber"] = "1", ["quantity"] = quantity, ["uomId"] = "EA"
        })
    };

    /// <summary>A claim create body for <see cref="Shipment"/>, matching ClaimWire's create validation.</summary>
    public JsonObject ClaimBody(string amount = "100.00") => new()
    {
        ["shipmentId"] = Shipment.ToString(),
        ["reasonCode"] = "damaged",
        ["claimedAmount"] = amount,
        ["currency"] = "CHF"
    };

    public sealed record Reply(int Status, string? Body, string? Correlation)
    {
        public JsonNode? Json => string.IsNullOrWhiteSpace(Body) ? null : JsonNode.Parse(Body);
        // Both modules nest the code: {"error":{"code":…},"contractVersion":"v1"}.
        public string? Code => Json?["error"]?["code"]?.GetValue<string>();
        public bool Replay => Json?["idempotentReplay"]?.GetValue<bool>() ?? false;
    }

    public async Task<Reply> Send(string method, string path, JsonNode? body = null, string? token = null,
        string? idempotencyKey = "k", string? correlation = null,
        Guid? tenant = null, Guid? legalEntity = null)
    {
        using var client = CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (idempotencyKey is not null) request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
        request.Headers.TryAddWithoutValidation("X-Tenant-Id", (tenant ?? Tenant).ToString());
        request.Headers.TryAddWithoutValidation("X-Legal-Entity-Id", (legalEntity ?? LegalEntity).ToString());
        request.Headers.TryAddWithoutValidation("X-Correlation-Id", correlation ?? Guid.NewGuid().ToString());
        if (body is not null)
            request.Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        using var response = await client.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        var header = response.Headers.TryGetValues("X-Correlation-Id", out var values) ? values.FirstOrDefault() : null;
        return new Reply((int)response.StatusCode, text, header);
    }
}

[CollectionDefinition("Returns Claims Http")]
public sealed class ReturnsClaimsHttpCollection : ICollectionFixture<ReturnsClaimsHttpHost>;
