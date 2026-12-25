using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account.Commands;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.Account.Handlers.CommandHandlers;

public sealed class BulkDeleteAccountHandler : IRequestHandler<BulkDeleteAccountCommand, Response<int>>
{
    private readonly ITenantContext _tenant;
    private readonly IAccountRepository _accounts;
    private readonly IAccountVisibility _visibility;
    private readonly IAccountAuditPublisher _audit;

    public BulkDeleteAccountHandler(ITenantContext tenant, IAccountRepository accounts, IAccountAuditPublisher audit,
        IAccountVisibility visibility)
    {
        _tenant = tenant;
        _accounts = accounts;
        _audit = audit;
        _visibility = visibility;
    }

    public async Task<Response<int>> Handle(BulkDeleteAccountCommand request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<int>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 §3.3 — the scope first: could not ask ⇒ 503 and NO id is deleted.
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<int>();
        }

        var deleted = 0;
        foreach (var id in request.Ids.Distinct())
        {
            var account = await _accounts.GetByIdAsync(tenantId, id, cancellationToken);
            if (account is null || !await _visibility.CanSeeAccountAsync(tenantId, scope, account, cancellationToken))
            {
                continue; // an invisible id is skipped exactly like a missing one and is not counted (AC-27)
            }

            account.IsDeleted = true;
            account.DeletedAt = DateTimeOffset.UtcNow;
            account.UpdatedAt = DateTimeOffset.UtcNow;
            await _accounts.UpdateAsync(account, cancellationToken);
            await _audit.PublishAsync(AccountAuditEvents.Delete, tenantId, account.Id, account.AccountCode, cancellationToken);
            deleted++;
        }

        return Response<int>.Success(deleted);
    }
}
