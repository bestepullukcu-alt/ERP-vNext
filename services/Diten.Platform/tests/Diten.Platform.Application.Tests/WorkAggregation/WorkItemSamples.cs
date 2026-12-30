using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Features.WorkAggregation.Providers;
using Diten.Platform.Application.Features.WorkAggregation.Services;
using Diten.Platform.Application.Tests.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Diten.Platform.Application.Tests.WorkAggregation;

/// <summary>Fictional items and providers shared by the read-contract tests (MOD-0024-FU01).</summary>
internal static class WorkItemSamples
{
    /// <summary>An accepted task nobody has started: <c>islerim</c> / <c>aktif</c>. Tests change what they are about.</summary>
    public static WorkItemProjectionDto Item(string id, string provider = "alpha", DateTimeOffset? dueAt = null)
        => new(
            FixtureKind: WorkItemContract.FixtureKindWorkItem,
            Id: id,
            WorkIntent: "task",
            AssignmentMode: "direct",
            OwnershipState: "owned",
            AdmissionState: "admitted",
            NormalizedStatus: WorkItemContract.StatusPending,
            TaskLifecycle: "Open",
            ExecutionState: "notStarted",
            TimerState: WorkItemContract.NotApplicable,
            SystemState: WorkItemContract.SystemFresh,
            ActionDepth: WorkItemContract.DepthInline,
            Title: WorkItemLabelDto.Display($"Deneme işi {id}"),
            NativeStatus: new WorkItemNativeStatusDto("Open", WorkItemLabelDto.Display("Open")),
            Source: new WorkItemSourceDto(provider, "1.0", "task", id, null),
            LifecycleOwner: provider,
            WorkItemCapabilities: [],
            Actions: [],
            Concurrency: new WorkItemConcurrencyDto("version", "1"),
            WaitingContext: null,
            Escalation: null,
            DueAt: dueAt);

    public static WorkItemBoardCollector Collector(params IWorkItemProvider[] providers)
        => Collector(TimeSpan.FromSeconds(30), providers);

    public static WorkItemBoardCollector Collector(TimeSpan budget, params IWorkItemProvider[] providers)
        => new(
            providers,
            new FakeCurrentUserContext(TaskTestData.Me),
            Options.Create(new WorkAggregationResilienceOptions { ProviderTimeout = budget }),
            NullLogger<WorkItemBoardCollector>.Instance);
}

/// <summary>A provider whose answer the test scripts call by call, and which counts how often it was asked.</summary>
internal sealed class ScriptedProvider(
    string code, Func<int, CancellationToken, Task<IReadOnlyList<WorkItemProjectionDto>>> answer) : IWorkItemProvider
{
    public ScriptedProvider(string code, params WorkItemProjectionDto[] items)
        : this(code, (_, _) => Task.FromResult<IReadOnlyList<WorkItemProjectionDto>>(items))
    {
    }

    public int Calls { get; private set; }

    public string ProviderCode => code;
    public string ProviderContractVersion => "1.0";
    public IReadOnlyCollection<string> RequiredActionPermissions => [];

    public Task<IReadOnlyList<WorkItemProjectionDto>> GetWorkItemsAsync(
        WorkItemActor actor, CancellationToken ct = default)
        => answer(++Calls, ct);
}
