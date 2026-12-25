using System.Collections.Concurrent;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Tests.Testing;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Enums;
using Diten.AuthService.Infrastructure.Services;
using Diten.AuthService.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

[CollectionDefinition(Name)]
public sealed class SupplierBindingCollection : ICollectionFixture<SupplierBindingTestHost>
{
    public const string Name = "MOD-0360-FU01 supplier bindings";
}

/// <summary>
/// MOD-0360-FU01 — the REAL AuthService Api (JWT validation, tenant resolution, [HasPermission], the production
/// handlers, repository and eligibility client) on a test-owned single-node REPLICA SET (the binding writes are Mongo
/// transactions), with its three outbound edges replaced:
/// <list type="bullet">
/// <item>Procurement, behind the Gateway address: the <see cref="ProcurementContractTwin"/> — a real HTTP server the
/// production <c>SupplierEligibilityClient</c> calls through its real typed client;</item>
/// <item>Platform (central audit, quota): <see cref="FakePlatformEdge"/> under the production typed clients;</item>
/// <item>the invitation mail: recorded, never sent.</item>
/// </list>
/// The supplier access audit writer is the production one, wrapped only so a test can make the ATTEMPT row fail for
/// one tenant (fault injection); with no fault set it is a pass-through.
/// </summary>
public sealed class SupplierBindingTestHost : AccountKindAcceptance.AuthTestHost, IDisposable
{
    public const string Manage = "auth.supplier-bindings.manage";
    public const string Read = "auth.supplier-bindings.read";

    public ProcurementContractTwin Twin { get; } = ProcurementContractTwin.Start();
    public FakePlatformEdge Platform { get; } = new();
    public SwitchableInvitationEmails Emails { get; } = new();
    public AuditFaults Faults { get; } = new();

    protected override bool UseSingleNodeReplicaSet => true;

    protected override IReadOnlyDictionary<string, string?> AdditionalEnvironment => new Dictionary<string, string?>
    {
        // The Gateway address comes from configuration only; here it is the contract twin. One second: the timeout case.
        ["SupplierEligibility__GatewayBaseUrl"] = Twin.BaseUrl,
        ["SupplierEligibility__TimeoutSeconds"] = "1"
    };

    protected override void ConfigureTestServices(IServiceCollection services)
    {
        services.AddHttpClient<IPlatformAuditForwarder, PlatformAuditForwarder>()
            .ConfigurePrimaryHttpMessageHandler(() => Platform.NewHandler());
        services.AddHttpClient<IUserQuotaClient, PlatformUserQuotaClient>()
            .ConfigurePrimaryHttpMessageHandler(() => Platform.NewHandler());
        services.AddScoped<ITenantUserInvitationEmailService>(_ => Emails);
        services.AddScoped<ISupplierAccessAuditWriter>(sp =>
            new FaultableSupplierAccessAuditWriter(sp.GetRequiredService<SupplierAccessAuditWriter>(), Faults));
    }

    public void Dispose() => Twin.DisposeAsync().AsTask().GetAwaiter().GetResult();

    // ── the disposable world ───────────────────────────────────────────────────────────────────────────

    public IMongoCollection<SupplierActorBinding> Bindings => Database.GetCollection<SupplierActorBinding>(SupplierActorBindingRepository.CollectionName);

    public IMongoCollection<User> Users => Database.GetCollection<User>("users");

    public IMongoCollection<BsonDocument> AuditRows => Database.GetCollection<BsonDocument>(SupplierAccessAuditWriter.CollectionName);

    /// <summary>A tenant user of <paramref name="tenantId"/> and a real AuthService token carrying exactly these permission claims.</summary>
    public async Task<(Guid ActorId, string Token)> ActorAsync(Guid tenantId, params string[] permissions)
    {
        var actor = await SeedAccountAsync(tenantId, $"admin.{Guid.NewGuid():N}@bindings.test", AccountKind.Unknown);
        using var scope = Factory.Services.CreateScope();
        var tokens = scope.ServiceProvider.GetRequiredService<ITokenService>();
        return (actor.Id, tokens.GenerateAccessToken(actor, ["binding-admin"], permissions, expiresInMinutes: 60));
    }

    /// <summary>A token whose actor type is NOT tenant_user (e.g. supplier_user), carrying the given permission claims.</summary>
    public string TokenOfActorType(Guid tenantId, string actorType, params string[] permissions)
    {
        using var scope = Factory.Services.CreateScope();
        var tokens = scope.ServiceProvider.GetRequiredService<ITokenService>();
        return tokens.GeneratePlatformAccessToken(
            Guid.NewGuid(), $"other.{Guid.NewGuid():N}@bindings.test", "Other", "Actor", tenantId, actorType, [], permissions, 60);
    }

    public async Task<User> SeedAccountAsync(Guid tenantId, string email, AccountKind kind)
    {
        var user = new User(email, "hash:not-a-real-hash", "Seeded", "Account", tenantId);
        user.ConfirmEmail();
        user.SetAccountKind(kind);
        await Users.InsertOneAsync(user);
        return user;
    }

