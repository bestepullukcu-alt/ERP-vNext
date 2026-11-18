using Diten.Platform.Domain.Entities.RecordCodes;
using Diten.Platform.Domain.Enums.RecordCodes;
using MongoDB.Driver;

namespace Diten.Platform.Infrastructure.Persistence.Schema;

public static partial class PlatformSchemaManifest
{
    /// <summary>
    /// MOD-0040-FU02 §4 — the shared record-code service (RCS-001). Every index is tenant-first. The counter is unique per
    /// (tenant, prefix, type); the ledger is unique per (tenant, caller, idempotency key) — the idempotency guarantee — and
    /// per (tenant, code) — the second defence against a code issued twice; the group-prefix setting is one row per tenant.
    /// The two LegalEntity lookups serve the interim short-code usage lock (§8.13).
    /// </summary>
    private static readonly SchemaCollection[] RecordCodesCollections =
    {
        Collection<RecordCodeCounter>(
            SchemaProfile.RecordCodes,
            PlatformCollections.RecordCodeCounters,
            () => new[]
            {
                new CreateIndexModel<RecordCodeCounter>(
                    Builders<RecordCodeCounter>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.Prefix).Ascending(x => x.RecordType),
                    new CreateIndexOptions { Name = "ux_record_code_counters_tenant_prefix_type", Unique = true })
            }),
        Collection<RecordCodeAllocation>(
            SchemaProfile.RecordCodes,
            PlatformCollections.RecordCodeAllocations,
            () => new[]
            {
                new CreateIndexModel<RecordCodeAllocation>(
                    Builders<RecordCodeAllocation>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.CallerService).Ascending(x => x.IdempotencyKey),
                    new CreateIndexOptions { Name = "ux_record_code_allocations_tenant_caller_key", Unique = true }),
                new CreateIndexModel<RecordCodeAllocation>(
                    Builders<RecordCodeAllocation>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.Code),
                    new CreateIndexOptions { Name = "ux_record_code_allocations_tenant_code", Unique = true }),
                new CreateIndexModel<RecordCodeAllocation>(
                    Builders<RecordCodeAllocation>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.RecordType).Ascending(x => x.Prefix).Descending(x => x.Sequence),
                    new CreateIndexOptions { Name = "ix_record_code_allocations_tenant_type_prefix_seq" }),
                new CreateIndexModel<RecordCodeAllocation>(
                    Builders<RecordCodeAllocation>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Descending(x => x.AllocatedAtUtc),
                    new CreateIndexOptions { Name = "ix_record_code_allocations_tenant_le_time" }),
                new CreateIndexModel<RecordCodeAllocation>(
                    Builders<RecordCodeAllocation>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.Prefix).Ascending(x => x.LegalEntityId),
                    new CreateIndexOptions { Name = "ix_record_code_allocations_tenant_prefix_le" })
            }),
        Collection<RecordCodeGroupPrefix>(
            SchemaProfile.RecordCodes,
            PlatformCollections.RecordCodeGroupPrefixes,
            () => new[]
            {
                new CreateIndexModel<RecordCodeGroupPrefix>(
                    Builders<RecordCodeGroupPrefix>.IndexKeys.Ascending(x => x.TenantId),
                    new CreateIndexOptions { Name = "ux_record_code_group_prefixes_tenant", Unique = true })
            }),
        // DL-3 §4.5 — the İKİSİ DE ownership ledger: a code is unique per (tenant, type) in EVERY status (a retired code is
        // still taken), a record has one active code, and the history reads a record's rows in claim order.
        Collection<RecordCodeClaim>(
            SchemaProfile.RecordCodes,
            PlatformCollections.RecordCodeClaims,
            () => new[]
            {
                new CreateIndexModel<RecordCodeClaim>(
                    Builders<RecordCodeClaim>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.RecordType).Ascending(x => x.Code),
                    new CreateIndexOptions { Name = "ux_record_code_claims_tenant_type_code", Unique = true }),
                new CreateIndexModel<RecordCodeClaim>(
                    Builders<RecordCodeClaim>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.RecordType).Ascending(x => x.RecordId),
                    new CreateIndexOptions<RecordCodeClaim>
                    {
                        Name = "ux_record_code_claims_tenant_type_record_active",
                        Unique = true,
                        PartialFilterExpression = Builders<RecordCodeClaim>.Filter.Eq(x => x.Status, RecordCodeClaimStatus.Active)
                    }),
                new CreateIndexModel<RecordCodeClaim>(
                    Builders<RecordCodeClaim>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.RecordType).Ascending(x => x.RecordId).Ascending(x => x.ClaimedAtUtc),
                    new CreateIndexOptions { Name = "ix_record_code_claims_tenant_type_record_time" })
            }),
        // DL-4 §4.6 (Q-18 A) — the tenant-less (Platform) rows live in their own GlobalEntity collections: no index starts with
        // a tenant because the documents have none. One counter per type; the ledger mirrors the tenant ledger's three indexes.
        Collection<RecordCodePlatformCounter>(
            SchemaProfile.RecordCodes,
            PlatformCollections.RecordCodePlatformCounters,
            () => new[]
            {
                new CreateIndexModel<RecordCodePlatformCounter>(
                    Builders<RecordCodePlatformCounter>.IndexKeys.Ascending(x => x.RecordType),
                    new CreateIndexOptions { Name = "ux_record_code_platform_counters_type", Unique = true })
            }),
        Collection<RecordCodePlatformClaim>(
            SchemaProfile.RecordCodes,
            PlatformCollections.RecordCodePlatformClaims,
            () => new[]
            {
                new CreateIndexModel<RecordCodePlatformClaim>(
                    Builders<RecordCodePlatformClaim>.IndexKeys.Ascending(x => x.RecordType).Ascending(x => x.Code),
                    new CreateIndexOptions { Name = RecordCodePlatformClaim.CodeIndex, Unique = true }),
                new CreateIndexModel<RecordCodePlatformClaim>(
                    Builders<RecordCodePlatformClaim>.IndexKeys.Ascending(x => x.RecordType).Ascending(x => x.RecordId),
                    new CreateIndexOptions<RecordCodePlatformClaim>
                    {
                        Name = RecordCodePlatformClaim.ActiveRecordIndex,
                        Unique = true,
                        PartialFilterExpression = Builders<RecordCodePlatformClaim>.Filter.Eq(x => x.Status, RecordCodeClaimStatus.Active)
                    }),
                new CreateIndexModel<RecordCodePlatformClaim>(
                    Builders<RecordCodePlatformClaim>.IndexKeys.Ascending(x => x.RecordType).Ascending(x => x.RecordId).Ascending(x => x.ClaimedAtUtc),
                    new CreateIndexOptions { Name = "ix_record_code_platform_claims_type_record_time" })
            })
    };
}
