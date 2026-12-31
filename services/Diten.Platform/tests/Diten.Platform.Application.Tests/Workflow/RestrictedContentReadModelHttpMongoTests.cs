using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.Platform.API.Controllers;
using Diten.Platform.API.Middleware;
using Diten.Platform.API.Observability;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Workflow;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Entities.Workflow;
using Diten.Platform.Domain.Enums.Workflow;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Diten.Platform.Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Workflow;

/// <summary>One disposable mongod for this class (never the shared 27017); a fixed database name (DB-010).</summary>
public sealed class RestrictedContentReadMongoFixture : IAsyncLifetime
{
    private DisposableStandaloneMongo? _mongo;

    public IPlatformDbContext DbContext { get; private set; } = null!;
    public IMongoDatabase Database { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        PlatformTestSerializers.Register();
        _mongo = await DisposableStandaloneMongo.StartAsync();
        var settings = MongoClientSettings.FromConnectionString($"mongodb://127.0.0.1:{_mongo.Port}/?directConnection=true");
#pragma warning disable CS0618
        settings.GuidRepresentation = GuidRepresentation.Standard;
#pragma warning restore CS0618
        var client = new MongoClient(settings);
        Database = client.GetDatabase("diten_platform_standalone_workflow_restricted_read");
        DbContext = new PlatformDbContext(client, Database);
        await PlatformSchemaManifest.ApplyAsync(Database, [SchemaProfile.WorkflowWorkCenter]);
    }

    public async Task DisposeAsync()
    {
        if (_mongo is not null)
        {
            await _mongo.DisposeAsync();
        }
    }
}

/// <summary>
/// MOD-0023-FU06 (DL-3, AC-13) — the read contract of the six workflow reads (<c>GET instances</c>, <c>instances/{id}</c>,
/// <c>instances/{id}/history</c>, <c>instances/by-objects</c>, <c>tasks</c>, <c>tasks/mine</c>) through the REAL wire: JWT,
/// tenant resolution, <c>[HasPermission]</c>, the MediatR pipeline, the real handlers and Mongo repositories.
/// <list type="bullet">
/// <item>Not restricted: <c>restrictedContent: false</c>, <c>reasonCodes: []</c>, and nothing else on the wire beyond the
/// fields the reads had before DL-3 (the key sets are pinned here).</item>
/// <item>Restricted: <c>true</c> and the pinned version's reason codes, in their order; every other field is exactly what the
/// same record answered while the template was not restricted. A not-restricted neighbour in the same tenant stays
/// <c>false</c>.</item>
/// </list>
/// The flag is init-only in the product (only the catalog writes it, DL-2); this test flips the STORED document between
/// two reads so the same instance, task and history row are compared with themselves.
/// </summary>
[Trait("Category", "Mongo")]
public sealed class RestrictedContentReadModelHttpMongoTests : IClassFixture<RestrictedContentReadMongoFixture>, IAsyncLifetime
{
    private const string ObjectType = "hr.hire";
    private static readonly string[] RestrictedReasonCodes = ["HIRE_APPROVED", "HIRE_REJECTED", "HIRE_WITHDRAWN"];

    // The wire fields each read answered before DL-3 (camelCase, the order does not matter).
    private static readonly string[] InstanceFields =
    [
        "id", "templateId", "templateVersionId", "objectType", "objectId", "objectRef", "status", "currentStage",
        "currentStep", "startedAt", "dueAt", "completedAt", "lastTransitionAt", "correlationId", "templateCode", "outcome",
        "displayContext"
    ];

    private static readonly string[] TaskFields =
    [
        "id", "workflowInstanceId", "stageCode", "stepCode", "status", "assignmentSnapshotId", "assigneeRef",
        "commentRequired", "evidenceRequired", "dueAt", "completedAt", "actionedBy", "actionReasonCode", "signatureRequired",
        "signatureMeaning"
    ];

    private static readonly string[] HistoryFields =
    [
        "sequenceNo", "action", "actorId", "actorDisplay", "fromStageCode", "fromStepCode", "toStageCode", "toStepCode",
        "stepName", "comment", "reasonCode", "occurredAt", "signatureId", "approvalTaskId", "idempotencyKey", "isDeleted"
    ];

    private static readonly string[] ByObjectsFields =
    [
        "workflowInstanceId", "status", "outcome", "currentStageCode", "currentStepCode", "startedAt", "completedAt",
        "idempotencyKey", "isDeleted"
    ];

