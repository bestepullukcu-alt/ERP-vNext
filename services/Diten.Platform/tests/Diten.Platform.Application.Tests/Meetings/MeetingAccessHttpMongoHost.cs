using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.Platform.API.Controllers;
using Diten.Platform.API.Observability;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Providers;
using Diten.Platform.Application.Features.Meetings.Services;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Organization;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Authorization;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Diten.Platform.Infrastructure.Services;
using Diten.Platform.Infrastructure.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28 — the HTTP + real-Mongo host the access slices (P2 create path, P3 follow-up rules, P4 matrix) share. It is
/// the <c>MeetingAttendeeSearchHttpMongoTests</c> host (real <c>AddApplication()</c>, real repositories, JWT with
/// permission claims, <c>UsePlatformAccessPipeline</c>) plus the production <see cref="CorrelationIdMiddleware"/> so a
/// fixed <c>X-Correlation-Id</c> header gives a fixed <c>correlation_id</c> in the envelope and two answers can be compared
/// byte for byte. The invitation mailer is the recording double: mail is measured on it, nothing is sent.
/// </summary>
internal sealed class MeetingAccessHttpMongoHost : IAsyncDisposable
{
    private const string Issuer = "diten-auth-s28-test";
    private const string Audience = "diten-platform-s28-test";
    private const string Secret = "S28 meetings access signing key, test only, 0123456789abcdef";

    public const string CorrelationHeader = "X-Correlation-Id";

    public static readonly Guid Tenant = Guid.Parse("28282828-0000-4000-8000-0000000000a1");
    public static readonly Guid OtherTenant = Guid.Parse("28282828-0000-4000-8000-0000000000b2");
    public static readonly Guid Organizer = Guid.Parse("28282828-0000-4000-8000-00000000c001");
    public static readonly Guid Attendee = Guid.Parse("28282828-0000-4000-8000-00000000c002");
    public static readonly Guid Stranger = Guid.Parse("28282828-0000-4000-8000-00000000c003");
    public static readonly Guid Invitee = Guid.Parse("28282828-0000-4000-8000-00000000c004");
    public static readonly Guid Scheduler = Guid.Parse("28282828-0000-4000-8000-00000000c005");
    /// <summary>An active user of tenant A whom the rule tests name as an extra attendee.</summary>
    public static readonly Guid Colleague = Guid.Parse("28282828-0000-4000-8000-00000000c006");
    /// <summary>A user with no position assignment: outside the eligibility filter the create path applies to attendees.</summary>
    public static readonly Guid Outsider = Guid.Parse("28282828-0000-4000-8000-00000000c007");
    public static readonly Guid HomeUnit = Guid.Parse("28282828-0000-4000-8000-0000000000e1");

    /// <summary>The keys a plain create holder carries; <c>read-all</c> is added per call.</summary>
    public static readonly string[] CreateKeys = [MeetingPermissions.Create, MeetingPermissions.Read];

    private readonly TestServer _server;

    public IMongoDatabase Database { get; }
    public Guid TypeId { get; }
    public FakeMeetingInviteMailer Mail { get; }

    /// <summary>The hook: set before a request, the NEXT carried-line insert of any request throws (a call cut off after
    /// <c>CreateMeetingCommand</c> wrote the meeting), then the hook is spent.</summary>
    public CarriedLineFault Fault { get; }

    /// <summary>S28 P5 — everything the host logged: <c>Diten.*</c> from the most verbose level, the rest from Information
    /// (the framework writes request bodies only at its most verbose level, which is off in production).</summary>
    public MeetingLogCapture Logs { get; }

    private readonly FakeAuth _auth;

    public sealed class CarriedLineFault
    {
        private int _armed;
        private int _overtaken;
        public void ThrowOnNextCarriedLine() => Interlocked.Exchange(ref _armed, 1);
        internal bool Take() => Interlocked.Exchange(ref _armed, 0) == 1;

        /// <summary>S28 P5 — before the NEXT carried-line insert, the same line is written as another call would have written
        /// it, so the insert meets the carried-line unique index (the database needs its schema for that).</summary>
        public void LoseNextCarriedLine() => Interlocked.Exchange(ref _overtaken, 1);
        internal bool TakeOvertaken() => Interlocked.Exchange(ref _overtaken, 0) == 1;
    }

