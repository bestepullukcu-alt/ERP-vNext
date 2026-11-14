using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Diten.Platform.Application.Features.TenantSecrets;

/// <summary>
/// MOD-0012-FU01 §21 (owner decision Q-8) — resolve is not audited; it is counted. <c>tenant_secret_resolve_total</c>
/// carries exactly two tags, <c>owner_module</c> and <c>outcome</c>: never the reference, the tenant, the name or the value.
/// <c>System.Diagnostics.Metrics</c> only (no package); Platform has no metric exporter for this meter yet.
/// </summary>
public static class TenantSecretResolveMetrics
{
    public const string MeterName = "Diten.Platform.TenantSecrets";
    public const string CounterName = "tenant_secret_resolve_total";
    public const string OwnerModuleTag = "owner_module";
    public const string OutcomeTag = "outcome";

    /// <summary>The owner module of a caller that is not a listed consumer (there is none to name).</summary>
    public const string UnlistedOwnerModule = "unlisted";

    public const string Ok = "ok";
    public const string NotFound = "not_found";
    public const string Revoked = "revoked";
    public const string Expired = "expired";
    public const string KeyUnavailable = "key_unavailable";
    public const string IntegrityFailed = "integrity_failed";
    public const string ConsumerNotAllowed = "consumer_not_allowed";
    public const string ValidationFailed = "validation_failed";

    private static readonly Meter Meter = new(MeterName);
    private static readonly Counter<long> Resolves = Meter.CreateCounter<long>(CounterName);

    public static void Record(string ownerModule, string outcome) =>
        Resolves.Add(1, new TagList { { OwnerModuleTag, ownerModule }, { OutcomeTag, outcome } });
}