    public Task<long> BindingCountAsync(Guid tenantId) =>
        Bindings.CountDocumentsAsync(Builders<SupplierActorBinding>.Filter.Eq(x => x.TenantId, tenantId));

    public Task<long> AccountCountAsync(Guid tenantId) =>
        Users.CountDocumentsAsync(Builders<User>.Filter.Eq(x => x.TenantId, tenantId));

    public Task<List<BsonDocument>> AuditRowsOfAsync(Guid tenantId) =>
        AuditRows.Find(new BsonDocument("TenantId", new BsonBinaryData(tenantId, GuidRepresentation.Standard))
                .Add("BindingId", new BsonDocument("$exists", true)))
            .Sort(new BsonDocument("OccurredAtTicks", 1))
            .ToListAsync();

    /// <summary>A fresh supplier code the twin answers "may be bound" for, and the canonical code it answers with.</summary>
    public (string Requested, string Canonical) EligibleSupplier(string? requested = null)
    {
        var canonical = "SUP-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var code = requested ?? "LEGACY-" + Guid.NewGuid().ToString("N")[..8];
        Twin.Eligible(code, canonical);
        return (code, canonical);
    }

    public static string NewEmail() => $"person.{Guid.NewGuid():N}@supplier.test";

    public static Task<HttpResponseMessage> PostCreateAsync(
        HttpClient client, string email, Guid legalEntityId, string supplierCode, string? firstName = "Ada", string? lastName = "Tedarik") =>
        client.PostAsJsonAsync("api/users/supplier-bindings", new { email, firstName, lastName, legalEntityId, supplierCode });

    public static async Task<JsonElement> JsonAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(text) ? "{}" : text);
        return document.RootElement.Clone();
    }

    public static string? ErrorCode(JsonElement body) =>
        body.TryGetProperty("errorCodes", out var codes) && codes.ValueKind == JsonValueKind.Array && codes.GetArrayLength() > 0
            ? codes[0].GetProperty("code").GetString()
            : null;

    public static string? ErrorParam(JsonElement body, string name) =>
        body.TryGetProperty("errorCodes", out var codes) && codes.ValueKind == JsonValueKind.Array && codes.GetArrayLength() > 0
        && codes[0].TryGetProperty("params", out var parameters) && parameters.ValueKind == JsonValueKind.Object
        && parameters.TryGetProperty(name, out var value)
            ? value.GetString()
            : null;

    /// <summary>Creates a binding over HTTP and returns its data element (asserting 201).</summary>
    public async Task<JsonElement> CreateBindingAsync(HttpClient client, string email, Guid legalEntityId, string supplierCode)
    {
        var response = await PostCreateAsync(client, email, legalEntityId, supplierCode);
        var body = await JsonAsync(response);
        Assert.True(response.StatusCode == System.Net.HttpStatusCode.Created, $"create answered {(int)response.StatusCode}: {body}");
        return body.GetProperty("data");
    }
}

/// <summary>Records who an invitation went to (never the link or its token); can be told to fail like a dead SMTP server.</summary>
public sealed class SwitchableInvitationEmails : ITenantUserInvitationEmailService
{
    private readonly ConcurrentQueue<string> _sent = new();

    public bool Fail { get; set; }

    public IReadOnlyList<string> SentTo => _sent.ToArray();

    public string BuildTenantSetPasswordUrl(string email, string setupToken) => "http://localhost/set-password?test";

    public Task SendTenantUserPasswordResetAsync(string email, string setupToken, CancellationToken ct) =>
        SendTenantUserInvitationAsync(email, setupToken, ct);

    public Task SendTenantUserInvitationAsync(string email, string setupToken, CancellationToken ct)
    {
        if (Fail) throw new InvalidOperationException("SMTP is down (test).");
        _sent.Enqueue(email);
        return Task.CompletedTask;
    }
}

/// <summary>The tenants whose ATTEMPT audit row must fail (fault injection). Empty = no fault.</summary>
public sealed class AuditFaults
{
    private readonly ConcurrentDictionary<Guid, byte> _attemptFails = new();

    public void FailAttemptsOf(Guid tenantId) => _attemptFails[tenantId] = 1;

    public bool AttemptFails(Guid tenantId) => _attemptFails.ContainsKey(tenantId);
}

/// <summary>The production writer, with one injectable fault: the attempt row of a marked tenant is not written.</summary>
public sealed class FaultableSupplierAccessAuditWriter(SupplierAccessAuditWriter inner, AuditFaults faults) : ISupplierAccessAuditWriter
{
    public Task<bool> WriteAttemptOnceAsync(SupplierAccessAuditEntry attempt, CancellationToken ct) =>
        faults.AttemptFails(attempt.TenantId)
            ? throw new SupplierAccessAuditUnavailableException("The audit store is down (test).")
            : inner.WriteAttemptOnceAsync(attempt, ct);

    public Task<bool> WriteRefusalAsync(SupplierAccessAuditEntry refusal, CancellationToken ct) => inner.WriteRefusalAsync(refusal, ct);
}
