using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.BuildingBlocks.Security.Secrets;
using Diten.Platform.API.Configuration;
using Diten.Platform.API.Controllers.Internal;
using Diten.Platform.API.Observability;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.TenantSecrets;
using Diten.Platform.Application.Tests.Audit;
using Diten.Platform.Application.Tests.DocumentRepository;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.Audit;
using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Authorization;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Diten.Platform.Infrastructure.Services;
using Diten.Platform.Infrastructure.Services.Audit;
using Diten.Platform.Infrastructure.Services.TenantSecrets;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Driver;
using DocumentHost = Diten.Platform.Application.Tests.DocumentRepository.TrustedDocumentRepositoryConsumerHost;

namespace Diten.Platform.Application.Tests.TenantSecrets;

/// <summary>What a <see cref="TenantSecretHttpHost"/> is built with; the defaults are one MOD-0179 consumer and one test KEK.</summary>
internal sealed class TenantSecretHostOptions
{
    public string? KekCurrentId { get; init; } = TenantSecretHttpHost.KekIdA;
    public string? KekCurrent { get; init; } = TenantSecretHttpHost.TestOnlyKekA;
    public Dictionary<string, string> KekPrevious { get; init; } = [];

    /// <summary>The consumer entries as configuration would give them (default: the one v1 entry).</summary>
    public List<TrustedSecretVaultConsumerEntry> Entries { get; init; } = [TenantSecretHttpHost.DefaultEntry()];

    public TimeProvider TimeProvider { get; init; } = TimeProvider.System;
    public TenantSecretLogs Logs { get; } = new();
    public Action<IServiceCollection>? ConfigureServices { get; init; }
}

/// <summary>
/// MOD-0012-FU01 — a real HTTP host for the internal tenant-secret endpoints over a real replica-set database: the shipped
/// controller and gate, the PRODUCTION registrations (<c>AddTrustedServiceTokenValidation</c>,
/// <c>AddTrustedSecretVaultConsumer</c>, <c>AddTenantSecretVault</c>, <c>AddSecretsProvider</c>, <c>AddApplication</c>), the
/// production pipeline order (<c>UsePlatformAccessPipeline</c>), <c>GlobalExceptionHandler</c>, the production repository,
/// transaction executor, in-transaction audit door and cipher. A generic host, so <c>ValidateOnStart</c> runs.
/// (The real <c>Program.cs</c> cannot be built more than once per process — Platform registers process-global BSON
/// serializers; <c>Diten.Platform.CompositionGuard.Tests</c> builds it once.) Every key here is test-only, made at run time.
/// </summary>
internal sealed class TenantSecretHttpHost : IAsyncDisposable
{
    public const string BasePath = "/api/internal/v1/tenant-secrets";
    public const string KekIdA = "test-kek-a";
    public const string KekIdB = "test-kek-b";
    public const string ConsumerService = "Diten.Inventory";
    public const string ConsumerModule = "MOD-0179";
    public const string Permission = "warehouse.third-party-logistics.channels.configure";

    public static readonly Guid Client = Guid.Parse("0012f001-0000-4000-8000-0000000000c1");
    public static readonly string TestOnlyKekA = TestOnlyKek(7);
    public static readonly string TestOnlyKekB = TestOnlyKek(11);

    private readonly IHost _host;

    private TenantSecretHttpHost(IHost host, IMongoDatabase database, TenantSecretHostOptions options)
    {
        _host = host;
        Database = database;
        Options = options;
    }

    public IMongoDatabase Database { get; }
    public TenantSecretHostOptions Options { get; }
    public TenantSecretLogs Logs => Options.Logs;
    public IServiceProvider Services => _host.Services;

    /// <summary>A 32-byte test-only key (a counting pattern), base64 — never a literal key in the source.</summary>
    public static string TestOnlyKek(int step) =>
        Convert.ToBase64String(Enumerable.Range(1, 32).Select(i => (byte)(i * step)).ToArray());

    public static TrustedSecretVaultConsumerEntry DefaultEntry() => new()
    {
        ConsumerModule = ConsumerModule,
        ServiceName = ConsumerService,
        ClientId = Client,
        AllowedNames = ["ApiKey", "OAuthClientSecret", "InboundSigningSecret"],
        LegalEntity = "Required",
        DelegatedPermission = Permission,
        VerificationGraceNames = ["InboundSigningSecret"]
    };

