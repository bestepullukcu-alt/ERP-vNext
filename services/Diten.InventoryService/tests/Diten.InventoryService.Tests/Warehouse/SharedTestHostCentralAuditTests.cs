using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Inventory;
using Diten.InventoryService.Tests.CentralAudit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.Warehouse.PutawayRecoveryTests;
using static Diten.InventoryService.Tests.Warehouse.PutawayScenario;

namespace Diten.InventoryService.Tests.Warehouse;

/// <summary>
/// The shared test host runs NO background central-audit dispatcher (XMC-001 Beste 2026-11-18). Every test host shares one outbox
/// collection, and the dispatcher's orphan release has no tenant filter: a background cycle of a host whose clock was advanced past
/// <c>CentralAudit:OrphanAfter</c> released the in-flight rows of OTHER hosts' commands (Pending, ConfirmedByCommand = false), so their
/// own Confirm / Abandon matched nothing. A test that needs a delivery cycle drives <c>CentralAuditDispatcher.RunOnceAsync</c> itself.
/// Runs alone (like the explicit orphan-release tests): with the setting removed, this host's dispatcher would release foreign rows.
/// </summary>
[Collection(PutawayCentralAuditAloneCollection.Name)]
public sealed class SharedTestHostCentralAuditTests : IClassFixture<WarehouseApiFactory>
{
    private readonly WarehouseApiFactory _factory;

    public SharedTestHostCentralAuditTests(WarehouseApiFactory factory) => _factory = factory;

    private List<CentralAuditOutboxRecord> Rows(PutawayScenario s, string requestType)
        => CentralAuditInventoryTests.Outbox(_factory).Find(x => x.TenantId == s.Tenant && x.RequestType == requestType).ToList();

    [Fact]
    public void The_shared_test_host_registers_no_background_dispatcher_and_keeps_the_dispatcher_for_explicit_cycles()
    {
        Assert.DoesNotContain(_factory.Services.GetServices<IHostedService>(), h => h is CentralAuditDispatcherHostedService);
        Assert.NotNull(_factory.Services.GetRequiredService<CentralAuditDispatcher>());
    }

    [Fact]
    public async Task A_row_of_a_command_in_flight_is_not_released_behind_its_back_when_the_hosts_clock_passes_OrphanAfter()
    {
        var s = await new PutawayScenario(_factory).ReadyAsync();
        await s.ReceiveAsync(100);
        var task = await s.TaskAsync(60);

        var held = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _factory.AroundPosting[s.Tenant] = async (_, _) =>
        {
            await held.Task.WaitAsync(TimeSpan.FromSeconds(60));          // the command is in flight inside the ledger call
            return Response<MovementResponseDto>.Fail("INVENTORY_UNAVAILABLE", "test: no answer", 503);
        };
        Task<HttpResponseMessage> confirm;
        try
        {
            confirm = s.ConfirmAsync(task, 20, s.A01);
            await WaitForAsync(() => Rows(s, "ConfirmPutawayTaskCommand") is [{ Status: CentralAuditOutboxStatus.AwaitingCommand }]);

            _factory.Clock.Advance(TimeSpan.FromMinutes(11));             // past OrphanAfter (10 min) on this host's clock
            var poll = _factory.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<CentralAuditOptions>>().Value.PollInterval;
            await Task.Delay(poll + poll);                                // two background cycles would have run

            var row = Assert.Single(Rows(s, "ConfirmPutawayTaskCommand"));
            Assert.Equal(CentralAuditOutboxStatus.AwaitingCommand, row.Status);   // nobody released it
            Assert.True(row.ConfirmedByCommand);
            Assert.Null(row.LastError);
        }
        finally
        {
            held.TrySetResult();
        }

        await confirm;
        var closed = Assert.Single(Rows(s, "ConfirmPutawayTaskCommand"));  // the command itself closes its own row
        Assert.NotEqual(CentralAuditOutboxStatus.AwaitingCommand, closed.Status);
        Assert.True(closed.ConfirmedByCommand);
    }
}