    private static readonly string[] AddedFields = ["restrictedContent", "reasonCodes"];

    private readonly RestrictedContentReadMongoFixture _fixture;
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _otherTenant = Guid.NewGuid();
    private readonly Guid _starter = Guid.NewGuid();
    private readonly Guid _viewer = Guid.NewGuid();
    private Host _host = null!;

    public RestrictedContentReadModelHttpMongoTests(RestrictedContentReadMongoFixture fixture) => _fixture = fixture;

    public async Task InitializeAsync()
    {
        foreach (var id in new[] { _tenant, _otherTenant })
        {
            await _fixture.Database.GetCollection<Tenant>(PlatformCollections.Tenants).InsertOneAsync(new Tenant
            {
                Id = id, Code = "T" + id.ToString("N")[..8], Slug = "t-" + id.ToString("N")[..8],
                Name = "Restricted read tenant", DisplayName = "Restricted read tenant", Domain = id.ToString("N")[..8] + ".example",
                Country = "TR", DefaultTimezone = "Europe/Istanbul", Settings = new TenantSettings { Timezone = "Europe/Istanbul" }
            });
        }

        _host = new Host(_fixture.DbContext);
    }

    public Task DisposeAsync()
    {
        _host.Dispose();
        return Task.CompletedTask;
    }

    public static TheoryData<string> Reads => new()
    {
        "instances", "instances/{id}", "instances/{id}/history", "instances/by-objects", "tasks", "tasks/mine"
    };

    [Theory(DisplayName = "[MOD-0023-FU06:AC-13] A not-restricted template's read says restrictedContent false, an empty reasonCodes list, and adds nothing else")]
    [MemberData(nameof(Reads))]
    public async Task Not_restricted_read_says_false_and_adds_only_the_two_fields(string read)
    {
        var plain = await SeedAsync("PLAIN");

        var element = await ReadAsync(read, plain);

        Assert.False(element.GetProperty("restrictedContent").GetBoolean());
        Assert.Equal(JsonValueKind.Array, element.GetProperty("reasonCodes").ValueKind);
        Assert.Empty(element.GetProperty("reasonCodes").EnumerateArray());
        Assert.Equal(
            FieldsBefore(read).Concat(AddedFields).OrderBy(x => x, StringComparer.Ordinal),
            element.EnumerateObject().Select(p => p.Name).OrderBy(x => x, StringComparer.Ordinal));
    }