    public static Dictionary<string, string?> Configuration(TenantSecretHostOptions options)
    {
        var configuration = new Dictionary<string, string?>
        {
            ["JwtSettings:Issuer"] = DocumentHost.UserIssuer,
            ["JwtSettings:Audience"] = DocumentHost.UserAudience,
            ["JwtSettings:Secret"] = DocumentHost.UserSecret,
            [$"{TrustedServiceTokenValidationOptions.SectionName}:Issuer"] = DocumentHost.ServiceIssuer,
            [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentKeyId"] = DocumentHost.KeyId,
            [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentPublicKeyPem"] = DocumentHost.PublicKeyPem
        };
        if (options.KekCurrentId is not null)
        {
            configuration[TenantSecretVaultOptions.CurrentIdKey] = options.KekCurrentId;
        }

        if (options.KekCurrent is not null)
        {
            configuration[TenantSecretVaultOptions.CurrentKey] = options.KekCurrent;
        }

        foreach (var (id, value) in options.KekPrevious)
        {
            configuration[$"{TenantSecretVaultOptions.PreviousPrefix}:{id}"] = value;
        }

        for (var i = 0; i < options.Entries.Count; i++)
        {
            var entry = options.Entries[i];
            var prefix = $"{TrustedSecretVaultConsumerAuthorizationOptions.SectionName}:Entries:{i}";
            configuration[$"{prefix}:ConsumerModule"] = entry.ConsumerModule;
            configuration[$"{prefix}:ServiceName"] = entry.ServiceName;
            configuration[$"{prefix}:ClientId"] = entry.ClientId.ToString("D");
            configuration[$"{prefix}:LegalEntity"] = entry.LegalEntity;
            configuration[$"{prefix}:DelegatedPermission"] = entry.DelegatedPermission;
            for (var n = 0; n < entry.AllowedNames.Count; n++)
            {
                configuration[$"{prefix}:AllowedNames:{n}"] = entry.AllowedNames[n];
            }

            for (var n = 0; n < entry.VerificationGraceNames.Count; n++)
            {
                configuration[$"{prefix}:VerificationGraceNames:{n}"] = entry.VerificationGraceNames[n];
            }
        }

        return configuration;
    }

    /// <summary>A host over a fresh database with the vault and audit schema applied.</summary>
    public static async Task<TenantSecretHttpHost> StartAsync(
        DisposableMongoReplicaSet mongo, string databaseName, TenantSecretHostOptions? options = null)
    {
        var database = await ReplicaSetClassFixture.FreshDatabaseAsync(mongo, databaseName);
        await PlatformSchemaManifest.ApplyAsync(database, new[] { SchemaProfile.TenantSecrets, SchemaProfile.AccessGovernance });
        return await StartOnAsync(mongo.Client, database, options);
    }

    /// <summary>Another host over the SAME database (a restart with other keys, another clock).</summary>
    public static async Task<TenantSecretHttpHost> StartOnAsync(
        IMongoClient client, IMongoDatabase database, TenantSecretHostOptions? options = null)
    {
        options ??= new TenantSecretHostOptions();
        var host = BuildHost(options, new PlatformDbContext(client, database));
        await host.StartAsync();
        return new TenantSecretHttpHost(host, database, options);
    }

    /// <summary>The host, built with the production registrations and NOT started (start-up tests start it themselves).</summary>
    public static IHost BuildHost(TenantSecretHostOptions options, IPlatformDbContext? dbContext = null)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(Configuration(options)).Build();
        return new HostBuilder()
            .ConfigureWebHost(web => web
                .UseTestServer()
                .UseEnvironment("Test")
                .ConfigureServices((context, services) =>
                {
                    services.AddSingleton<IConfiguration>(config);
                    services.AddRouting();
                    services.AddLogging(logging =>
                    {
                        logging.SetMinimumLevel(LogLevel.Trace);
                        logging.AddProvider(options.Logs);
                    });
                    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                        .AddJwtBearer(jwt =>
                        {
                            jwt.MapInboundClaims = false;
                            jwt.TokenValidationParameters = new TokenValidationParameters
                            {
                                ValidateIssuer = true,
                                ValidateAudience = true,
                                ValidateLifetime = true,
                                ValidateIssuerSigningKey = true,
                                ValidIssuer = DocumentHost.UserIssuer,
                                ValidAudience = DocumentHost.UserAudience,
                                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(DocumentHost.UserSecret)),
                                ClockSkew = TimeSpan.Zero
                            };
                        });
                    services.AddTrustedServiceTokenValidation(config);
                    services.AddAuthorization();
                    services.AddHttpContextAccessor();
                    services.AddPeopleSearchRateLimit();
                    services.AddProblemDetails();
                    services.AddExceptionHandler<Diten.Platform.API.Middleware.GlobalExceptionHandler>();

                    services.AddApplication();
                    services.AddScoped<IDataScopeResolver>(_ => new FakeDataScopeResolver());
                    services.AddScoped<ITenantAuthorizationContext, JwtTenantAuthorizationContext>();
                    services.AddScoped<ICurrentUserContext, CurrentUserContext>();
                    services.AddScoped<ITenantContext, TenantContext>();
                    services.AddScoped<IActorPermissionContext, ClaimsActorPermissionContext>();
                    services.AddScoped<ICorrelationContext, CorrelationContext>();
                    services.AddSingleton<IAuditOutboxWriter>(new InMemoryAuditOutbox());
                    services.AddSingleton(options.TimeProvider);

                    if (dbContext is not null)
                    {
                        services.AddSingleton(dbContext);
                        services.AddScoped<AuditOutboxRepository>();
                        services.AddScoped<ITransactionalAuditOutboxStore>(provider => provider.GetRequiredService<AuditOutboxRepository>());
                        services.AddScoped<IPlatformTransactionExecutor>(_ => new PlatformTransactionExecutor(dbContext));
                    }

                    // The production registrations of the vault — the same three calls Program.cs / AddInfrastructure make.
                    services.AddSecretsProvider(config, context.HostingEnvironment, secrets => secrets.ServiceName = "Platform");
                    services.AddTenantSecretVault();
                    services.AddTrustedSecretVaultConsumer(config);

                    services.AddControllers().AddApplicationPart(typeof(InternalTenantSecretsController).Assembly);
                    options.ConfigureServices?.Invoke(services);
                })
                .Configure(app =>
                {
                    app.UseExceptionHandler();
                    app.UseRouting();
                    app.UsePlatformAccessPipeline();
                    app.UseEndpoints(endpoints => endpoints.MapControllers());
                }))
            .Build();
    }

