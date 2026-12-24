using Diten.BuildingBlocks.CentralAudit;
using Diten.Platform.API.Controllers.Internal;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.Audit;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Models;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Diten.Platform.Infrastructure.Services;
using Diten.Platform.Infrastructure.Services.Audit;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Audit;

/*
 * MOD-0021-FU03 AC-40 (a) — PLATFORM'S WORKER FILES A NEW ENUM VALUE, IT DOES NOT DEAD-LETTER IT.
 *
 * The wire and the storage are the real ones: the shared package's client sends the number (PlatformCentralAuditClient),
 * InternalAuditController → AuditService queue it in audit_outbox on a TEST-OWNED replica set, AuditOutboxProcessor reads
 * the payload back from Mongo (a number, not a typed enum — so the mapper's Enum.IsDefined runs) and writes audit_events.
 * The operation is given only as the library's name / Platform's number (17), never as the Platform symbol: with Read
 * removed from AuditEnums.cs this file still compiles and the case turns red (dead letter, no record).
 *
 *   DL-4  Operation = 17 (Read)              → Completed in audit_outbox, one record in audit_events
 *   DL-6  Category = 20 (Pharmacovigilance)  → its own case, added by DL-6
 */
[Trait("Category", "Mongo")]
public sealed class AuditOutboxNewEnumMappingTests : IAsyncLifetime
{
    private const string Key = "fu03-dl4-new-enum-mapping-test-key-0123456789";
    private static readonly Guid Tenant = Guid.Parse("50150150-0000-4000-8000-0000000004a0");

    private DisposableMongoReplicaSet? _mongo;
    private IMongoDatabase _database = null!;
    private TestServer? _server;

    public async Task InitializeAsync()
    {
        _mongo = await DisposableMongoReplicaSet.StartAsync();
        _database = _mongo.CreateDatabase();
        await PlatformSchemaManifest.ApplyAsync(_database, new[] { SchemaProfile.AccessGovernance });
        var dbContext = new PlatformDbContext(_mongo.Client, _database);

        var builder = new WebHostBuilder()
            .UseEnvironment("Test")
            .ConfigureAppConfiguration(c => c.AddInMemoryCollection(new Dictionary<string, string?> { ["AuthService:InternalApiKey"] = Key }))
            .ConfigureServices(services =>
            {
                services.AddRouting();
                services.AddLogging();
                services.AddHttpContextAccessor();
                services.AddApplication();
                services.AddScoped<ITenantContext, TenantContext>();
                services.AddScoped<ICurrentUserContext, CurrentUserContext>();
                services.AddSingleton<IPlatformDbContext>(dbContext);
                services.AddScoped<AuditOutboxRepository>();
                services.AddScoped<IAuditOutboxWriter>(sp => sp.GetRequiredService<AuditOutboxRepository>());
                services.AddControllers().AddApplicationPart(typeof(InternalAuditController).Assembly);
            })
            .Configure(app =>
            {
                app.UseRouting();
                app.UseEndpoints(endpoints => endpoints.MapControllers());
            });

        _server = new TestServer(builder);
    }

    public async Task DisposeAsync()
    {
        _server?.Dispose();
        if (_mongo is not null)
        {
            await _mongo.DisposeAsync();
        }
    }

    /// <summary>AC-40 (a), DL-4 — Operation = 17 is mapped and filed; the outbox message completes instead of dead-lettering.</summary>
    [Fact]
    public async Task Outbox_mapper_accepts_read_operation()
    {
        var record = new CentralAuditOutboxRecord
        {
            Id = Guid.NewGuid(),
            TenantId = Tenant,
            CompanyId = Guid.NewGuid(),
            ActorId = Guid.NewGuid(),
            ActorType = CentralAuditActorTypes.TenantUser,
            SourceService = "Diten.PvgService",
            SourceModule = "case-intake",
            Category = "MasterData",
            Operation = "Read",
            EntityType = "CaseIntake",
            EntityId = Guid.NewGuid(),
            RequestType = "GetCaseIntakeByIdQuery",
            CorrelationId = Guid.NewGuid(),
            OccurredAtUtc = DateTime.SpecifyKind(DateTime.UtcNow.AddSeconds(-5), DateTimeKind.Utc),
            Outcome = "Succeeded",
            Status = CentralAuditOutboxStatus.PendingV2
        };
        Assert.Equal(17, CentralAuditPlatformValues.Operations[record.Operation]);

        Assert.Equal(CentralAuditDeliveryOutcome.Accepted, (await Client().SendAsync(record, CancellationToken.None)).Outcome);
        await ProcessOutboxAsync();

        var message = Assert.Single(await _database.GetCollection<BsonDocument>("audit_outbox")
            .Find(FilterDefinition<BsonDocument>.Empty)
            .ToListAsync());
        var status = message["Status"].ToString();
        Assert.True(
            status == nameof(AuditOutboxStatus.Completed) || status == ((int)AuditOutboxStatus.Completed).ToString(),
            $"the audit_outbox message ended as {status}, not Completed");

        var filed = Assert.Single(await ReadAsync(Tenant, record.CorrelationId));
        Assert.Equal(17, (int)filed.Operation);
        Assert.Equal(AuditOutcome.Succeeded, filed.Outcome);
        Assert.Equal(record.Id.ToString(), filed.Metadata["eventId"]?.ToString());
    }

    private PlatformCentralAuditClient Client() => new(
        new TestServerClientFactory(_server!),
        new FixedOptions(new CentralAuditOptions { PlatformBaseUrl = "http://localhost", InternalApiKey = Key }));

    private async Task ProcessOutboxAsync()
    {
        using var scope = _server!.Services.CreateScope();
        var processor = new AuditOutboxProcessor(
            scope.ServiceProvider.GetRequiredService<AuditOutboxRepository>(),
            new AuditEventRepository(_database, scope.ServiceProvider.GetRequiredService<ITenantContext>()),
            scope.ServiceProvider.GetRequiredService<ITenantContext>(),
            new AuditOutboxPayloadMapper(),
            new AuditOutboxWorkerOptions { BatchSize = 50, MaxAttempts = 3, ProcessingStaleAfter = TimeSpan.FromMinutes(5) },
            NullLogger<AuditOutboxProcessor>.Instance);
        while (await processor.ProcessBatchAsync() > 0)
        {
        }
    }

    private async Task<IReadOnlyList<AuditEvent>> ReadAsync(Guid tenant, Guid correlation)
    {
        var context = new TenantContext();
        using var _ = TenantScope.Begin(context, tenant);
        return await new AuditEventRepository(_database, context).GetByCorrelationIdAsync(correlation);
    }

    private sealed class FixedOptions(CentralAuditOptions value) : IOptionsMonitor<CentralAuditOptions>
    {
        public CentralAuditOptions CurrentValue => value;
        public CentralAuditOptions Get(string? name) => value;
        public IDisposable? OnChange(Action<CentralAuditOptions, string?> listener) => null;
    }

    private sealed class TestServerClientFactory(TestServer server) : IHttpClientFactory
    {
        private readonly HttpMessageHandler _handler = server.CreateHandler();

        public HttpClient CreateClient(string name) => new(_handler, disposeHandler: false) { BaseAddress = new Uri("http://localhost") };
    }
}