    /// <param name="HeaderNames">S53 — the names of the response AND content headers, one per line, sorted
    /// (<c>Content-Disposition</c> is a content header). One string, so two answers still compare by value.</param>
    public sealed record Result(HttpStatusCode Status, string Body, string? ReasonCode, string HeaderNames = "")
    {
        public JsonElement Data => JsonDocument.Parse(Body).RootElement.GetProperty("data");
    }

    private MeetingAccessHttpMongoHost(
        IMongoDatabase database, Guid typeId, FakeMeetingInviteMailer mail, TestServer server, CarriedLineFault fault,
        MeetingLogCapture logs, FakeAuth auth)
    {
        Logs = logs;
        _auth = auth;
        Fault = fault;
        Database = database;
        TypeId = typeId;
        Mail = mail;
        _server = server;
    }

    public static async Task<MeetingAccessHttpMongoHost> StartAsync(
        DisposableMongoReplicaSet mongo, string databaseName, MeetingRaceHooks? hooks = null)
    {
        var database = await ReplicaSetClassFixture.FreshDatabaseAsync(mongo, databaseName);
        var dbContext = new PlatformDbContext(mongo.Client, database);
        var mail = new FakeMeetingInviteMailer();
        var auth = new FakeAuth();
        var fault = new CarriedLineFault();
        var logs = new MeetingLogCapture();

        var builder = new WebHostBuilder()
            .UseEnvironment("Test")
            .ConfigureServices(services =>
            {
                services.AddRouting();
                services.AddLogging(logging =>
                {
                    logging.SetMinimumLevel(LogLevel.Information);
                    logging.AddFilter("Diten", LogLevel.Trace);
                    logging.AddProvider(logs);
                });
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
                services.Configure<ObservabilityOptions>(_ => { });

                services.AddApplication();
                services.AddScoped<IDataScopeResolver>(_ => new FakeDataScopeResolver(
                    new EntitlementDataScope(EntitlementDataScopeKind.OrgUnit, HomeUnit, "HOME")));
                services.AddScoped<ITenantAuthorizationContext, JwtTenantAuthorizationContext>();
                services.AddScoped<ICurrentUserContext, CurrentUserContext>();
                services.AddScoped<ITenantContext, TenantContext>();
                services.AddScoped<ICorrelationContext, CorrelationContext>();
                services.AddScoped<IActorPermissionContext, ClaimsActorPermissionContext>();

                services.AddSingleton<IPlatformDbContext>(dbContext);
                services.AddScoped<IPositionRepository, PositionRepository>();
                services.AddScoped<IPositionAssignmentRepository, PositionAssignmentRepository>();
                services.AddScoped<IOrganizationUnitRepository, OrganizationUnitRepository>();
                services.AddScoped<ITaskTransitionRepository, TaskTransitionRepository>();
                services.AddScoped<ITaskItemRepository, TaskItemRepository>();
                services.AddScoped<IRecordLinkRepository, RecordLinkRepository>();
                if (hooks is null)
                {
                    services.AddScoped<IMeetingRepository, MeetingRepository>();
                }
                else
                {
                    // S28 P5 — the race rows hold two calls at one point of the real repository.
                    services.AddScoped<IMeetingRepository>(sp => MeetingRepositoryHold.Over(
                        new MeetingRepository(sp.GetRequiredService<IPlatformDbContext>(), sp.GetRequiredService<ITenantContext>()),
                        hooks));
                }

                services.AddScoped<IMeetingAttendeeRepository, MeetingAttendeeRepository>();
                services.AddScoped<IAgendaItemRepository>(sp => new FaultableAgendaStore(
                    new AgendaItemRepository(sp.GetRequiredService<IPlatformDbContext>(), sp.GetRequiredService<ITenantContext>()),
                    fault, hooks));
                services.AddScoped<IMeetingTypeRepository, MeetingTypeRepository>();
                services.AddScoped<IMeetingMinutesVersionRepository, MeetingMinutesVersionRepository>();
                services.AddScoped<IMeetingSeriesRepository, MeetingSeriesRepository>();
                services.AddSingleton<IMeetingInviteMailer>(mail);

                // P4 — what the write handlers beyond create/follow-up need, as production registers it: the Platform transaction
                // (minutes publish and correction; the replica set the caller owns supports it) and MOD-0024's REAL read and write
                // rules and create path (the task bridge). Only the data-scope source and the notification sender are doubles.
                services.AddScoped<IPlatformTransactionExecutor>(_ => new PlatformTransactionExecutor(dbContext));
                services.AddScoped<ITaskWatcherRepository, TaskWatcherRepository>();
                services.AddSingleton<Diten.Platform.Application.Features.Tasks.Services.ITaskNotificationService>(
                    new Diten.Platform.Application.Tests.Tasks.FakeTaskNotificationService());
                services.AddScoped<Diten.Platform.Application.Features.Tasks.Services.ITaskAssignmentScopeResolver,
                    Diten.Platform.Application.Features.Tasks.Services.TaskAssignmentScopeResolver>();
                services.AddScoped<Diten.Platform.Application.Features.Tasks.Services.ITaskTeamResolver,
                    Diten.Platform.Application.Features.Tasks.Services.TaskTeamResolver>();
                services.AddScoped<Diten.Platform.Application.Features.Tasks.Services.ITaskReadAccessPolicy,
                    Diten.Platform.Application.Features.Tasks.Services.TaskReadAccessPolicy>();
                services.AddScoped<Diten.Platform.Application.Features.Tasks.Services.ITaskWriteGate,
                    Diten.Platform.Application.Features.Tasks.Services.TaskWriteGate>();
                services.AddScoped<ITaskTypeRepository, TaskTypeRepository>();
                services.AddScoped<ITaskFieldDefinitionRepository, TaskFieldDefinitionRepository>();
                services.AddScoped<ITaskDependencyRepository, TaskDependencyRepository>();
                services.AddScoped<IChecklistRunRepository, ChecklistRunRepository>();
                services.AddScoped<ITaskAttachmentRepository, TaskAttachmentRepository>();
                // The minutes path ends in the time-entry observers; their sender and recipients are silent doubles here.
                services.AddSingleton<Diten.Platform.Application.Contracts.ITaskNotificationRecipientResolver>(new SilentRecipients());
                services.AddSingleton<Diten.Platform.Application.Features.Notifications.Services.INotificationEventDispatchAdapter>(new SilentDispatch());
                services.AddSingleton(TimeProvider.System);
                services.AddScoped<Diten.Platform.Application.Features.TimeEntry.Services.ITimeEntryLinks, TimeEntryLinks>();
                // Whatever repository a handler or an observer on the minutes path asks for and is not named above: the production
                // implementation of the same name (IFooRepository -> FooRepository), without overriding what is registered.
                foreach (var contract in typeof(IMeetingRepository).Assembly.GetTypes().Where(t =>
                             t.IsInterface && t.Namespace == "Diten.Platform.Domain.Repositories" && t.Name.EndsWith("Repository", StringComparison.Ordinal)))
                {
                    var implementation = typeof(MeetingRepository).Assembly.GetTypes().FirstOrDefault(t =>
                        t.IsClass && !t.IsAbstract && t.Name == contract.Name[1..] && contract.IsAssignableFrom(t));
                    if (implementation is not null)
                    {
                        Microsoft.Extensions.DependencyInjection.Extensions.ServiceCollectionDescriptorExtensions.TryAddScoped(
                            services, contract, implementation);
                    }
                }

                services.AddSingleton<IHttpClientFactory>(auth);
                services.AddSingleton<IOptions<AuthServiceOptions>>(Options.Create(new AuthServiceOptions
                {
                    BaseUrl = "http://auth.s28.test", InternalApiKey = "s28-test-key-not-a-secret"
                }));
                services.AddScoped<AuthUserDisplayNameClient>();
                services.AddScoped<IUserDisplayNameResolver>(sp => sp.GetRequiredService<AuthUserDisplayNameClient>());
                services.AddScoped<IUserDisplayNameChecker>(sp => sp.GetRequiredService<AuthUserDisplayNameClient>());
                services.AddSingleton<Diten.Platform.Application.Contracts.Audit.IAuditOutboxWriter>(
                    new Diten.Platform.Application.Tests.Audit.InMemoryAuditOutbox());

                services.AddControllers().ConfigureApplicationPartManager(manager =>
                {
                    manager.ApplicationParts.Clear();
                    manager.ApplicationParts.Add(new AssemblyPart(typeof(TasksController).Assembly));
                    manager.FeatureProviders.Add(new OnlyControllers(typeof(MeetingsController)));
                });
            })
            .Configure(app =>
            {
                app.UseExceptionHandler();
                app.UseMiddleware<CorrelationIdMiddleware>();   // as Program.cs does, before routing
                app.UseRouting();
                app.UsePlatformAccessPipeline();                // THE production order (Program.cs calls the same method)
                app.UseEndpoints(endpoints => endpoints.MapControllers());
            });

        var server = new TestServer(builder);

        var units = database.GetCollection<OrganizationUnit>(PlatformCollections.OrganizationUnits);
        var positions = database.GetCollection<Position>(PlatformCollections.Positions);
        var assignments = database.GetCollection<PositionAssignment>(PlatformCollections.PositionAssignments);

        async Task PersonAsync(Guid tenant, Guid unitId, Guid userId, string name)
        {
            var positionId = Guid.NewGuid();
            await positions.InsertOneAsync(new Position
            {
                Id = positionId, TenantId = tenant, Code = "P" + positionId.ToString("N")[..8], Name = "Uzman",
                OrganizationUnitId = unitId, Status = PositionStatus.Active
            });
            await assignments.InsertOneAsync(new PositionAssignment
            {
                TenantId = tenant, PositionId = positionId, UserId = userId, EffectiveFrom = DateTimeOffset.UtcNow.AddYears(-1)
            });
            auth.Add(tenant, userId, name);
        }

        var otherUnit = Guid.NewGuid();
        await units.InsertManyAsync(
        [
            new OrganizationUnit { Id = HomeUnit, TenantId = Tenant, Code = "TR-PLAN", Name = "Planlama", LegalEntityId = Guid.NewGuid() },
            new OrganizationUnit { Id = otherUnit, TenantId = OtherTenant, Code = "B", Name = "Başka", LegalEntityId = Guid.NewGuid() }
        ]);
        foreach (var (id, name) in new[]
        {
            (Organizer, "Organizatör"), (Attendee, "Katılımcı"), (Stranger, "Yabancı"),
            (Invitee, "Davetli"), (Scheduler, "Zamanlayıcı"), (Colleague, "Meslektaş")
        })
        {
            await PersonAsync(Tenant, HomeUnit, id, name);
        }

        var typeId = Guid.NewGuid();
        await database.GetCollection<MeetingType>(PlatformCollections.MeetingTypes)
            .InsertOneAsync(new MeetingType { Id = typeId, TenantId = Tenant, Name = "Kalite" });

        return new MeetingAccessHttpMongoHost(database, typeId, mail, server, fault, logs, auth);
    }