    // ── Tokens (signed with the document-repository test host's test keys; this host validates with the same). ──

    /// <summary>A vault service token exactly as Auth would mint it for the consumer (ten claims, 300 s, RS256).</summary>
    public static string ServiceToken(
        Guid tenantId,
        Guid? clientId = null,
        string serviceName = ConsumerService,
        string audience = TrustedServiceTokenValidationExtensions.SecretVaultRequiredAudience) =>
        DocumentHost.ServiceToken(clientId ?? Client, tenantId, audience, claims =>
        {
            claims.RemoveAll(claim => claim.Type == "service_name");
            claims.Add(new Claim("service_name", serviceName));
        });

    /// <summary>A person's token; by default a tenant user holding the consumer's delegated permission.</summary>
    public static string UserToken(Guid tenantId, Guid userId, string actorType = "tenant_user", params string[] permissions) =>
        DocumentHost.UserToken(tenantId, userId, actorType, permissions);

    public static string ConfiguringUser(Guid tenantId, Guid userId) => UserToken(tenantId, userId, "tenant_user", Permission);

    // ── Requests. ────────────────────────────────────────────────────────────────────────────────────────

    public async Task<TenantSecretAnswer> SendAsync(
        HttpMethod method,
        string path,
        string? serviceToken,
        string? delegatedToken = null,
        string? json = null,
        string? idempotencyKey = null,
        Action<HttpRequestMessage>? edit = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (json is not null)
        {
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        if (serviceToken is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", serviceToken);
        }

        if (delegatedToken is not null)
        {
            request.Headers.TryAddWithoutValidation(
                TrustedServiceTokenValidationExtensions.DelegatedAuthorizationHeader, "Bearer " + delegatedToken);
        }

        if (idempotencyKey is not null)
        {
            request.Headers.TryAddWithoutValidation(TrustedSecretVaultConsumerRequestExecutor.IdempotencyKeyHeader, idempotencyKey);
        }

        edit?.Invoke(request);
        using var response = await _host.GetTestServer().CreateClient().SendAsync(request);
        var body = await response.Content.ReadAsByteArrayAsync();
        var raw = Encoding.UTF8.GetString(body);
        var headers = response.Headers.Concat(response.Content.Headers)
            .ToDictionary(h => h.Key, h => string.Join(",", h.Value), StringComparer.OrdinalIgnoreCase);
        var printed = raw + "\n" + string.Join("\n", headers.Select(h => h.Key + ": " + h.Value));
        Responses.Add(printed);
        return TenantSecretAnswer.Read((int)response.StatusCode, raw) with { Body = body, Headers = headers, Printed = printed };
    }

    /// <summary>DL-2 — <c>POST …/{vaultRef}/resolve</c> with the service token only; <paramref name="json"/> null sends no body.</summary>
    public Task<TenantSecretAnswer> ResolveAsync(Guid tenantId, string vaultRef, string? json = null, string? serviceToken = null) =>
        SendAsync(HttpMethod.Post, $"{BasePath}/{vaultRef}/resolve", serviceToken ?? ServiceToken(tenantId), json: json);

    public static string UseBody(string use) => JsonSerializer.Serialize(new { use });

    /// <summary>Every response body and header set this host has answered with (the leak scan reads them).</summary>
    public List<string> Responses { get; } = [];

    public Task<TenantSecretAnswer> WriteAsync(
        Guid tenantId, Guid userId, string json, string? idempotencyKey = null, string? serviceToken = null, string? delegatedToken = null) =>
        SendAsync(HttpMethod.Post, BasePath, serviceToken ?? ServiceToken(tenantId), delegatedToken ?? ConfiguringUser(tenantId, userId),
            json, idempotencyKey ?? NewKey());

    public Task<TenantSecretAnswer> RotateAsync(
        Guid tenantId, Guid userId, string vaultRef, string json, string? idempotencyKey = null) =>
        SendAsync(HttpMethod.Post, $"{BasePath}/{vaultRef}/rotate", ServiceToken(tenantId), ConfiguringUser(tenantId, userId),
            json, idempotencyKey ?? NewKey());

    public Task<TenantSecretAnswer> RevokeAsync(
        Guid tenantId, Guid userId, string vaultRef, int expectedSecretVersion, string? idempotencyKey = null) =>
        SendAsync(HttpMethod.Post, $"{BasePath}/{vaultRef}/revoke", ServiceToken(tenantId), ConfiguringUser(tenantId, userId),
            JsonSerializer.Serialize(new { expectedSecretVersion, reason = "revoked by the integration test" }), idempotencyKey ?? NewKey());

    public Task<TenantSecretAnswer> MetadataAsync(Guid tenantId, string vaultRef) =>
        SendAsync(HttpMethod.Get, $"{BasePath}/{vaultRef}/metadata", ServiceToken(tenantId));

    public static string NewKey() => "idem-" + Guid.NewGuid().ToString("N");

    public static string WriteBody(Guid? legalEntityId, string scopeRef, string name, string value, DateTime? expiresAt = null) =>
        JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["legalEntityId"] = legalEntityId?.ToString("D"),
            ["scopeRef"] = scopeRef,
            ["name"] = name,
            ["value"] = value,
            ["expiresAt"] = expiresAt?.ToString("O")
        });

    public static string RotateBody(string value, int expectedSecretVersion, int? previousValidForHours = null) =>
        JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["value"] = value,
            ["expectedSecretVersion"] = expectedSecretVersion,
            ["previousValidForHours"] = previousValidForHours
        });

    // ── The database, raw. ───────────────────────────────────────────────────────────────────────────────

    public IMongoCollection<BsonDocument> Raw(string name) => Database.GetCollection<BsonDocument>(name);

    public IMongoCollection<TenantSecret> Secrets => Database.GetCollection<TenantSecret>(PlatformCollections.TenantSecrets);

    public Task<long> CountAsync(string collection) => Raw(collection).CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty);

    /// <summary>The raw BSON bytes of every document of every collection of the database.</summary>
    public async Task<byte[]> DumpAsync()
    {
        using var dump = new MemoryStream();
        foreach (var name in await (await Database.ListCollectionNamesAsync()).ToListAsync())
        {
            foreach (var document in await Raw(name).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync())
            {
                dump.Write(document.ToBson());
            }
        }

        return dump.ToArray();
    }

    /// <summary>One pass of the production outbox processor (the worker's unit of work).</summary>
    public Task<int> ProcessOutboxAsync()
    {
        var tenantContext = new TenantContext();
        var dbContext = new PlatformDbContext(Database.Client, Database);
        return new AuditOutboxProcessor(new AuditOutboxRepository(dbContext), new AuditEventRepository(Database, tenantContext),
            tenantContext, new AuditOutboxPayloadMapper(),
            new AuditOutboxWorkerOptions { BatchSize = 200, MaxAttempts = 5, InitialRetryDelay = TimeSpan.FromSeconds(1), MaxRetryDelay = TimeSpan.FromSeconds(5) },
            NullLogger<AuditOutboxProcessor>.Instance).ProcessBatchAsync();
    }

    public async Task<IReadOnlyList<AuditEvent>> DeliveredAuditEventsAsync()
    {
        await ProcessOutboxAsync();
        return await Database.GetCollection<AuditEvent>(AuditCollectionNames.AuditEvents).Find(FilterDefinition<AuditEvent>.Empty).ToListAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await _host.StopAsync();
        _host.Dispose();
    }
}

