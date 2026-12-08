using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Common.Services;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Persistence.Repositories;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.AuthService.Persistence.Seed;

/// <summary>
/// The Mongo side of <see cref="BaselineGrantRetraction"/>: a one-time, audited clean-up of ONE widening
/// (<see cref="BaselineGrantRetraction.Definition"/> — Q358: <see cref="Q358ShipmentGrantRetraction"/>, G7:
/// <see cref="G7SandopCapacityGrantRetraction"/>, q10a: <see cref="Q10aViewerOutboundReadRetraction"/>), run only when that
/// definition's <c>…Retraction:Mode</c> says so (default Off). (The file keeps its Q358 name: the closed writer inventory
/// lists its calls by path.)
///
/// <para>⚠ AN AUTHORITY WRITER. <see cref="BaselineGrantRetraction.Mode.DryRun"/> writes NOTHING and reports the plan;
/// <see cref="BaselineGrantRetraction.Mode.Apply"/> changes only candidate grants (<see cref="BaselineGrantRetraction.IsCandidate"/>)
/// of the definition's keys on the tenant system role the definition names (Admin for Q358 / G7, Viewer for q10a).</para>
///
/// <para><b>Audit first (AUD-001, K2 fail-closed).</b> Each change writes its audit row (deterministic id) BEFORE the grant
/// is touched: a write of the row that fails (other than "already there") fails the tenant and the grant is not touched;
/// a row that is already there is the record of this same decision by an earlier, interrupted run. The grant change itself
/// is conditional — only a
/// grant that is STILL live and STILL a candidate source changes — so a repeated run, or a second instance, changes nothing
/// twice. A row written for a change that then did not happen (an administrator, or another writer, changed the grant in
/// between) is withdrawn by a <c>…_not_applied</c> row of its own.</para>
///
/// <para><b>Lifetime audit (q10a, <see cref="BaselineGrantRetraction.AuditScheme.RowLifetime"/>; design record 02).</b> The
/// ids are the depot path's (<see cref="PutawayPickingPackingAuditIds"/>: lifetime <c>(Id, AssignedAt)</c> and generation),
/// shared with DL-1 so one deletion gets one "revoked" record whichever path writes first. The "revoked" record (and a K-D
/// repair) goes through <see cref="IRoleAuditRecorder.RecordOnceAsync"/> — local certain, Platform forward best effort, only
/// by the call that wrote it (owner decisions 11, D-6); no "granted" record is written (D-4/1). The soft delete's filter is
/// bound to the read lifetime and to the definition's candidate sources only. A withdrawal is local only. After the plan,
/// in every tenant that has the role: K-C (a live row's latest not-withdrawn "revoked" record of THIS lifetime is
/// withdrawn), then K-D (a withdrawn record whose row's lifetime ended is repaired by the next generation).</para>
///
/// <para><b>Soft delete.</b> A revoked grant is marked <c>IsDeleted</c> with <c>DeletedAt</c> (and
/// <c>UpdatedAt</c>/<c>UpdatedBy</c>). Granting it again later — the tenant buys the module — revives that document and
/// clears <c>DeletedAt</c> (<see cref="RolePermissionRepository.AssignAsync"/>), because the unique (role, permission,
/// tenant) index still holds it.</para>
///
/// <para><b>Unknown entitlement → nothing.</b> A tenant whose entitlement cannot be read authoritatively is skipped and
/// reported; it is looked at again on the next run (<see cref="BaselineGrantRetraction.Policy.EntitlementAware"/> only;
/// <see cref="BaselineGrantRetraction.Policy.AlwaysRevoke"/> never reads it).</para>
/// </summary>
public static class Q358ShipmentGrantRetractionRunner
{
    private const string SystemUser = "system";
    public const string NotAppliedEventName = "role_permission_retraction_not_applied";

    /// <summary>The depot path's generation bound (DL-1's <c>MaxRevocationGenerations</c>).</summary>
    private const int MaxRevocationGenerations = 1024;

    /// <summary>The named points of a <see cref="BaselineGrantRetraction.AuditScheme.RowLifetime"/> run at which the test
    /// seam <c>pointHook</c> is called (design record 02, D-7).</summary>
    public enum Point
    {
        /// <summary>The grant is planned; its "revoked" record is not written yet.</summary>
        AfterPlan,

