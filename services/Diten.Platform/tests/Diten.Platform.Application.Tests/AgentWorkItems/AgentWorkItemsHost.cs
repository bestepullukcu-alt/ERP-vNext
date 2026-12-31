using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.Platform.API.AgentWorkItems;
using Diten.Platform.API.Controllers;
using Diten.Platform.API.Observability;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.Notifications;
using Diten.Platform.Application.Features.Notifications.Services;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Application.Tests.Audit;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Entities.Organization;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Authorization;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Diten.Platform.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Xunit;

namespace Diten.Platform.Application.Tests.AgentWorkItems;

/// <summary>How one host starts. The defaults are the open, allowed case: environment Test, both synthetic tenants listed.</summary>
internal sealed record AgentWorkItemsSettings
{
    public string Environment { get; init; } = "Test";

    /// <summary>Null: the setting is absent.</summary>
    public string? Enabled { get; init; } = "true";
    public IReadOnlyList<string> AllowedTenantIds { get; init; } =
        [AgentWorkItemsHost.Tenant.ToString(), AgentWorkItemsHost.OtherTenant.ToString()];

    /// <summary>Development's default tenant (<c>TenantResolution:DevBypassEnabled</c>).</summary>
    public Guid? DefaultTenant { get; init; }
    public bool TenantRecordsUnreadable { get; init; }

    /// <summary>What the mediator throws when an agent query is sent; null: it answers.</summary>
    public Exception? QueryFailure { get; init; }

    /// <summary>What the central audit door answers; null: the production door over an in-memory outbox.</summary>
    public Func<AuditAppendResult>? AuditAnswer { get; init; }
    public TimeProvider Clock { get; init; } = TimeProvider.System;
}

/// <summary>
/// MOD-0024-FU04 — the agent endpoints beside the real task endpoints: production pipeline
/// (<c>UsePlatformAccessPipeline</c>), real handlers, real repositories on a real Mongo. Only the directory services outside
/// Platform, the notification sender and the workflow engine are doubles. Everything seeded here is made up.
/// </summary>
internal sealed class AgentWorkItemsHost : IDisposable
{
    public const string Root = "/api/v1/agent-work-items";
    private const string Issuer = "diten-auth-fu04-test";
    private const string Audience = "diten-platform-fu04-test";
    private const string Secret = "MOD-0024-FU04 signing key, test only, 0123456789abcdef0123";

    public static readonly Guid Tenant = Guid.Parse("0f040000-0000-4000-8000-00000000b001");
    public static readonly Guid OtherTenant = Guid.Parse("0f040000-0000-4000-8000-00000000b002");

    /// <summary>Active and with a synthetic code: the ONLY thing it lacks is a place in the list.</summary>
    public static readonly Guid UnlistedTenant = Guid.Parse("0f040000-0000-4000-8000-00000000b003");
    public static readonly Guid Caller = Guid.Parse("0f040000-0000-4000-8000-0000000000a1");
    public static readonly Guid Person = Guid.Parse("0f040000-0000-4000-8000-0000000000a2");
    public static readonly Guid Reviewer = Guid.Parse("0f040000-0000-4000-8000-0000000000a3");
    public static readonly Guid Unit = Guid.Parse("0f040000-0000-4000-8000-0000000000e1");
    public static readonly Guid Pool = Guid.Parse("0f040000-0000-4000-8000-0000000000c1");

    public static readonly string[] ReadOnlyKeys = [TaskPermissions.Read];

    /// <summary>Every task key: what the persons who prepare a task through the real commands carry.</summary>
    public static readonly string[] AllKeys = [.. typeof(TaskPermissions)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(field => field.FieldType == typeof(string)).Select(field => (string)field.GetValue(null)!)];

    private readonly TestServer _server;
    private readonly InMemoryAuditOutbox _outbox;

    private AgentWorkItemsHost(
        TestServer server, IMongoDatabase database, SentRequests sent, LogLines logs, InMemoryAuditOutbox outbox)
    {
        _server = server;
        Database = database;
        Sent = sent;
        Logs = logs;
        _outbox = outbox;
    }

