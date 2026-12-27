using System.Net;
using System.Text.Json;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.Leave;
using Diten.Platform.Application.Tests.Audit;
using Diten.Platform.Application.Tests.TimeEntry;
using Diten.Platform.Domain.Enums;
using Xunit;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>MOD-0280-FU02 — the audit records of the write commands, taken from the real pipeline.</summary>
[Collection(LeaveMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class LeaveAuditHttpMongoTests(LeaveMongoFixture fixture) : LeaveScenario(fixture)
{
    [Theory]
    [MemberData(nameof(WriteCommands))]
    public async Task Each_type_event_is_written_once_with_the_listed_fields(string command)
    {
        var expected = LeaveExpectations.Events[$"{char.ToUpperInvariant(command[0])}{command[1..]}LeaveTypeCommand"];
        Guid id;
        ApiResult answer;
        if (command == "create")
        {
            answer = await Host.PostAsync(TypesPath, HrToken(),
                CreateBody("CREATED", ("maxDaysPerRequest", 4m), ("carryOverLimitDays", 5.5m)));
            id = answer.Data.GetProperty("id").GetGuid();
        }
        else
        {
            id = (await SeedAsync("SEEDED", active: command != "activate", maxDays: 10m, carryOver: 0m)).Id;
            answer = command == "update"
                ? await Host.PutAsync($"{TypesPath}/{id}", HrToken(),
                    UpdateBody(("requiresApproval", false), ("maxDaysPerRequest", 4m), ("carryOverLimitDays", 5.5m)))
                : await Host.PostAsync($"{TypesPath}/{id}/{command}", HrToken(), new { expectedVersion = 1 });
        }

        Assert.True(answer.Status is HttpStatusCode.OK or HttpStatusCode.Created, answer.ToString());
        var record = Assert.Single(Host.Audit.Requests);
        Assert.Equal(expected.Event, record.Metadata["event"]);
        Assert.Equal(
            (expected.Operation, expected.EntityType, (Guid?)id, "leave", AuditCategory.Tasks, AuditOutcome.Succeeded),
            (record.Operation, record.EntityType, record.EntityId, record.SourceModule, record.Category, record.Outcome));
        Assert.Equal(expected.Before.Order(), record.BeforeState!.Keys.Order());
        Assert.Equal(expected.After.Order(), record.AfterState!.Keys.Order());
        Assert.All(record.BeforeState.Values.Concat(record.AfterState.Values).Concat(record.Metadata.Values),
            value => Assert.True(value is string or bool or int or decimal or Guid, $"{value?.GetType()}"));

        switch (command)
        {
            case "create":
                Assert.Equal(
                    ("CREATED", "Label", "annual", "day", true, true, 4m, 5.5m),
                    (record.AfterState["Code"], record.AfterState["LabelText"], record.AfterState["Category"], record.AfterState["Unit"],
                        record.AfterState["ReducesBalance"], record.AfterState["RequiresApproval"],
                        record.AfterState["MaxDaysPerRequest"], record.AfterState["CarryOverLimitDays"]));
                break;
            case "update":
                Assert.Equal(("Label", true, 10m, 0m), Editable(record.BeforeState));
                Assert.Equal(("New label", false, 4m, 5.5m), Editable(record.AfterState));
                break;
            default:
                Assert.Equal(command != "activate", record.BeforeState["IsActive"]);
                Assert.Equal(command == "activate", record.AfterState["IsActive"]);
                break;
        }
    }

    private static (object?, object?, object?, object?) Editable(IReadOnlyDictionary<string, object?> fields)
        => (fields["LabelText"], fields["RequiresApproval"], fields["MaxDaysPerRequest"], fields["CarryOverLimitDays"]);

    [Fact]
    public async Task A_cleared_limit_is_in_the_values_before_and_missing_after()
    {
        var type = await SeedAsync("SEEDED", maxDays: 10m, carryOver: 5m);

        Assert.Equal(HttpStatusCode.OK, (await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody())).Status);

        var record = Assert.Single(Host.Audit.Requests);
        Assert.Equal((10m, 5m), (record.BeforeState!["MaxDaysPerRequest"], record.BeforeState["CarryOverLimitDays"]));
        Assert.DoesNotContain("MaxDaysPerRequest", record.AfterState!.Keys);
        Assert.DoesNotContain("CarryOverLimitDays", record.AfterState.Keys);
    }

    [Theory]
    [MemberData(nameof(WriteCommands))]
    public async Task A_command_the_handler_refuses_names_no_event_and_carries_no_values(string command)
    {
        const string typed = "Typed by the caller";
        var type = await SeedAsync("SEEDED");
        var answer = command switch
        {
            "create" => await Host.PostAsync(TypesPath, HrToken(), CreateBody("SEEDED", ("labelText", typed))),
            "update" => await Host.PutAsync($"{TypesPath}/{type.Id}", HrToken(), UpdateBody(("expectedVersion", 9), ("labelText", typed))),
            _ => await Host.PostAsync($"{TypesPath}/{type.Id}/{command}", HrToken(), new { expectedVersion = 9 })
        };

        Assert.Equal(HttpStatusCode.Conflict, answer.Status);
        var record = Assert.Single(Host.Audit.Requests);
        Assert.Equal(AuditOutcome.Failed, record.Outcome);
        Assert.False(record.Metadata.ContainsKey("event"));
        Assert.Empty(record.BeforeState!);
        Assert.Empty(record.AfterState!);
        Assert.DoesNotContain(typed, JsonSerializer.Serialize(record.Metadata) + answer.Body);
    }

    [Fact]
    public async Task A_request_the_validator_refuses_writes_no_record()
    {
        Assert.Equal(HttpStatusCode.BadRequest, (await Host.PostAsync(TypesPath, HrToken(), CreateBody("lower"))).Status);

        Assert.Empty(Host.Audit.Requests);
    }
}

/// <summary>MOD-0280-FU02 — the same record behind the production audit service, redactor and outbox mapper.</summary>
[Collection(LeaveMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class LeaveAuditOutboxMongoTests(LeaveMongoFixture fixture) : LeaveScenario(fixture, realAudit: true)
{
    [Fact]
    public async Task The_stored_record_keeps_the_listed_fields_and_names_no_person()
    {
        Assert.Equal(HttpStatusCode.Created, (await Host.PostAsync(TypesPath, HrToken(),
            CreateBody("CREATED", ("maxDaysPerRequest", 4m), ("carryOverLimitDays", 5.5m)))).Status);

        var record = InMemoryAuditOutbox.ToAuditEvent(Assert.Single(Host.Outbox.Writes));
        var expected = LeaveExpectations.Events[nameof(Features.Leave.Commands.CreateLeaveTypeCommand)];

        Assert.Equal(expected.Event, record.Metadata["event"]);
        Assert.Equal(expected.After.Order(), record.AfterState!.Keys.Order());
        Assert.Equal(("CREATED", "Label"), (record.AfterState["Code"], record.AfterState["LabelText"])); // nothing masked away
        Assert.Equal((AuditActorType.TenantUser, (Guid?)Hr, Tenant), (record.ActorType, record.ActorId, record.TenantId));

        var values = JsonSerializer.Serialize(new { record.BeforeState, record.AfterState, record.Metadata });
        Assert.DoesNotContain("Actor Example", values);
        Assert.DoesNotContain("@", values);
    }
}
