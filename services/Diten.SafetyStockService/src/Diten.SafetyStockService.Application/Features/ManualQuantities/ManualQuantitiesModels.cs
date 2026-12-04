namespace Diten.SafetyStockService.Application.Features.ManualQuantities;

/// <summary>MOD-0191 §23.1 states of a manual quantity used by DL-2 (K1). Override / Superseded / Rejected are DL-3.</summary>
public static class ManualQuantityStates
{
    public const string Draft = "Draft";
    public const string InReview = "InReview";
    public const string Approved = "Approved";
    public const string Active = "Active";
}

/// <summary>DL-2 writes only <see cref="Manual"/>; the override kind is DL-3 (S-1 A).</summary>
public static class ManualQuantityKinds
{
    public const string Manual = "Manual";
}

/// <summary>§21 r2 rows: how a record became <c>Active</c>.</summary>
public static class ManualQuantityActivationSources
{
    public const string Command = "Command";
    public const string MigrationK1 = "MigrationK1";
}

/// <summary>§23.3 one-time K1 migration (Approved → Active) and its completion marker.</summary>
public static class MigrationK1
{
    public const string DocumentId = "K1-approved-to-active";
    public const string SystemActor = "system:migration-k1";
    public const string Running = "Running";
    public const string Completed = "Completed";
}

/// <summary>Health of the K1 migration (§23.3 "Sağlık ucu"): not completed / completed / completed with held series.</summary>
public enum MigrationK1Health { NotCompleted, Completed, CompletedWithHeldSeries }

public sealed record MigrationK1Result(MigrationK1Health Health, long ConvertedCount, int HeldSeriesCount,
    int HeldRecordCount);