    // ── requests ────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>One request as <paramref name="userId"/>, with exactly <paramref name="permissions"/> (plus read-all when asked).
    /// P4: <paramref name="tenant"/> puts the token in another tenant, <paramref name="actorType"/> makes it a platform
    /// actor's (the tenant route answers those 403 before the controller, K-21).</summary>
    public async Task<Result> SendAsync(
        HttpMethod method, string path, object? body, Guid userId, IEnumerable<string>? permissions = null,
        bool readAll = false, string? correlationId = null, Guid? tenant = null, string actorType = "tenant_user",
        string? email = null)
    {
        using var client = _server.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", Token(userId, permissions ?? CreateKeys, readAll, tenant ?? Tenant, actorType, email));
        using var request = new HttpRequestMessage(method, path);
        if (correlationId is not null)
        {
            request.Headers.Add(CorrelationHeader, correlationId);
        }

        if (body is not null)
        {
            request.Content = new StringContent(
                body is string raw ? raw : JsonSerializer.Serialize(body, new JsonSerializerOptions(JsonSerializerDefaults.Web)),
                Encoding.UTF8, "application/json");
        }

        using var response = await client.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        string? code = null;
        if (!string.IsNullOrWhiteSpace(text) && text.TrimStart().StartsWith('{'))
        {
            using var json = JsonDocument.Parse(text);
            foreach (var name in new[] { "reasonCode", "reason_code" })
            {
                if (json.RootElement.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
                {
                    code = value.GetString();
                }
            }
        }

        var headers = string.Join('\n', response.Headers.Concat(response.Content.Headers)
            .Select(h => h.Key)
            .Order(StringComparer.OrdinalIgnoreCase));
        return new Result(response.StatusCode, text, code, headers);
    }

    public Task<Result> PostAsync(string path, object body, Guid userId, bool readAll = false, string? correlationId = null)
        => SendAsync(HttpMethod.Post, path, body, userId, CreateKeys, readAll, correlationId);

    /// <summary>The body <c>POST /api/v1/meetings</c> takes, with the five key values the idempotency key is made of.</summary>
    public object CreateBody(
        string title, DateTimeOffset start, Guid? organizerUserId, IReadOnlyList<Guid>? attendeeUserIds = null,
        Guid? followUpOfMeetingId = null, IDictionary<string, object?>? extra = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["title"] = title,
            ["meetingTypeId"] = TypeId,
            ["startAt"] = start,
            ["endAt"] = start.AddHours(1),
            ["organizerUserId"] = organizerUserId,
            ["attendeeUserIds"] = attendeeUserIds,
            ["followUpOfMeetingId"] = followUpOfMeetingId
        };
        if (extra is not null)
        {
            foreach (var pair in extra)
            {
                body[pair.Key] = pair.Value;
            }
        }

        return body;
    }

