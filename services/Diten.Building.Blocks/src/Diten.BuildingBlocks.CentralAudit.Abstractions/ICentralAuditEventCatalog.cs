namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-2 (F-3) — the service's closed lists, registered by the service in DI. Only a value in these sets can
/// reach a record: a format alone would let a name that carries a person's name through.
/// <list type="bullet">
/// <item><see cref="EventNames"/> — the event names its declarations may carry (<see cref="ICentralAuditEventName"/>).</item>
/// <item><see cref="FailureReasons"/> — the reason codes its <see cref="ICentralAuditRegulated.ClassifyFailure"/> may
/// return; any other code is recorded as <c>invalid-reason</c>. The library's own codes (<c>not-enlisted</c>,
/// <c>invalid-reason</c>) need not be listed.</item>
/// <item><see cref="ReadRequestTypes"/> — the single-entity read request types (DL-4).</item>
/// </list>
/// No catalog registered = every set is empty.
/// </summary>
public interface ICentralAuditEventCatalog
{
    IReadOnlySet<string> EventNames { get; }

    IReadOnlySet<string> FailureReasons { get; }

    IReadOnlySet<string> ReadRequestTypes { get; }
}
