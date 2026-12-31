using System.Text.Json;
using Diten.Platform.Application.Features.WorkAggregation;
using Xunit;

namespace Diten.Platform.Application.Tests.WorkAggregation;

// WC-1b — the browser validates every item against fixture-contract.js (validateWorkItem), which reads camelCase
// field names. ASP.NET Core's default web JSON options are camelCase; this test ASSERTS that rather than assuming
// it, so a future serializer-options change cannot silently break the executable contract.
public sealed class WorkItemProjectionSerializationTests
{
    // JsonSerializerDefaults.Web is what ASP.NET Core MVC uses for controller responses.
    private static readonly JsonSerializerOptions WebOptions = new(JsonSerializerDefaults.Web);

    private static WorkItemProjectionDto Sample() => new(
        FixtureKind: WorkItemContract.FixtureKindWorkItem,
        Id: "11111111-1111-1111-1111-111111111111",
        WorkIntent: WorkItemContract.IntentApproval,
        AssignmentMode: WorkItemContract.AssignmentApproval,
        OwnershipState: WorkItemContract.NotApplicable,
        AdmissionState: WorkItemContract.NotApplicable,
        NormalizedStatus: WorkItemContract.StatusPending,
        TaskLifecycle: WorkItemContract.NotApplicable,
        ExecutionState: WorkItemContract.NotApplicable,
        TimerState: WorkItemContract.NotApplicable,
        SystemState: WorkItemContract.SystemFresh,
        ActionDepth: WorkItemContract.DepthInline,
        Title: WorkItemLabelDto.Resource("WorkAggregation_Title_Approval", new Dictionary<string, string>
        {
            ["objectType"] = "invoice",
            ["objectId"] = "INV-1"
        }),
        NativeStatus: new WorkItemNativeStatusDto("WaitingApproval",
            WorkItemLabelDto.Resource("WorkAggregation_NativeStatus_WaitingApproval")),
        Source: new WorkItemSourceDto("workflow", "1.0", "invoice", "INV-1", null),
        LifecycleOwner: WorkItemContract.LifecycleOwnerWorkflow,
        WorkItemCapabilities: [],
        Actions:
        [
            new WorkItemActionDto("approve", WorkItemLabelDto.Resource("WorkAggregation_Action_Approve"),
                "approve", true, WorkItemContract.ActionSourceProvider, null, null, true, false, false, true,
                "normal", TargetStatus: "InProgress")
        ],
        Concurrency: new WorkItemConcurrencyDto("version", "17"),
        WaitingContext: null,
        Escalation: null,
        DueAt: null);

    [Fact]
    public void Serializes_top_level_fields_in_camelCase_matching_the_executable_contract()
    {
        using var doc = JsonDocument.Parse(JsonSerializer.Serialize(Sample(), WebOptions));
        var root = doc.RootElement;

        // Exactly the field names fixture-contract.js validateWorkItem reads.
        foreach (var field in new[]
                 {
                     "fixtureKind", "id", "workIntent", "assignmentMode", "ownershipState", "admissionState",
                     "normalizedStatus", "taskLifecycle", "executionState", "timerState", "systemState",
                     "actionDepth", "nativeStatus", "source", "workItemCapabilities", "actions", "concurrency"
                 })
        {
            Assert.True(root.TryGetProperty(field, out _), $"Missing camelCase field '{field}'.");
        }

        // PascalCase must NOT appear (would silently fail every contract check in the browser).
        Assert.False(root.TryGetProperty("WorkIntent", out _));
        Assert.False(root.TryGetProperty("NormalizedStatus", out _));
    }

    /// <summary>
    /// MOD-0024-FU01 AC-2 — the wire shape an item had before <c>tab</c>, <c>segment</c> and <c>updatedAt</c> existed,
    /// character for character. An item that carries none of the three must still serialize as exactly this: a name, a
    /// type, a value or an order that moves is a changed contract, and a new optional field written as <c>null</c> would
    /// show up here at the end. The text was checked against the code BEFORE the fields were added.
    /// </summary>
    [Fact]
    public void An_item_without_the_new_fields_serializes_exactly_as_it_did_before_them()
        => Assert.Equal(
            """
            {"fixtureKind":"workItem","id":"11111111-1111-1111-1111-111111111111","workIntent":"approval","assignmentMode":"approval","ownershipState":"notApplicable","admissionState":"notApplicable","normalizedStatus":"Pending","taskLifecycle":"notApplicable","executionState":"notApplicable","timerState":"notApplicable","systemState":"fresh","actionDepth":"inline","title":{"kind":"resource","key":"WorkAggregation_Title_Approval","args":{"objectType":"invoice","objectId":"INV-1"}},"nativeStatus":{"code":"WaitingApproval","label":{"kind":"resource","key":"WorkAggregation_NativeStatus_WaitingApproval"}},"source":{"providerCode":"workflow","providerContractVersion":"1.0","objectType":"invoice","objectId":"INV-1","deepLink":null},"lifecycleOwner":"workflow","workItemCapabilities":[],"actions":[{"code":"approve","label":{"kind":"resource","key":"WorkAggregation_Action_Approve"},"semanticType":"approve","enabled":true,"source":"provider","disabledReasonCode":null,"disabledReason":null,"requiresConfirmation":true,"requiresReason":false,"requiresEvidence":false,"supportsBulk":true,"riskLevel":"normal","targetStatus":"InProgress"}],"concurrency":{"kind":"version","token":"17"},"waitingContext":null,"escalation":null,"dueAt":null,"primaryActionCode":null,"overflowActionCodes":null}
            """,
            JsonSerializer.Serialize(Sample(), WebOptions));