    // ── what the database holds (the "nothing is written" side of every refusal) ──────────────────────────

    /// <summary>The counts of every collection a create or a follow-up could write to.</summary>
    public async Task<IReadOnlyDictionary<string, long>> WriteCountsAsync()
    {
        var counts = new Dictionary<string, long>();
        foreach (var name in new[]
        {
            PlatformCollections.MeetingMeetings, PlatformCollections.MeetingAttendees, PlatformCollections.MeetingAgendaItems,
            PlatformCollections.MeetingRecordLinks, PlatformCollections.TaskItems, PlatformCollections.MeetingSeries
        })
        {
            counts[name] = await Database.GetCollection<MongoDB.Bson.BsonDocument>(name)
                .CountDocumentsAsync(MongoDB.Bson.BsonDocument.Parse("{}"));
        }

        return counts;
    }

    /// <summary>P4 — everything a write could touch, as one text: the documents of every collection a meeting write reaches,
    /// sorted by id. Two equal snapshots mean no document was added, removed or changed (a version bump included).</summary>
    public async Task<string> SnapshotAsync(Guid? onlyTenant = null)
    {
        var text = new StringBuilder();
        foreach (var name in new[]
        {
            PlatformCollections.MeetingMeetings, PlatformCollections.MeetingAttendees, PlatformCollections.MeetingAgendaItems,
            PlatformCollections.MeetingMinutesVersions, PlatformCollections.MeetingRecordLinks, PlatformCollections.TaskItems,
            PlatformCollections.MeetingSeries
        })
        {
            var documents = await Database.GetCollection<MongoDB.Bson.BsonDocument>(name)
                .Find(MongoDB.Bson.BsonDocument.Parse("{}")).ToListAsync();
            if (onlyTenant is { } tenantId)
            {
                documents = documents.Where(d => d["TenantId"].AsBsonBinaryData.ToGuid(GuidRepresentation.Standard) == tenantId).ToList();
            }

            text.Append(name).Append('=');
            foreach (var document in documents.OrderBy(d => d["_id"].ToString(), StringComparer.Ordinal))
            {
                text.Append(document.ToJson()).Append('\n');
            }
        }

        return text.ToString();
    }

