using System.Globalization;
using System.Net;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.Platform.API.AgentWorkItems;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Xunit;
using static Diten.Platform.Application.Tests.AgentWorkItems.AgentWorkItemsHost;

namespace Diten.Platform.Application.Tests.AgentWorkItems;

/// <summary>
/// MOD-0024-FU04 DL-2 — every call leaves a record or gives no result, and nobody calls more than sixty times a minute.
/// AC-21, AC-22, AC-23, AC-24, AC-55. The endpoints are read from the controller: one added later is measured too.
/// </summary>
public sealed class AgentWorkItemsCallTests(ReplicaSetClassFixture fixture) : IClassFixture<ReplicaSetClassFixture>
{
    private const string Number = "0f040000-0000-4000-8000-0000000000f7";
    private static readonly IReadOnlyList<MethodInfo> DataActions = [.. AgentWorkItemsEndpoints.Actions.Where(action => !AgentWorkItemsEndpoints.IsAccess(action))];

    private Task<AgentWorkItemsHost> StartAsync(AgentWorkItemsSettings? settings = null)
        => AgentWorkItemsHost.StartAsync(fixture.Mongo, "agent_work_items_calls", settings);

    private static async Task<IReadOnlyList<Guid>> SeedAsync(AgentWorkItemsHost host)
    {
        await host.Database.GetCollection<TaskType>(PlatformCollections.TaskTypes)
            .InsertOneAsync(new TaskType { TenantId = Tenant, Code = "gizli-tur", Name = "gizli-tur-adi" });
        var ids = new List<Guid>();
        for (var i = 0; i < 3; i++)
        {
            ids.Add((await host.InsertAsync(new TaskItem
            {
                TenantId = Tenant, Title = "gizli-baslik", Description = "gizli-aciklama", CreatedByUserId = Caller, AssigneeUserId = Caller,
                OrganizationUnitId = Unit, AssignmentTarget = TaskAssignmentTarget.SelfAssigned
            })).Id);
        }

        return ids;
    }

    private static JsonNode Payload(AuditOutboxWriteRequest record) => JsonSerializer.SerializeToNode(record.Payload)!;

    /// <summary>The one record of the one call since the last look.</summary>
    private static JsonNode Single(AgentWorkItemsHost host, ref int seen)
    {
        var record = Assert.Single(host.Calls.Skip(seen));
        seen++;
        Assert.Equal((Tenant, Guid.Parse(Number)), (record.TenantId, record.CorrelationId));
        var payload = Payload(record);
        Assert.Equal((Caller, "TenantUser", "Integration", "McpToolCall"),
            ((Guid)payload["ActorId"]!, (string)payload["ActorType"]!, (string)payload["Category"]!, (string)payload["EntityType"]!));
        Assert.DoesNotContain("gizli", payload.ToJsonString(), StringComparison.OrdinalIgnoreCase);
        Assert.True((long)payload["Metadata"]!["DurationMs"]! >= 0);
        return payload;
    }

    private static void Says(JsonNode payload, string tool, int status, string code, string outcome, params Guid[] items)
    {
        var metadata = payload["Metadata"]!;
        Assert.Equal((tool, status, code, outcome),
            ((string)metadata["Tool"]!, (int)metadata["StatusCode"]!, (string)metadata["ResultCode"]!, (string)payload["Outcome"]!));
        Assert.Equal(items.Order(), metadata["ItemIds"]!.AsArray().Select(id => Guid.Parse((string)id!)).Order());
    }

    // ---- AC-21 ----

    [Fact]
    public async Task Every_call_that_passed_the_gate_leaves_one_record_the_refused_ones_too()
    {
        using var host = await StartAsync();
        var ids = await SeedAsync(host);
        var seen = 0;
        Assert.NotEmpty(DataActions);
        foreach (var action in DataActions)
        {
            var tool = action.GetCustomAttribute<AgentWorkItemsCallAuditAttribute>()?.Tool;
            Assert.False(string.IsNullOrEmpty(tool), $"{action.Name} has no call record.");
            var path = AgentWorkItemsEndpoints.Path(action, ids[0]);

            Assert.Equal(HttpStatusCode.OK, (await host.GetAsync(path, CallerToken, ("X-Correlation-Id", Number))).Status);
            Says(Single(host, ref seen), tool!, 200, "OK", "Succeeded",
                path == Root ? [.. ids] : path.EndsWith("/reference", StringComparison.Ordinal) ? [] : [ids[0]]);

            Assert.Equal(HttpStatusCode.Forbidden, (await host.GetAsync(path, Token(Caller, [], Tenant), ("X-Correlation-Id", Number))).Status);
            Says(Single(host, ref seen), tool!, 403, "PERM_DENIED", "Denied");

            Assert.Equal(HttpStatusCode.BadRequest, (await host.GetAsync(path + "?gizli_ad=gizli-deger", CallerToken, ("X-Correlation-Id", Number))).Status);
            Says(Single(host, ref seen), tool!, 400, AgentTaskReasonCodes.ArgumentInvalid, "Failed");
        }

        Assert.Equal(HttpStatusCode.NotFound, (await host.GetAsync($"{Root}/{Guid.NewGuid()}", CallerToken, ("X-Correlation-Id", Number))).Status);
        Says(Single(host, ref seen), "workitem_get", 404, "TASK_NOT_FOUND", "Failed");

        await host.GetAsync(Root + "/access", CallerToken);
        Assert.Equal(seen, host.Calls.Count);
    }