    [Theory(DisplayName = "[MOD-0023-FU06:AC-13] A restricted template's read says restrictedContent true with the version's reason codes; every other field stays")]
    [MemberData(nameof(Reads))]
    public async Task Restricted_read_says_true_with_the_reason_codes_and_nothing_else_changes(string read)
    {
        var restricted = await SeedAsync("HIRE");
        var neighbour = await SeedAsync("PLAIN");
        var before = await ReadAsync(read, restricted);
        Assert.False(before.GetProperty("restrictedContent").GetBoolean()); // non-vacuity: the same record, not yet restricted

        await MakeRestrictedAsync(restricted);
        var after = await ReadAsync(read, restricted);
        var neighbourAfter = await ReadAsync(read, neighbour);

        Assert.True(after.GetProperty("restrictedContent").GetBoolean());
        Assert.Equal(RestrictedReasonCodes, after.GetProperty("reasonCodes").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(WithoutAddedFields(before), WithoutAddedFields(after));
        Assert.False(neighbourAfter.GetProperty("restrictedContent").GetBoolean());
        Assert.Empty(neighbourAfter.GetProperty("reasonCodes").EnumerateArray());
    }

    public static TheoryData<string> TaskReads => new() { "tasks", "tasks/mine" };

    [Theory(DisplayName = "[MOD-0023-FU06:AC-13] A live task whose instance is soft-deleted, of a not-restricted template, reads restrictedContent false and an empty list; every other field stays")]
    [MemberData(nameof(TaskReads))]
    public async Task Task_of_a_soft_deleted_instance_of_a_plain_template_reads_false(string read)
    {
        var plain = await SeedAsync("PLAIN");
        var before = await ReadAsync(read, plain);

        await SoftDeleteInstanceAsync(plain);
        var after = await ReadAsync(read, plain);

        Assert.False(after.GetProperty("restrictedContent").GetBoolean());
        Assert.Equal(JsonValueKind.Array, after.GetProperty("reasonCodes").ValueKind);
        Assert.Empty(after.GetProperty("reasonCodes").EnumerateArray());
        Assert.Equal(before.GetRawText(), after.GetRawText());
    }

    [Theory(DisplayName = "[MOD-0023-FU06:AC-13] A live task whose instance is soft-deleted, of a restricted template, reads true with the pinned version's reason codes; every other field stays")]
    [MemberData(nameof(TaskReads))]
    public async Task Task_of_a_soft_deleted_instance_of_a_restricted_template_reads_true_with_the_codes(string read)
    {
        var restricted = await SeedAsync("HIRE");
        var neighbour = await SeedAsync("PLAIN");
        await MakeRestrictedAsync(restricted);
        var before = await ReadAsync(read, restricted);

        await SoftDeleteInstanceAsync(restricted);
        var after = await ReadAsync(read, restricted);
        var neighbourAfter = await ReadAsync(read, neighbour);

        Assert.True(after.GetProperty("restrictedContent").GetBoolean());
        Assert.Equal(RestrictedReasonCodes, after.GetProperty("reasonCodes").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(before.GetRawText(), after.GetRawText());
        Assert.False(neighbourAfter.GetProperty("restrictedContent").GetBoolean());
        Assert.Empty(neighbourAfter.GetProperty("reasonCodes").EnumerateArray());
    }

    [Theory(DisplayName = "[MOD-0023-FU06:AC-13] A live task whose instance row is not in the store at all reads as restricted with an empty reasonCodes list")]
    [MemberData(nameof(TaskReads))]
    public async Task Task_whose_instance_row_is_absent_reads_as_restricted_with_no_reason_codes(string read)
    {
        var orphan = await SeedAsync("PLAIN");
        var neighbour = await SeedAsync("PLAIN");
        var before = await ReadAsync(read, orphan);
        Assert.False(before.GetProperty("restrictedContent").GetBoolean()); // non-vacuity: the same task, instance still there

        await RemoveInstanceRowAsync(orphan);
        var after = await ReadAsync(read, orphan);
        var neighbourAfter = await ReadAsync(read, neighbour);

        Assert.True(after.GetProperty("restrictedContent").GetBoolean());
        Assert.Equal(JsonValueKind.Array, after.GetProperty("reasonCodes").ValueKind);
        Assert.Empty(after.GetProperty("reasonCodes").EnumerateArray());
        Assert.Equal(WithoutAddedFields(before), WithoutAddedFields(after));
        Assert.False(neighbourAfter.GetProperty("restrictedContent").GetBoolean());
    }

    [Theory(DisplayName = "[MOD-0023-FU06:AC-13] A task whose instance id names another tenant's row (live or soft-deleted) never carries that tenant's flag source or reason codes")]
    [InlineData("tasks", false)]
    [InlineData("tasks", true)]
    [InlineData("tasks/mine", false)]
    [InlineData("tasks/mine", true)]
    public async Task Task_whose_instance_is_another_tenants_row_reads_as_unknown_not_as_that_tenants_codes(string read, bool softDeleted)
    {
        var task = await SeedAsync("PLAIN");
        await MakeRestrictedAsync(task);
        var before = await ReadAsync(read, task);
        Assert.Equal(RestrictedReasonCodes, before.GetProperty("reasonCodes").EnumerateArray().Select(x => x.GetString())); // non-vacuity

        // The instance, its template and its version now belong to the other tenant; the task stays in this one.
        await MoveTemplateAndInstanceToAsync(task, _otherTenant);
        if (softDeleted)
        {
            await SoftDeleteInstanceAsync(task);
        }

        var after = await ReadAsync(read, task);

        Assert.True(after.GetProperty("restrictedContent").GetBoolean());
        Assert.Empty(after.GetProperty("reasonCodes").EnumerateArray());
        Assert.Equal(WithoutAddedFields(before), WithoutAddedFields(after));
    }

    [Theory(DisplayName = "[MOD-0023-FU06:AC-13] Another tenant's restricted and plain records never reach a read: absent from the lists, 404 on the single reads")]
    [MemberData(nameof(Reads))]
    public async Task Another_tenants_records_never_reach_a_read(string read)
    {
        var own = await SeedAsync("PLAIN");
        var foreignRestricted = await SeedAsync("HIRE", _otherTenant);
        var foreignPlain = await SeedAsync("PLAIN", _otherTenant);
        await MakeRestrictedAsync(foreignRestricted);
        var token = _host.Token(_viewer, _tenant, WorkflowPermissions.InstancesView);

        // Non-vacuity: the other tenant's own token reads its records on the same wire.
        var foreignToken = _host.Token(_viewer, _otherTenant, WorkflowPermissions.InstancesView);
        var foreignView = await ReadAsync(read, foreignRestricted, foreignToken);
        Assert.True(foreignView.GetProperty("restrictedContent").GetBoolean());
        Assert.Equal(RestrictedReasonCodes, foreignView.GetProperty("reasonCodes").EnumerateArray().Select(x => x.GetString()));

        foreach (var foreign in new[] { foreignRestricted, foreignPlain })
        {
            switch (read)
            {
                case "instances":
                    var instances = (await GetOkAsync("/api/v1/workflow/instances", token)).EnumerateArray().ToList();
                    Assert.Contains(instances, r => r.GetProperty("id").GetGuid() == own.InstanceId);
                    Assert.DoesNotContain(instances, r => r.GetProperty("id").GetGuid() == foreign.InstanceId);
                    break;
                case "instances/{id}":
                    await AssertNotFoundAsync($"/api/v1/workflow/instances/{foreign.InstanceId}", token);
                    break;
                case "instances/{id}/history":
                    await AssertNotFoundAsync($"/api/v1/workflow/instances/{foreign.InstanceId}/history", token);
                    break;
                case "instances/by-objects":
                    foreach (var includeDeleted in new[] { false, true })
                    {
                        var objects = (await GetOkAsync(
                            $"/api/v1/workflow/instances/by-objects?objectType={ObjectType}&objectIds={foreign.ObjectId},{own.ObjectId}&includeDeleted={includeDeleted.ToString().ToLowerInvariant()}",
                            token)).EnumerateArray().ToList();
                        Assert.Empty(objects.Single(o => o.GetProperty("objectId").GetString() == foreign.ObjectId)
                            .GetProperty("instances").EnumerateArray());
                        Assert.Single(objects.Single(o => o.GetProperty("objectId").GetString() == own.ObjectId)
                            .GetProperty("instances").EnumerateArray());
                    }

                    break;
                case "tasks":
                case "tasks/mine":
                    var path = read == "tasks" ? "/api/v1/workflow/tasks" : "/api/v1/workflow/tasks/mine";
                    var tasks = (await GetOkAsync(path, token)).EnumerateArray().ToList();
                    Assert.Contains(tasks, r => r.GetProperty("id").GetGuid() == own.TaskId);
                    Assert.DoesNotContain(tasks, r => r.GetProperty("id").GetGuid() == foreign.TaskId);
                    Assert.DoesNotContain(tasks, r => r.GetProperty("workflowInstanceId").GetGuid() == foreign.InstanceId);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(read), read, null);
            }
        }
    }

    [Theory(DisplayName = "[MOD-0023-FU06:AC-13] A token without platform.workflow.instances.view is refused 403 on every read and carries no restricted-content field")]
    [MemberData(nameof(Reads))]
    public async Task A_token_without_the_view_permission_is_refused(string read)
    {
        var restricted = await SeedAsync("HIRE");
        await MakeRestrictedAsync(restricted);
        var withoutView = _host.Token(_viewer, _tenant, WorkflowPermissions.DefinitionsView);

        // Non-vacuity: the same read with the permission answers 200.
        var allowed = await _host.GetAsync(PathOf(read, restricted), _host.Token(_viewer, _tenant, WorkflowPermissions.InstancesView));
        Assert.True(allowed.Status == HttpStatusCode.OK, allowed.ToString());

        var refused = await _host.GetAsync(PathOf(read, restricted), withoutView);

        Assert.True(refused.Status == HttpStatusCode.Forbidden, refused.ToString());
        Assert.DoesNotContain("restrictedContent", refused.Body, StringComparison.Ordinal);
        Assert.DoesNotContain("reasonCodes", refused.Body, StringComparison.Ordinal);
        Assert.DoesNotContain(RestrictedReasonCodes[0], refused.Body, StringComparison.Ordinal);
    }

    private static string PathOf(string read, Seeded seed) => read switch
    {
        "instances" => "/api/v1/workflow/instances",
        "instances/{id}" => $"/api/v1/workflow/instances/{seed.InstanceId}",
        "instances/{id}/history" => $"/api/v1/workflow/instances/{seed.InstanceId}/history",
        "instances/by-objects" => $"/api/v1/workflow/instances/by-objects?objectType={ObjectType}&objectIds={seed.ObjectId}",
        "tasks" => "/api/v1/workflow/tasks",
        "tasks/mine" => "/api/v1/workflow/tasks/mine",
        _ => throw new ArgumentOutOfRangeException(nameof(read), read, null)
    };

    private async Task AssertNotFoundAsync(string path, string token)
    {
        var result = await _host.GetAsync(path, token);
        Assert.True(result.Status == HttpStatusCode.NotFound, result.ToString());
        Assert.DoesNotContain("restrictedContent", result.Body, StringComparison.Ordinal);
        Assert.DoesNotContain(RestrictedReasonCodes[0], result.Body, StringComparison.Ordinal);
    }

    private static string[] FieldsBefore(string read) => read switch
    {
        "instances" or "instances/{id}" => InstanceFields,
        "instances/{id}/history" => HistoryFields,
        "instances/by-objects" => ByObjectsFields,
        "tasks" or "tasks/mine" => TaskFields,
        _ => throw new ArgumentOutOfRangeException(nameof(read), read, null)
    };

    private static string WithoutAddedFields(JsonElement element)
    {
        var node = JsonNode.Parse(element.GetRawText())!.AsObject();
        foreach (var field in AddedFields)
        {
            node.Remove(field);
        }

        return node.ToJsonString();
    }

    /// <summary>The one element the read answers for <paramref name="seed"/>'s instance (or its task / its history row).</summary>
    private async Task<JsonElement> ReadAsync(string read, Seeded seed, string? bearer = null)
    {
        var token = bearer ?? _host.Token(_viewer, _tenant, WorkflowPermissions.InstancesView);
        switch (read)
        {
            case "instances":
                return Single((await GetOkAsync("/api/v1/workflow/instances", token)).EnumerateArray(), "id", seed.InstanceId);
            case "instances/{id}":
                return await GetOkAsync($"/api/v1/workflow/instances/{seed.InstanceId}", token);
            case "instances/{id}/history":
                return (await GetOkAsync($"/api/v1/workflow/instances/{seed.InstanceId}/history", token)).EnumerateArray().Single();
            case "instances/by-objects":
                var objects = await GetOkAsync(
                    $"/api/v1/workflow/instances/by-objects?objectType={ObjectType}&objectIds={seed.ObjectId}", token);
                return objects.EnumerateArray().Single().GetProperty("instances").EnumerateArray().Single();
            case "tasks":
                return Single((await GetOkAsync("/api/v1/workflow/tasks", token)).EnumerateArray(), "id", seed.TaskId);
            case "tasks/mine":
                return Single((await GetOkAsync("/api/v1/workflow/tasks/mine", token)).EnumerateArray(), "id", seed.TaskId);
            default:
                throw new ArgumentOutOfRangeException(nameof(read), read, null);
        }
    }

    private static JsonElement Single(IEnumerable<JsonElement> rows, string key, Guid id)
        => rows.Single(r => r.GetProperty(key).GetGuid() == id);

    private async Task<JsonElement> GetOkAsync(string path, string token)
    {
        var result = await _host.GetAsync(path, token);
        Assert.True(result.Status == HttpStatusCode.OK, result.ToString());
        using var document = JsonDocument.Parse(result.Body);
        return document.RootElement.GetProperty("data").Clone();
    }

    private sealed record Seeded(Guid TemplateId, Guid VersionId, Guid InstanceId, Guid TaskId, string ObjectId);

    /// <summary>A published, not-restricted template with one active instance whose single task waits for the viewer.</summary>
    private async Task<Seeded> SeedAsync(string codePrefix, Guid? tenantId = null)
    {
        var tenant = tenantId ?? _tenant;
        var db = _fixture.Database;
        var code = codePrefix + "-" + Guid.NewGuid().ToString("N")[..8];
        var template = new WorkflowTemplate
        {
            TenantId = tenant, TemplateCode = code, Name = code, Status = WorkflowTemplateStatus.Published
        };
        var version = new WorkflowTemplateVersion
        {
            TenantId = tenant, TemplateId = template.Id, VersionNumber = 1, DefinitionJson = "{}", SchemaVersion = "1.0",
            ExpressionVersion = "1.0", Status = WorkflowTemplateVersionStatus.Published, IsImmutable = true,
            PublishedAt = DateTime.UtcNow, PublishedBy = "catalog"
        };
        template.ActivePublishedVersionId = version.Id;
        template.CurrentVersionId = version.Id;

        var objectId = Guid.NewGuid().ToString();
        var startedAt = DateTimeOffset.UtcNow.AddMinutes(-5);
        var instance = new WorkflowInstance
        {
            TenantId = tenant, TemplateId = template.Id, WorkflowTemplateId = template.Id, TemplateVersionId = version.Id,
            TemplateCode = code, ObjectType = ObjectType, ObjectId = objectId, ObjectRef = "hr|" + ObjectType + "|" + objectId,
            Status = WorkflowInstanceStatus.Active, StartedBy = _starter.ToString(), StartedByUserId = _starter,
            StartedAt = startedAt, LastTransitionAt = startedAt, CorrelationId = Guid.NewGuid().ToString(),
            IdempotencyKey = Guid.NewGuid().ToString()
        };
        var task = new ApprovalTask
        {
            TenantId = tenant, WorkflowInstanceId = instance.Id, StageCode = "stage-1", StepCode = "step-1",
            Status = ApprovalTaskStatus.WaitingApproval, AssigneeRef = _viewer.ToString()
        };
        var snapshot = new RuntimeAssignmentSnapshot
        {
            TenantId = tenant, WorkflowInstanceId = instance.Id, ApprovalTaskId = task.Id, ResolverSource = "test",
            ResolvedPrincipalId = _viewer.ToString(), CandidatePrincipalIds = [_viewer.ToString()],
            ResolvedAt = DateTime.UtcNow, TieBreakExplanation = "single_candidate"
        };
        task.AssignmentSnapshotId = snapshot.Id;
        var log = new WorkflowTransitionLog
        {
            TenantId = tenant, WorkflowInstanceId = instance.Id, ApprovalTaskId = task.Id,
            Action = WorkflowTransitionAction.Start, SequenceNo = 1, ActorId = _starter.ToString(),
            ToStatus = WorkflowInstanceStatus.Active.ToString(), IdempotencyKey = instance.IdempotencyKey
        };

        await db.GetCollection<WorkflowTemplate>(PlatformCollections.WorkflowTemplates).InsertOneAsync(template);
        await db.GetCollection<WorkflowTemplateVersion>(PlatformCollections.WorkflowTemplateVersions).InsertOneAsync(version);
        await db.GetCollection<WorkflowInstance>(PlatformCollections.WorkflowInstances).InsertOneAsync(instance);
        await db.GetCollection<ApprovalTask>(PlatformCollections.ApprovalTasks).InsertOneAsync(task);
        await db.GetCollection<RuntimeAssignmentSnapshot>(PlatformCollections.WorkflowRuntimeAssignmentSnapshots)
            .InsertOneAsync(snapshot);
        await db.GetCollection<WorkflowTransitionLog>(PlatformCollections.WorkflowTransitionLogs).InsertOneAsync(log);
        return new Seeded(template.Id, version.Id, instance.Id, task.Id, objectId);
    }

    /// <summary>What the catalog writes for a restricted entry (DL-2): the flag on the template, the codes on the version.</summary>
    private async Task MakeRestrictedAsync(Seeded seed)
    {
        var templates = await _fixture.Database.GetCollection<BsonDocument>(PlatformCollections.WorkflowTemplates).UpdateOneAsync(
            ById(seed.TemplateId), Builders<BsonDocument>.Update.Set("RestrictedContent", true));
        var versions = await _fixture.Database.GetCollection<BsonDocument>(PlatformCollections.WorkflowTemplateVersions).UpdateOneAsync(
            ById(seed.VersionId), Builders<BsonDocument>.Update.Set("ReasonCodes", new BsonArray(RestrictedReasonCodes)));
        Assert.Equal(1, templates.ModifiedCount);
        Assert.Equal(1, versions.ModifiedCount);
    }

    /// <summary>Soft-deletes the stored instance only; its task stays live, so the instance read finds nothing.</summary>
    private async Task SoftDeleteInstanceAsync(Seeded seed)
    {
        var instances = await _fixture.Database.GetCollection<BsonDocument>(PlatformCollections.WorkflowInstances).UpdateOneAsync(
            ById(seed.InstanceId), Builders<BsonDocument>.Update.Set("IsDeleted", true));
        Assert.Equal(1, instances.ModifiedCount);
    }

    /// <summary>Removes the stored instance document itself (a row the store does not have at all); its task stays live.
    /// The product never hard-deletes an instance; this only builds the "no row" state the read must still answer.</summary>
    private async Task RemoveInstanceRowAsync(Seeded seed)
    {
        var removed = await _fixture.Database.GetCollection<BsonDocument>(PlatformCollections.WorkflowInstances)
            .DeleteOneAsync(ById(seed.InstanceId));
        Assert.Equal(1, removed.DeletedCount);
    }

    /// <summary>Moves the stored instance, template and version to <paramref name="tenantId"/>; the task stays where it was.</summary>
    private async Task MoveTemplateAndInstanceToAsync(Seeded seed, Guid tenantId)
    {
        var tenant = Builders<BsonDocument>.Update.Set("TenantId", new BsonBinaryData(tenantId, GuidRepresentation.Standard));
        foreach (var (collection, id) in new[]
                 {
                     (PlatformCollections.WorkflowInstances, seed.InstanceId),
                     (PlatformCollections.WorkflowTemplates, seed.TemplateId),
                     (PlatformCollections.WorkflowTemplateVersions, seed.VersionId)
                 })
        {
            var moved = await _fixture.Database.GetCollection<BsonDocument>(collection).UpdateOneAsync(ById(id), tenant);
            Assert.Equal(1, moved.ModifiedCount);
        }
    }

    private static FilterDefinition<BsonDocument> ById(Guid id)
        => Builders<BsonDocument>.Filter.Eq("_id", new BsonBinaryData(id, GuidRepresentation.Standard));

    private sealed record ApiResult(HttpStatusCode Status, string Body)
    {
        public override string ToString() => $"{(int)Status} {Body}";
    }

    /// <summary>The real wire for the six reads: JWT, tenant resolution, [HasPermission], the MediatR pipeline (validation),
    /// the real MOD-0023 handlers and Mongo repositories.</summary>
    private sealed class Host : IDisposable
    {
        private const string Issuer = "diten-auth-workflow-restricted-read";
        private const string Audience = "diten-platform-workflow-restricted-read";
        private const string Secret = "MOD-0023-FU06 DL-3 restricted read signing key, test only, 0123456789abcdef";
        private readonly TestServer _server;

        public Host(IPlatformDbContext db)
        {
            var builder = new WebHostBuilder()
                .UseEnvironment("Test")
                .ConfigureServices(services =>
                {
                    services.AddRouting();
                    services.AddLogging();
                    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
                    {
                        options.MapInboundClaims = false;
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true, ValidateIssuerSigningKey = true,
                            ValidIssuer = Issuer, ValidAudience = Audience,
                            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)), ClockSkew = TimeSpan.Zero
                        };
                    });
                    services.AddAuthorization();
                    services.AddHttpContextAccessor();
                    services.AddProblemDetails();
                    services.AddExceptionHandler<GlobalExceptionHandler>();
                    services.AddScoped<ITenantContext, TenantContext>();
                    services.AddScoped<ICurrentUserContext, CurrentUserContext>();
                    services.AddScoped<ICorrelationContext>(_ =>
                    {
                        var correlation = new CorrelationContext();
                        correlation.SetCorrelationId(Guid.NewGuid().ToString());
                        return correlation;
                    });
                    services.AddScoped<IActorPermissionContext>(sp => new ClaimsActorPermissionContext(sp.GetRequiredService<IHttpContextAccessor>()));
                    services.AddSingleton(db);

                    services.AddScoped<IWorkflowTemplateRepository, WorkflowTemplateRepository>();
                    services.AddScoped<IWorkflowTemplateVersionRepository, WorkflowTemplateVersionRepository>();
                    services.AddScoped<IWorkflowInstanceRepository, WorkflowInstanceRepository>();
                    services.AddScoped<IApprovalTaskRepository, ApprovalTaskRepository>();
                    services.AddScoped<IRuntimeAssignmentSnapshotRepository, RuntimeAssignmentSnapshotRepository>();
                    services.AddScoped<IWorkflowTransitionLogRepository, WorkflowTransitionLogRepository>();

                    var application = typeof(WorkflowPermissions).Assembly;
                    services.AddMediatR(cfg =>
                    {
                        cfg.RegisterServicesFromAssembly(application);
                        cfg.AddOpenBehavior(typeof(Application.Contracts.Behaviors.ValidationBehavior<,>));
                    });
                    services.AddValidatorsFromAssembly(application);
                    services.AddControllers().AddApplicationPart(typeof(WorkflowDefinitionsController).Assembly);
                })
                .Configure(app =>
                {
                    app.UseExceptionHandler();
                    app.UseRouting();
                    app.UseAuthentication();
                    app.UseTenantResolution();
                    app.UseAuthorization();
                    app.UseEndpoints(endpoints => endpoints.MapControllers());
                });
            _server = new TestServer(builder);
        }

        public string Token(Guid user, Guid tenant, params string[] permissions)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.ToString()),
                new(JwtRegisteredClaimNames.Email, $"{user:N}@tenant.example"),
                new("tenant_id", tenant.ToString()),
                new("actor_type", "tenant_user")
            };
            claims.AddRange(permissions.Select(key => new Claim("permission", key)));
            return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
                Issuer, Audience, claims, expires: DateTime.UtcNow.AddMinutes(10),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)), SecurityAlgorithms.HmacSha256)));
        }

        public async Task<ApiResult> GetAsync(string path, string bearer)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
            var response = await _server.CreateClient().SendAsync(request);
            return new ApiResult(response.StatusCode, await response.Content.ReadAsStringAsync());
        }

        public void Dispose() => _server.Dispose();
    }
}

