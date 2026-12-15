using Diten.MdmService.Api.Services.LegalEntities;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Features.LegalEntity.Commands;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Kit = Diten.MdmService.Api.Tests.LegalEntityApprovalBackfillHttpKit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T8 (MDM-0220-DL1) — the audit of the backfill through the real MediatR pipeline of the shipped host,
/// with MdmHttpHost's recording forwarder (Platform is another service). The runner is the host's own singleton (or, for
/// the second replica, one built from the same container). Every test measures only the tenants it set up.
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class LegalEntityApprovalBackfillAuditTests(MdmHttpHost host)
{
    private const string RequestType = "BackfillLegacyLegalEntityApprovalStatusCommand";

    private IReadOnlyList<AuditForwardRequest> ForwardsOf(Guid tenant) =>
        host.Audit.Forwarded.Where(x => x.RequestType == RequestType && x.TenantId == tenant).ToList();

    [Fact]
    public async Task Each_transfer_forwards_one_system_audit_record()
    {
        var tenant = Guid.NewGuid();
        var absent = Kit.NewRow(tenant, 4, null);  // AC-T6 row 1 shape
        var draft = Kit.NewRow(tenant, 4, 1);      // AC-T6 row 5 shape
        var submitted = Kit.NewRow(tenant, 4, 2);  // untouched
        foreach (var row in new[] { absent, draft, submitted }) await Kit.InsertAsync(host.Database, row);

        await host.Factory.Services.GetRequiredService<LegalEntityApprovalStatusBackfillRunner>().RunAsync(CancellationToken.None);

        var forwards = ForwardsOf(tenant);
        Assert.Equal(2, forwards.Count);
        foreach (var (row, before) in new[] { (absent, (string?)null), (draft, "DRAFT") })
        {
            var record = Assert.Single(forwards, x => x.EntityId == row.Id);
            Assert.Equal(RequestType, record.RequestType);
            Assert.Equal((int)AuditCategory.MasterData, record.Category);
            Assert.Equal((int)AuditOperation.Update, record.Operation);
            Assert.Equal("LegalEntity", record.EntityType);
            Assert.Equal("legal-entity", record.SourceModule);
            Assert.Equal(tenant, record.TenantId);
            Assert.True(record.SystemActor);
            Assert.Equal(1, record.Outcome); // succeeded
            Assert.NotNull(record.BeforeState);
            Assert.True(record.BeforeState!.ContainsKey("approvalStatus"));
            Assert.Equal(before, record.BeforeState["approvalStatus"]);
            Assert.Equal("APPROVED", record.AfterState!["approvalStatus"]);
            Assert.Equal("LEGACY_RECORD_BACKFILL", record.Metadata!["reason"]);
        }
    }

    [Fact]
    public async Task Not_applicable_call_forwards_nothing()
    {
        var tenant = Guid.NewGuid();
        var row = Kit.NewRow(tenant, 4, null);
        await Kit.InsertAsync(host.Database, row);
        await host.Factory.Services.GetRequiredService<LegalEntityApprovalStatusBackfillRunner>().RunAsync(CancellationToken.None);
        var before = ForwardsOf(tenant).Count;
        Assert.Equal(1, before);

        await using var scope = host.Factory.Services.CreateAsyncScope();
        var answer = await scope.ServiceProvider.GetRequiredService<IMediator>()
            .Send(new BackfillLegacyLegalEntityApprovalStatusCommand(row.Id, tenant));

        Assert.Equal(409, answer.StatusCode);
        Assert.Equal("LEGAL_ENTITY_APPROVAL_BACKFILL_NOT_APPLICABLE", Assert.Single(answer.Errors));
        Assert.Equal(before, ForwardsOf(tenant).Count);
    }

    [Fact]
    public async Task Two_runners_together_forward_once_per_transfer()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var seed = await Kit.SeedAc6Async(host.Database, tenantA, tenantB);
        var first = host.Factory.Services.GetRequiredService<LegalEntityApprovalStatusBackfillRunner>();
        var second = ActivatorUtilities.CreateInstance<LegalEntityApprovalStatusBackfillRunner>(host.Factory.Services);

        await Task.WhenAll(
            Task.Run(() => first.RunAsync(CancellationToken.None)),
            Task.Run(() => second.RunAsync(CancellationToken.None)));

        foreach (var row in seed)
        {
            var succeeded = host.Audit.Forwarded.Count(x => x.RequestType == RequestType && x.EntityId == row.Id && x.Outcome == 1);
            Assert.Equal(Kit.Eligible(row) ? 1 : 0, succeeded);
        }

        Assert.Equal(9, ForwardsOf(tenantA).Count(x => x.Outcome == 1) + ForwardsOf(tenantB).Count(x => x.Outcome == 1));
    }
}
