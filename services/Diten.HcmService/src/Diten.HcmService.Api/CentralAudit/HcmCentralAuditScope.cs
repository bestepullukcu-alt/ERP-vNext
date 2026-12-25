using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common;

namespace Diten.HcmService.Api.CentralAudit;

/// <summary>
/// Under which tenant and actor an audit record is filed: those of the verified token, or, for a background job, the tenant of the
/// record it works on and the system. A request needs both, because the shared library runs a command with an unresolved scope and
/// only leaves the record out.
/// </summary>
public sealed class HcmCentralAuditScope(ITenantContext tenantContext, IUserContext userContext, HcmSystemScope systemScope)
    : ICentralAuditScope
{
    public bool IsResolved => TenantId != Guid.Empty && (IsSystem || ActorId is not null);

    public Guid TenantId => systemScope.TenantId ?? (tenantContext.HasTenant ? tenantContext.TenantId ?? Guid.Empty : Guid.Empty);

    public Guid? CompanyId => null;

    public Guid? ActorId => IsSystem ? null : userContext.UserId;

    /// <summary>Left empty on purpose: the id of the actor is enough, and a name would be personal data in the record.</summary>
    public string? ActorDisplayName => null;

    public string ActorType => IsSystem ? CentralAuditActorTypes.System : CentralAuditActorTypes.TenantUser;

    /// <summary>Only a background job has one. It is empty for a request, and the library then uses the id of the event.</summary>
    public Guid CorrelationId => systemScope.CorrelationId;

    private bool IsSystem => systemScope.TenantId is not null;
}
