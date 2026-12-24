using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.AccountContact.Queries;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.AccountContact.Handlers;

public sealed class ListContactsForAccountHandler
    : IRequestHandler<ListContactsForAccountQuery, Response<IReadOnlyList<AccountRelatedContactDto>>>
{
    private readonly ITenantContext _tenant;
    private readonly IAccountRepository _accounts;
    private readonly IContactRepository _contacts;
    private readonly IAccountContactLinkRepository _links;
    private readonly IAccountVisibility _visibility;

    public ListContactsForAccountHandler(ITenantContext tenant, IAccountRepository accounts, IContactRepository contacts, IAccountContactLinkRepository links,
        IAccountVisibility visibility)
    {
        _tenant = tenant;
        _visibility = visibility;
        _accounts = accounts;
        _contacts = contacts;
        _links = links;
    }

    public async Task<Response<IReadOnlyList<AccountRelatedContactDto>>> Handle(ListContactsForAccountQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<IReadOnlyList<AccountRelatedContactDto>>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — scope before the path record is loaded (503 equal for existing and missing ids); the path
        // account outside it is 404; a contact the caller does not see is not listed (OD-4).
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<IReadOnlyList<AccountRelatedContactDto>>();
        }

        if (await _accounts.GetByIdAsync(tenantId, request.AccountId, cancellationToken) is not { } account
            || !await _visibility.CanSeeAccountAsync(tenantId, scope, account, cancellationToken))
        {
            return Response<IReadOnlyList<AccountRelatedContactDto>>.Fail("Account not found.", 404);
        }

        var links = await _links.ListByAccountAsync(tenantId, request.AccountId, cancellationToken);

        // Resolve contacts once, then map ReportsToContactId → manager display name for the org-hierarchy view.
        var contactsById = new Dictionary<Guid, Diten.CrmService.Domain.Entities.Contact>();
        foreach (var link in links)
        {
            if (!contactsById.ContainsKey(link.ContactId)
                && await _contacts.GetByIdAsync(tenantId, link.ContactId, cancellationToken) is { } c
                && await _visibility.CanSeeContactAsync(tenantId, scope, c.Id, cancellationToken))
            {
                contactsById[link.ContactId] = c;
            }
        }

        var rows = new List<AccountRelatedContactDto>();
        foreach (var link in links)
        {
            // Skip links whose contact has since been soft-deleted (join is best-effort; never fabricate).
            if (!contactsById.TryGetValue(link.ContactId, out var contact))
            {
                continue;
            }
            string? reportsToName = link.ReportsToContactId is { } pid && contactsById.TryGetValue(pid, out var parent)
                ? parent.DisplayName
                : null;
            rows.Add(AccountContactMapper.ToRelatedContact(link, contact, reportsToName));
        }

        return Response<IReadOnlyList<AccountRelatedContactDto>>.Success(rows);
    }
}

public sealed class ListAccountsForContactHandler
    : IRequestHandler<ListAccountsForContactQuery, Response<IReadOnlyList<ContactLinkedAccountDto>>>
{
    private readonly ITenantContext _tenant;
    private readonly IAccountRepository _accounts;
    private readonly IContactRepository _contacts;
    private readonly IAccountContactLinkRepository _links;

    private readonly IAccountVisibility _visibility;

    public ListAccountsForContactHandler(ITenantContext tenant, IAccountRepository accounts, IContactRepository contacts, IAccountContactLinkRepository links,
        IAccountVisibility visibility)
    {
        _tenant = tenant;
        _visibility = visibility;
        _accounts = accounts;
        _contacts = contacts;
        _links = links;
    }

    public async Task<Response<IReadOnlyList<ContactLinkedAccountDto>>> Handle(ListAccountsForContactQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<IReadOnlyList<ContactLinkedAccountDto>>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — scope first; a contact outside it is 404; an account the caller does not see is not listed.
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<IReadOnlyList<ContactLinkedAccountDto>>();
        }

        if (await _contacts.GetByIdAsync(tenantId, request.ContactId, cancellationToken) is null
            || !await _visibility.CanSeeContactAsync(tenantId, scope, request.ContactId, cancellationToken))
        {
            return Response<IReadOnlyList<ContactLinkedAccountDto>>.Fail("Contact not found.", 404);
        }

        var links = await _links.ListByContactAsync(tenantId, request.ContactId, cancellationToken);
        var rows = new List<ContactLinkedAccountDto>();
        foreach (var link in links)
        {
            var account = await _accounts.GetByIdAsync(tenantId, link.AccountId, cancellationToken);
            if (account is not null && await _visibility.CanSeeAccountAsync(tenantId, scope, account, cancellationToken))
            {
                rows.Add(AccountContactMapper.ToLinkedAccount(link, account));
            }
        }

        return Response<IReadOnlyList<ContactLinkedAccountDto>>.Success(rows);
    }
}

public sealed class GetAccountContactLinkByIdHandler : IRequestHandler<GetAccountContactLinkByIdQuery, Response<AccountContactLinkDto>>
{
    private readonly ITenantContext _tenant;
    private readonly IAccountContactLinkRepository _links;
    private readonly IAccountRepository _accounts;
    private readonly IAccountVisibility _visibility;

    public GetAccountContactLinkByIdHandler(ITenantContext tenant, IAccountContactLinkRepository links, IAccountRepository accounts,
        IAccountVisibility visibility)
    {
        _tenant = tenant;
        _links = links;
        _accounts = accounts;
        _visibility = visibility;
    }

    public async Task<Response<AccountContactLinkDto>> Handle(GetAccountContactLinkByIdQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<AccountContactLinkDto>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — scope first; the link answers its own 404 when its account or its contact is outside the scope.
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<AccountContactLinkDto>();
        }

        var link = await _links.GetByIdAsync(tenantId, request.LinkId, cancellationToken);
        if (link is null || link.AccountId != request.AccountId
            || await _accounts.GetByIdAsync(tenantId, link.AccountId, cancellationToken) is not { } account
            || !await _visibility.CanSeeAccountAsync(tenantId, scope, account, cancellationToken)
            || !await _visibility.CanSeeContactAsync(tenantId, scope, link.ContactId, cancellationToken))
        {
            return Response<AccountContactLinkDto>.Fail("Account-contact link not found.", 404);
        }

        return Response<AccountContactLinkDto>.Success(AccountContactMapper.ToDto(link));
    }
}
