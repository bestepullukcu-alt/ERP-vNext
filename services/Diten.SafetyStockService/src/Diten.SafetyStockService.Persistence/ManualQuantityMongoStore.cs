using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.SafetyStockService.Application;
using Diten.SafetyStockService.Application.Features.ManualQuantities;
using Diten.SafetyStockService.Application.Features.ManualQuantities.Commands;
using Diten.SafetyStockService.Domain;
using MongoDB.Driver;

namespace Diten.SafetyStockService.Persistence;

public sealed class ManualQuantityMongoStore(SafetyStockMongoContext context, IPolicyAuditAppender audit,
    TimeProvider? clock = null) : IManualQuantityStore
{
    private const string CreatedRow = "safety-stock.manual-quantity-created";
    private const string SubmittedRow = "safety-stock.manual-quantity-submitted";
    private const string ApprovedRow = "safety-stock.manual-quantity-approved";
    private const string ActivatedRow = "safety-stock.manual-quantity-activated";
    private const string MigratedRow = "safety-stock.manual-quantity-activated-by-migration";
    // §21: deliberately without the "safety-stock.manual-quantity-" prefix the effective integrity check counts.
    private const string SeriesHeldRow = "safety-stock.migration-k1-series-held";

    private readonly TimeProvider _clock = clock ?? TimeProvider.System;

    public async Task<ManualQuantityResult> ExecuteAsync(ManualQuantityCommand command,
        ActorSeriesScope scope, string baseUomId, CancellationToken ct)
    {
        if (command.PolicyId == Guid.Empty || command.PolicyRevisionId == Guid.Empty ||
            string.IsNullOrWhiteSpace(command.IdempotencyKey) || command.IdempotencyKey.Length > 128 ||
            command.Operation == ManualQuantityOperation.Create &&
            (command.QuantityId != Guid.Empty || command.Quantity is null or < 0 ||
             command.EffectiveFrom is null || command.EffectiveUntil is null ||
             command.EffectiveFrom > command.EffectiveUntil || string.IsNullOrWhiteSpace(command.Reason)) ||
            command.Operation != ManualQuantityOperation.Create &&
            (command.QuantityId == Guid.Empty || command.ExpectedVersion is null or <= 0))
            return new(ManualQuantityStatus.Invalid);
        if (!scope.Contains(new SeriesKey(command.SkuId, command.WarehouseId)))
            return new(ManualQuantityStatus.NotFound);

        try
        {
            await EnsureIndexesAsync(ct);
            using var session = await context.Client.StartSessionAsync(cancellationToken: ct);
            session.StartTransaction(new TransactionOptions(readConcern: ReadConcern.Snapshot,
                writeConcern: WriteConcern.WMajority, readPreference: ReadPreference.Primary));
            try
            {
                // §23.3: while the K1 migration is not Completed no approval may be written, so its cut is exact.
                if (!await MigrationCompletedAsync(session, ct))
                    return await AbortAsync(session, ManualQuantityStatus.Unavailable, ct);
                var fingerprint = Fingerprint(command);
                var prior = await context.ManualQuantityReceipts.Find(session, ReceiptFilter(command.TenantId,
                        command.ActorId, command.IdempotencyKey))
                    .FirstOrDefaultAsync(ct);
                if (prior is not null)
                {
                    await session.AbortTransactionAsync(ct);
                    return prior.Fingerprint == fingerprint &&
                        prior.PolicyId == command.PolicyId.ToString("D") &&
                        prior.PolicyRevisionId == command.PolicyRevisionId.ToString("D")
                        ? new(prior.Outcome == nameof(ManualQuantityStatus.Created) ?
                            ManualQuantityStatus.Created : ManualQuantityStatus.Updated, Receipt(prior))
                        : new(ManualQuantityStatus.Conflict);
                }

                var policy = await context.Policies.Find(session, Builders<PolicyDocument>.Filter.Where(p =>
                    p.Id == command.PolicyId.ToString("D") && p.TenantId == command.TenantId.ToString("D") &&
                    p.LegalEntityId == command.LegalEntityId.ToString("D") && !p.IsDeleted))
                    .FirstOrDefaultAsync(ct);
                if (policy is null || policy.SkuId != command.SkuId.ToString("D") ||
                    policy.WarehouseId != command.WarehouseId.ToString("D"))
                    return await AbortAsync(session, ManualQuantityStatus.NotFound, ct);
                var create = command.Operation == ManualQuantityOperation.Create;
                // O-R5-1 (§23.7): only a NEW normal record binds to the policy's current approved revision; submit and
                // approve bind to the record's own revision, so a newer policy revision does not lock them.
                if (create && policy.CurrentRevisionId != command.PolicyRevisionId.ToString("D"))
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                var revision = await context.Revisions.Find(session, Builders<PolicyRevisionDocument>.Filter.Where(r =>
                    r.Id == command.PolicyRevisionId.ToString("D") && r.PolicyId == policy.Id &&
                    r.TenantId == policy.TenantId && r.LegalEntityId == policy.LegalEntityId && !r.IsDeleted))
                    .FirstOrDefaultAsync(ct);
                if (revision is null || revision.State != ManualQuantityStates.Approved ||
                    revision.SkuId != policy.SkuId || revision.WarehouseId != policy.WarehouseId)
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                if (!await HasPolicyApprovalAsync(session, revision, ct))
                    return await AbortAsync(session, ManualQuantityStatus.Unavailable, ct);

                var now = _clock.GetUtcNow().UtcDateTime;
                ManualQuantityDocument quantity;
                string before;
                if (create)
                {
                    quantity = new ManualQuantityDocument
                    {
                        Id = Guid.NewGuid().ToString("D"), TenantId = policy.TenantId,
                        LegalEntityId = policy.LegalEntityId, PolicyId = policy.Id,
                        PolicyRevisionId = revision.Id, SkuId = policy.SkuId,
                        WarehouseId = policy.WarehouseId, Quantity = command.Quantity!.Value,
                        BaseUomId = baseUomId, Kind = ManualQuantityKinds.Manual,
                        EffectiveFromUtc = command.EffectiveFrom!.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
                        EffectiveUntilUtc = command.EffectiveUntil!.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
                        Reason = command.Reason!.Trim(), PreparedBy = command.ActorId.ToString("D"),
                        CreatedAtUtc = now, UpdatedAtUtc = now
                    };
                    before = string.Empty;
                    await context.ManualQuantities.InsertOneAsync(session, quantity, cancellationToken: ct);
                }
                else
                {
                    quantity = await context.ManualQuantities.Find(session,
                        QuantityFilter(command.TenantId, command.LegalEntityId) &
                        Builders<ManualQuantityDocument>.Filter.Eq(q => q.Id, command.QuantityId.ToString("D")))
                        .FirstOrDefaultAsync(ct) ?? new ManualQuantityDocument();
                    if (quantity.Id.Length == 0 || quantity.PolicyId != policy.Id ||
                        quantity.SkuId != policy.SkuId || quantity.WarehouseId != policy.WarehouseId)
                        return await AbortAsync(session, ManualQuantityStatus.NotFound, ct);
                    if (quantity.PolicyRevisionId != revision.Id)
                        return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                    if (quantity.BaseUomId != baseUomId || quantity.Version != command.ExpectedVersion)
                        return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                    if (command.Operation == ManualQuantityOperation.Submit && quantity.State != ManualQuantityStates.Draft ||
                        command.Operation == ManualQuantityOperation.Approve && quantity.State != ManualQuantityStates.InReview ||
                        command.Operation == ManualQuantityOperation.Approve &&
                        (quantity.PreparedBy == command.ActorId.ToString("D") ||
                         quantity.SubmittedBy == command.ActorId.ToString("D")))
                        return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                    // S-3: no overlap check at approval; overlap is checked only at activation, against Active records.
                    before = quantity.State;
                    var previousVersion = quantity.Version;
                    quantity.State = command.Operation == ManualQuantityOperation.Submit ?
                        ManualQuantityStates.InReview : ManualQuantityStates.Approved;
                    quantity.Version++;
                    quantity.UpdatedAtUtc = now;
                    if (command.Operation == ManualQuantityOperation.Submit)
                        quantity.SubmittedBy = command.ActorId.ToString("D");
                    if (command.Operation == ManualQuantityOperation.Approve)
                        quantity.ReviewedBy = command.ActorId.ToString("D");
                    var updated = await context.ManualQuantities.UpdateOneAsync(session,
                        QuantityFilter(command.TenantId, command.LegalEntityId) &
                        Builders<ManualQuantityDocument>.Filter.Eq(q => q.Id, quantity.Id) &
                        Builders<ManualQuantityDocument>.Filter.Eq(q => q.Version, previousVersion),
                        Builders<ManualQuantityDocument>.Update.Set(q => q.State, quantity.State)
                            .Set(q => q.Version, quantity.Version).Set(q => q.UpdatedAtUtc, now)
                            .Set(q => q.SubmittedBy, quantity.SubmittedBy)
                            .Set(q => q.ReviewedBy, quantity.ReviewedBy), cancellationToken: ct);
                    if (updated.MatchedCount != 1)
                        return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                }

                var lockFilter = Builders<PolicyDocument>.Filter.Where(p => p.Id == policy.Id &&
                    p.TenantId == policy.TenantId && p.LegalEntityId == policy.LegalEntityId &&
                    p.Version == policy.Version && !p.IsDeleted);
                if (create)
                    lockFilter &= Builders<PolicyDocument>.Filter.Eq(p => p.CurrentRevisionId, revision.Id);
                var policyLock = await context.Policies.UpdateOneAsync(session, lockFilter,
                    Builders<PolicyDocument>.Update.Inc(p => p.Version, 1), cancellationToken: ct);
                if (policyLock.MatchedCount != 1)
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);

                var operation = command.Operation switch
                {
                    ManualQuantityOperation.Create => CreatedRow,
                    ManualQuantityOperation.Submit => SubmittedRow,
                    _ => ApprovedRow
                };
                await audit.AppendAsync(session, new PolicyAuditDocument
                {
                    Id = Guid.NewGuid().ToString("D"), TenantId = policy.TenantId,
                    LegalEntityId = policy.LegalEntityId, PolicyId = policy.Id,
                    RevisionId = quantity.Id, ActorId = command.ActorId.ToString("D"),
                    Operation = operation, BeforeState = before, AfterState = quantity.State,
                    Reason = create ? quantity.Reason : null,
                    Quantity = quantity.Quantity, BaseUomId = quantity.BaseUomId,
                    EffectiveFromUtc = quantity.EffectiveFromUtc,
                    EffectiveUntilUtc = quantity.EffectiveUntilUtc,
                    OccurredAtUtc = now, CorrelationId = command.IdempotencyKey
                }, ct);
                var receipt = NewReceipt(command.TenantId, command.ActorId, command.IdempotencyKey, fingerprint,
                    quantity, create ? nameof(ManualQuantityStatus.Created) : nameof(ManualQuantityStatus.Updated));
                await context.ManualQuantityReceipts.InsertOneAsync(session, receipt, cancellationToken: ct);
                await session.CommitTransactionAsync(ct);
                return new(create ? ManualQuantityStatus.Created : ManualQuantityStatus.Updated, Receipt(receipt));
            }
            catch
            {
                if (session.IsInTransaction) await session.AbortTransactionAsync(CancellationToken.None);
                throw;
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (MongoException ex) when (ex.HasErrorLabel("TransientTransactionError"))
        { return new(ManualQuantityStatus.Conflict); }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        { return new(ManualQuantityStatus.Conflict); }
        catch (Exception) { return new(ManualQuantityStatus.Unavailable); }
    }

    /// <summary>
    /// §23.2 (K1): <c>Approved → Active</c> in one Mongo transaction — preconditions in the pack's order, the record, the
    /// policy version lock, the local trail row and the idempotency receipt; any failure leaves none of them.
    /// </summary>
    public async Task<ManualQuantityResult> ExecuteAsync(ActivateManualQuantityCommand command,
        ActorSeriesScope scope, string baseUomId, CancellationToken ct)
    {
        if (command.PolicyId == Guid.Empty || command.QuantityId == Guid.Empty ||
            command.PolicyRevisionId == Guid.Empty || command.ExpectedVersion <= 0 ||
            string.IsNullOrWhiteSpace(command.IdempotencyKey) || command.IdempotencyKey.Length > 128)
            return new(ManualQuantityStatus.Invalid);
        if (!scope.Contains(new SeriesKey(command.SkuId, command.WarehouseId)))
            return new(ManualQuantityStatus.NotFound);

        try
        {
            await EnsureIndexesAsync(ct);
            using var session = await context.Client.StartSessionAsync(cancellationToken: ct);
            session.StartTransaction(new TransactionOptions(readConcern: ReadConcern.Snapshot,
                writeConcern: WriteConcern.WMajority, readPreference: ReadPreference.Primary));
            try
            {
                if (!await MigrationCompletedAsync(session, ct))
                    return await AbortAsync(session, ManualQuantityStatus.Unavailable, ct);
                var actor = command.ActorId.ToString("D");
                var fingerprint = Fingerprint(command);
                var prior = await context.ManualQuantityReceipts.Find(session, ReceiptFilter(command.TenantId,
                        command.ActorId, command.IdempotencyKey))
                    .FirstOrDefaultAsync(ct);
                if (prior is not null)
                {
                    await session.AbortTransactionAsync(ct);
                    return prior.Fingerprint == fingerprint && prior.QuantityId == command.QuantityId.ToString("D")
                        ? new(ManualQuantityStatus.Updated, Receipt(prior))
                        : new(ManualQuantityStatus.Conflict);
                }

                var policy = await context.Policies.Find(session, Builders<PolicyDocument>.Filter.Where(p =>
                    p.Id == command.PolicyId.ToString("D") && p.TenantId == command.TenantId.ToString("D") &&
                    p.LegalEntityId == command.LegalEntityId.ToString("D") && !p.IsDeleted))
                    .FirstOrDefaultAsync(ct);
                if (policy is null || policy.SkuId != command.SkuId.ToString("D") ||
                    policy.WarehouseId != command.WarehouseId.ToString("D"))
                    return await AbortAsync(session, ManualQuantityStatus.NotFound, ct);
                var quantity = await context.ManualQuantities.Find(session,
                    QuantityFilter(command.TenantId, command.LegalEntityId) &
                    Builders<ManualQuantityDocument>.Filter.Eq(q => q.Id, command.QuantityId.ToString("D")))
                    .FirstOrDefaultAsync(ct);
                if (quantity is null || quantity.PolicyId != policy.Id ||
                    quantity.SkuId != policy.SkuId || quantity.WarehouseId != policy.WarehouseId)
                    return await AbortAsync(session, ManualQuantityStatus.NotFound, ct);
                // O-R5-1: the record's OWN policy revision; the policy's current revision is not looked at.
                if (quantity.PolicyRevisionId != command.PolicyRevisionId.ToString("D"))
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                var revision = await context.Revisions.Find(session, Builders<PolicyRevisionDocument>.Filter.Where(r =>
                    r.Id == quantity.PolicyRevisionId && r.PolicyId == policy.Id &&
                    r.TenantId == policy.TenantId && r.LegalEntityId == policy.LegalEntityId && !r.IsDeleted))
                    .FirstOrDefaultAsync(ct);
                if (revision is null || revision.State != ManualQuantityStates.Approved ||
                    revision.SkuId != policy.SkuId || revision.WarehouseId != policy.WarehouseId)
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                if (!await HasPolicyApprovalAsync(session, revision, ct))
                    return await AbortAsync(session, ManualQuantityStatus.Unavailable, ct);
                if (quantity.State != ManualQuantityStates.Approved || quantity.Version != command.ExpectedVersion)
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                if (!ApprovedTrailIntact(quantity, await TrailAsync(session, quantity, ct)))
                    return await AbortAsync(session, ManualQuantityStatus.Unavailable, ct);
                if (quantity.BaseUomId != baseUomId)
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                // S-13: today comes from the injected clock (UTC date), never from DateTime.UtcNow.
                var now = _clock.GetUtcNow().UtcDateTime;
                if (DateOnly.FromDateTime(quantity.EffectiveUntilUtc) < DateOnly.FromDateTime(now))
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                // K2: the approver may not activate; S-2: preparer / submitter may.
                if (quantity.ReviewedBy == actor)
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                // K1 option A: no overlapping Active record in the same Tenant × LegalEntity × SKU × Warehouse.
                var overlap = Builders<ManualQuantityDocument>.Filter.Where(q =>
                    q.TenantId == quantity.TenantId && q.LegalEntityId == quantity.LegalEntityId &&
                    q.SkuId == quantity.SkuId && q.WarehouseId == quantity.WarehouseId &&
                    q.Id != quantity.Id && q.State == ManualQuantityStates.Active && !q.IsDeleted &&
                    q.EffectiveFromUtc <= quantity.EffectiveUntilUtc &&
                    q.EffectiveUntilUtc >= quantity.EffectiveFromUtc);
                if (await context.ManualQuantities.Find(session, overlap).AnyAsync(ct))
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);

                var previousVersion = quantity.Version;
                quantity.State = ManualQuantityStates.Active;
                quantity.Version = previousVersion + 1;
                quantity.ActivatedBy = actor;
                quantity.ActivatedAtUtc = now;
                quantity.ActivationSource = ManualQuantityActivationSources.Command;
                quantity.UpdatedAtUtc = now;
                var updated = await context.ManualQuantities.UpdateOneAsync(session,
                    QuantityFilter(command.TenantId, command.LegalEntityId) &
                    Builders<ManualQuantityDocument>.Filter.Eq(q => q.Id, quantity.Id) &
                    Builders<ManualQuantityDocument>.Filter.Eq(q => q.Version, previousVersion) &
                    Builders<ManualQuantityDocument>.Filter.Eq(q => q.State, ManualQuantityStates.Approved),
                    Builders<ManualQuantityDocument>.Update.Set(q => q.State, quantity.State)
                        .Set(q => q.Version, quantity.Version).Set(q => q.ActivatedBy, quantity.ActivatedBy)
                        .Set(q => q.ActivatedAtUtc, quantity.ActivatedAtUtc)
                        .Set(q => q.ActivationSource, quantity.ActivationSource)
                        .Set(q => q.UpdatedAtUtc, now), cancellationToken: ct);
                if (updated.MatchedCount != 1)
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);
                // The policy version lock orders concurrent commands of the series (r1 lock, without the
                // CurrentRevisionId equality — O-R5-1).
                var policyLock = await context.Policies.UpdateOneAsync(session,
                    Builders<PolicyDocument>.Filter.Where(p => p.Id == policy.Id &&
                        p.TenantId == policy.TenantId && p.LegalEntityId == policy.LegalEntityId &&
                        p.Version == policy.Version && !p.IsDeleted),
                    Builders<PolicyDocument>.Update.Inc(p => p.Version, 1), cancellationToken: ct);
                if (policyLock.MatchedCount != 1)
                    return await AbortAsync(session, ManualQuantityStatus.Conflict, ct);

                await audit.AppendAsync(session, ActivationRow(quantity, policy.Id, actor, ActivatedRow,
                    ManualQuantityActivationSources.Command, previousVersion, now, command.IdempotencyKey), ct);
                var receipt = NewReceipt(command.TenantId, command.ActorId, command.IdempotencyKey, fingerprint,
                    quantity, nameof(ManualQuantityStatus.Updated));
                await context.ManualQuantityReceipts.InsertOneAsync(session, receipt, cancellationToken: ct);
                await session.CommitTransactionAsync(ct);
                return new(ManualQuantityStatus.Updated, Receipt(receipt));
            }
            catch
            {
                if (session.IsInTransaction) await session.AbortTransactionAsync(CancellationToken.None);
                throw;
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (MongoException ex) when (ex.HasErrorLabel("TransientTransactionError"))
        { return new(ManualQuantityStatus.Conflict); }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        { return new(ManualQuantityStatus.Conflict); }
        catch (Exception) { return new(ManualQuantityStatus.Unavailable); }
    }

    /// <summary>
    /// §23.3 effective read (K1: MRP reads only Active): (1) migration not Completed → 503; (2) an open hold of the series
    /// whose range covers <c>asOf</c> → 503; (3) no Active record → 404, one → integrity, several → 503. The record is
    /// read against its OWN approved policy revision (S-7 A); the policy's current revision is not compared.
    /// </summary>
    public async Task<ManualQuantityResult> ReadEffectiveAsync(EffectiveManualQuantityQuery query,
        ActorSeriesScope scope, string baseUomId, CancellationToken ct)
    {
        if (query.AsOf == default)
            return new(ManualQuantityStatus.Invalid);
        if (!scope.Contains(new SeriesKey(query.SkuId, query.WarehouseId)))
            return new(ManualQuantityStatus.NotFound);
        try
        {
            using var session = await context.Client.StartSessionAsync(cancellationToken: ct);
            session.StartTransaction(new TransactionOptions(readConcern: ReadConcern.Snapshot,
                readPreference: ReadPreference.Primary));
            if (!await MigrationCompletedAsync(session, ct))
                return new(ManualQuantityStatus.Unavailable);
            var date = query.AsOf.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var tenant = query.TenantId.ToString("D");
            var company = query.LegalEntityId.ToString("D");
            var sku = query.SkuId.ToString("D");
            var warehouse = query.WarehouseId.ToString("D");
            var held = Builders<ManualQuantityMigrationHoldDocument>.Filter.Where(h => h.TenantId == tenant &&
                    h.LegalEntityId == company && h.SkuId == sku && h.WarehouseId == warehouse &&
                    h.ClearedAtUtc == null) &
                Builders<ManualQuantityMigrationHoldDocument>.Filter.ElemMatch(h => h.Records,
                    r => r.EffectiveFromUtc <= date && r.EffectiveUntilUtc >= date);
            if (await context.MigrationHolds.Find(session, held).AnyAsync(ct))
                return new(ManualQuantityStatus.Unavailable);
            var filter = QuantityFilter(query.TenantId, query.LegalEntityId) &
                Builders<ManualQuantityDocument>.Filter.Where(q => q.SkuId == sku &&
                    q.WarehouseId == warehouse && q.State == ManualQuantityStates.Active &&
                    q.EffectiveFromUtc <= date && q.EffectiveUntilUtc >= date);
            var matches = await context.ManualQuantities.Find(session, filter).Limit(2).ToListAsync(ct);
            if (matches.Count == 0) return new(ManualQuantityStatus.NotFound);
            if (matches.Count != 1) return new(ManualQuantityStatus.Unavailable);
            var quantity = matches[0];
            var policy = await context.Policies.Find(session, Builders<PolicyDocument>.Filter.Where(p =>
                p.Id == quantity.PolicyId && p.TenantId == quantity.TenantId &&
                p.LegalEntityId == quantity.LegalEntityId && !p.IsDeleted)).FirstOrDefaultAsync(ct);
            var revision = await context.Revisions.Find(session, Builders<PolicyRevisionDocument>.Filter.Where(r =>
                r.Id == quantity.PolicyRevisionId && r.PolicyId == quantity.PolicyId &&
                r.TenantId == quantity.TenantId && r.LegalEntityId == quantity.LegalEntityId &&
                !r.IsDeleted)).FirstOrDefaultAsync(ct);
            if (policy is null || revision is null || revision.State != ManualQuantityStates.Approved ||
                policy.SkuId != quantity.SkuId || policy.WarehouseId != quantity.WarehouseId ||
                revision.SkuId != quantity.SkuId || revision.WarehouseId != quantity.WarehouseId ||
                quantity.BaseUomId != baseUomId ||
                !ActiveTrailIntact(quantity, await TrailAsync(session, quantity, ct)))
                return new(ManualQuantityStatus.Unavailable);
            if (!await HasPolicyApprovalAsync(session, revision, ct))
                return new(ManualQuantityStatus.Unavailable);
            return new(ManualQuantityStatus.Found, Receipt(quantity));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception) { return new(ManualQuantityStatus.Unavailable); }
    }

    /// <summary>
    /// §23.3 one-time K1 migration. Marker <c>K1-approved-to-active</c>: absent → written <c>Running</c> (StartedAtUtc
    /// once, insert-only); <c>Running</c> → resume the scan; <c>Completed</c> → only open holds are retried. Each series
    /// converts in its own transaction; a series that cannot convert is rolled back and held in a separate transaction.
    /// The marker becomes <c>Completed</c> only when every series is converted or held.
    /// </summary>
    public async Task<MigrationK1Result> ExecuteAsync(MigrateApprovedQuantitiesCommand command, CancellationToken ct)
    {
        await EnsureIndexesAsync(ct);
        var marker = await context.Migrations.Find(d => d.Id == MigrationK1.DocumentId).FirstOrDefaultAsync(ct);
        if (marker is null)
        {
            await context.Migrations.UpdateOneAsync(d => d.Id == MigrationK1.DocumentId,
                Builders<SafetyStockMigrationDocument>.Update
                    .SetOnInsert(d => d.State, MigrationK1.Running)
                    .SetOnInsert(d => d.StartedAtUtc, _clock.GetUtcNow().UtcDateTime),
                new UpdateOptions { IsUpsert = true }, ct);
            marker = await context.Migrations.Find(d => d.Id == MigrationK1.DocumentId).FirstAsync(ct);
        }

        if (marker.State == MigrationK1.Completed)
        {
            long cleared = 0;
            var open = await context.MigrationHolds.Find(h => h.ClearedAtUtc == null).ToListAsync(ct);
            foreach (var hold in open)
            {
                var outcome = await ConvertSeriesAsync(new(hold.TenantId, hold.LegalEntityId, hold.SkuId,
                    hold.WarehouseId), hold.Records.Select(r => r.QuantityId).ToList(), hold.Id, marker.StartedAtUtc, ct);
                cleared += outcome.Converted;
            }
            if (cleared > 0)
                await MarkCompletedAsync(MigrationK1.Completed, cleared, ct);
            return await ReadMigrationStatusAsync(ct);
        }

        var keys = await context.ManualQuantities
            .Find(q => q.State == ManualQuantityStates.Approved && !q.IsDeleted)
            .Project(q => new { q.TenantId, q.LegalEntityId, q.SkuId, q.WarehouseId })
            .ToListAsync(ct);
        long converted = 0;
        var complete = true;
        foreach (var key in keys.Distinct())
        {
            var series = new MigrationSeries(key.TenantId, key.LegalEntityId, key.SkuId, key.WarehouseId);
            var openHold = await context.MigrationHolds.Find(OpenHoldFilter(series)).FirstOrDefaultAsync(ct);
            var outcome = await ConvertSeriesAsync(series, null, openHold?.Id, marker.StartedAtUtc, ct);
            converted += outcome.Converted;
            if (outcome.Held is { Count: > 0 } && openHold is null &&
                !await WriteHoldAsync(series, outcome.Held, outcome.ReasonCode, ct))
                complete = false;
        }

        if (complete)
            await MarkCompletedAsync(MigrationK1.Running, converted, ct);
        return await ReadMigrationStatusAsync(ct);
    }

    public async Task<MigrationK1Result> ReadMigrationStatusAsync(CancellationToken ct)
    {
        try
        {
            var marker = await context.Migrations.Find(d => d.Id == MigrationK1.DocumentId).FirstOrDefaultAsync(ct);
            if (marker is null || marker.State != MigrationK1.Completed)
                return new(MigrationK1Health.NotCompleted, marker?.ConvertedCount ?? 0, 0, 0);
            var open = await context.MigrationHolds.Find(h => h.ClearedAtUtc == null).ToListAsync(ct);
            return new(open.Count == 0 ? MigrationK1Health.Completed : MigrationK1Health.CompletedWithHeldSeries,
                marker.ConvertedCount, open.Count, open.Sum(h => h.Records.Count));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception) { return new(MigrationK1Health.NotCompleted, 0, 0, 0); }
    }

    private sealed record MigrationSeries(string TenantId, string LegalEntityId, string SkuId, string WarehouseId);

    private sealed record SeriesOutcome(long Converted, IReadOnlyList<ManualQuantityDocument>? Held, string ReasonCode);

    /// <summary>
    /// Converts the series' r1 <c>Approved</c> records whose approval row predates <paramref name="startedAtUtc"/> in ONE
    /// transaction, each with its <c>-activated-by-migration</c> row; an open hold of the series closes in the same
    /// transaction. Integrity is the r1 read rule without <c>policy.CurrentRevisionId == revision.Id</c> (S-7 A). Any
    /// breach, r1-forbidden overlap or unexpected error rolls the series back and returns its records to be held.
    /// </summary>
    private async Task<SeriesOutcome> ConvertSeriesAsync(MigrationSeries series, IReadOnlyCollection<string>? onlyIds,
        string? openHoldId, DateTime startedAtUtc, CancellationToken ct)
    {
        var candidates = new List<ManualQuantityDocument>();
        using var session = await context.Client.StartSessionAsync(cancellationToken: ct);
        session.StartTransaction(new TransactionOptions(readConcern: ReadConcern.Snapshot,
            writeConcern: WriteConcern.WMajority, readPreference: ReadPreference.Primary));
        try
        {
            var filter = Builders<ManualQuantityDocument>.Filter.Where(q => q.TenantId == series.TenantId &&
                q.LegalEntityId == series.LegalEntityId && q.SkuId == series.SkuId &&
                q.WarehouseId == series.WarehouseId && q.State == ManualQuantityStates.Approved && !q.IsDeleted);
            if (onlyIds is not null)
                filter &= Builders<ManualQuantityDocument>.Filter.In(q => q.Id, onlyIds);
            var approved = await context.ManualQuantities.Find(session, filter).ToListAsync(ct);
            var trails = new Dictionary<string, List<PolicyAuditDocument>>(StringComparer.Ordinal);
            string? reason = null;
            foreach (var quantity in approved)
            {
                var trail = await TrailAsync(session, quantity, ct);
                var approval = trail.Where(a => a.Operation == ApprovedRow)
                    .Select(a => (DateTime?)a.OccurredAtUtc).FirstOrDefault();
                if (approval is not null && approval.Value >= startedAtUtc)
                    continue; // approved after the migration started: it waits for an activation command (§23.3)
                candidates.Add(quantity);
                trails[quantity.Id] = trail;
                if (approval is null) reason = "trail-integrity";
            }
            if (candidates.Count == 0)
            {
                await session.AbortTransactionAsync(ct);
                return new(0, null, string.Empty);
            }

            foreach (var quantity in candidates)
            {
                if (reason is not null) break;
                var policy = await context.Policies.Find(session, Builders<PolicyDocument>.Filter.Where(p =>
                    p.Id == quantity.PolicyId && p.TenantId == quantity.TenantId &&
                    p.LegalEntityId == quantity.LegalEntityId && !p.IsDeleted)).FirstOrDefaultAsync(ct);
                var revision = await context.Revisions.Find(session, Builders<PolicyRevisionDocument>.Filter.Where(r =>
                    r.Id == quantity.PolicyRevisionId && r.PolicyId == quantity.PolicyId &&
                    r.TenantId == quantity.TenantId && r.LegalEntityId == quantity.LegalEntityId &&
                    !r.IsDeleted)).FirstOrDefaultAsync(ct);
                if (policy is null || revision is null || revision.State != ManualQuantityStates.Approved ||
                    policy.SkuId != quantity.SkuId || policy.WarehouseId != quantity.WarehouseId ||
                    revision.SkuId != quantity.SkuId || revision.WarehouseId != quantity.WarehouseId ||
                    !ApprovedTrailIntact(quantity, trails[quantity.Id]) ||
                    !await HasPolicyApprovalAsync(session, revision, ct))
                    reason = "trail-integrity";
            }

            if (reason is null)
            {
                var active = await context.ManualQuantities.Find(session, Builders<ManualQuantityDocument>.Filter.Where(q =>
                    q.TenantId == series.TenantId && q.LegalEntityId == series.LegalEntityId &&
                    q.SkuId == series.SkuId && q.WarehouseId == series.WarehouseId &&
                    q.State == ManualQuantityStates.Active && !q.IsDeleted)).ToListAsync(ct);
                var ranges = candidates.Concat(active).ToList();
                if (ranges.Any(a => ranges.Any(b => !ReferenceEquals(a, b) &&
                        a.EffectiveFromUtc <= b.EffectiveUntilUtc && a.EffectiveUntilUtc >= b.EffectiveFromUtc)))
                    reason = "r1-overlap";
            }

            if (reason is not null)
            {
                await session.AbortTransactionAsync(ct);
                return new(0, candidates, reason);
            }

            var now = _clock.GetUtcNow().UtcDateTime;
            foreach (var quantity in candidates)
            {
                var previousVersion = quantity.Version;
                quantity.State = ManualQuantityStates.Active;
                quantity.Version = previousVersion + 1;
                quantity.ActivatedBy = MigrationK1.SystemActor;
                quantity.ActivatedAtUtc = now;
                quantity.ActivationSource = ManualQuantityActivationSources.MigrationK1;
                var updated = await context.ManualQuantities.UpdateOneAsync(session,
                    Builders<ManualQuantityDocument>.Filter.Where(q => q.Id == quantity.Id &&
                        q.TenantId == series.TenantId && q.LegalEntityId == series.LegalEntityId &&
                        q.Version == previousVersion && q.State == ManualQuantityStates.Approved && !q.IsDeleted),
                    Builders<ManualQuantityDocument>.Update.Set(q => q.State, quantity.State)
                        .Set(q => q.Version, quantity.Version).Set(q => q.ActivatedBy, quantity.ActivatedBy)
                        .Set(q => q.ActivatedAtUtc, quantity.ActivatedAtUtc)
                        .Set(q => q.ActivationSource, quantity.ActivationSource)
                        .Set(q => q.UpdatedAtUtc, now), cancellationToken: ct);
                if (updated.MatchedCount != 1)
                    throw new InvalidOperationException("The record changed while its series was migrating.");
                await audit.AppendAsync(session, ActivationRow(quantity, quantity.PolicyId, MigrationK1.SystemActor,
                    MigratedRow, ManualQuantityActivationSources.MigrationK1, previousVersion, now,
                    MigrationK1.DocumentId), ct);
            }
            if (openHoldId is not null)
            {
                var closed = await context.MigrationHolds.UpdateOneAsync(session,
                    Builders<ManualQuantityMigrationHoldDocument>.Filter.Where(h => h.Id == openHoldId &&
                        h.TenantId == series.TenantId && h.LegalEntityId == series.LegalEntityId &&
                        h.ClearedAtUtc == null),
                    Builders<ManualQuantityMigrationHoldDocument>.Update.Set(h => h.ClearedAtUtc, now),
                    cancellationToken: ct);
                if (closed.MatchedCount != 1)
                    throw new InvalidOperationException("The series hold changed while its series was migrating.");
            }
            await session.CommitTransactionAsync(ct);
            return new(candidates.Count, null, string.Empty);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception)
        {
            if (session.IsInTransaction) await session.AbortTransactionAsync(CancellationToken.None);
            return new(0, candidates, "unexpected-error");
        }
    }

    /// <summary>§23.3 hold: its own transaction — the hold document and the <c>migration-k1-series-held</c> row together.</summary>
    private async Task<bool> WriteHoldAsync(MigrationSeries series, IReadOnlyList<ManualQuantityDocument> records,
        string reasonCode, CancellationToken ct)
    {
        try
        {
            using var session = await context.Client.StartSessionAsync(cancellationToken: ct);
            session.StartTransaction(new TransactionOptions(readConcern: ReadConcern.Snapshot,
                writeConcern: WriteConcern.WMajority, readPreference: ReadPreference.Primary));
            try
            {
                var now = _clock.GetUtcNow().UtcDateTime;
                var hold = new ManualQuantityMigrationHoldDocument
                {
                    Id = Guid.NewGuid().ToString("D"), TenantId = series.TenantId,
                    LegalEntityId = series.LegalEntityId, SkuId = series.SkuId, WarehouseId = series.WarehouseId,
                    Records = records.Select(r => new HeldQuantityRange
                    {
                        QuantityId = r.Id, EffectiveFromUtc = r.EffectiveFromUtc, EffectiveUntilUtc = r.EffectiveUntilUtc
                    }).ToList(),
                    ReasonCode = reasonCode, CreatedAtUtc = now
                };
                await context.MigrationHolds.InsertOneAsync(session, hold, cancellationToken: ct);
                await audit.AppendAsync(session, new PolicyAuditDocument
                {
                    Id = Guid.NewGuid().ToString("D"), TenantId = series.TenantId,
                    LegalEntityId = series.LegalEntityId, PolicyId = records[0].PolicyId, RevisionId = hold.Id,
                    ActorId = MigrationK1.SystemActor, Operation = SeriesHeldRow,
                    BeforeState = ManualQuantityStates.Approved, AfterState = "Held",
                    SkuId = series.SkuId, WarehouseId = series.WarehouseId,
                    SubjectIds = hold.Records.Select(r => r.QuantityId).ToList(), ReasonCode = reasonCode,
                    OccurredAtUtc = now, CorrelationId = MigrationK1.DocumentId
                }, ct);
                await session.CommitTransactionAsync(ct);
                return true;
            }
            catch
            {
                if (session.IsInTransaction) await session.AbortTransactionAsync(CancellationToken.None);
                throw;
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception) { return false; }
    }

    private async Task MarkCompletedAsync(string fromState, long converted, CancellationToken ct)
    {
        var open = await context.MigrationHolds.Find(h => h.ClearedAtUtc == null).ToListAsync(ct);
        var update = Builders<SafetyStockMigrationDocument>.Update.Inc(d => d.ConvertedCount, converted)
            .Set(d => d.HeldSeriesCount, open.Count).Set(d => d.HeldRecordCount, open.Sum(h => h.Records.Count));
        if (fromState == MigrationK1.Running)
            update = update.Set(d => d.State, MigrationK1.Completed)
                .Set(d => d.CompletedAtUtc, _clock.GetUtcNow().UtcDateTime);
        await context.Migrations.UpdateOneAsync(d => d.Id == MigrationK1.DocumentId && d.State == fromState, update,
            cancellationToken: ct);
    }

    private static FilterDefinition<ManualQuantityMigrationHoldDocument> OpenHoldFilter(MigrationSeries series) =>
        Builders<ManualQuantityMigrationHoldDocument>.Filter.Where(h => h.TenantId == series.TenantId &&
            h.LegalEntityId == series.LegalEntityId && h.SkuId == series.SkuId &&
            h.WarehouseId == series.WarehouseId && h.ClearedAtUtc == null);

    private async Task<bool> MigrationCompletedAsync(IClientSessionHandle session, CancellationToken ct)
    {
        var marker = await context.Migrations.Find(session, Builders<SafetyStockMigrationDocument>.Filter.Eq(
            d => d.Id, MigrationK1.DocumentId)).FirstOrDefaultAsync(ct);
        return marker?.State == MigrationK1.Completed;
    }

    private Task<List<PolicyAuditDocument>> TrailAsync(IClientSessionHandle session, ManualQuantityDocument quantity,
        CancellationToken ct) =>
        context.Audit.Find(session, Builders<PolicyAuditDocument>.Filter.Where(a => a.TenantId == quantity.TenantId &&
                a.LegalEntityId == quantity.LegalEntityId && a.PolicyId == quantity.PolicyId &&
                a.RevisionId == quantity.Id && a.Operation.StartsWith("safety-stock.manual-quantity-")))
            .ToListAsync(ct);

    /// <summary>The r1 integrity rule of an Approved record: Version 3 and exactly the create / submit / approve rows.</summary>
    private static bool ApprovedTrailIntact(ManualQuantityDocument quantity, IReadOnlyList<PolicyAuditDocument> records) =>
        quantity.Version == 3 && records.Count == 3 && R1RowsIntact(quantity, records);

    /// <summary>
    /// §23.7 integrity of an Active record: Version 4 and four rows — the r1 three plus the activation row. A command
    /// activation also needs <c>ActivatedBy != ReviewedBy</c> (§23.5); a migration row is the system actor's.
    /// </summary>
    private static bool ActiveTrailIntact(ManualQuantityDocument quantity, IReadOnlyList<PolicyAuditDocument> records) =>
        quantity.Version == 4 && records.Count == 4 && R1RowsIntact(quantity, records) &&
        quantity.ActivatedBy is not null && quantity.ActivatedAtUtc is not null &&
        (quantity.ActivationSource == ManualQuantityActivationSources.Command &&
         quantity.ActivatedBy != quantity.ReviewedBy && ActivationRowIntact(quantity, records, ActivatedRow) ||
         quantity.ActivationSource == ManualQuantityActivationSources.MigrationK1 &&
         quantity.ActivatedBy == MigrationK1.SystemActor && ActivationRowIntact(quantity, records, MigratedRow));

    private static bool R1RowsIntact(ManualQuantityDocument quantity, IReadOnlyList<PolicyAuditDocument> records) =>
        quantity.Quantity >= 0 && quantity.SubmittedBy is not null && quantity.ReviewedBy is not null &&
        quantity.ReviewedBy != quantity.PreparedBy && quantity.ReviewedBy != quantity.SubmittedBy &&
        records.Any(a => a.Operation == CreatedRow && a.ActorId == quantity.PreparedBy &&
            a.AfterState == ManualQuantityStates.Draft && a.Reason == quantity.Reason &&
            a.Quantity == quantity.Quantity && a.BaseUomId == quantity.BaseUomId &&
            a.EffectiveFromUtc == quantity.EffectiveFromUtc && a.EffectiveUntilUtc == quantity.EffectiveUntilUtc) &&
        records.Any(a => a.Operation == SubmittedRow && a.ActorId == quantity.SubmittedBy &&
            a.BeforeState == ManualQuantityStates.Draft && a.AfterState == ManualQuantityStates.InReview) &&
        records.Any(a => a.Operation == ApprovedRow && a.ActorId == quantity.ReviewedBy &&
            a.BeforeState == ManualQuantityStates.InReview && a.AfterState == ManualQuantityStates.Approved);

    private static bool ActivationRowIntact(ManualQuantityDocument quantity, IReadOnlyList<PolicyAuditDocument> records,
        string operation) =>
        records.Any(a => a.Operation == operation && a.ActorId == quantity.ActivatedBy &&
            a.BeforeState == ManualQuantityStates.Approved && a.AfterState == ManualQuantityStates.Active &&
            a.Quantity == quantity.Quantity && a.BaseUomId == quantity.BaseUomId &&
            a.EffectiveFromUtc == quantity.EffectiveFromUtc && a.EffectiveUntilUtc == quantity.EffectiveUntilUtc);

    private static PolicyAuditDocument ActivationRow(ManualQuantityDocument quantity, string policyId, string actor,
        string operation, string source, long previousVersion, DateTime now, string correlation) => new()
    {
        Id = Guid.NewGuid().ToString("D"), TenantId = quantity.TenantId, LegalEntityId = quantity.LegalEntityId,
        PolicyId = policyId, RevisionId = quantity.Id, ActorId = actor, Operation = operation,
        BeforeState = ManualQuantityStates.Approved, AfterState = ManualQuantityStates.Active,
        Quantity = quantity.Quantity, BaseUomId = quantity.BaseUomId,
        EffectiveFromUtc = quantity.EffectiveFromUtc, EffectiveUntilUtc = quantity.EffectiveUntilUtc,
        ActivationSource = source, PreviousVersion = previousVersion, NextVersion = previousVersion + 1,
        OccurredAtUtc = now, CorrelationId = correlation
    };

    private async Task EnsureIndexesAsync(CancellationToken ct)
    {
        await context.ManualQuantityReceipts.Indexes.CreateOneAsync(new CreateIndexModel<ManualQuantityReceiptDocument>(
            Builders<ManualQuantityReceiptDocument>.IndexKeys.Ascending(r => r.TenantId)
                .Ascending(r => r.ActorId).Ascending(r => r.IdempotencyKey),
            new CreateIndexOptions { Unique = true }), cancellationToken: ct);
        await context.ManualQuantities.Indexes.CreateOneAsync(new CreateIndexModel<ManualQuantityDocument>(
            Builders<ManualQuantityDocument>.IndexKeys.Ascending(q => q.TenantId)
                .Ascending(q => q.LegalEntityId).Ascending(q => q.SkuId)
                .Ascending(q => q.WarehouseId).Ascending(q => q.EffectiveFromUtc)),
            cancellationToken: ct);
        await context.MigrationHolds.Indexes.CreateOneAsync(new CreateIndexModel<ManualQuantityMigrationHoldDocument>(
            Builders<ManualQuantityMigrationHoldDocument>.IndexKeys.Ascending(h => h.TenantId)
                .Ascending(h => h.LegalEntityId).Ascending(h => h.SkuId).Ascending(h => h.WarehouseId)),
            cancellationToken: ct);
    }

    private async Task<bool> HasPolicyApprovalAsync(IClientSessionHandle session,
        PolicyRevisionDocument revision, CancellationToken ct)
    {
        if (revision.DecisionBy is null || revision.MaterialContributors.Contains(revision.DecisionBy))
            return false;
        var approval = Builders<PolicyAuditDocument>.Filter.Where(a =>
            a.TenantId == revision.TenantId && a.LegalEntityId == revision.LegalEntityId &&
            a.PolicyId == revision.PolicyId && a.RevisionId == revision.Id &&
            a.Operation == "Approve" && a.AfterState == "Approved" &&
            a.ActorId == revision.DecisionBy);
        return await context.Audit.Find(session, approval).AnyAsync(ct);
    }

    private static FilterDefinition<ManualQuantityDocument> QuantityFilter(Guid tenant, Guid company) =>
        Builders<ManualQuantityDocument>.Filter.Where(q => q.TenantId == tenant.ToString("D") &&
            q.LegalEntityId == company.ToString("D") && !q.IsDeleted);

    private static FilterDefinition<ManualQuantityReceiptDocument> ReceiptFilter(Guid tenant, Guid actor, string key) =>
        Builders<ManualQuantityReceiptDocument>.Filter.Where(r => r.TenantId == tenant.ToString("D") &&
            r.ActorId == actor.ToString("D") && r.IdempotencyKey == key);

    private static string Fingerprint(ManualQuantityCommand command) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(command with { IdempotencyKey = string.Empty }))));

    private static string Fingerprint(ActivateManualQuantityCommand command) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            "activate:" + JsonSerializer.Serialize(command with { IdempotencyKey = string.Empty }))));

    private static ManualQuantityReceiptDocument NewReceipt(Guid tenant, Guid actor, string key, string fingerprint,
        ManualQuantityDocument quantity, string outcome) => new()
    {
        Id = Guid.NewGuid().ToString("D"), TenantId = tenant.ToString("D"),
        ActorId = actor.ToString("D"), IdempotencyKey = key,
        Fingerprint = fingerprint, QuantityId = quantity.Id, PolicyId = quantity.PolicyId,
        PolicyRevisionId = quantity.PolicyRevisionId, Quantity = quantity.Quantity, BaseUomId = quantity.BaseUomId,
        EffectiveFromUtc = quantity.EffectiveFromUtc, EffectiveUntilUtc = quantity.EffectiveUntilUtc,
        State = quantity.State, Version = quantity.Version, Outcome = outcome
    };

    private static ManualQuantityReceipt Receipt(ManualQuantityDocument value) => new(
        Guid.Parse(value.Id), Guid.Parse(value.PolicyId), Guid.Parse(value.PolicyRevisionId),
        value.Quantity, value.BaseUomId, DateOnly.FromDateTime(value.EffectiveFromUtc),
        DateOnly.FromDateTime(value.EffectiveUntilUtc), value.State, value.Version);

    private static ManualQuantityReceipt Receipt(ManualQuantityReceiptDocument value) => new(
        Guid.Parse(value.QuantityId), Guid.Parse(value.PolicyId), Guid.Parse(value.PolicyRevisionId),
        value.Quantity, value.BaseUomId, DateOnly.FromDateTime(value.EffectiveFromUtc),
        DateOnly.FromDateTime(value.EffectiveUntilUtc), value.State, value.Version);

    private static async Task<ManualQuantityResult> AbortAsync(IClientSessionHandle session,
        ManualQuantityStatus status, CancellationToken ct)
    {
        await session.AbortTransactionAsync(ct);
        return new(status);
    }
}