    public IMongoDatabase Database { get; }
    public SentRequests Sent { get; }
    public LogLines Logs { get; }
    public IServiceProvider Services => _server.Services;

    /// <summary>The central audit records of the agent calls, as they are stored.</summary>
    public IReadOnlyList<AuditOutboxWriteRequest> Calls
        => [.. _outbox.Writes.Where(write => write.RequestType == AgentWorkItemsCallAuditAttribute.RequestType)];

    /// <summary>The address the requests come from; the in-memory server knows none.</summary>
    public IPAddress? RemoteAddress { get; set; } = IPAddress.Loopback;

    public static async Task<AgentWorkItemsHost> StartAsync(
        DisposableMongoReplicaSet mongo, string databaseName, AgentWorkItemsSettings? settings = null)
    {
        var database = await ReplicaSetClassFixture.FreshDatabaseAsync(mongo, databaseName);
        var host = Start(mongo, database, settings);
        await host.SeedDirectoryAsync();
        return host;
    }

    /// <summary>A second host over a database that is already seeded: another setting, the same data.</summary>
    public static AgentWorkItemsHost Start(
        DisposableMongoReplicaSet mongo, IMongoDatabase database, AgentWorkItemsSettings? settings = null)
    {
        settings ??= new AgentWorkItemsSettings();
        var dbContext = new PlatformDbContext(mongo.Client, database);
        var sent = new SentRequests();
        var logs = new LogLines();
        var outbox = new InMemoryAuditOutbox();
        AgentWorkItemsHost? host = null;

        // As production: Serilog, the request number from the log context, the framework from Warning.
        var logger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Sink(logs)
            .CreateLogger();

        var configuration = new Dictionary<string, string?>
        {
            ["TenantResolution:DevBypassEnabled"] = settings.DefaultTenant is null ? "false" : "true",
            ["TenantResolution:DevBypassTenantId"] = settings.DefaultTenant?.ToString()
        };
        if (settings.Enabled is not null)
        {
            configuration["AgentWorkItems:Enabled"] = settings.Enabled;
        }

        for (var i = 0; i < settings.AllowedTenantIds.Count; i++)
        {
            configuration[$"AgentWorkItems:AllowedTenantIds:{i}"] = settings.AllowedTenantIds[i];
        }

        var builder = new WebHostBuilder()
            .UseEnvironment(settings.Environment)
            .ConfigureAppConfiguration(configured => configured.AddInMemoryCollection(configuration))
            .ConfigureServices(services =>
            {
                services.AddRouting();

                services.AddSerilog(logger);
                services.AddMemoryCache();
                services.AddProblemDetails();
                services.AddExceptionHandler<Diten.Platform.API.Middleware.GlobalExceptionHandler>();
                services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                    .AddJwtBearer(options =>
                    {
                        options.MapInboundClaims = false;
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,
                            ValidIssuer = Issuer,
                            ValidAudience = Audience,
                            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)),
                            ClockSkew = TimeSpan.Zero
                        };
                    });
                services.AddAuthorization();
                services.AddHttpContextAccessor();
                services.AddPeopleSearchRateLimit();
                services.AddAgentWorkItems();
                services.AddAgentWorkItemsRateLimit();
                services.Configure<ObservabilityOptions>(_ => { });

                services.AddApplication();
                services.AddScoped<IMediator>(sp => new RecordingMediator(new Mediator(sp), sent, settings.QueryFailure));
                services.AddScoped<IDataScopeResolver>(_ => new FakeDataScopeResolver(
                    new EntitlementDataScope(EntitlementDataScopeKind.OrgUnit, Unit, "UYD"),
                    new EntitlementDataScope(EntitlementDataScopeKind.Position, Pool, "UYD-HAVUZ")));
                services.AddScoped<ITenantAuthorizationContext, JwtTenantAuthorizationContext>();
                services.AddScoped<ICurrentUserContext, CurrentUserContext>();
                services.AddScoped<ITenantContext, TenantContext>();
                services.AddScoped<ICorrelationContext, CorrelationContext>();
                services.AddScoped<IActorPermissionContext, ClaimsActorPermissionContext>();
                services.AddSingleton(settings.Clock);