    [Fact]
    public async Task A_call_that_ends_with_an_unexpected_error_leaves_its_record_too()
    {
        using var host = await StartAsync(new AgentWorkItemsSettings { QueryFailure = new IOException("gizli") });
        var seen = 0;
        foreach (var action in DataActions)
        {
            var answer = await host.GetAsync(AgentWorkItemsEndpoints.Path(action), CallerToken, ("X-Correlation-Id", Number));
            Assert.Equal(HttpStatusCode.InternalServerError, answer.Status);
            Says(Single(host, ref seen), action.GetCustomAttribute<AgentWorkItemsCallAuditAttribute>()!.Tool, 500, "INTERNAL_ERROR", "Failed");
        }
    }

    // ---- AC-22 ----

    public static TheoryData<string> NotRecorded()
        => new() { "Duplicate", "SkippedRecursion", "Rejected", "EnqueueFailed", "thrown" };

    [Theory]
    [MemberData(nameof(NotRecorded))]
    public async Task Without_a_record_no_endpoint_gives_its_result(string how)
    {
        using var host = await StartAsync(new AgentWorkItemsSettings
        {
            AuditAnswer = () => how switch
            {
                "Duplicate" => AuditAppendResult.Duplicate("x"),
                "SkippedRecursion" => AuditAppendResult.SkippedRecursion("x"),
                "Rejected" => AuditAppendResult.Rejected("x"),
                "EnqueueFailed" => AuditAppendResult.EnqueueFailed("x", "x"),
                _ => throw new IOException("ayrinti")
            }
        });
        var ids = await SeedAsync(host);

        foreach (var action in DataActions)
        {
            var answer = await host.GetAsync(AgentWorkItemsEndpoints.Path(action, ids[0]), CallerToken, ("X-Correlation-Id", Number));

            Assert.Equal((HttpStatusCode.ServiceUnavailable, "AUDIT_UNAVAILABLE"), (answer.Status, answer.ReasonCode));
            Assert.Equal("{}", answer.Data.ToJsonString());
            foreach (var hidden in new[] { "gizli", "ayrinti", ids[0].ToString(), "cursor", "items", "states" })
            {
                Assert.DoesNotContain(hidden, answer.Body);
            }

            Assert.Contains(host.Logs.All, line => line.StartsWith("Error", StringComparison.Ordinal) && line.Contains(Number, StringComparison.Ordinal));
        }

        Assert.Equal(HttpStatusCode.OK, (await host.GetAsync(Root + "/access", CallerToken)).Status);
    }

    // ---- AC-23 ----

    [Fact]
    public async Task Two_equal_calls_with_one_request_number_are_two_records()
    {
        using var host = await StartAsync();
        var ids = await SeedAsync(host);
        for (var i = 0; i < 2; i++)
        {
            Assert.Equal(HttpStatusCode.OK, (await host.GetAsync($"{Root}/{ids[0]}", CallerToken, ("X-Correlation-Id", Number))).Status);
        }

        // The store keeps one record per key, so two records need two keys.
        Assert.Equal(2, host.Calls.Count);
        Assert.Equal(2, host.Calls.Select(call => call.IdempotencyKey).Distinct().Count());
        Assert.Single(host.Calls.Select(call => call.CorrelationId).Distinct());
    }

    // ---- AC-55 ----

