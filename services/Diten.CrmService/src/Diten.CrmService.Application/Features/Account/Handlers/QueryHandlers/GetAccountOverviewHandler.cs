using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account.Queries;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.Account.Handlers.QueryHandlers;

public sealed class GetAccountOverviewHandler : IRequestHandler<GetAccountOverviewQuery, Response<AccountOverviewDto>>
{
    private readonly ITenantContext _tenant;
    private readonly IAccountRepository _accounts;
    private readonly IAccountExternalReferenceRepository _externalRefs;
    private readonly IAccountAttributeValueRepository _attributes;
    private readonly IAccountVisibility _visibility;

    public GetAccountOverviewHandler(
        ITenantContext tenant,
        IAccountRepository accounts,
        IAccountExternalReferenceRepository externalRefs,
        IAccountAttributeValueRepository attributes,
        IAccountVisibility visibility)
    {
        _visibility = visibility;
        _tenant = tenant;
        _accounts = accounts;
        _externalRefs = externalRefs;
        _attributes = attributes;
    }

    public async Task<Response<AccountOverviewDto>> Handle(GetAccountOverviewQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<AccountOverviewDto>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — the scope BEFORE the load (503 for an unanswerable read-all holder, whatever the id); an
        // account outside it answers exactly like a missing one.
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<AccountOverviewDto>();
        }

        var account = await _accounts.GetByIdAsync(tenantId, request.Id, cancellationToken);
        if (account is null || !await _visibility.CanSeeAccountAsync(tenantId, scope, account, cancellationToken))
        {
            return Response<AccountOverviewDto>.Fail("Account not found.", 404);
        }

        var externalRefs = (await _externalRefs.ListByAccountAsync(tenantId, account.Id, cancellationToken))
            .Select(AccountMapper.ToDto).ToList();
        var attributes = (await _attributes.ListByAccountAsync(tenantId, account.Id, cancellationToken))
            .Select(AccountMapper.ToDto).ToList();
        var children = new List<AccountListItemDto>();
        foreach (var child in await _accounts.GetChildrenAsync(tenantId, account.Id, cancellationToken))
        {
            // MOD-0149-FU02 (OD-4) — a child outside the scope is not listed.
            if (await _visibility.CanSeeAccountAsync(tenantId, scope, child, cancellationToken))
            {
                children.Add(AccountMapper.ToListItem(child));
            }
        }

        var detail = AccountMapper.ToDetail(account, externalRefs, attributes);
        // Coverage is a read-only projection owned by MOD-0151; not available until MOD-0151 ships (§3.1).
        var overview = new AccountOverviewDto(detail, account.ParentAccountId, children, CoverageSummaryDto.NotAvailable());
        return Response<AccountOverviewDto>.Success(overview);
    }
}