                services.AddSingleton<IPlatformDbContext>(dbContext);
                services.AddScoped<IPlatformTransactionExecutor>(_ => new PlatformTransactionExecutor(dbContext));
                services.AddScoped<IAgentTaskReader, AgentTaskReader>();
                if (settings.TenantRecordsUnreadable)
                {
                    services.AddScoped(_ => DispatchProxy.Create<ITenantRegistryRepository, Unreadable>());
                }

                foreach (var contract in typeof(ITaskItemRepository).Assembly.GetTypes().Where(type =>
                             type.IsInterface && type.Namespace == "Diten.Platform.Domain.Repositories"
                             && type.Name.EndsWith("Repository", StringComparison.Ordinal)))
                {
                    var implementation = typeof(TaskItemRepository).Assembly.GetTypes().FirstOrDefault(type =>
                        type is { IsClass: true, IsAbstract: false } && type.Name == contract.Name[1..] && contract.IsAssignableFrom(type));
                    if (implementation is not null)
                    {
                        services.TryAddScoped(contract, implementation);
                    }
                }

                services.AddSingleton<ITaskNotificationService>(new FakeTaskNotificationService());
                services.AddSingleton<ITaskNotificationRecipientResolver>(new EverybodyHasAnAccount());
                services.AddSingleton<INotificationEventDispatchAdapter>(new SilentDispatch());
                services.AddSingleton<ITaskReviewService>(new FakeTaskReviewService());
                services.AddSingleton<ITaskApprovalService>(new FakeTaskApprovalService());
                services.AddSingleton<IWorkflowTransitionGate>(new FakeWorkflowTransitionGate());
                services.AddSingleton<IUserDisplayNameResolver>(new FakeUserDisplayNameResolver(
                    (Caller, "Uydurma Çağıran"), (Person, "Uydurma Kişi"), (Reviewer, "Uydurma Gözden Geçiren")));
                services.AddSingleton<IAuditOutboxWriter>(outbox);
                if (settings.AuditAnswer is { } auditAnswer)
                {
                    services.AddSingleton<IAuditService>(new AnsweringAudit(auditAnswer));
                }

                services.AddScoped(_ => DispatchProxy.Create<IAuthPermissionModulesClient, Unreadable>());

                // Whatever else a command asks for and nothing above replaced: production's own class.
                foreach (var implementation in typeof(CurrentUserContext).Assembly.GetTypes().Where(type =>
                             type is { IsClass: true, IsAbstract: false, IsPublic: true } && type.Namespace == typeof(CurrentUserContext).Namespace))
                {
                    foreach (var contract in implementation.GetInterfaces().Where(type => type.Assembly == typeof(ICurrentUserContext).Assembly))
                    {
                        services.TryAddScoped(contract, implementation);
                    }
                }

