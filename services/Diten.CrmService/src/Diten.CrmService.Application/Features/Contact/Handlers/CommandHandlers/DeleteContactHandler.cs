using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.Contact.Commands;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.Contact.Handlers.CommandHandlers;

public sealed class DeleteContactHandler : IRequestHandler<DeleteContactCommand, Response<bool>>
{
    private readonly ITenantContext _tenant;
    private readonly IContactRepository _contacts;
    private readonly IContactAuditPublisher _audit;
    private readonly IAccountVisibility _visibility;

    public DeleteContactHandler(ITenantContext tenant, IContactRepository contacts, IContactAuditPublisher audit,
        IAccountVisibility visibility)
    {
        _tenant = tenant;
        _contacts = contacts;
        _audit = audit;
        _visibility = visibility;
    }

    public async Task<Response<bool>> Handle(DeleteContactCommand request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<bool>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 §3.3 — the scope before the record; an invisible contact answers like a missing one.
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<bool>();
        }

        var contact = await _contacts.GetByIdAsync(tenantId, request.Id, cancellationToken);
        if (contact is null || !await _visibility.CanSeeContactAsync(tenantId, scope, contact.Id, cancellationToken))
        {
            return Response<bool>.Fail("Contact not found.", 404);
        }

        contact.IsDeleted = true;
        contact.DeletedAt = DateTimeOffset.UtcNow;
        contact.UpdatedAt = DateTimeOffset.UtcNow;
        await _contacts.UpdateAsync(contact, cancellationToken);

        // PII-safe: identify by ContactId only; never write the DisplayName (name = PII) to audit/log.
        await _audit.PublishAsync(ContactAuditEvents.Delete, tenantId, contact.Id, detail: null, cancellationToken);
        return Response<bool>.Success(true);
    }
}