        /// <summary>The "revoked" record is written; the grant is not touched yet.</summary>
        AfterAudit,

        /// <summary>The grant is soft-deleted; the quick check has not run yet.</summary>
        AfterDelete
    }

    /// <summary>What one run decided and did. <paramref name="Planned"/> is the full plan (also in DryRun).
    /// <paramref name="Withdrawn"/>: lifetime withdrawals written (plan + K-C); <paramref name="Repaired"/>: K-D repairs.</summary>
    public sealed record Result(
        BaselineGrantRetraction.Mode Mode,
        int RolesScanned,
        int Converted,
        int SoftDeleted,
        int NotApplied,
        IReadOnlyList<BaselineGrantRetraction.Planned> Planned,
        IReadOnlyList<Guid> UnknownTenants,
        IReadOnlyList<Guid> FailedTenants,
        int Withdrawn = 0,
        int Repaired = 0)
    {
        public bool Clean => UnknownTenants.Count == 0 && FailedTenants.Count == 0;
    }

    private sealed class Tally
    {
        public int Withdrawn;
        public int Repaired;
    }

    /// <param name="readEntitlement">The tenant's entitled module codes, or null when they cannot be read authoritatively.
    /// Never called under <see cref="BaselineGrantRetraction.Policy.AlwaysRevoke"/>.</param>
    /// <param name="hook">Test seam: called after a change's audit row is written and before the grant is touched.</param>
    /// <param name="recorder">The role audit recorder; required to Apply a
    /// <see cref="BaselineGrantRetraction.AuditScheme.RowLifetime"/> definition (the run throws without it), unused otherwise.</param>
    /// <param name="pointHook">Test seam (RowLifetime only): called at each <see cref="Point"/>.</param>
    /// <param name="candidateOverride">Test seam: replaces <see cref="BaselineGrantRetraction.IsCandidate"/> in the plan and in
    /// the tenant skip ONLY — never in the soft delete's filter, K-C or K-D. Null in production.</param>
    public static async Task<Result> RunAsync(
        IMongoDatabase database,
        BaselineGrantRetraction.Definition definition,
        BaselineGrantRetraction.Mode mode,
        Func<Guid, CancellationToken, Task<IReadOnlyCollection<string>?>> readEntitlement,
        ILogger logger,
        CancellationToken ct = default,
        Func<BaselineGrantRetraction.Planned, Task>? hook = null,
        IRoleAuditRecorder? recorder = null,
        Func<Point, BaselineGrantRetraction.Planned, Task>? pointHook = null,
        Func<BaselineGrantRetraction.Definition, BaselineGrantRetraction.Grant, bool>? candidateOverride = null)
    {
        if (mode == BaselineGrantRetraction.Mode.Off)
            return new Result(mode, 0, 0, 0, 0, [], [], []);

        var lifetime = definition.Audit == BaselineGrantRetraction.AuditScheme.RowLifetime;
        if (lifetime && mode == BaselineGrantRetraction.Mode.Apply && recorder is null)
            throw new InvalidOperationException($"The {definition.Name} retraction cannot Apply without the role audit recorder: no deletion without its forwarded record.");
        var candidate = candidateOverride ?? BaselineGrantRetraction.IsCandidate;
        var alwaysRevoke = definition.RetractionPolicy == BaselineGrantRetraction.Policy.AlwaysRevoke;

        var permissions = (await database.GetCollection<Permission>("permissions")
                .Find(Builders<Permission>.Filter.In(p => p.Key, definition.AllKeys)
                      & Builders<Permission>.Filter.Eq(p => p.IsDeleted, false))
                .ToListAsync(ct))
            .ToDictionary(p => p.Id, p => p.Key);

        // The definition's tenant role only: the system role of that name of a real tenant. Other roles: never.
        var targetRoles = await database.GetCollection<Role>("roles")
            .Find(Builders<Role>.Filter.Eq(r => r.Name, definition.TargetRoleName)
                  & Builders<Role>.Filter.Eq(r => r.IsSystem, true)
                  & Builders<Role>.Filter.Eq(r => r.IsDeleted, false)
                  & Builders<Role>.Filter.Ne(r => r.TenantId, Guid.Empty))
            .ToListAsync(ct);
        if (permissions.Count == 0 || targetRoles.Count == 0)
            return new Result(mode, targetRoles.Count, 0, 0, 0, [], [], []);

        var rpCol = database.GetCollection<RolePermission>("rolePermissions");
        // Source is filtered in memory: a legacy document without GrantSource reads as System (the entity's default).
        var grants = (await rpCol
                .Find(Builders<RolePermission>.Filter.In(rp => rp.RoleId, targetRoles.Select(r => r.Id))
                      & Builders<RolePermission>.Filter.In(rp => rp.PermissionId, permissions.Keys)
                      & Builders<RolePermission>.Filter.Eq(rp => rp.IsDeleted, false))
                .ToListAsync(ct))
            .Select(rp => ToGrant(rp, permissions))
            .ToList();

        var roleTenant = targetRoles.ToDictionary(r => r.Id, r => r.TenantId);
        var auditCol = database.GetCollection<AuthAuditLog>("authAuditLogs");
        var audit = new AuthAuditService(database);
        var versions = new RoleAssignmentVersionRepository(database);
        var planned = new List<BaselineGrantRetraction.Planned>();
        var unknown = new List<Guid>();
        var failed = new List<Guid>();
        var tally = new Tally();
        int converted = 0, softDeleted = 0, notApplied = 0;

        // A grant whose tenant differs from its role's is not this rule's to decide (and is reported, not touched).
        foreach (var stray in grants.Where(g => roleTenant[g.RoleId] != g.TenantId))
        {
            logger.LogError("{Retraction} retraction skips grant {GrantId}: its tenant {TenantId} is not its role's.", definition.Name, stray.GrantId, stray.TenantId);
        }

        // D-5: a lifetime Apply also completes (K-C, K-D) every tenant that has the role, live rows or not.
        var complete = lifetime && mode == BaselineGrantRetraction.Mode.Apply;
        var byTenant = grants.Where(g => roleTenant[g.RoleId] == g.TenantId)
            .GroupBy(g => g.TenantId)
            .ToDictionary(g => g.Key, g => g.ToList());
        var rolesOfTenant = targetRoles.GroupBy(r => r.TenantId).ToDictionary(g => g.Key, g => (IReadOnlyCollection<Guid>)g.Select(r => r.Id).ToList());
        IEnumerable<Guid> visited = complete ? rolesOfTenant.Keys : byTenant.Keys;
        var tenantIds = visited.OrderBy(id => id).ToList();

        foreach (var tenantId in tenantIds)
        {
            var tenant = byTenant.GetValueOrDefault(tenantId) ?? [];
            var hasCandidate = tenant.Any(g => candidate(definition, g));
            if (!hasCandidate && !complete) continue; // nothing to decide: no entitlement read
            try
            {
                IReadOnlyList<BaselineGrantRetraction.Planned> plan = [];
                if (hasCandidate)
                {
                    var entitled = alwaysRevoke ? null : await readEntitlement(tenantId, ct);
                    plan = BaselineGrantRetraction.Plan(definition, tenant, entitled, candidateOverride);
                    planned.AddRange(plan);
                    if (!alwaysRevoke && entitled is null)
                    {
                        unknown.Add(tenantId);
                        logger.LogWarning("{Retraction} retraction skips tenant {TenantId}: its entitlement could not be read; {Count} grant(s) left as they are.",
                            definition.Name, tenantId, plan.Count);
                        continue;
                    }

                    foreach (var item in plan)
                    {
                        logger.LogInformation("{Retraction} retraction {Mode}: tenant {TenantId}, role {RoleId}, key {PermissionKey} → {Action}.",
                            definition.Name, mode, item.Grant.TenantId, item.Grant.RoleId, item.Grant.PermissionKey, item.Action);
                    }
                }

                if (mode != BaselineGrantRetraction.Mode.Apply) continue;

                var changedAny = false;
                try
                {
                    foreach (var item in plan)
                    {
                        Guid auditId;
                        bool ownRow;
                        var generation = 0;
                        if (lifetime)
                        {
                            if (pointHook is not null) await pointHook(Point.AfterPlan, item);
                            // D-4/2: the lowest generation that is absent or not withdrawn — an earlier interrupted run's
                            // record is reused (false: not written again, not forwarded again).
                            generation = await SelectGenerationAsync(audit, item.Grant, ct);
                            auditId = RevokedId(item.Grant.GrantId, item.Grant.AssignedAt, generation);
                            ownRow = await RecordRevokedAsync(recorder!, auditId, item.Grant.TenantId, item.Grant.RoleId,
                                RevokedBody(definition, item.Grant.RoleId, item.Grant.PermissionId, item.Grant.PermissionKey, item.Grant.GrantId,
                                    item.Grant.AssignedAt, generation, recordedLate: false, Before(item.Grant.Source, item.Grant.SourceModuleCode)), ct);
                            if (pointHook is not null) await pointHook(Point.AfterAudit, item);
                        }
                        else
                        {
                            auditId = BaselineGrantRetraction.AuditId(definition, item.Grant.TenantId, item.Grant.RoleId, item.Grant.PermissionKey, item.Action);
                            ownRow = await InsertOnceAsync(auditCol, AuditRow(definition, item, auditId), ct);
                        }

                        if (hook is not null) await hook(item);

                        var filter = lifetime
                            ? LifetimeFilter(definition, item.Grant)
                            : Builders<RolePermission>.Filter.Eq(rp => rp.Id, item.Grant.GrantId)
                              & Builders<RolePermission>.Filter.Eq(rp => rp.IsDeleted, false)
                              & Builders<RolePermission>.Filter.Or(
                                  Builders<RolePermission>.Filter.Eq(rp => rp.GrantSource, GrantSource.System),
                                  Builders<RolePermission>.Filter.Exists(rp => rp.GrantSource, false));
                        var now = DateTimeOffset.UtcNow;
                        var update = item.Action == BaselineGrantRetraction.Action.ConvertToModule
                            ? Builders<RolePermission>.Update
                                .Set(rp => rp.GrantSource, GrantSource.Module)
                                .Set(rp => rp.SourceModuleCode, item.ModuleCode)
                            : Builders<RolePermission>.Update.Set(rp => rp.IsDeleted, true).Set(rp => rp.DeletedAt, now);
                        update = update.Set(rp => rp.UpdatedAt, now).Set(rp => rp.UpdatedBy, SystemUser);

                        var changed = await rpCol.UpdateOneAsync(filter, update, cancellationToken: ct);
                        if (changed.ModifiedCount == 1)
                        {
                            changedAny = true;
                            if (item.Action == BaselineGrantRetraction.Action.ConvertToModule) converted++; else softDeleted++;
                            if (lifetime)
                            {
                                if (pointHook is not null) await pointHook(Point.AfterDelete, item);
                                // D-4/4, the quick check: withdrawn meanwhile → the next generation, late.
                                if (await audit.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(auditId), tenantId, ct))
                                {
                                    await RecordRevokedAsync(recorder!, RevokedId(item.Grant.GrantId, item.Grant.AssignedAt, generation + 1),
                                        item.Grant.TenantId, item.Grant.RoleId,
                                        RevokedBody(definition, item.Grant.RoleId, item.Grant.PermissionId, item.Grant.PermissionKey, item.Grant.GrantId,
                                            item.Grant.AssignedAt, generation + 1, recordedLate: true, Before(item.Grant.Source, item.Grant.SourceModuleCode)), ct);
                                }
                            }

                            continue;
                        }

                        if (lifetime)
                        {
                            // D-4/5 (F-3): not deleted — the row is not re-read (no production path leaves it live in the
                            // same lifetime). Another run that deleted it holds a true record; only THIS call's record
                            // whose permission left the catalog is withdrawn, locally.
                            if (ownRow && await IsPermissionRemovedFromCatalogAsync(database, item.Grant.PermissionId, ct)
                                && await InsertOnceAsync(auditCol, WithdrawalRow(definition, item.Grant.TenantId, item.Grant.RoleId, item.Grant.PermissionId,
                                    item.Grant.PermissionKey, item.Grant.GrantId, item.Grant.AssignedAt, generation, auditId,
                                    Before(item.Grant.Source, item.Grant.SourceModuleCode), recordedLate: false), ct))
                            {
                                tally.Withdrawn++;
                            }

                            continue;
                        }

                        // Not changed: someone else did it first (a repeated run, a second instance) or an administrator
                        // changed the grant since it was read. Only a row THIS run wrote claims a change; withdraw it.
                        if (ownRow)
                        {
                            await InsertOnceAsync(auditCol, NotAppliedRow(definition, item, auditId), ct);
                            notApplied++;
                        }
                    }

                    if (complete)
                    {
                        var roleIds = rolesOfTenant[tenantId];
                        await WithdrawDanglingAsync(rpCol, auditCol, audit, definition, tenantId, roleIds, permissions, tally, ct);
                        await RepairWithdrawnAsync(rpCol, database, audit, recorder!, definition, tenantId, roleIds, permissions, tally, ct);
                    }
                }
                finally
                {
                    // Cached authorization snapshots of this tenant are invalidated (FU13) once its grants changed — also
                    // when a later step of the same tenant fails after a change (design record 02, D-4).
                    if (changedAny) await versions.IncrementAsync(tenantId, ct);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                failed.Add(tenantId);
                logger.LogError("{Retraction} retraction failed for tenant {TenantId}: {ExceptionType}. It is looked at again on the next run.",
                    definition.Name, tenantId, ex.GetType().FullName);
            }
        }

        return new Result(mode, targetRoles.Count, converted, softDeleted, notApplied, planned, unknown, failed, tally.Withdrawn, tally.Repaired);
    }