/// <summary>An answer of the internal endpoints: status, the envelope's reason code and data members, and the raw body.</summary>
internal sealed record TenantSecretAnswer(int Status, string? Reason, JsonElement? Data, string Raw)
{
    public static TenantSecretAnswer Read(int status, string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return new TenantSecretAnswer(status, null, null, raw);
        }

        try
        {
            using var document = JsonDocument.Parse(raw);
            var root = document.RootElement;
            var reason = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("reason_code", out var r) && r.ValueKind == JsonValueKind.String
                ? r.GetString()
                : null;
            JsonElement? data = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Object
                ? d.Clone()
                : null;
            return new TenantSecretAnswer(status, reason, data, raw);
        }
        catch (JsonException)
        {
            return new TenantSecretAnswer(status, null, null, raw);
        }
    }

    public string VaultRef => Data!.Value.GetProperty("vaultRef").GetString()!;

    public int SecretVersion => Data!.Value.GetProperty("secretVersion").GetInt32();

    public string[] DataMembers => Data is { } data ? data.EnumerateObject().Select(member => member.Name).ToArray() : [];

    /// <summary>The body exactly as it came off the wire.</summary>
    public byte[] Body { get; init; } = [];

    /// <summary>The response and content headers (names case-insensitive).</summary>
    public IReadOnlyDictionary<string, string> Headers { get; init; } = new Dictionary<string, string>();

    /// <summary>Body and headers as one text (what the leak scan reads).</summary>
    public string Printed { get; init; } = string.Empty;

    /// <summary>The resolved value (200 of resolve).</summary>
    public string Value => Data!.Value.GetProperty("value").GetString()!;
}