                services.AddControllers().ConfigureApplicationPartManager(manager =>
                {
                    manager.ApplicationParts.Clear();
                    manager.ApplicationParts.Add(new AssemblyPart(typeof(TasksController).Assembly));
                    manager.FeatureProviders.Add(new OnlyControllers(typeof(TasksController), typeof(AgentWorkItemsController)));
                });
            })
            .Configure(app =>
            {
                app.Use((context, next) =>
                {
                    context.Connection.RemoteIpAddress = host!.RemoteAddress;
                    return next(context);
                });
                app.UseExceptionHandler();
                app.UseMiddleware<CorrelationIdMiddleware>();
                app.UseSerilogRequestLogging(options => options.Logger = logger);
                app.UseRouting();
                app.UsePlatformAccessPipeline();   // the production order, called and not written again
                app.UseEndpoints(endpoints => endpoints.MapControllers());
            });

        host = new AgentWorkItemsHost(new TestServer(builder), database, sent, logs, outbox);
        return host;
    }

    // ---- requests ----

    public sealed record Answer(HttpStatusCode Status, string Body, string? RetryAfter)
    {
        public JsonNode Json => JsonNode.Parse(Body)!;
        public string? ReasonCode => Body.TrimStart().StartsWith('{') ? (string?)Json["reason_code"] : null;
        public JsonNode Data => Json["data"]!;
    }

    public Task<Answer> GetAsync(string path, string? token, params (string Name, string Value)[] headers)
        => SendAsync(HttpMethod.Get, path, token, null, headers);

    public async Task<Answer> SendAsync(
        HttpMethod method, string path, string? token, object? body = null, params (string Name, string Value)[] headers)
    {
        using var client = _server.CreateClient();
        using var request = new HttpRequestMessage(method, path);
        if (token is not null)
        {
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + token);
        }

        foreach (var (name, value) in headers)
        {
            request.Headers.TryAddWithoutValidation(name, value);
        }

        if (body is not null)
        {
            request.Content = new StringContent(
                JsonSerializer.Serialize(body, new JsonSerializerOptions(JsonSerializerDefaults.Web)), Encoding.UTF8, "application/json");
        }

        using var response = await client.SendAsync(request);
        return new Answer(
            response.StatusCode, await response.Content.ReadAsStringAsync(),
            response.Headers.TryGetValues("Retry-After", out var wait) ? wait.Single() : null);
    }

    /// <summary>One real task command as <paramref name="user"/>; the test stops when it is refused.</summary>
    public async Task<string> DoAsync(Guid user, HttpMethod method, string path, object body, Guid? tenant = null)
    {
        var answer = await SendAsync(method, "/api/v1/tasks" + path, Token(user, AllKeys, tenant ?? Tenant), body);
        Assert.True((int)answer.Status is >= 200 and < 300, $"{method} {path}: {answer.Status} {answer.Body}");
        return answer.Body;
    }

    public async Task<Guid> CreateAsync(Guid user, Dictionary<string, object?> body, Guid? tenant = null)
    {
        var request = new Dictionary<string, object?>
        {
            ["title"] = "Uydurma iş", ["priority"] = "Medium", ["assignmentTarget"] = "SelfAssigned",
            ["dueAt"] = DateTimeOffset.UtcNow.AddDays(7),
            ["reviewRequired"] = false, ["approvalRequired"] = false, ["emailNotificationsEnabled"] = false, ["delegationAllowed"] = true
        };
        foreach (var (name, value) in body)
        {
            request[name] = value;
        }

        var data = JsonNode.Parse(await DoAsync(user, HttpMethod.Post, "", request, tenant))!["data"]!;
        return data is JsonValue ? data.GetValue<Guid>() : (Guid)data["id"]!;
    }

    /// <summary>One command that names the version it changes; the version is read from the stored task.</summary>
    public async Task ActAsync(Guid user, Guid task, string action, object? extra = null)
    {
        var body = JsonSerializer.SerializeToNode(extra ?? new { })!.AsObject();
        body["expectedVersion"] = (await StoredAsync(task)).Version;
        await DoAsync(user, HttpMethod.Post, $"/{task}/{action}", body);
    }

    public Task<TaskItem> StoredAsync(Guid id) => Tasks.Find(task => task.Id == id).SingleAsync();

    public IMongoCollection<TaskItem> Tasks => Database.GetCollection<TaskItem>(PlatformCollections.TaskItems);

    // ---- tokens ----

    public static string Token(
        Guid user, IEnumerable<string> permissions, Guid? tenant, string? actorType = "tenant_user",
        bool expired = false, bool badlySigned = false)
        => new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            Issuer, Audience,
            new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.ToString()),
                actorType is null ? null : new Claim("actor_type", actorType),
                tenant is null ? null : new Claim("tenant_id", tenant.Value.ToString())
            }.OfType<Claim>().Concat(permissions.Select(key => new Claim("permission", key))),
            DateTime.UtcNow.AddMinutes(-60), DateTime.UtcNow.AddMinutes(expired ? -30 : 30),
            new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(badlySigned ? Secret + "x" : Secret)), SecurityAlgorithms.HmacSha256)));

    /// <summary>The caller: created the tasks, may read tasks, nothing else.</summary>
    public static string CallerToken => Token(Caller, ReadOnlyKeys, Tenant);

    // ---- data ----

    public static Tenant TenantRecord(Guid id, string code, TenantStatus status = TenantStatus.Active, bool deleted = false) => new()
    {
        Id = id, Code = code, Slug = code.ToLowerInvariant(), Name = "MCPDMO uydurma kiracı", DisplayName = "MCPDMO uydurma kiracı",
        Domain = code.ToLowerInvariant() + ".example", Status = status, IsDeleted = deleted
    };

    public IMongoCollection<Tenant> Tenants => Database.GetCollection<Tenant>(PlatformCollections.Tenants);

    private async Task SeedDirectoryAsync()
    {
        await Tenants.InsertManyAsync(
        [
            TenantRecord(Tenant, "MCPDMO0001"), TenantRecord(OtherTenant, "MCPDMO0002"), TenantRecord(UnlistedTenant, "MCPDMO0003")
        ]);

        // The ids are the same in both tenants on purpose: only the token's tenant tells them apart.
        foreach (var (tenant, unit, pool) in new[] { (Tenant, Unit, Pool), (OtherTenant, Guid.NewGuid(), Guid.NewGuid()) })
        {
            await Database.GetCollection<OrganizationUnit>(PlatformCollections.OrganizationUnits).InsertOneAsync(new OrganizationUnit
            {
                Id = unit, TenantId = tenant, Code = "UYD", Name = "Uydurma birim", LegalEntityId = Guid.NewGuid(), Status = OrgUnitStatus.Active
            });
            await Database.GetCollection<Position>(PlatformCollections.Positions).InsertOneAsync(new Position
            {
                Id = pool, TenantId = tenant, Code = "UYD-HAVUZ", Name = "Uydurma havuz", OrganizationUnitId = unit, Status = PositionStatus.Active
            });
            foreach (var user in new[] { Caller, Person, Reviewer })
            {
                await Database.GetCollection<PositionAssignment>(PlatformCollections.PositionAssignments).InsertOneAsync(new PositionAssignment
                {
                    TenantId = tenant, PositionId = pool, UserId = user, EffectiveFrom = DateTimeOffset.UtcNow.AddYears(-1)
                });
            }
        }
    }

    /// <summary>A task written as it is, for what no command can produce (fixed ids, fixed times, another tenant).</summary>
    public async Task<TaskItem> InsertAsync(TaskItem task, Guid? acceptedBy = null)
    {
        if (acceptedBy is { } user)
        {
            task.CloseAcceptanceGate(user);
        }

        await Tasks.InsertOneAsync(task);
        return task;
    }

    public void Dispose() => _server.Dispose();

    // ---- doubles ----

    private sealed class EverybodyHasAnAccount : ITaskNotificationRecipientResolver
    {
        public Task<IReadOnlyList<TaskNotificationRecipient>> ResolveAsync(IReadOnlyCollection<Guid> userIds, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<TaskNotificationRecipient>>(
                [.. userIds.Select(id => new TaskNotificationRecipient(id, $"{id:N}@tenant.example", null))]);
    }

    private sealed class SilentDispatch : INotificationEventDispatchAdapter
    {
        public Task<Diten.Platform.Application.Common.Response<NotificationDispatchDto>> DispatchByEventCodeAsync(
            NotificationEventDispatchRequest request, CancellationToken ct = default)
            => Task.FromResult(Diten.Platform.Application.Common.Response<NotificationDispatchDto>.Success());
    }

    private sealed class AnsweringAudit(Func<AuditAppendResult> answer) : IAuditService
    {
        public Task<AuditAppendResult> AppendAsync(AuditAppendRequest request, CancellationToken ct = default)
            => request.RequestType == AgentWorkItemsCallAuditAttribute.RequestType
                ? Task.FromResult(answer())
                : Task.FromResult(AuditAppendResult.Queued("x"));
    }

    private sealed class OnlyControllers(params Type[] controllers) : ControllerFeatureProvider
    {
        protected override bool IsController(TypeInfo typeInfo) => controllers.Contains(typeInfo.AsType());
    }
}

