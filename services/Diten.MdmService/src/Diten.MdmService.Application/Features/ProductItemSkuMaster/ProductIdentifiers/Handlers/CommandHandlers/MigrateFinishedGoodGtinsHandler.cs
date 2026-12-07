using System.Diagnostics.Metrics;
using Diten.MdmService.Application.Common;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;
using Diten.MdmService.Application.Features.ProductLegalEntityScopes;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Domain.ValueObjects;
using Diten.Shared.Core;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Handlers.CommandHandlers;

/*
 * MOD-0290-FU07 DL-1 — the GTIN migration of ONE sales-box GTIN of a tenant (K-11, K-17, N-4):
 *  - the ledger must be ready (K-15) and the tenant's write fence open (ProductIdentityBackgroundScope) — otherwise the
 *    tenant is skipped, reported, and tried again at the next start;
 *  - a GTIN a ledger row already holds is not touched (idempotent: a second run changes nothing);
 *  - K-11: the live Finished Good (Draft / pending / approved) gets an Active row; with no live holder, the Finished Good
 *    retired MOST RECENTLY gets a Retired row (MigrationNote); every other holder gets no row and is reported by a log
 *    line and a counter (tenant, GTIN, Finished Good ids) — not an audit event; a cancelled draft's released GTIN is
 *    never carried over (its Gtin is unset, AK-3);
 *  - the row is written HERE, by the command the runner sends through MediatR as the system actor — one path b audit
 *    record per written row (product-identifier.migrated); nothing here stops the start.
 * A retired Finished Good takes no edit, so its last write is its retirement: UpdatedAt is its retirement time.
 */
