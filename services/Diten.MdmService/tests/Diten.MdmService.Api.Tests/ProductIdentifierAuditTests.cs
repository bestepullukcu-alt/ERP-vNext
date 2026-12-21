using System.Net;
using Diten.MdmService.Api.Services.ProductIdentifiers;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Persistence.Repositories;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0290-FU07 DL-1 (pack AC-9, §15) — path b: each ledger and prefix write forwards exactly one audit record with
/// the table's event name; the migration's rows are audited one by one with the system actor, through MediatR — the
/// host's REAL ProductIdentifierMigrationRunner is run for one tenant (the command is not sent by the test).
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class ProductIdentifierAuditTests(MdmHttpHost host)
{
    private readonly ProductIdentifierHttpWorld _world = new(host, Guid.NewGuid());

    [Fact]
    public async Task Every_ledger_and_prefix_write_produces_one_path_b_audit_record_with_the_table_event_name()
    {
        var client = _world.Client();
        var item = await _world.SeedItemAsync(ItemLifecycleStatus.Draft);
        var other = await _world.SeedItemAsync(ItemLifecycleStatus.Active);
        var withdrawnGtin = ProductIdentifierHttpWorld.Gtin(14);
        var retiredGtin = ProductIdentifierHttpWorld.Gtin(14);
        Assert.Equal(HttpStatusCode.Created, (await _world.AssignAsync(client, withdrawnGtin, "Item", "Item", item.Id)).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await _world.AssignAsync(client, retiredGtin, "Item", "Item", other.Id)).StatusCode);
        var toWithdraw = (await _world.RowAsync(withdrawnGtin))!;
        var toRetire = (await _world.RowAsync(retiredGtin))!;
        Assert.Equal(HttpStatusCode.OK, (await _world.WithdrawAsync(client, toWithdraw.Id, toWithdraw.Version)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _world.RetireAsync(client, toRetire.Id, toRetire.Version, "audit")).StatusCode);
        var added = await Envelope.ReadAsync(await _world.AddPrefixAsync(client, ProductIdentifierHttpWorld.Prefix(9)));
        var prefixId = added.GetProperty("data").GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.OK, (await _world.RetirePrefixAsync(client, prefixId, 0)).StatusCode);

        AssertOne(nameof(AssignProductIdentifierCommand), ProductIdentifierAudit.Assigned, "productIdentifierId", toWithdraw.Id);
        AssertOne(nameof(AssignProductIdentifierCommand), ProductIdentifierAudit.Assigned, "productIdentifierId", toRetire.Id);
        AssertOne(nameof(WithdrawProductIdentifierCommand), ProductIdentifierAudit.Withdrawn, "productIdentifierId", toWithdraw.Id);
        AssertOne(nameof(RetireProductIdentifierCommand), ProductIdentifierAudit.Retired, "productIdentifierId", toRetire.Id);
        AssertOne(nameof(AddGs1CompanyPrefixCommand), ProductIdentifierAudit.PrefixAdded, "gs1CompanyPrefixId", prefixId);
        AssertOne(nameof(RetireGs1CompanyPrefixCommand), ProductIdentifierAudit.PrefixRetired, "gs1CompanyPrefixId", prefixId);
    }

    [Fact]
    public async Task The_migration_runner_sends_the_command_through_mediatr_and_each_row_is_audited_with_the_system_actor()
    {
        var first = await SeedHolderAsync(ProductIdentityLifecycleStatus.IdentityApproved);
        var second = await SeedHolderAsync(ProductIdentityLifecycleStatus.Retired);

        await host.RunAsync<ProductIdentifierMigrationRunner>(runner => runner.RunTenantAsync(_world.TenantId, default));

        foreach (var (holder, status) in new[] { (first, ProductIdentifierStatus.Active), (second, ProductIdentifierStatus.Retired) })
        {
            var row = (await _world.RowAsync(holder.Gtin!))!;
            Assert.Equal((holder.Id, status), (row.TargetId, row.Status));
            var record = AssertOne(nameof(MigrateFinishedGoodGtinsCommand), ProductIdentifierAudit.Migrated, "productIdentifierId", row.Id);
            Assert.True(record.SystemActor);
            Assert.Equal(_world.TenantId, record.TenantId);
            Assert.Equal(ProductIdentifierAudit.MigrationActor, record.Metadata![ProductIdentifierAudit.ActorKey]);
            Assert.Equal(1, record.Outcome);
        }

        // A second run sends nothing more: no new row, no new record.
        await host.RunAsync<ProductIdentifierMigrationRunner>(runner => runner.RunTenantAsync(_world.TenantId, default));
        Assert.Equal(2, (await _world.RowsAsync()).Count);
        Assert.Equal(2, Records(nameof(MigrateFinishedGoodGtinsCommand)).Count(r => r.TenantId == _world.TenantId));
    }

    [Fact]
    public async Task The_finished_good_door_and_the_draft_cancels_carry_the_withdrawn_gtins()
    {
        // Pack §15 rows 303–304: the existing events, with the GTINs the ledger withdrew as an added field.
        var finishedGood = await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft);
        var fgClient = _world.Client(StockBehaviourKeys.EditFinishedGood);
        var a = ProductIdentifierHttpWorld.Gtin(14);
        var b = ProductIdentifierHttpWorld.Gtin(14);
        Assert.Equal(HttpStatusCode.OK, (await Put(fgClient, $"api/finished-goods/{finishedGood.Id:D}/gtin",
            new { expectedVersion = finishedGood.Version, gtin = a })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Put(fgClient, $"api/finished-goods/{finishedGood.Id:D}/gtin",
            new { expectedVersion = finishedGood.Version + 1, gtin = b })).StatusCode);
        var doors = Records(nameof(Diten.MdmService.Application.Features.ProductItemSkuMaster.StockBehaviour.AssignFinishedGoodGtinCommand))
            .Where(record => record.EntityId == finishedGood.Id).ToList();
        Assert.Equal(2, doors.Count);
        Assert.All(doors, record => Assert.Equal("finished-good.gtin-assigned", record.Metadata![ProductIdentifierAudit.EventKey]));
        var change = Assert.Single(doors, record => record.Metadata!.ContainsKey("withdrawnGtin"));
        Assert.Equal(a, change.Metadata!["withdrawnGtin"]);
        Assert.Equal((a, b), (change.BeforeState!["gtin"], change.AfterState!["gtin"]));

        var caseRow = await _world.InsertRowAsync(ProductIdentifierPackagingLevel.Case, ProductIdentifierTargetKind.FinishedGood, finishedGood.Id);
        await Post(_world.Client("mdm.finished-goods.create"), $"api/finished-goods/{finishedGood.Id:D}/cancel-draft",
            new { expectedVersion = finishedGood.Version + 2, reasonCode = "CREATED_BY_MISTAKE" });
        var cancel = Assert.Single(Records("CancelFinishedGoodDraftCommand"), record => record.EntityId == finishedGood.Id);
        Assert.Equal(new[] { b, caseRow.Gtin }.Order(), Assert.IsAssignableFrom<IEnumerable<string>>(cancel.Metadata!["withdrawnGtins"]).Order());
        Assert.Empty(await _world.RowsAsync());

        var lsku = await _world.SeedLskuAsync(ProductIdentityLifecycleStatus.Draft);
        var lskuRow = await _world.InsertRowAsync(ProductIdentifierPackagingLevel.Lsku, ProductIdentifierTargetKind.Lsku, lsku.Id);
        var lskuCancel = await Post(_world.Client("mdm.lskus.create"), $"api/lskus/{lsku.Id:D}/draft/cancel",
            new { expectedVersion = lsku.Version, reasonCode = "CREATED_BY_MISTAKE" });
        Assert.True(lskuCancel.StatusCode == HttpStatusCode.OK, await lskuCancel.Content.ReadAsStringAsync());
        var lskuRecord = Assert.Single(Records("CancelLskuDraftCommand"), record => record.EntityId == lsku.Id);
        Assert.Equal(new[] { lskuRow.Gtin }, Assert.IsAssignableFrom<IEnumerable<string>>(lskuRecord.Metadata!["withdrawnGtins"]));
    }

    private static class StockBehaviourKeys
    {
        public const string EditFinishedGood = "mdm.finished-goods.create";
    }

    private static Task<HttpResponseMessage> Put(HttpClient client, string path, object body) =>
        Send(client, HttpMethod.Put, path, body);

    private static Task<HttpResponseMessage> Post(HttpClient client, string path, object body) =>
        Send(client, HttpMethod.Post, path, body);

    private static Task<HttpResponseMessage> Send(HttpClient client, HttpMethod method, string path, object body)
    {
        var request = new HttpRequestMessage(method, path) { Content = System.Net.Http.Json.JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString("D"));
        return client.SendAsync(request);
    }

    private IEnumerable<AuditForwardRequest> Records(string requestType) =>
        host.Audit.Forwarded.Where(record => record.RequestType == requestType);

    private AuditForwardRequest AssertOne(string requestType, string eventName, string idKey, Guid id)
    {
        var records = Records(requestType)
            .Where(record => record.Metadata is { } metadata && metadata.TryGetValue(idKey, out var value) && Equals(value, id))
            .ToList();
        var record = Assert.Single(records);
        Assert.Equal(eventName, record.Metadata![ProductIdentifierAudit.EventKey]);
        Assert.Equal("product-item-sku-master", record.SourceModule);
        return record;
    }

    private async Task<FinishedGood> SeedHolderAsync(ProductIdentityLifecycleStatus status)
    {
        _ = new FinishedGoodRepository(host.Database, _world.Tenant());
        var finishedGood = new FinishedGood
        {
            Id = Guid.NewGuid(), TenantId = _world.TenantId, GskuId = Guid.NewGuid(),
            CanonicalCode = "FG-" + Random.Shared.NextInt64(100_000_000_000, 999_999_999_999), CodeReservationId = Guid.NewGuid(),
            CreationCommandId = Guid.NewGuid().ToString("N"), LifecycleStatus = status, Version = 3,
            Gtin = ProductIdentifierHttpWorld.Gtin(14), UpdatedAt = DateTimeOffset.UtcNow
        };
        await host.Database.GetCollection<FinishedGood>("mdm_finished_goods").InsertOneAsync(finishedGood);
        return finishedGood;
    }
}