/// <summary>The tenant registry when its database does not answer.</summary>
internal class Unreadable : DispatchProxy
{
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        => throw new MongoConnectionException(
            new MongoDB.Driver.Core.Connections.ConnectionId(new MongoDB.Driver.Core.Servers.ServerId(
                new MongoDB.Driver.Core.Clusters.ClusterId(), new DnsEndPoint("db.invalid", 1))), "gizli ayrinti");
}

/// <summary>A clock that stands still.</summary>
internal sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

/// <summary>What the controllers handed to <c>IMediator</c>, in order.</summary>
internal sealed class SentRequests
{
    private readonly ConcurrentQueue<object> _requests = new();

    public IReadOnlyList<object> All => [.. _requests];
    public void Clear() => _requests.Clear();
    internal void Add(object request) => _requests.Enqueue(request);
}

/// <summary>The production mediator behind a counter.</summary>
internal sealed class RecordingMediator(IMediator inner, SentRequests sent, Exception? failure) : IMediator
{
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        sent.Add(request);
        return failure is null ? inner.Send(request, cancellationToken) : throw failure;
    }

    public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest
    {
        sent.Add(request);
        return inner.Send(request, cancellationToken);
    }

    public Task<object?> Send(object request, CancellationToken cancellationToken = default)
    {
        sent.Add(request);
        return inner.Send(request, cancellationToken);
    }

    public Task Publish(object notification, CancellationToken cancellationToken = default)
    {
        sent.Add(notification);
        return inner.Publish(notification, cancellationToken);
    }

    public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification
    {
        sent.Add(notification);
        return inner.Publish(notification, cancellationToken);
    }

    public IAsyncEnumerable<TResponse> CreateStream<TResponse>(
        IStreamRequest<TResponse> request, CancellationToken cancellationToken = default) => inner.CreateStream(request, cancellationToken);

    public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default)
        => inner.CreateStream(request, cancellationToken);
}

