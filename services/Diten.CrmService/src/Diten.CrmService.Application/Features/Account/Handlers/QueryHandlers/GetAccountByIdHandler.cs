using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account.Queries;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.Account.Handlers.QueryHandlers;

public sealed class GetAccountByIdHandler : IRequestHandler<GetAccountByIdQuery, Response<AccountDetailDto>>
{
    private readonly ITenantContext _tenant;
    private readonly IAccountRepository _accounts;
    private readonly IAccountExternalReferenceRepository _externalRefs;
    private readonly IAccountAttributeValueRepository _attributes;
    private readonly IAccountVisibility _visibility;

    public GetAccountByIdHandler(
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

    public async Task<Response<AccountDetailDto>> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<AccountDetailDto>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — the scope BEFORE the load (503 for an unanswerable read-all holder, whatever the id); an
        // account outside it answers exactly like a missing one.
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<AccountDetailDto>();
        }

        var account = await _accounts.GetByIdAsync(tenantId, request.Id, cancellationToken);
        if (account is null || !await _visibility.CanSeeAccountAsync(tenantId, scope, account, cancellationToken))
        {
            return Response<AccountDetailDto>.Fail("Account not found.", 404);
        }

        var externalRefs = (await _externalRefs.ListByAccountAsync(tenantId, account.Id, cancellationToken))
            .Select(AccountMapper.ToDto).ToList();
        var attributes = (await _attributes.ListByAccountAsync(tenantId, account.Id, cancellationToken))
            .Select(AccountMapper.ToDto).ToList();

        return Response<AccountDetailDto>.Success(AccountMapper.ToDetail(account, externalRefs, attributes));
    }
}
