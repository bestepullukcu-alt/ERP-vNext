using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Common.ReferenceValidation;
using Diten.CrmService.Application.Features.AccountRelationship.Queries;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.AccountRelationship.Handlers;

public sealed class ListRelationshipsForAccountHandler
    : IRequestHandler<ListRelationshipsForAccountQuery, Response<IReadOnlyList<RelatedAccountDto>>>
{
    private readonly ITenantContext _tenant;
    private readonly IAccountRepository _accounts;
    private readonly IAccountRelationshipRepository _relationships;
    private readonly IReferenceMetadataReader _metadataReader;
    private readonly IAccountVisibility _visibility;

    public ListRelationshipsForAccountHandler(
        ITenantContext tenant, IAccountRepository accounts, IAccountRelationshipRepository relationships, IReferenceMetadataReader metadataReader,
        IAccountVisibility visibility)
    {
        _tenant = tenant;
        _visibility = visibility;
        _accounts = accounts;
        _relationships = relationships;
        _metadataReader = metadataReader;
    }

    public async Task<Response<IReadOnlyList<RelatedAccountDto>>> Handle(ListRelationshipsForAccountQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<IReadOnlyList<RelatedAccountDto>>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — scope first; the source account outside it is 404; an invisible other side is not listed (OD-4).
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<IReadOnlyList<RelatedAccountDto>>();
        }

        if (await _accounts.GetByIdAsync(tenantId, request.AccountId, cancellationToken) is not { } source
            || !await _visibility.CanSeeAccountAsync(tenantId, scope, source, cancellationToken))
        {
            return Response<IReadOnlyList<RelatedAccountDto>>.Fail("Account not found.", 404);
        }

        var relationships = await _relationships.ListByAccountAsync(tenantId, request.AccountId, cancellationToken);
        var metadataCache = new Dictionary<string, RelationshipTypeMetadata>(StringComparer.OrdinalIgnoreCase);
        var rows = new List<RelatedAccountDto>();

        foreach (var rel in relationships)
        {
            var queriedIsSource = rel.SourceAccountId == request.AccountId;
            var relatedId = queriedIsSource ? rel.TargetAccountId : rel.SourceAccountId;
            var related = await _accounts.GetByIdAsync(tenantId, relatedId, cancellationToken);
            if (related is null || !await _visibility.CanSeeAccountAsync(tenantId, scope, related, cancellationToken))
            {
                continue; // related account soft-deleted (or outside the caller's scope — FU02) — skip, never fabricate.
            }

            if (!metadataCache.TryGetValue(rel.RelationshipType, out var metadata))
            {
                var attrs = await _metadataReader.GetValueAttributesAsync(RelationshipReferenceValidation.TypeSet, rel.RelationshipType, cancellationToken);
                metadata = RelationshipTypeMetadata.Parse(attrs);
                metadataCache[rel.RelationshipType] = metadata;
            }

            rows.Add(AccountRelationshipMapper.ToRelatedAccount(rel, related, metadata, queriedIsSource));
        }

        return Response<IReadOnlyList<RelatedAccountDto>>.Success(rows);
    }
}

public sealed class GetAccountRelationshipByIdHandler : IRequestHandler<GetAccountRelationshipByIdQuery, Response<AccountRelationshipDto>>
{
    private readonly ITenantContext _tenant;
    private readonly IAccountRelationshipRepository _relationships;
    private readonly IAccountRepository _accounts;
    private readonly IAccountVisibility _visibility;

    public GetAccountRelationshipByIdHandler(ITenantContext tenant, IAccountRelationshipRepository relationships, IAccountRepository accounts,
        IAccountVisibility visibility)
    {
        _tenant = tenant;
        _relationships = relationships;
        _accounts = accounts;
        _visibility = visibility;
    }

    public async Task<Response<AccountRelationshipDto>> Handle(GetAccountRelationshipByIdQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<AccountRelationshipDto>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — scope first; the relationship answers its own 404 when either side is outside the scope.
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<AccountRelationshipDto>();
        }

        var relationship = await _relationships.GetByIdAsync(tenantId, request.RelationshipId, cancellationToken);
        if (relationship is null || relationship.SourceAccountId != request.SourceAccountId
            || (await _visibility.VisibleAccountIdsAsync(
                tenantId, scope, new[] { relationship.SourceAccountId, relationship.TargetAccountId }, cancellationToken))
               is var visible && !(visible.Contains(relationship.SourceAccountId) && visible.Contains(relationship.TargetAccountId)))
        {
            return Response<AccountRelationshipDto>.Fail("Account relationship not found.", 404);
        }

        return Response<AccountRelationshipDto>.Success(AccountRelationshipMapper.ToDto(relationship));
    }
}