    /// <summary>The three fields themselves: camelCase, after everything that was there, and each on its own.</summary>
    [Fact]
    public void The_tab_the_segment_and_updatedAt_are_written_when_they_are_known_and_only_then()
    {
        var known = JsonSerializer.Serialize(
            Sample() with { Tab = "islerim", Segment = "aktif", UpdatedAt = new DateTimeOffset(2026, 11, 20, 9, 0, 0, TimeSpan.Zero) },
            WebOptions);
        var withoutSegment = JsonSerializer.Serialize(Sample() with { Tab = "inbox" }, WebOptions);

        Assert.EndsWith(",\"tab\":\"islerim\",\"segment\":\"aktif\",\"updatedAt\":\"2026-11-20T09:00:00+00:00\"}", known);
        Assert.EndsWith(",\"tab\":\"inbox\"}", withoutSegment);
    }

    [Fact]
    public void Serializes_nested_contract_shapes_in_camelCase()
    {
        using var doc = JsonDocument.Parse(JsonSerializer.Serialize(Sample(), WebOptions));
        var root = doc.RootElement;

        var source = root.GetProperty("source");
        Assert.True(source.TryGetProperty("providerCode", out _));
        Assert.True(source.TryGetProperty("providerContractVersion", out _));
        Assert.True(source.TryGetProperty("objectType", out _));
        Assert.True(source.TryGetProperty("objectId", out _));

        var nativeStatus = root.GetProperty("nativeStatus");
        Assert.True(nativeStatus.TryGetProperty("code", out _));
        var nativeLabel = nativeStatus.GetProperty("label");
        Assert.Equal("resource", nativeLabel.GetProperty("kind").GetString());
        Assert.True(nativeLabel.TryGetProperty("key", out _));

        var action = root.GetProperty("actions")[0];
        foreach (var field in new[] { "code", "label", "enabled", "source", "semanticType" })
        {
            Assert.True(action.TryGetProperty(field, out _), $"Missing action field '{field}'.");
        }

        // WP-WCN-KANBAN-01 — targetStatus is a JSON STRING, never a numeric enum. This project has broken this
        // exact way before (a JSON enum-serialization regression escaped 1500 passing unit tests), so the wire
        // shape is asserted here rather than assumed from the C# type.
        Assert.Equal(JsonValueKind.String, action.GetProperty("targetStatus").ValueKind);
        Assert.Equal("InProgress", action.GetProperty("targetStatus").GetString());

        var concurrency = root.GetProperty("concurrency");
        Assert.True(concurrency.TryGetProperty("kind", out _));
        Assert.True(concurrency.TryGetProperty("token", out _));

        // Label args survive as a named object — the JS l10n helper substitutes {objectType}/{objectId} (DEC-3).
        var titleArgs = root.GetProperty("title").GetProperty("args");
        Assert.Equal("invoice", titleArgs.GetProperty("objectType").GetString());
        Assert.Equal("INV-1", titleArgs.GetProperty("objectId").GetString());
    }

    [Fact]
    public void Serializes_truthful_people_and_omits_explicit_absence()
    {
        var withPeople = Sample() with
        {
            Assignee = new WorkItemPersonDto("assignee", IsCurrentUser: true),
            Requester = new WorkItemPersonDto("requester")
        };

        using var presentDoc = JsonDocument.Parse(JsonSerializer.Serialize(withPeople, WebOptions));
        Assert.Equal("assignee", presentDoc.RootElement.GetProperty("assignee").GetProperty("id").GetString());
        Assert.True(presentDoc.RootElement.GetProperty("assignee").GetProperty("isCurrentUser").GetBoolean());
        Assert.Equal("requester", presentDoc.RootElement.GetProperty("requester").GetProperty("id").GetString());

        using var absentDoc = JsonDocument.Parse(JsonSerializer.Serialize(Sample(), WebOptions));
        Assert.False(absentDoc.RootElement.TryGetProperty("assignee", out _));
        Assert.False(absentDoc.RootElement.TryGetProperty("requester", out _));
    }
}
