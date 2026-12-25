using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.BuildingBlocks.CentralAudit.Tests;

/// <summary>
/// MOD-0021-FU03 DL-2 (F-3, AC-42) — a value reaches a record only through the service catalog: a reason code outside
/// <see cref="ICentralAuditEventCatalog.FailureReasons"/> is recorded as <c>invalid-reason</c>, and the raw value reaches
/// neither the row, the log nor Platform. (The read-request-type case is DL-4.)
/// </summary>
public sealed class CentralAuditCatalogLeakTests
{
    [Theory]
    [InlineData("hasta-ahmet-yilmaz")]
    [InlineData(ReadCases.UncataloguedRequestType)]
    public async Task Failure_reason_and_read_request_type_outside_the_catalog_never_reach_the_record(string reason)
    {
        if (reason == ReadCases.UncataloguedRequestType)
        {
            // DL-4 (AC-42) — the read request type case: refused before load, the raw value reaches nothing.
            await ReadCases.RequestTypeOutsideTheCatalogNeverReachesTheRecordAsync(reason);
            return;
        }

        using var harness = new Harness(configure: services =>
            services.AddSingleton<ICentralAuditEventCatalog>(new TestCatalog(failureReasons: ["widget-not-found"])));

        Assert.False((await harness.SendAsync(new FreeReasonWidgetCommand(reason))).IsSuccessful);

        var row = Assert.Single(harness.Store.Rows);
        Assert.Equal(CentralAuditFailureClass.FailedOutcome, row.Outcome);
        Assert.Equal(CentralAuditEventCatalogGuard.InvalidReason, row.FailureReason);
        await harness.Get<ICentralAuditPlatformClient>().SendAsync(row, CancellationToken.None);

        var everything = string.Join("\n", new[]
        {
            string.Join("|", typeof(CentralAuditOutboxRecord).GetProperties().Select(p => p.GetValue(row)?.ToString())),
            string.Join("\n", harness.Logs.Entries.Select(e => e.Message)),
            string.Join("\n", harness.Platform.Calls.Select(c => c.Body))
        });
        Assert.DoesNotContain(reason, everything, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ahmet", everything, StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>A regulated command whose classifier returns whatever code it was given — a code that is format-valid but uncatalogued.</summary>
public sealed record FreeReasonWidgetCommand(string Reason) : IRequest<Result<WidgetView>>, ICentralAuditRegulated
{
    public CentralAuditMetadata CentralAudit => new("MasterData", "Update", "Widget", "widget-catalog");

    public Guid? CentralAuditEntityId(object? response) => null;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => CentralAuditFailureClass.Failed(Reason);
}

internal sealed class FreeReasonWidgetHandler : IRequestHandler<FreeReasonWidgetCommand, Result<WidgetView>>
{
    public Task<Result<WidgetView>> Handle(FreeReasonWidgetCommand request, CancellationToken ct) => Task.FromResult(Result<WidgetView>.Fail());
}