    private static BaselineGrantRetraction.Grant ToGrant(RolePermission rp, IReadOnlyDictionary<Guid, string> permissions)
        => new(rp.Id, rp.TenantId, rp.RoleId, rp.PermissionId, permissions[rp.PermissionId], rp.GrantSource, rp.SourceModuleCode, rp.AssignedAt);

    /// <summary>The one lifetime id of the runner (every Revoked / NotApplied id it builds goes through here).</summary>
    private static Guid RevokedId(Guid grantId, DateTime assignedAt, int generation)
        => PutawayPickingPackingAuditIds.Revoked(grantId, assignedAt, generation);

    /// <summary>
    /// D-4/3: the soft delete's filter — the read lifetime (<c>Id</c>, <c>TenantId</c>, live, <c>AssignedAt</c>) and a source
    /// condition built from the DEFINITION only, never from the value read: System (or no field), or Module whose source
    /// module matches the definition's code (escaped, anchored, case-insensitive). A wrong candidate decision can therefore
    /// never delete a Manual row or another module's row.
    /// </summary>
    private static FilterDefinition<RolePermission> LifetimeFilter(BaselineGrantRetraction.Definition definition, BaselineGrantRetraction.Grant grant)
    {
        var f = Builders<RolePermission>.Filter;
        var system = f.Or(f.Eq(rp => rp.GrantSource, GrantSource.System), f.Exists(rp => rp.GrantSource, false));
        var source = definition.CandidateModuleCode is { } code
            ? f.Or(system, f.And(
                f.Eq(rp => rp.GrantSource, GrantSource.Module),
                f.Regex(rp => rp.SourceModuleCode, new BsonRegularExpression("^" + Regex.Escape(code) + "$", "i"))))
            : system;
        return f.Eq(rp => rp.Id, grant.GrantId)
               & f.Eq(rp => rp.TenantId, grant.TenantId)
               & f.Eq(rp => rp.IsDeleted, false)
               & f.Eq(rp => rp.AssignedAt, grant.AssignedAt)
               & source;
    }

