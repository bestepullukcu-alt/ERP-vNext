using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Knowledge.Content.Queries;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.Knowledge.Content.Handlers;

public sealed class ListKnowledgeContentHandler
    : IRequestHandler<ListKnowledgeContentQuery, Response<KnowledgeContentListDto>>
{
    private readonly ITenantContext _tenant;
    private readonly IKnowledgeContentRepository _repository;
    private readonly ICallerScope _caller;
    private readonly IKnowledgePathRevisionRepository? _revisions;
    private readonly IKnowledgePathRepository? _paths;

    public ListKnowledgeContentHandler(
        ITenantContext tenant,
        IKnowledgeContentRepository repository,
        ICallerScope caller,
        IKnowledgePathRevisionRepository? revisions = null,
        IKnowledgePathRepository? paths = null)
    {
        _tenant = tenant;
        _repository = repository;
        _caller = caller;
        _revisions = revisions;
        _paths = paths;
    }

    public async Task<Response<KnowledgeContentListDto>> Handle(
        ListKnowledgeContentQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<KnowledgeContentListDto>.Fail("Tenant context is required.", 400);
        }

        if ((request.Page is null) != (request.PageSize is null)
            || request.Page is < 1
            || request.PageSize is < 1 or > MaxPageSize)
        {
            return Response<KnowledgeContentListDto>.Fail(
                $"page (1 or more) and pageSize (1-{MaxPageSize}) must be sent together.", 400);
        }

        if (!TryReadProductIds(request, out var productIds))
        {
            return Response<KnowledgeContentListDto>.Fail(
                $"productIds must be a comma-separated list of at most {MaxProductIds} product ids.", 400);
        }

        IEnumerable<KnowledgeContent> rows = await _repository.ListAsync(tenantId, cancellationToken);

        // MOD-0162-FU06 (FU06-K7) — before every filter: a filter only narrows what the caller may see.
        var visibility = KnowledgeContentVisibility.For(_caller);
        var now = DateTimeOffset.UtcNow;
        rows = rows.Where(c => visibility.Shows(c, now));

        if (!string.IsNullOrWhiteSpace(request.ContentType))
        {
            var type = KnowledgeContentTypes.Normalize(request.ContentType);
            rows = rows.Where(c => c.ContentType == type);
        }

        if (!string.IsNullOrWhiteSpace(request.ContentStatus))
        {
            var status = KnowledgeContentStatuses.Normalize(request.ContentStatus);
            rows = rows.Where(c => c.ContentStatus == status);
        }

        if (request.SubjectId is { } subjectId && subjectId != Guid.Empty)
        {
            rows = rows.Where(c => c.SubjectId == subjectId);
        }

        if (request.TopicId is { } topicId && topicId != Guid.Empty)
        {
            rows = rows.Where(c => c.TopicId == topicId);
        }

        if (request.AudienceProfileId is { } profileId && profileId != Guid.Empty)
        {
            rows = rows.Where(c => c.AudienceProfileId == profileId);
        }

        if (!string.IsNullOrWhiteSpace(request.LanguageCode))
        {
            var language = request.LanguageCode.Trim();
            rows = rows.Where(c => string.Equals(c.LanguageCode, language, StringComparison.OrdinalIgnoreCase));
        }

        if (request.BrandId is { } brandId && brandId != Guid.Empty)
        {
            rows = rows.Where(c => c.BrandId == brandId);
        }

        if (productIds.Count > 0)
        {
            rows = rows.Where(c => c.ProductId is { } id && productIds.Contains(id));
        }

        if (request.CampaignId is { } campaignId && campaignId != Guid.Empty)
        {
            rows = rows.Where(c => c.CampaignId == campaignId);
        }

        if (request.EffectiveAt is { } at)
        {
            rows = rows.Where(c => c.EffectiveFrom <= at && (c.EffectiveTo is null || at <= c.EffectiveTo));
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            rows = rows.Where(c =>
                c.ContentTitle.Contains(term, StringComparison.OrdinalIgnoreCase)
                || c.ContentCode.Contains(term, StringComparison.OrdinalIgnoreCase)
                || (c.Summary?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (!request.IncludeArchived)
        {
            rows = rows.Where(c => !c.IsArchived());
        }

        if (request.FilePinned is { } pinned)
        {
            rows = rows.Where(c => pinned ? c.PinnedFile is not null : c.PinnedFile is null && c.DocumentId() is not null);
        }

        var approvals = await KnowledgeMlrApprovals.LoadAsync(tenantId, _revisions, _paths, cancellationToken);
        if (request.UpdatedSince is { } since)
        {
            // A release, a withdrawal or a path that stopped being published changes hcpFacing without touching the row.
            rows = rows.Where(c => c.CreatedAt >= since || c.UpdatedAt >= since || c.ArchivedAt >= since
                || approvals.ChangedAt(c.Id) >= since);
        }

        var matched = rows.ToList();
        IEnumerable<KnowledgeContent> page = matched;
        if (request.Page is { } number && request.PageSize is { } size)
        {
            // Immutable keys only: a row updated between two pages must not move to another page.
            page = matched.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
                .Skip((int)Math.Min((number - 1L) * size, int.MaxValue)).Take(size);
        }

        return Response<KnowledgeContentListDto>.Success(new KnowledgeContentListDto(
            page.Select(c => KnowledgeMapper.ToDto(c, approvals)).ToList(), matched.Count, request.Page, request.PageSize));
    }

    private const int MaxPageSize = 200;
    private const int MaxProductIds = 50;

    /// <summary><c>productIds</c> together with the older single <c>productId</c>: a content of ANY of them matches.</summary>
    private static bool TryReadProductIds(ListKnowledgeContentQuery request, out HashSet<Guid> ids)
    {
        ids = [];
        if (!string.IsNullOrWhiteSpace(request.ProductIds))
        {
            var parts = request.ProductIds.Split(',');
            if (parts.Length > MaxProductIds)
            {
                return false;
            }

            foreach (var part in parts)
            {
                if (!Guid.TryParse(part, out var id) || id == Guid.Empty)
                {
                    return false;
                }

                ids.Add(id);
            }
        }

        if (request.ProductId is { } single && single != Guid.Empty)
        {
            ids.Add(single);
        }

        return true;
    }
}

public sealed class GetKnowledgeContentHandler
    : IRequestHandler<GetKnowledgeContentQuery, Response<KnowledgeContentDto>>
{
    private readonly ITenantContext _tenant;
    private readonly IKnowledgeContentRepository _repository;
    private readonly IClaimRepository? _claims;
    private readonly IClaimCountryVersionRepository? _claimVersions;
    private readonly ICallerScope _caller;
    private readonly IKnowledgePathRevisionRepository? _revisions;
    private readonly IKnowledgePathRepository? _paths;

    public GetKnowledgeContentHandler(
        ITenantContext tenant,
        IKnowledgeContentRepository repository,
        ICallerScope caller,
        IClaimRepository? claims = null,
        IClaimCountryVersionRepository? claimVersions = null,
        IKnowledgePathRevisionRepository? revisions = null,
        IKnowledgePathRepository? paths = null)
    {
        _tenant = tenant;
        _repository = repository;
        _caller = caller;
        _claims = claims;
        _claimVersions = claimVersions;
        _revisions = revisions;
        _paths = paths;
    }

    public async Task<Response<KnowledgeContentDto>> Handle(
        GetKnowledgeContentQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<KnowledgeContentDto>.Fail("Tenant context is required.", 400);
        }

        var content = await _repository.GetByIdAsync(tenantId, request.ContentId, cancellationToken);
        // MOD-0162-FU06 (FU06-K7) — a content the caller may not see answers exactly like one that is not there.
        if (content is null || !KnowledgeContentVisibility.For(_caller).Shows(content, DateTimeOffset.UtcNow))
        {
            return Response<KnowledgeContentDto>.Fail("Knowledge content not found.", 404);
        }

        var approvals = await KnowledgeMlrApprovals.LoadAsync(tenantId, _revisions, _paths, cancellationToken);
        var dto = KnowledgeMapper.ToDto(content, approvals);
        if (content.ClaimRefs.Count > 0)
        {
            // WP-CL-BE-6 — each ref with the CURRENT status of its claim record / country version (FE badge input).
            dto = dto with
            {
                ClaimRefs = await KnowledgeContentClaimLinks.EnrichAsync(
                    content.ClaimRefs, tenantId, _claims, _claimVersions, cancellationToken)
            };
        }

        return Response<KnowledgeContentDto>.Success(dto);
    }
}