    public Task<List<Meeting>> MeetingsAsync()
        => Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).Find(_ => true).ToListAsync();

    public Task<List<MeetingAttendee>> AttendeesOfAsync(Guid meetingId)
        => Database.GetCollection<MeetingAttendee>(PlatformCollections.MeetingAttendees)
            .Find(a => a.MeetingId == meetingId).ToListAsync();

    /// <summary>Seeds a meeting of tenant A directly (no HTTP, no mail) with the given attendees (the organizer is not added).</summary>
    public async Task<Meeting> SeedMeetingAsync(Guid organizer, DateTimeOffset start, string title, params Guid[] attendees)
    {
        var meeting = new Meeting
        {
            TenantId = Tenant, Title = title, MeetingTypeId = TypeId, StartAt = start, EndAt = start.AddHours(1),
            OrganizerUserId = organizer, IdempotencyKey = Guid.NewGuid().ToString("N")
        };
        await Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).InsertOneAsync(meeting);
        foreach (var userId in attendees.Prepend(organizer).Distinct())
        {
            await Database.GetCollection<MeetingAttendee>(PlatformCollections.MeetingAttendees).InsertOneAsync(
                new MeetingAttendee { TenantId = Tenant, MeetingId = meeting.Id, UserId = userId });
        }

        return meeting;
    }

    /// <summary>Seeds a source meeting of tenant A (organizer + attendees) with <paramref name="openActions"/> open actions, each
    /// anchored by an agenda line, the way the follow-up carry reads them. Returns the meeting and the task ids.</summary>
    public async Task<(Meeting Source, IReadOnlyList<Guid> TaskIds)> SeedSourceWithActionsAsync(
        Guid organizer, DateTimeOffset start, string title, int openActions, params Guid[] attendees)
    {
        var source = await SeedMeetingAsync(organizer, start, title, attendees);
        var taskIds = new List<Guid>();
        using var scope = ScopeOf(organizer);
        var links = scope.ServiceProvider.GetRequiredService<Diten.Platform.Application.Features.Meetings.RecordLinks.IRecordLinkService>();
        var agenda = scope.ServiceProvider.GetRequiredService<IAgendaItemRepository>();
        for (var i = 0; i < openActions; i++)
        {
            var task = new Diten.Platform.Domain.Entities.Tasks.TaskItem
            {
                TenantId = Tenant, Title = "İş " + i,
                AssignmentTarget = Diten.Platform.Domain.Enums.Tasks.TaskAssignmentTarget.Person,
                AssigneeUserId = organizer, CreatedByUserId = organizer, OrganizationUnitId = HomeUnit,
                Lifecycle = Diten.Platform.Domain.Enums.Tasks.TaskLifecycle.Open
            };
            await Database.GetCollection<Diten.Platform.Domain.Entities.Tasks.TaskItem>(PlatformCollections.TaskItems).InsertOneAsync(task);
            taskIds.Add(task.Id);
            var link = await links.AddLinkAsync(
                new Diten.Platform.Application.Features.Meetings.RecordLinks.RecordLinkEndpoint(
                    RecordLinkModuleCodes.Meetings, source.Id),
                new Diten.Platform.Application.Features.Meetings.RecordLinks.RecordLinkEndpoint(
                    RecordLinkModuleCodes.Tasks, task.Id),
                RecordLinkTypes.Agenda);
            await agenda.CreateAsync(new AgendaItem
            {
                TenantId = Tenant, MeetingId = source.Id, Text = "satır " + i, SortOrder = i, RecordLinkId = link.Id
            });
        }

        return (source, taskIds);
    }

    public Task SetLifecycleAsync(Guid meetingId, Diten.Platform.Domain.Enums.Meetings.MeetingLifecycle lifecycle)
        => Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).UpdateOneAsync(
            m => m.Id == meetingId, Builders<Meeting>.Update.Set(m => m.Lifecycle, lifecycle));

    /// <summary>Deletes one attendee row in the database (what removing a person, or a pre-S27 reassignment, leaves).</summary>
    public Task RemoveAttendeeRowAsync(Guid meetingId, Guid userId)
        => Database.GetCollection<MeetingAttendee>(PlatformCollections.MeetingAttendees)
            .DeleteManyAsync(a => a.MeetingId == meetingId && a.UserId == userId);

    public Task<List<AgendaItem>> AgendaLinesOfAsync(Guid meetingId)
        => Database.GetCollection<AgendaItem>(PlatformCollections.MeetingAgendaItems).Find(a => a.MeetingId == meetingId).ToListAsync();

    public Task<List<RecordLink>> LinksBySourceAsync(Guid sourceId)
        => Database.GetCollection<RecordLink>(PlatformCollections.MeetingRecordLinks).Find(l => l.SourceRecordId == sourceId).ToListAsync();

    /// <summary>S28 P5 — a DI scope of the host that carries the claims of <paramref name="userId"/> with the given actor type:
    /// what a handler sent through <c>IMediator</c> sees (the tenant route answers a platform actor 403 before the
    /// controller, K-21, so the handler is reached only this way). S53 — <paramref name="tenant"/> (claim and
    /// <c>ITenantContext</c> alike), <paramref name="permissions"/> and <paramref name="email"/> are optional; without them
    /// the scope is tenant A's, with no permission key and no e-mail.</summary>
    public IServiceScope ScopeFor(
        Guid userId, string actorType, Guid? tenant = null, IEnumerable<string>? permissions = null, string? email = null)
        => ScopeOf(userId, actorType, tenant, permissions, email);

    /// <summary>S28 P5 — the name AuthService answers for this user from now on.</summary>
    public void SetDisplayName(Guid userId, string name, Guid? tenant = null) => _auth.Add(tenant ?? Tenant, userId, name);

    /// <summary>S28 P5 — a logger of the host's own logging pipeline (the positive control of the capture).</summary>
    public ILogger CreateLogger(string category)
        => _server.Services.GetRequiredService<ILoggerFactory>().CreateLogger(category);

    /// <summary>S28 P5 — what tenant B needs to create a meeting of its own: a selectable user (a position and an assignment in
    /// B's unit, the same <c>sub</c> as <paramref name="userId"/>) and a meeting type. Returns B's type id.</summary>
    public async Task<Guid> SeedOtherTenantAsync(Guid userId)
    {
        var unit = await Database.GetCollection<OrganizationUnit>(PlatformCollections.OrganizationUnits)
            .Find(u => u.TenantId == OtherTenant).FirstAsync();
        var positionId = Guid.NewGuid();
        await Database.GetCollection<Position>(PlatformCollections.Positions).InsertOneAsync(new Position
        {
            Id = positionId, TenantId = OtherTenant, Code = "P" + positionId.ToString("N")[..8], Name = "Uzman",
            OrganizationUnitId = unit.Id, Status = PositionStatus.Active
        });
        await Database.GetCollection<PositionAssignment>(PlatformCollections.PositionAssignments).InsertOneAsync(
            new PositionAssignment
            {
                TenantId = OtherTenant, PositionId = positionId, UserId = userId, EffectiveFrom = DateTimeOffset.UtcNow.AddYears(-1)
            });
        _auth.Add(OtherTenant, userId, "B kullanıcısı");

        var typeId = Guid.NewGuid();
        await Database.GetCollection<MeetingType>(PlatformCollections.MeetingTypes)
            .InsertOneAsync(new MeetingType { Id = typeId, TenantId = OtherTenant, Name = "B türü" });
        return typeId;
    }

    private IServiceScope ScopeOf(
        Guid userId, string actorType = "tenant_user", Guid? tenant = null, IEnumerable<string>? permissions = null,
        string? email = null)
    {
        var scope = _server.Services.CreateScope();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim("actor_type", actorType),
                new Claim("tenant_id", (tenant ?? Tenant).ToString())
            }
            .Concat((permissions ?? []).Select(p => new Claim("permission", p)))
            .Concat(email is null ? Array.Empty<Claim>() : [new Claim(JwtRegisteredClaimNames.Email, email)]),
            "test"));
        scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>().HttpContext = new DefaultHttpContext { User = principal };
        scope.ServiceProvider.GetRequiredService<ITenantContext>().SetTenant(tenant ?? Tenant);
        return scope;
    }

    // ── the Task Center side ────────────────────────────────────────────────────────────────────────────

    /// <summary>The work items the REAL <see cref="MeetingWorkItemProvider"/> returns for <paramref name="userId"/>, over the
    /// real repositories in a scope that carries that user's claims.</summary>
    public async Task<IReadOnlyList<WorkItemProjectionDto>> WorkItemsOfAsync(Guid userId)
    {
        using var scope = ScopeOf(userId);

        var provider = new MeetingWorkItemProvider(
            scope.ServiceProvider.GetRequiredService<IMeetingAttendeeRepository>(),
            scope.ServiceProvider.GetRequiredService<IMeetingRepository>(),
            scope.ServiceProvider.GetRequiredService<IMeetingTypeRepository>(),
            scope.ServiceProvider.GetRequiredService<IUserDisplayNameResolver>(),
            SlaForTests.Real());
        return await provider.GetWorkItemsAsync(
            new WorkItemActor(userId, false, new HashSet<string>(StringComparer.Ordinal)), CancellationToken.None);
    }

    // ── plumbing ────────────────────────────────────────────────────────────────────────────────────────

    private static string Token(
        Guid userId, IEnumerable<string> permissions, bool readAll, Guid tenant, string actorType, string? email) =>
        new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            Issuer, Audience,
            new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim("actor_type", actorType),
                new Claim("tenant_id", tenant.ToString())
            }
            .Concat(permissions.Select(p => new Claim("permission", p)))
            .Concat(readAll ? [new Claim("permission", MeetingPermissions.ReadAll)] : Array.Empty<Claim>())
            .Concat(email is null ? Array.Empty<Claim>() : [new Claim(JwtRegisteredClaimNames.Email, email)]),
            DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(30),
            new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)), SecurityAlgorithms.HmacSha256)));

    public ValueTask DisposeAsync()
    {
        _server.Dispose();
        return ValueTask.CompletedTask; // the replica set is the class fixture's
    }

    /// <summary>AuthService's display-name endpoint, played per tenant like the real one.</summary>
    private sealed class FakeAuth : HttpMessageHandler, IHttpClientFactory
    {
        private readonly Dictionary<(Guid Tenant, Guid User), string> _names = new();

        public void Add(Guid tenant, Guid user, string name)
        {
            lock (_names) { _names[(tenant, user)] = name; }
        }

        public HttpClient CreateClient(string name) => new(this, disposeHandler: false);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var query = System.Web.HttpUtility.ParseQueryString(request.RequestUri!.Query);
            var tenant = Guid.Parse(query["tenantId"]!);
            var ids = query["ids"] ?? string.Empty;
            List<object> rows;
            lock (_names)
            {
                rows = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(Guid.Parse)
                    .Where(id => _names.ContainsKey((tenant, id)))
                    .Select(id => (object)new { id, displayName = _names[(tenant, id)] })
                    .ToList();
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(rows), Encoding.UTF8, "application/json")
            });
        }
    }

    /// <summary>The real agenda repository, except that the next carried-line insert can be made to throw once.</summary>
    private sealed class FaultableAgendaStore(IAgendaItemRepository inner, CarriedLineFault fault, MeetingRaceHooks? hooks)
        : IAgendaItemRepository
    {
        public Task<AgendaItem> CreateAsync(AgendaItem item, CancellationToken ct = default) => inner.CreateAsync(item, ct);

        public async Task<AgendaItem?> TryCreateAsync(AgendaItem item, CancellationToken ct = default)
        {
            if (fault.Take())
            {
                throw new IOException("The call was cut off after the meeting was written.");
            }

            if (fault.TakeOvertaken())
            {
                await inner.CreateAsync(new AgendaItem
                {
                    TenantId = item.TenantId, MeetingId = item.MeetingId, Text = item.Text, SortOrder = item.SortOrder,
                    RecordLinkId = item.RecordLinkId, CarriedFromMeetingId = item.CarriedFromMeetingId
                }, ct);
            }

            return await inner.TryCreateAsync(item, ct);
        }

        public Task<AgendaItem?> GetByIdAsync(Guid id, CancellationToken ct = default) => inner.GetByIdAsync(id, ct);
        public async Task<IReadOnlyList<AgendaItem>> ListByMeetingIdAsync(Guid meetingId, CancellationToken ct = default)
        {
            var lines = await inner.ListByMeetingIdAsync(meetingId, ct);
            if (hooks?.AfterAgendaListed is { } hold)
            {
                await hold(this, meetingId);
            }

            return lines;
        }

        public Task<bool> UpdateAsync(AgendaItem item, int expectedVersion, CancellationToken ct = default) => inner.UpdateAsync(item, expectedVersion, ct);
        public Task DeleteAsync(Guid id, CancellationToken ct = default) => inner.DeleteAsync(id, ct);
    }

    private sealed class SilentRecipients : Diten.Platform.Application.Contracts.ITaskNotificationRecipientResolver
    {
        public Task<IReadOnlyList<Diten.Platform.Application.Contracts.TaskNotificationRecipient>> ResolveAsync(
            IReadOnlyCollection<Guid> userIds, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Diten.Platform.Application.Contracts.TaskNotificationRecipient>>([]);
    }

    private sealed class SilentDispatch : Diten.Platform.Application.Features.Notifications.Services.INotificationEventDispatchAdapter
    {
        public Task<Diten.Platform.Application.Common.Response<Diten.Platform.Application.Features.Notifications.NotificationDispatchDto>> DispatchByEventCodeAsync(
            Diten.Platform.Application.Features.Notifications.Services.NotificationEventDispatchRequest request, CancellationToken ct = default)
            => Task.FromResult(Diten.Platform.Application.Common.Response<Diten.Platform.Application.Features.Notifications.NotificationDispatchDto>.Success());
    }

    private sealed class OnlyControllers(params Type[] controllers) : ControllerFeatureProvider
    {
        protected override bool IsController(System.Reflection.TypeInfo typeInfo) => controllers.Contains(typeInfo.AsType());
    }
}