    private static async Task<int> SelectGenerationAsync(AuthAuditService audit, BaselineGrantRetraction.Grant grant, CancellationToken ct)
    {
        for (var generation = 0; generation < MaxRevocationGenerations; generation++)
        {
            var revokedId = RevokedId(grant.GrantId, grant.AssignedAt, generation);
            if (!await audit.ExistsAsync(revokedId, grant.TenantId, ct)
                || !await audit.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(revokedId), grant.TenantId, ct))
            {
                return generation;
            }
        }

        throw new InvalidOperationException("Retraction revocation generations exhausted for one grant lifetime.");
    }

    private static async Task<int> LatestGenerationAsync(AuthAuditService audit, Guid tenantId, Guid grantId, DateTime assignedAt, CancellationToken ct)
    {
        var generation = 0;
        while (generation < MaxRevocationGenerations && await audit.ExistsAsync(RevokedId(grantId, assignedAt, generation), tenantId, ct))
        {
            generation++;
        }

        return generation - 1;
    }

    /// <summary>
    /// D-5, K-C: after the plan, every LIVE row of the key on the tenant's role(s), whatever its source. A live row whose
    /// latest "revoked" record of THIS lifetime is not withdrawn holds a dangling record: it is withdrawn, late, locally.
    /// </summary>
    private static async Task WithdrawDanglingAsync(
        IMongoCollection<RolePermission> rpCol,
        IMongoCollection<AuthAuditLog> auditCol,
        AuthAuditService audit,
        BaselineGrantRetraction.Definition definition,
        Guid tenantId,
        IReadOnlyCollection<Guid> roleIds,
        IReadOnlyDictionary<Guid, string> permissions,
        Tally tally,
        CancellationToken ct)
    {
        var live = await rpCol
            .Find(Builders<RolePermission>.Filter.In(rp => rp.RoleId, roleIds)
                  & Builders<RolePermission>.Filter.In(rp => rp.PermissionId, permissions.Keys)
                  & Builders<RolePermission>.Filter.Eq(rp => rp.TenantId, tenantId)
                  & Builders<RolePermission>.Filter.Eq(rp => rp.IsDeleted, false))
            .ToListAsync(ct);
        foreach (var row in live.OrderBy(rp => rp.Id))
        {
            var latest = await LatestGenerationAsync(audit, tenantId, row.Id, row.AssignedAt, ct);
            if (latest < 0) continue;

            var revokedId = RevokedId(row.Id, row.AssignedAt, latest);
            if (await audit.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(revokedId), tenantId, ct)) continue;

            if (await InsertOnceAsync(auditCol, WithdrawalRow(definition, tenantId, row.RoleId, row.PermissionId, permissions[row.PermissionId],
                    row.Id, row.AssignedAt, latest, revokedId, Before(row.GrantSource, row.SourceModuleCode), recordedLate: true), ct))
            {
                tally.Withdrawn++;
            }
        }
    }

    /// <summary>
    /// D-5, K-D: from the tenant's withdrawals (any source — the depot sync's and this runner's share the ids), each
    /// withdrawn "revoked" record of the definition's permission on the tenant's role whose row's lifetime ended (no row,
    /// soft-deleted, or another <c>AssignedAt</c>) is repaired by the next generation through the recorder, unless the
    /// permission left the catalog. A withdrawal without the lifetime fields (Q358 / G7) is passed over.
    /// </summary>
    private static async Task RepairWithdrawnAsync(
        IMongoCollection<RolePermission> rpCol,
        IMongoDatabase database,
        AuthAuditService audit,
        IRoleAuditRecorder recorder,
        BaselineGrantRetraction.Definition definition,
        Guid tenantId,
        IReadOnlyCollection<Guid> roleIds,
        IReadOnlyDictionary<Guid, string> permissions,
        Tally tally,
        CancellationToken ct)
    {
        var withdrawals = await audit.ListByEventAsync(NotAppliedEventName, tenantId, ct);
        foreach (var withdrawal in withdrawals)
        {
            if (!TryReadWithdrawal(withdrawal.Metadata, out var body)) continue;
            if (!permissions.ContainsKey(body.PermissionId) || !roleIds.Contains(body.RoleId)) continue;
            if (body.Withdraws != RevokedId(body.GrantId, body.AssignedAt, body.Generation)) continue;

            var nextId = RevokedId(body.GrantId, body.AssignedAt, body.Generation + 1);
            if (await audit.ExistsAsync(nextId, tenantId, ct)) continue;

            var row = await rpCol
                .Find(Builders<RolePermission>.Filter.Eq(rp => rp.Id, body.GrantId)
                      & Builders<RolePermission>.Filter.Eq(rp => rp.TenantId, tenantId))
                .FirstOrDefaultAsync(ct);
            var lifetimeEnded = row is null
                                || row.IsDeleted
                                || PutawayPickingPackingAuditIds.Lifetime(row.AssignedAt) != PutawayPickingPackingAuditIds.Lifetime(body.AssignedAt);
            if (!lifetimeEnded || await IsPermissionRemovedFromCatalogAsync(database, body.PermissionId, ct)) continue;

            if (await RecordRevokedAsync(recorder, nextId, tenantId, body.RoleId,
                    RevokedBody(definition, body.RoleId, body.PermissionId, body.PermissionKey ?? permissions[body.PermissionId], body.GrantId,
                        body.AssignedAt, body.Generation + 1, recordedLate: true, body.Before), ct))
            {
                tally.Repaired++;
            }
        }
    }

    private static async Task<bool> IsPermissionRemovedFromCatalogAsync(IMongoDatabase database, Guid permissionId, CancellationToken ct)
    {
        var permission = await database.GetCollection<Permission>("permissions")
            .Find(Builders<Permission>.Filter.Eq(p => p.Id, permissionId))
            .FirstOrDefaultAsync(ct);
        return permission is null || permission.IsDeleted;
    }

    /// <summary>D-6: the "revoked" record (and a K-D repair) — local certain, forwarded best effort by the writing call only.</summary>
    private static Task<bool> RecordRevokedAsync(
        IRoleAuditRecorder recorder, Guid auditId, Guid tenantId, Guid roleId, IReadOnlyDictionary<string, object?> body, CancellationToken ct)
        => recorder.RecordOnceAsync(auditId, BaselineGrantRetraction.RevokedEventName, tenantId, roleId, body, ct);

    /// <summary>The row's real source (a missing field reads as System).</summary>
    private static Dictionary<string, object?> Before(GrantSource source, string? sourceModuleCode)
        => new(StringComparer.Ordinal) { ["grantSource"] = source.ToString(), ["sourceModuleCode"] = sourceModuleCode };

    /// <summary>D-4/2: today's audit row fields plus the depot path's (DL-1-compatible) lifetime fields.</summary>
    private static Dictionary<string, object?> RevokedBody(
        BaselineGrantRetraction.Definition definition, Guid roleId, Guid permissionId, string? permissionKey, Guid grantId,
        DateTime assignedAt, int generation, bool recordedLate, IReadOnlyDictionary<string, object?> before)
    {
        var beforeState = new Dictionary<string, object?>(before, StringComparer.Ordinal);
        if (beforeState.Count != 0) beforeState["isDeleted"] = false;
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["roleId"] = roleId,
            ["roleName"] = definition.TargetRoleName,
            ["permissionId"] = permissionId,
            ["permissionKey"] = permissionKey,
            ["grantId"] = grantId,
            ["assignedAt"] = PutawayPickingPackingAuditIds.LifetimeText(assignedAt),
            ["generation"] = generation,
            ["recordedLate"] = recordedLate,
            ["before"] = beforeState,
            ["after"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["isDeleted"] = true },
            ["decision"] = definition.DecisionRef,
            ["source"] = definition.AuditSource,
            ["actor"] = SystemUser,
            ["actorId"] = null
        };
    }

    /// <summary>D-4/5: the local-only withdrawal, DL-1-compatible (its K-D reads these fields), plus the row's real source.</summary>
    private static AuthAuditLog WithdrawalRow(
        BaselineGrantRetraction.Definition definition, Guid tenantId, Guid roleId, Guid permissionId, string? permissionKey, Guid grantId,
        DateTime assignedAt, int generation, Guid withdraws, IReadOnlyDictionary<string, object?> before, bool recordedLate)
        => new(NotAppliedEventName, Guid.Empty, tenantId, JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["roleId"] = roleId,
            ["roleName"] = definition.TargetRoleName,
            ["permissionId"] = permissionId,
            ["permissionKey"] = permissionKey,
            ["grantId"] = grantId,
            ["assignedAt"] = PutawayPickingPackingAuditIds.LifetimeText(assignedAt),
            ["generation"] = generation,
            ["withdraws"] = withdraws,
            ["before"] = before,
            ["source"] = definition.AuditSource,
            ["recordedLate"] = recordedLate,
            ["actor"] = SystemUser,
            ["actorId"] = null
        }))
        {
            Id = PutawayPickingPackingAuditIds.NotApplied(withdraws)
        };

    private sealed record WithdrawalBody(
        Guid RoleId, Guid PermissionId, string? PermissionKey, Guid GrantId, DateTime AssignedAt, int Generation, Guid Withdraws,
        IReadOnlyDictionary<string, object?> Before);

    /// <summary>K-D's parse: every lifetime field must be there; a body missing one (Q358 / G7) is passed over silently.</summary>
    private static bool TryReadWithdrawal(string metadata, out WithdrawalBody body)
    {
        body = null!;
        try
        {
            using var document = JsonDocument.Parse(metadata);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object
                || !TryGuid(root, "roleId", out var roleId)
                || !TryGuid(root, "permissionId", out var permissionId)
                || !TryGuid(root, "grantId", out var grantId)
                || !TryGuid(root, "withdraws", out var withdraws)
                || !root.TryGetProperty("assignedAt", out var assignedAtText) || assignedAtText.ValueKind != JsonValueKind.String
                || !DateTime.TryParse(assignedAtText.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var assignedAt)
                || !root.TryGetProperty("generation", out var generationValue) || generationValue.ValueKind != JsonValueKind.Number
                || !generationValue.TryGetInt32(out var generation))
            {
                return false;
            }

            var before = new Dictionary<string, object?>(StringComparer.Ordinal);
            if (root.TryGetProperty("before", out var beforeValue) && beforeValue.ValueKind == JsonValueKind.Object)
            {
                if (beforeValue.TryGetProperty("grantSource", out var source) && source.ValueKind == JsonValueKind.String)
                    before["grantSource"] = source.GetString();
                if (beforeValue.TryGetProperty("sourceModuleCode", out var module) && module.ValueKind is JsonValueKind.String or JsonValueKind.Null)
                    before["sourceModuleCode"] = module.ValueKind == JsonValueKind.String ? module.GetString() : null;
            }

            var permissionKey = root.TryGetProperty("permissionKey", out var key) && key.ValueKind == JsonValueKind.String ? key.GetString() : null;
            body = new WithdrawalBody(roleId, permissionId, permissionKey, grantId, assignedAt, generation, withdraws, before);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static bool TryGuid(JsonElement root, string name, out Guid value)
    {
        value = Guid.Empty;
        return root.TryGetProperty(name, out var element) && element.ValueKind == JsonValueKind.String && element.TryGetGuid(out value);
    }

    private static AuthAuditLog AuditRow(BaselineGrantRetraction.Definition definition, BaselineGrantRetraction.Planned item, Guid auditId)
    {
        var convert = item.Action == BaselineGrantRetraction.Action.ConvertToModule;
        return new AuthAuditLog(
            convert ? BaselineGrantRetraction.ConvertedEventName : BaselineGrantRetraction.RevokedEventName,
            Guid.Empty, item.Grant.TenantId, JsonSerializer.Serialize(new Dictionary<string, object?>
            {
                ["roleId"] = item.Grant.RoleId,
                ["roleName"] = BaselineGrantRetraction.AdminRoleName,
                ["permissionId"] = item.Grant.PermissionId,
                ["permissionKey"] = item.Grant.PermissionKey,
                ["grantId"] = item.Grant.GrantId,
                ["before"] = new Dictionary<string, object?> { ["grantSource"] = GrantSource.System.ToString(), ["isDeleted"] = false },
                ["after"] = convert
                    ? new Dictionary<string, object?> { ["grantSource"] = GrantSource.Module.ToString(), ["sourceModuleCode"] = item.ModuleCode }
                    : new Dictionary<string, object?> { ["isDeleted"] = true },
                ["decision"] = definition.DecisionRef,
                ["source"] = definition.AuditSource,
                ["actor"] = SystemUser,
                ["actorId"] = null
            }))
        {
            Id = auditId
        };
    }

    private static AuthAuditLog NotAppliedRow(BaselineGrantRetraction.Definition definition, BaselineGrantRetraction.Planned item, Guid withdraws)
        => new(NotAppliedEventName, Guid.Empty, item.Grant.TenantId, JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["roleId"] = item.Grant.RoleId,
            ["permissionKey"] = item.Grant.PermissionKey,
            ["grantId"] = item.Grant.GrantId,
            ["withdraws"] = withdraws,
            ["source"] = definition.AuditSource,
            ["actor"] = SystemUser,
            ["actorId"] = null
        }))
        {
            Id = BaselineGrantRetraction.NotAppliedAuditId(definition, withdraws)
        };

    private static async Task<bool> InsertOnceAsync<T>(IMongoCollection<T> collection, T document, CancellationToken ct)
    {
        try
        {
            await collection.InsertOneAsync(document, cancellationToken: ct);
            return true;
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }
}
