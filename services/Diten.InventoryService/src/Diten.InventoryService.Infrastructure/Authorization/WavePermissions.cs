namespace Diten.InventoryService.Infrastructure.Authorization;

/// <summary>
/// MOD-0180 permission keys — sub-namespace <c>warehouse.waves.*</c>, owned by MOD-0180 (pack §14, D-4; PKS-001 §4 names the sub-namespace as
/// MOD-0180's exception inside MOD-0178's <c>warehouse.*</c>). All Tenant scope. <see cref="Implemented"/> are the keys the controllers enforce
/// so far — exactly what the manifest declares; release (DL-2), recall and exceptions (DL-3) and the KPIs (DL-5) came with their slices. There is
/// no <c>delete</c> key: a Draft wave is cancelled, never deleted (pack §10 G-0180-01).
/// </summary>
public static class WavePermissions
{
    /// <summary>The sub-namespace every MOD-0180 key starts with — and no MOD-0178 key does (pack §14, AC-5).</summary>
    public const string Prefix = "warehouse.waves.";

    /// <summary>Board, list, detail, orders, load, timeline, planner list, warehouse setting read.</summary>
    public const string Read = "warehouse.waves.read";

    /// <summary>Create a wave.</summary>
    public const string Create = "warehouse.waves.create";

    /// <summary>Edit a Draft, add / remove orders, suggestions — NOT the warehouse setting (Q-6 = B).</summary>
    public const string Update = "warehouse.waves.update";

    /// <summary>Write the warehouse wave setting (Tier 3): it changes MOD-0178's task issuance for the whole warehouse.</summary>
    public const string SettingsConfigure = "warehouse.waves.settings.configure";

    /// <summary>Cancel a Draft wave (Tier 3, reason required).</summary>
    public const string Cancel = "warehouse.waves.cancel";

    /// <summary>DL-2 (pack §14, Tier 3): release a Draft wave — the route and MOD-0178's pick tasks.</summary>
    public const string Release = "warehouse.waves.release";

    /// <summary>The keys DL-1's controller enforces (pack §14 "Dilim" column).</summary>
    public static readonly IReadOnlyList<string> Dl1 = [Read, Create, Update, SettingsConfigure, Cancel];

    /// <summary>The key DL-2 adds.</summary>
    public static readonly IReadOnlyList<string> Dl2 = [Release];

    /// <summary>DL-3 (pack §14, Tier-3): recall the remaining tasks of a released wave (reason mandatory).</summary>
    public const string Recall = "warehouse.waves.recall";

    /// <summary>DL-3 (pack §14, Tier-1): the exception queue.</summary>
    public const string ExceptionsRead = "warehouse.waves.exceptions.read";

    /// <summary>DL-3 (pack §14, Tier-3): the exception actions — remove the order, move it to the next wave, ignore.</summary>
    public const string ExceptionsResolve = "warehouse.waves.exceptions.resolve";

    public static readonly IReadOnlyList<string> Dl3 = [Recall, ExceptionsRead, ExceptionsResolve];

    /// <summary>DL-5 (pack §14, Tier-1): the performance page — the KPI series.</summary>
    public const string KpisRead = "warehouse.waves.kpis.read";

    /// <summary>DL-5 (pack §14, Tier-2): the CSV of the KPI series — its own key; the page's read key does not open it.</summary>
    public const string KpisExport = "warehouse.waves.kpis.export";

    public static readonly IReadOnlyList<string> Dl5 = [KpisRead, KpisExport];

    /// <summary>Every key the controllers enforce so far — exactly the manifest's.</summary>
    public static IReadOnlyList<string> Implemented => [.. Dl1, .. Dl2, .. Dl3, .. Dl5];
}
