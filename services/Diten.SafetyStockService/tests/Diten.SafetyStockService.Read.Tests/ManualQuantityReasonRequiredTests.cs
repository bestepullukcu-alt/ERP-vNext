using System.Net;
using Diten.SafetyStockService.Application;
using Diten.SafetyStockService.Application.Features.ManualQuantities;
using MongoDB.Driver;
using Xunit;
using static Diten.SafetyStockService.Read.Tests.K1Series;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>
/// WP-MOD0191-DL1-TEST-GAPS G-3 (AC-S05, PP-1 condition 3): a manual quantity without a reason is never written — on the
/// production <see cref="Diten.SafetyStockService.Persistence.ManualQuantityMongoStore"/> and through the real HTTP host —
/// and a reasoned create leaves its reason, actor, time and revision on the record and its trail row. Real replica set;
/// no skip: without a disposable replica set these tests are red.
/// </summary>
public sealed class ManualQuantityReasonRequiredTests
{
    private static readonly DateOnly Monday = new(2026, 10, 19);
    private static readonly DateOnly Sunday = new(2026, 10, 25);
    private static ManualClock Noon() => new(new DateTimeOffset(2026, 10, 20, 12, 0, 0, TimeSpan.Zero));

    public static TheoryData<string?> MissingReasons => new() { null, "", "   " };

    [Theory]
    [MemberData(nameof(MissingReasons))]
    public async Task AC_S05_Store_RejectsCreateWithoutReason_AndWritesNothing(string? reason)
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var before = await TenantFootprint.ReadAsync(series.Context, series.Tenant);

        var result = await series.Store.ExecuteAsync(new ManualQuantityCommand(ManualQuantityOperation.Create,
            series.Tenant, series.Company, series.Author, series.Policy.PolicyId, series.Policy.RevisionId, Guid.Empty,
            series.Sku, series.Warehouse, 12m, Monday, Sunday, reason, null, Key()), All, "EA", default);

        Assert.Equal(ManualQuantityStatus.Invalid, result.Status);
        Assert.Null(result.Value);
        Assert.Equal(before, await TenantFootprint.ReadAsync(series.Context, series.Tenant));
        Assert.Equal(0, before.Quantities);
    }

    [Theory]
    [MemberData(nameof(MissingReasons))]
    public async Task AC_S05_Http_RejectsCreateWithoutReason_AndWritesNothing(string? reason)
    {
        var context = PolicyMutationMongoTests.Context();
        var series = await StartAsync(context, Noon());
        using var host = new Dl1GapHost(Noon(), context);
        var before = await TenantFootprint.ReadAsync(context, series.Tenant);

        var (status, _) = await host.SendAsync(HttpMethod.Post,
            $"{Dl1GapHost.Route}/{series.Policy.PolicyId:D}/manual-quantities",
            Dl1GapHost.Token(series.Tenant, series.Author, Dl1GapHost.AuthorPermissions), series.Company,
            new
            {
                policyRevisionId = series.Policy.RevisionId, skuId = series.Sku, warehouseId = series.Warehouse,
                quantity = 12m, effectiveFrom = "2026-10-19", effectiveUntil = "2026-10-25", reason
            });

        // Today's code (measured): a JSON null fails [ApiController] model validation of the non-nullable Reason (400)
        // before the store; "" and whitespace reach the store, whose reason check answers Invalid (422). Nothing is written.
        Assert.Equal(reason is null ? HttpStatusCode.BadRequest : HttpStatusCode.UnprocessableEntity, status);
        Assert.Equal(before, await TenantFootprint.ReadAsync(context, series.Tenant));
        Assert.Equal(0, before.Quantities);
    }

    [Fact]
    public async Task AC_S05_ReasonedCreate_LeavesReasonActorTimeAndRevisionOnRecordAndTrail()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var result = await series.Store.ExecuteAsync(new ManualQuantityCommand(ManualQuantityOperation.Create,
            series.Tenant, series.Company, series.Author, series.Policy.PolicyId, series.Policy.RevisionId, Guid.Empty,
            series.Sku, series.Warehouse, 12m, Monday, Sunday, "  Promotion buffer  ", null, Key()), All, "EA", default);

        Assert.Equal(ManualQuantityStatus.Created, result.Status);
        var record = Ok(result.Value);
        var document = await series.DocumentAsync(record.Id);
        Assert.Equal(("Promotion buffer", series.Author.ToString("D"), series.Policy.RevisionId.ToString("D"), 1L,
                ManualQuantityStates.Draft),
            (document.Reason, document.PreparedBy, document.PolicyRevisionId, document.Version, document.State));
        Assert.Equal(series.Clock.Now.UtcDateTime, document.CreatedAtUtc);

        var row = await series.Context.Audit.Find(a => a.TenantId == series.Tenant.ToString("D") &&
            a.RevisionId == record.Id.ToString("D")).SingleAsync();
        Assert.Equal("safety-stock.manual-quantity-created", row.Operation);
        Assert.Equal("Promotion buffer", row.Reason);
        Assert.Equal(series.Author.ToString("D"), row.ActorId);
        Assert.Equal(series.Clock.Now.UtcDateTime, row.OccurredAtUtc);
        Assert.Equal((series.Company.ToString("D"), series.Policy.PolicyId.ToString("D")), (row.LegalEntityId, row.PolicyId));
        Assert.Equal((string.Empty, ManualQuantityStates.Draft, 12m, "EA"),
            (row.BeforeState, row.AfterState, row.Quantity, row.BaseUomId));
    }
}