/// <summary>MOD-0023-FU06 (DL-3, AC-13) — the rule behind the read flag, without a store.</summary>
public sealed class RestrictedContentReadModelTests
{
    private static readonly Guid Tenant = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000f06");

    [Fact(DisplayName = "[MOD-0023-FU06:AC-13] A restricted template answers true with the pinned version's codes, in order")]
    public void Restricted_template_answers_true_with_the_pinned_versions_codes_in_order()
    {
        var template = Template(restricted: true);
        var view = WorkflowRestrictedContentReads.Resolve(template.Id, template, Version(template.Id, "B", "A"));

        Assert.True(view.RestrictedContent);
        Assert.Equal(["B", "A"], view.ReasonCodes);
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-13] A not-restricted template answers false and an empty list")]
    public void Not_restricted_template_answers_false_and_an_empty_list()
    {
        var template = Template(restricted: false);
        var view = WorkflowRestrictedContentReads.Resolve(template.Id, template, Version(template.Id));

        Assert.False(view.RestrictedContent);
        Assert.NotNull(view.ReasonCodes);
        Assert.Empty(view.ReasonCodes);
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-13] A restricted template without a pinned version is still restricted")]
    public void Restricted_template_without_a_pinned_version_is_still_restricted()
    {
        var template = Template(restricted: true);
        var view = WorkflowRestrictedContentReads.Resolve(template.Id, template, version: null);

        Assert.True(view.RestrictedContent);
        Assert.Empty(view.ReasonCodes);
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-13] An unreadable template whose pinned version carries codes reads as restricted")]
    public void Unreadable_template_with_codes_on_its_pinned_version_reads_as_restricted()
    {
        // Only a restricted entry's version carries codes; a missing template never opens free text.
        var templateId = Guid.NewGuid();
        var view = WorkflowRestrictedContentReads.Resolve(templateId, template: null, Version(templateId, "HIRE_OK"));

        Assert.True(view.RestrictedContent);
        Assert.Equal(["HIRE_OK"], view.ReasonCodes);
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-13] A version of another template is ignored")]
    public void A_version_of_another_template_is_ignored()
    {
        var template = Template(restricted: false);
        var view = WorkflowRestrictedContentReads.Resolve(template.Id, template, Version(Guid.NewGuid(), "OTHER"));

        Assert.False(view.RestrictedContent);
        Assert.Empty(view.ReasonCodes);
    }

    private static WorkflowTemplate Template(bool restricted) => new()
    {
        TenantId = Tenant, TemplateCode = "T", Name = "T", Status = WorkflowTemplateStatus.Published, RestrictedContent = restricted
    };

    private static WorkflowTemplateVersion Version(Guid templateId, params string[] codes) => new()
    {
        TenantId = Tenant, TemplateId = templateId, VersionNumber = 1, DefinitionJson = "{}", SchemaVersion = "1.0",
        ExpressionVersion = "1.0", ReasonCodes = codes.ToList()
    };
}