public sealed class MigrateFinishedGoodGtinsHandler(
    ITenantContext tenantContext,
    IProductIdentifierRepository identifiers,
    ProductIdentityBackgroundScope backgroundScope,
    TimeProvider clock,
    ILogger<MigrateFinishedGoodGtinsHandler> logger)
    : IRequestHandler<MigrateFinishedGoodGtinsCommand, Response<ProductIdentifierMigrationResult>>
{
    public const string MeterName = "Diten.MdmService.ProductIdentifiers";
    public const string LiveNote = "MIGRATED_FROM_LIVE_FINISHED_GOOD";
    public const string RetiredNote = "MIGRATED_FROM_MOST_RECENTLY_RETIRED_FINISHED_GOOD";
    public const string RetiredReason = "TARGET_RETIRED_BEFORE_MIGRATION";

    private static readonly Meter Meter = new(MeterName);
    private static readonly Counter<long> Reported = Meter.CreateCounter<long>(
        "mdm.product_identifiers.migration_reported", "{finished_good}",
        "Finished Goods that held a migrated GTIN but got no ledger row (K-11), by tenant.");
    private static readonly Counter<long> Skipped = Meter.CreateCounter<long>(
        "mdm.product_identifiers.migration_skipped", "{tenant}",
        "Tenants the GTIN migration skipped (fence closed or ledger index not ready), by reason.");

    private static readonly ProductIdentityLifecycleStatus[] LiveStatuses =
    [
        ProductIdentityLifecycleStatus.Draft,
        ProductIdentityLifecycleStatus.PendingIdentityApproval,
        ProductIdentityLifecycleStatus.IdentityApproved
    ];

    public async Task<Response<ProductIdentifierMigrationResult>> Handle(
        MigrateFinishedGoodGtinsCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (!tenantContext.IsResolved || command.TenantId == Guid.Empty || command.TenantId != tenantContext.TenantId
            || !StockBehaviourRules.IsValidGtin14(command.Gtin))
            return Fail(ProductIdentifierCodes.Invalid, 400);
        if (!identifiers.Ready)
        {
            Skip(command.TenantId, ProductIdentifierCodes.StoreUnavailable);
            return Fail(ProductIdentifierCodes.StoreUnavailable, 503);
        }
        if (await backgroundScope.ResolveAsync(cancellationToken) == ProductIdentityBackgroundScope.TenantMode.Nothing)
        {
            Skip(command.TenantId, ProductIdentifierCodes.MigrationTenantSkipped);
            return Fail(ProductIdentifierCodes.MigrationTenantSkipped, 409);
        }
        if (await identifiers.GetByGtinAsync(command.Gtin, cancellationToken) is not null)
            return Fail(ProductIdentifierCodes.MigrationNotNeeded, 409);

        var holders = (await identifiers.GetFinishedGoodHoldersAsync(command.Gtin, cancellationToken))
            .Where(finishedGood => finishedGood.DraftCancellation is null)
            .ToList();
        var live = holders.Where(finishedGood => LiveStatuses.Contains(finishedGood.LifecycleStatus)).ToList();
        var retired = holders.Where(finishedGood => finishedGood.LifecycleStatus == ProductIdentityLifecycleStatus.Retired).ToList();
        FinishedGood? chosen;
        ProductIdentifierStatus status;
        if (live.Count > 0)
        {
            chosen = live.OrderBy(finishedGood => finishedGood.Id).First();
            status = ProductIdentifierStatus.Active;
        }
        else
        {
            // K-11: the Finished Good retired most recently — its retirement is its last write.
            chosen = retired.OrderByDescending(RetiredAt).ThenBy(finishedGood => finishedGood.Id).FirstOrDefault();
            status = ProductIdentifierStatus.Retired;
        }
        if (chosen is null) return Fail(ProductIdentifierCodes.MigrationNotNeeded, 409);

        var reported = holders.Where(finishedGood => finishedGood.Id != chosen.Id).Select(finishedGood => finishedGood.Id)
            .OrderBy(id => id).ToList();
        foreach (var other in reported)
        {
            Reported.Add(1, new KeyValuePair<string, object?>("tenant", command.TenantId.ToString("D")));
            logger.LogWarning(
                "GTIN migration conflict: tenant {TenantId}, GTIN {Gtin} — Finished Good {FinishedGoodId} gets no ledger row (kept by {ChosenId}, {Status}).",
                command.TenantId, command.Gtin, other, chosen.Id, status);
        }

        var now = clock.GetUtcNow().ToUniversalTime();
        var mark = new ProductIdentifierCommandMark(
            DeterministicOperationId(command.TenantId, command.Gtin), "migration:" + command.Gtin, 0);
        var row = new ProductIdentifier
        {
            Id = Guid.NewGuid(), Gtin = command.Gtin, PackagingLevel = ProductIdentifierPackagingLevel.SalesBox,
            TargetKind = ProductIdentifierTargetKind.FinishedGood, TargetId = chosen.Id, TargetCode = chosen.CanonicalCode,
            Origin = ProductIdentifierOrigin.External, Status = status, AssignedAt = now,
            RetiredAt = status == ProductIdentifierStatus.Retired ? RetiredAt(chosen) : null,
            RetirementReason = status == ProductIdentifierStatus.Retired ? RetiredReason : null,
            MigrationNote = status == ProductIdentifierStatus.Active ? LiveNote : RetiredNote,
            Version = 0, AssignCommand = mark, LastCommand = mark
        };
        var written = await identifiers.InsertAsync(row, cancellationToken);
        if (written.Outcome != ProductIdentifierWriteOutcome.Written || written.Row is null)
        {
            if (written.Outcome == ProductIdentifierWriteOutcome.GtinConflict)
                return Fail(ProductIdentifierCodes.MigrationNotNeeded, 409);
            var (code, failure) = ProductIdentifierCodes.Of(written.Outcome);
            return Fail(failure, code);
        }

        ProductIdentifierAudit.Row(command.AuditDetails, ProductIdentifierAudit.Migrated, written.Row);
        command.AuditDetails.Set(ProductIdentifierAudit.ActorKey, ProductIdentifierAudit.MigrationActor);
        command.AuditDetails.Created("status", written.Row.Status.ToString());
        command.AuditDetails.Created("migrationNote", written.Row.MigrationNote);
        logger.LogInformation("GTIN migration: tenant {TenantId}, GTIN {Gtin} → Finished Good {FinishedGoodId} ({Status}).",
            command.TenantId, command.Gtin, chosen.Id, status);
        return Response<ProductIdentifierMigrationResult>.Success(
            new(written.Row.Id, chosen.Id, status.ToString(), reported), 200);
    }

    private static DateTimeOffset RetiredAt(FinishedGood finishedGood) => finishedGood.UpdatedAt ?? finishedGood.CreatedAt;

    private void Skip(Guid tenantId, string reason)
    {
        Skipped.Add(1, new KeyValuePair<string, object?>("reason", reason));
        logger.LogWarning("GTIN migration skipped tenant {TenantId} ({Reason}); it is tried again at the next start.",
            tenantId, reason);
    }

    // The same tenant + GTIN is always the same operation (a repeated migration is recognisable as such).
    private static Guid DeterministicOperationId(Guid tenantId, string gtin) =>
        new(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes($"{ProductIdentifierAudit.MigrationActor}|{tenantId:D}|{gtin}"))[..16]);

    private static Response<ProductIdentifierMigrationResult> Fail(string code, int status) =>
        Response<ProductIdentifierMigrationResult>.Fail(code, status);
}
