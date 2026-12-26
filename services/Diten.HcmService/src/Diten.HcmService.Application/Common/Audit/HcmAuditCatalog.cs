using System.Collections.Frozen;
using Diten.BuildingBlocks.CentralAudit;

namespace Diten.HcmService.Application.Common.Audit;

/// <summary>The closed lists of this service: no other event name and no other reason reaches an audit record.</summary>
public sealed class HcmAuditCatalog : ICentralAuditEventCatalog
{
    public IReadOnlySet<string> EventNames { get; } = new[]
    {
        HcmAuditEventNames.DraftCreated,
        HcmAuditEventNames.DraftUpdated,
        HcmAuditEventNames.DraftSubmissionRequested,
        HcmAuditEventNames.DraftSimilarPersonDecided,
        HcmAuditEventNames.DraftCancelled,
        HcmAuditEventNames.ProtectionRenewed
    }.ToFrozenSet(StringComparer.Ordinal);

    public IReadOnlySet<string> FailureReasons { get; } = new[]
    {
        HcmAuditReasons.AccessRefused,
        HcmAuditReasons.Conflict,
        HcmAuditReasons.DependencyUnavailable,
        HcmAuditReasons.ProtectedFieldUnreadable,
        HcmAuditReasons.SubmitNotEnabled,
        HcmAuditReasons.Unexpected
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>Reading leaves no record in this version.</summary>
    public IReadOnlySet<string> ReadRequestTypes { get; } = FrozenSet<string>.Empty;
}
