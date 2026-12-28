namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-3 (G-d, K-12) — the service's closed list of changed-field NAMES, per entity type
/// (<see cref="CentralAuditMetadata.EntityType"/>), registered by the service in DI. Only a name in the entity type's set can
/// reach a record (<c>CentralAuditChangedFields</c>): a format alone would let a name that carries a value through. Names
/// only, never values (K-7). No catalog registered = every set is empty: every changed-field name is refused.
/// </summary>
public interface ICentralAuditFieldCatalog
{
    /// <summary>The changed-field names each entity type's records may carry, keyed by entity type (ordinal).</summary>
    IReadOnlyDictionary<string, IReadOnlySet<string>> ChangedFields { get; }
}
