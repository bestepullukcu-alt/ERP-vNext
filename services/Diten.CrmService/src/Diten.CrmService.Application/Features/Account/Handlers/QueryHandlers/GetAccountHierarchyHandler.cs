using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account.Queries;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Domain.Repositories;
using MediatR;
using DomainAccount = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Features.Account.Handlers.QueryHandlers;

public sealed class GetAccountHierarchyHandler : IRequestHandler<GetAccountHierarchyQuery, Response<AccountHierarchyNodeDto>>
{
    private const int MaxDepth = 20;
    private readonly ITenantContext _tenant;
    private readonly IAccountRepository _accounts;
    private readonly IAccountVisibility _visibility;

    public GetAccountHierarchyHandler(ITenantContext tenant, IAccountRepository accounts, IAccountVisibility visibility)
    {
        _tenant = tenant;
        _accounts = accounts;
        _visibility = visibility;
    }

    public async Task<Response<AccountHierarchyNodeDto>> Handle(GetAccountHierarchyQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<AccountHierarchyNodeDto>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — scope before the load; a root outside it is 404, an invisible child's branch is pruned (OD-4).
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<AccountHierarchyNodeDto>();
        }

        var root = await _accounts.GetByIdAsync(tenantId, request.Id, cancellationToken);
        if (root is null || !await _visibility.CanSeeAccountAsync(tenantId, scope, root, cancellationToken))
        {
            return Response<AccountHierarchyNodeDto>.Fail("Account not found.", 404);
        }

        var node = await BuildNodeAsync(tenantId, scope, root, depth: 0, cancellationToken);
        return Response<AccountHierarchyNodeDto>.Success(node);
    }

    private async Task<AccountHierarchyNodeDto> BuildNodeAsync(Guid tenantId, AccountRowScope scope, DomainAccount account, int depth, CancellationToken cancellationToken)
    {
        var children = new List<AccountHierarchyNodeDto>();
        if (depth < MaxDepth)
        {
            foreach (var child in await _accounts.GetChildrenAsync(tenantId, account.Id, cancellationToken))
            {
                if (!await _visibility.CanSeeAccountAsync(tenantId, scope, child, cancellationToken))
                {
                    continue; // MOD-0149-FU02 (OD-4) — the invisible child's whole branch is pruned.
                }

                children.Add(await BuildNodeAsync(tenantId, scope, child, depth + 1, cancellationToken));
            }
        }

        return new AccountHierarchyNodeDto(account.Id, account.AccountName, account.AccountCode, children);
    }
}
