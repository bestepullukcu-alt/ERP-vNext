using Diten.CrmService.Application.Common.Models;
using MediatR;

namespace Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;

// WP-VW-W6 W6-BE-a — MOD-0168 §3 reads. Every one is scoped to the tenant and to what the caller sees (§4.8).

/// <summary>The B list (server mode). <paramref name="AwaitingMe"/> = "waiting for my approval".</summary>
public sealed record GetPreOrderListQuery(
    string? Status, DateOnly? From, DateOnly? To, Guid? RepUserId, Guid? PharmacyAccountId, Guid? DepotAccountId, Guid? SkuId,
    Guid? LegalEntityId, string? CountryCode, bool AwaitingMe, string? Search, int? Page, int? PageSize) : IRequest<Response<PreOrderPageDto>>;

/// <summary>MOD-0168-FU01 (K-FC-10, K-PO-5) — the order the caller already made with this key on this endpoint: 201 with its
/// state NOW, 422 when the key was used for another request, 404 when the key is new. A read: the central audit records nothing.</summary>
public sealed record FindPreOrderIdempotentReplayQuery(string Endpoint, string Key, string Fingerprint) : IRequest<Response<PreOrderDto>>;

public sealed record GetPreOrderByIdQuery(Guid Id) : IRequest<Response<PreOrderDto>>;

/// <summary>Screen A's strip (seller, country, currencies, price mode) + the approver preview; with a depot also the
/// distributor that sells through it (MOD-0168-FU02).</summary>
public sealed record GetPreOrderContextQuery(Guid? DepotAccountId = null) : IRequest<Response<PreOrderContextDto>>;

/// <summary>MOD-0168-FU01 (K-FC-8) — the pharmacies of the caller's current territory; without a current assignment every
/// pharmacy of their company's country, marked <c>unassigned</c> (K-PO-2). MOD-0168-FU02 §4.3.1 (Y-6): only pharmacies of the
/// caller's countries; the creation checks the same rule.</summary>
public sealed record GetPreOrderPharmacyPickerQuery(string? Search = null, int? Page = null, int? PageSize = null)
    : IRequest<Response<PreOrderPharmacyPickerDto>>;

/// <summary>MOD-0168-FU01 (K-PO-1) — the pharmacy's linked depots; without a link (or without a pharmacy) every depot, marked
/// <c>type</c>. MOD-0168-FU02 §4.3.2: only depots of the caller's countries; <paramref name="Scope"/> = <c>all</c> lists all
/// of them with the linked ones marked, null keeps the rule above.</summary>
public sealed record GetPreOrderDepotPickerQuery(Guid? PharmacyAccountId = null, string? Search = null, int? Page = null, int? PageSize = null,
    string? Scope = null)
    : IRequest<Response<PreOrderDepotPickerDto>>;

/// <summary>The same MOD-0156 evaluation as the submission, nothing written.</summary>
public sealed record PreviewPreOrderQuery(PreOrderPreviewInput Input) : IRequest<Response<PreOrderPreviewDto>>;

/// <summary>Screen C: the pharmacy's orders of the last six months, for anyone who sees the order: all of them for its approver
/// and read-all, else the rows the order list would show the caller (MOD-0168-FU01, K-FC-9).</summary>
public sealed record GetPharmacyOrderHistoryQuery(Guid PreOrderId) : IRequest<Response<PreOrderPharmacyHistoryDto>>;

public sealed record GetPreOrderSettingsQuery : IRequest<Response<PreOrderSettingsDto>>;

/// <summary>The link screen after sign-in: the state, and the order only while the link is valid and the caller is its
/// approver.</summary>
public sealed record ResolvePreOrderApprovalLinkQuery(string Token) : IRequest<Response<PreOrderApprovalLinkDto>>;

public sealed record GetPreOrderExportQuery(GetPreOrderListQuery Filter) : IRequest<Response<PreOrderExportDto>>;