/// <summary>Everything the host logged, with every property (the request number among them) and the exception.</summary>
internal sealed class LogLines : ILogEventSink
{
    private readonly ConcurrentQueue<string> _lines = new();

    public IReadOnlyList<string> All => [.. _lines];
    public void Clear() => _lines.Clear();

    public void Emit(LogEvent logEvent)
        => _lines.Enqueue($"{logEvent.Level} {logEvent.RenderMessage()} "
            + string.Join(' ', logEvent.Properties.Select(pair => $"{pair.Key}={pair.Value}")) + $" {logEvent.Exception}");
}

/// <summary>One file of <c>tests/Shared/AgentWorkItems</c>. Read from the source tree: the same file the MCP tests read.</summary>
internal sealed record AgentContractSample(string Method, string PathAndQuery, int Status, JsonNode Body)
{
    public static AgentContractSample Read(string name)
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            var file = Path.Combine(folder.FullName, "tests", "Shared", "AgentWorkItems", name + ".json");
            if (File.Exists(file))
            {
                var json = JsonNode.Parse(File.ReadAllText(file))!;
                var request = json["request"]!;
                var query = string.Join('&', request["query"]!.AsObject()
                    .Select(pair => $"{pair.Key}={Uri.EscapeDataString((string)pair.Value!)}"));
                return new AgentContractSample(
                    (string)request["method"]!, (string)request["path"]! + (query.Length == 0 ? "" : "?" + query),
                    (int)json["response"]!["status"]!, json["response"]!["body"]!);
            }
        }

        throw new FileNotFoundException($"The contract sample {name}.json was not found above the test output.");
    }
}
