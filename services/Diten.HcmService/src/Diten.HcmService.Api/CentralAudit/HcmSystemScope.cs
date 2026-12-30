namespace Diten.HcmService.Api.CentralAudit;

/// <summary>
/// Set by a background job in a scope of its own: the tenant of the records it works on, and an id of this one piece of work that
/// its audit row and its log line share. A request never sets it.
/// </summary>
public sealed class HcmSystemScope
{
    public Guid? TenantId { get; private set; }

    public Guid CorrelationId { get; private set; }

    public void ActFor(Guid tenantId, Guid correlationId)
    {
        TenantId = tenantId;
        CorrelationId = correlationId;
    }
}