/// <summary>
/// DL-2 (AC-18) — every <see cref="Activity"/> of every source started while this is alive, kept by reference so that tags
/// added at any time before the scan are seen. No exporter package: <see cref="ActivityListener"/> is the BCL's own seam.
/// </summary>
internal sealed class TenantSecretActivityCapture : IDisposable
{
    private readonly ActivityListener _listener;

    public TenantSecretActivityCapture()
    {
        _listener = new ActivityListener
        {
            ShouldListenTo = _ => true,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            SampleUsingParentId = (ref ActivityCreationOptions<string> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStarted = activity => Activities.Enqueue(activity)
        };
        ActivitySource.AddActivityListener(_listener);
    }

    public System.Collections.Concurrent.ConcurrentQueue<Activity> Activities { get; } = new();

    /// <summary>Everything an exporter would ship for one activity: names, status, tags, events with their tags, baggage.</summary>
    public static string Print(Activity activity)
    {
        var text = new StringBuilder()
            .Append(activity.Source.Name).Append('\n').Append(activity.OperationName).Append('\n')
            .Append(activity.DisplayName).Append('\n').Append(activity.StatusDescription).Append('\n');
        foreach (var tag in activity.TagObjects)
        {
            text.Append(tag.Key).Append('=').Append(tag.Value).Append('\n');
        }

        foreach (var item in activity.Baggage)
        {
            text.Append(item.Key).Append('=').Append(item.Value).Append('\n');
        }

        foreach (var activityEvent in activity.Events)
        {
            text.Append(activityEvent.Name).Append('\n');
            foreach (var tag in activityEvent.Tags)
            {
                text.Append(tag.Key).Append('=').Append(tag.Value).Append('\n');
            }
        }

        return text.ToString();
    }

    public void Dispose() => _listener.Dispose();
}

/// <summary>DL-2 — every measurement of <c>tenant_secret_resolve_total</c> made while this is alive, with its full tag set.</summary>
internal sealed class TenantSecretResolveCounterCapture : IDisposable
{
    private readonly MeterListener _listener = new();

    public TenantSecretResolveCounterCapture()
    {
        _listener.InstrumentPublished = (instrument, listener) =>
        {
            if (instrument.Meter.Name == TenantSecretResolveMetrics.MeterName)
            {
                listener.EnableMeasurementEvents(instrument);
            }
        };
        _listener.SetMeasurementEventCallback<long>((instrument, measurement, tags, _) =>
            Measurements.Enqueue((instrument.Name, measurement,
                tags.ToArray().Select(tag => new KeyValuePair<string, string?>(tag.Key, tag.Value?.ToString())).ToArray())));
        _listener.Start();
    }

    public System.Collections.Concurrent.ConcurrentQueue<(string Instrument, long Value, KeyValuePair<string, string?>[] Tags)> Measurements { get; } = new();

    public void Dispose() => _listener.Dispose();
}
