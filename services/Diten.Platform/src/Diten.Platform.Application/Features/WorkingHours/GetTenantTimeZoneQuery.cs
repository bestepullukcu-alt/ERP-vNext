using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.WorkingHours;

/// <summary>
/// MOD-0024 pack §23 — which zone does this company of this tenant live in, for another service. The caller has pinned
/// the tenant context to <paramref name="TenantId"/>; <paramref name="LegalEntityId"/> is optional.
/// </summary>
public sealed record GetTenantTimeZoneQuery(Guid TenantId, Guid? LegalEntityId) : IRequest<Response<TenantTimeZoneDto>>;

/// <summary><paramref name="Source"/> is one of <c>legal-entity</c>, <c>tenant-setting</c>, <c>tenant-default</c>,
/// <c>utc-fallback</c>.</summary>
public sealed record TenantTimeZoneDto(Guid TenantId, Guid? LegalEntityId, string TimeZoneId, string Source);