    [Fact]
    public async Task Every_refusal_of_the_gate_is_one_line_in_the_log_and_no_audit_record()
    {
        using var open = await StartAsync();
        using var closed = Start(fixture.Mongo, open.Database, new AgentWorkItemsSettings { Enabled = "false" });
        using var unreadable = Start(fixture.Mongo, open.Database, new AgentWorkItemsSettings { TenantRecordsUnreadable = true });
        using var defaulted = Start(fixture.Mongo, open.Database, new AgentWorkItemsSettings { DefaultTenant = Tenant, Environment = "Development" });

        foreach (var (host, token, headers, code, user, tenant) in new (AgentWorkItemsHost, string, (string, string)[], string, string, string)[]
        {
            (closed, CallerToken, [], "CLOSED", Caller.ToString(), Tenant.ToString()),
            (open, CallerToken, [("X-Forwarded-For", "gizli-adres")], "LOCAL_ONLY", Caller.ToString(), Tenant.ToString()),
            (open, Token(Caller, ReadOnlyKeys, UnlistedTenant), [], "TENANT_NOT_ALLOWED", Caller.ToString(), UnlistedTenant.ToString()),
            (defaulted, Token(Caller, ReadOnlyKeys, null), [], "TENANT_NOT_ALLOWED", Caller.ToString(), "unknown"),
            (unreadable, CallerToken, [], "TENANT_LOOKUP_UNAVAILABLE", Caller.ToString(), Tenant.ToString())
        })
        {
            foreach (var action in AgentWorkItemsEndpoints.Actions)
            {
                host.Logs.Clear();
                await host.GetAsync(AgentWorkItemsEndpoints.Path(action), token, [.. headers, ("X-Correlation-Id", Number)]);

                var line = Assert.Single(host.Logs.All, line => line.Contains(code, StringComparison.Ordinal));
                foreach (var part in new[] { "refused at the gate", Number, $"user {user}", $"tenant {tenant}" })
                {
                    Assert.Contains(part, line.Replace("\"", string.Empty, StringComparison.Ordinal));
                }

                Assert.DoesNotContain(host.Logs.All, line => line.Contains("gizli", StringComparison.OrdinalIgnoreCase)
                    || line.Contains(token.Split('.')[1], StringComparison.Ordinal));
                Assert.Empty(host.Calls);
            }
        }
    }

    // ---- AC-24 ----

    [Fact]
    public async Task The_61st_call_of_one_user_is_429_and_nobody_else_is_touched()
    {
        using var host = await StartAsync();
        for (var i = 0; i < 60; i++)
        {
            var answer = await host.GetAsync(AgentWorkItemsEndpoints.Path(DataActions[i % DataActions.Count]), CallerToken);
            Assert.True(answer.Status is HttpStatusCode.OK or HttpStatusCode.NotFound, $"{i}: {answer.Status}");
        }

        host.Sent.Clear();
        var records = host.Calls.Count;
        foreach (var action in DataActions)
        {
            host.Logs.Clear();
            var refused = await host.SendAsync(HttpMethod.Get,
                AgentWorkItemsEndpoints.Path(action) + "?cursor=gizli-imlec&arama=gizli-arama", CallerToken, null, ("X-Correlation-Id", Number));
            var line = Assert.Single(host.Logs.All, line => line.Contains("refused by the call limit", StringComparison.Ordinal))
                .Replace("\"", string.Empty, StringComparison.Ordinal);
            Assert.All([Number, "429 RATE_LIMITED", $"user {Caller}", $"tenant {Tenant}"], part => Assert.Contains(part, line));
            Assert.DoesNotContain(host.Logs.All, line => line.Contains("gizli", StringComparison.OrdinalIgnoreCase)
                || line.Contains(CallerToken.Split('.')[1], StringComparison.Ordinal));
            Assert.Equal((HttpStatusCode.TooManyRequests, "RATE_LIMITED"), (refused.Status, refused.ReasonCode));
            Assert.InRange(int.Parse(refused.RetryAfter!, CultureInfo.InvariantCulture), 1, 60);
        }

        Assert.Empty(host.Sent.All);
        Assert.Equal(records, host.Calls.Count);

        Assert.Equal(HttpStatusCode.OK, (await host.GetAsync(Root, Token(Person, ReadOnlyKeys, Tenant))).Status);
        Assert.Equal(HttpStatusCode.OK, (await host.GetAsync(Root, Token(Caller, ReadOnlyKeys, OtherTenant))).Status);
        Assert.Equal(HttpStatusCode.OK, (await host.GetAsync(Root + "/access", CallerToken)).Status);
        Assert.NotEqual(HttpStatusCode.TooManyRequests,
            (await host.GetAsync("/api/v1/tasks/lookups/decision-makers?search=uydurma", Token(Caller, AllKeys, Tenant))).Status);
    }

    [Fact]
    public async Task Neither_access_nor_a_closed_endpoint_is_ever_429()
    {
        using var open = await StartAsync();
        using var closed = Start(fixture.Mongo, open.Database, new AgentWorkItemsSettings { Enabled = "false" });
        for (var i = 0; i < 65; i++)
        {
            Assert.Equal(HttpStatusCode.OK, (await open.GetAsync(Root + "/access", CallerToken)).Status);
            Assert.Equal(HttpStatusCode.NotFound, (await closed.GetAsync(Root, CallerToken)).Status);
        }
    }
}
