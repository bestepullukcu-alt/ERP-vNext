using Diten.MdmService.Application.Contracts.Audit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.CompetitorProducts;

// WP-VW-W4 (W4-BE-b2) — the MediatR surface of the competitor products. Every WRITE is an audited command
// (IAuditableCommand + IAuditMetadataProvider → AuditForwardingBehavior → Platform's central audit store, the MDM
// LegalEntity pattern), so no write is left outside the audit trail (AUD-001). The logic is CompetitorProductService's.

internal static class CompetitorAudit
{
    public const string SourceModule = "competitor-products";

    public static AuditMetadata Of(AuditOperation operation, string entityType = "CompetitorProduct")
        => new(AuditCategory.MasterData, operation, entityType, SourceModule);
}

/// <summary>
/// The list. LEGACY (no parameter, or <c>page</c> / <c>pageSize</c>): answered exactly as before. WP-MDM-COMP-UI — a
/// <c>start</c> or <c>length</c> makes it a CONTRACT call of the shared server-mode list (start / length / search / orderBy /
/// orderDir; <see cref="CompetitorListContract"/>).
/// </summary>
public sealed record ListCompetitorProductsQuery(
    Guid? ProductId = null, string? Company = null, string? Ingredient = null, string? Market = null, string? Reimbursement = null,
    string? Status = null, string? Q = null, string? IncludeProposed = null, int? Page = null, int? PageSize = null,
    int? Start = null, int? Length = null, string? Search = null, string? OrderBy = null, string? OrderDir = null)
    : IRequest<Response<CompetitorListDto>>
{
    public bool IsContract => Start is not null || Length is not null;
}

/// <summary>
/// WP-MDM-COMP-UI §NE 2 — the list's export: the SAME filters, search and order as a contract call of
/// <see cref="ListCompetitorProductsQuery"/> (and the same 400), every matching row up to <paramref name="RowCap"/> + 1 (one
/// more than the cap, so the caller can tell "more than allowed"), with the names of our products the rows compete with.
/// Never bound from a list request: the list cannot be turned into an unpaged read by adding a parameter.
/// </summary>
public sealed record ExportCompetitorProductsQuery(ListCompetitorProductsQuery Filter, int RowCap) : IRequest<Response<CompetitorExportDto>>;

public sealed record GetCompetitorProductQuery(Guid Id) : IRequest<Response<CompetitorProductDto>>;

public sealed record LookupCompetitorProductsQuery(Guid? ProductId, Guid? IndicationNodeId, string? Market, string? Q)
    : IRequest<Response<IReadOnlyList<CompetitorLookupDto>>>;

public sealed record CompetitorMergeCandidatesQuery(Guid? SourceId, string? Q) : IRequest<Response<IReadOnlyList<CompetitorSimilarDto>>>;

public sealed record GetCompetitorUsageQuery(Guid Id) : IRequest<Response<CompetitorUsageDto>>;

public sealed record ListCompetitorProposalsQuery : IRequest<Response<IReadOnlyList<CompetitorProposalDto>>>;

public sealed record GetCompetitorProposalQuery(Guid ProposalId) : IRequest<Response<CompetitorProposalDto>>;

public sealed record CreateCompetitorProductCommand(CompetitorProductWriteRequest Request)
    : IRequest<Response<Guid>>, IAuditableCommand, IAuditMetadataProvider
{
    public AuditMetadata GetAuditMetadata() => CompetitorAudit.Of(AuditOperation.Create);
}

public sealed record UpdateCompetitorProductCommand(Guid CompetitorProductId, CompetitorProductWriteRequest Request)
    : IRequest<Response<CompetitorProductDto>>, IAuditableCommand, IAuditMetadataProvider
{
    public AuditMetadata GetAuditMetadata() => CompetitorAudit.Of(AuditOperation.Update);
}

public sealed record DeactivateCompetitorProductCommand(Guid CompetitorProductId, int? ExpectedVersion)
    : IRequest<Response<CompetitorProductDto>>, IAuditableCommand, IAuditMetadataProvider
{
    public AuditMetadata GetAuditMetadata() => CompetitorAudit.Of(AuditOperation.Deactivate);
}

public sealed record MergeCompetitorProductCommand(Guid CompetitorProductId, CompetitorMergeRequest Request)
    : IRequest<Response<CompetitorProductDto>>, IAuditableCommand, IAuditMetadataProvider
{
    public AuditMetadata GetAuditMetadata() => CompetitorAudit.Of(AuditOperation.Update);
}

public sealed record ProposeCompetitorProductCommand(CompetitorProposalRequest Request)
    : IRequest<Response<CompetitorProposalResult>>, IAuditableCommand, IAuditMetadataProvider
{
    public AuditMetadata GetAuditMetadata() => CompetitorAudit.Of(AuditOperation.Create);
}

public sealed record SaveCompetitorDecisionCommand(Guid ProposalId, CompetitorDecisionRequest Request)
    : IRequest<Response<CompetitorDecisionDto>>, IAuditableCommand, IAuditMetadataProvider
{
    public AuditMetadata GetAuditMetadata() => CompetitorAudit.Of(AuditOperation.Update, "CompetitorProposalDecision");
}

public sealed record SubmitCompetitorDecisionCommand(Guid ProposalId)
    : IRequest<Response<CompetitorDecisionDto>>, IAuditableCommand, IAuditMetadataProvider
{
    public AuditMetadata GetAuditMetadata() => CompetitorAudit.Of(AuditOperation.Execute, "CompetitorProposalDecision");
}

public sealed record WithdrawCompetitorDecisionCommand(Guid ProposalId)
    : IRequest<Response<CompetitorDecisionDto>>, IAuditableCommand, IAuditMetadataProvider
{
    public AuditMetadata GetAuditMetadata() => CompetitorAudit.Of(AuditOperation.Revoke, "CompetitorProposalDecision");
}

public sealed record ReviewCompetitorDecisionCommand(Guid ProposalId, CompetitorReviewDecisionRequest Request)
    : IRequest<Response<CompetitorDecisionDto>>, IAuditableCommand, IAuditMetadataProvider
{
    public AuditMetadata GetAuditMetadata() => CompetitorAudit.Of(AuditOperation.Execute, "CompetitorProposalDecision");
}

/// <summary>One handler for the whole surface: each request is a thin call onto <see cref="CompetitorProductService"/>.</summary>
public sealed class CompetitorProductHandlers :
    IRequestHandler<ListCompetitorProductsQuery, Response<CompetitorListDto>>,
    IRequestHandler<GetCompetitorProductQuery, Response<CompetitorProductDto>>,
    IRequestHandler<LookupCompetitorProductsQuery, Response<IReadOnlyList<CompetitorLookupDto>>>,
    IRequestHandler<CompetitorMergeCandidatesQuery, Response<IReadOnlyList<CompetitorSimilarDto>>>,
    IRequestHandler<GetCompetitorUsageQuery, Response<CompetitorUsageDto>>,
    IRequestHandler<ListCompetitorProposalsQuery, Response<IReadOnlyList<CompetitorProposalDto>>>,
    IRequestHandler<GetCompetitorProposalQuery, Response<CompetitorProposalDto>>,
    IRequestHandler<CreateCompetitorProductCommand, Response<Guid>>,
    IRequestHandler<UpdateCompetitorProductCommand, Response<CompetitorProductDto>>,
    IRequestHandler<DeactivateCompetitorProductCommand, Response<CompetitorProductDto>>,
    IRequestHandler<MergeCompetitorProductCommand, Response<CompetitorProductDto>>,
    IRequestHandler<ProposeCompetitorProductCommand, Response<CompetitorProposalResult>>,
    IRequestHandler<SaveCompetitorDecisionCommand, Response<CompetitorDecisionDto>>,
    IRequestHandler<SubmitCompetitorDecisionCommand, Response<CompetitorDecisionDto>>,
    IRequestHandler<WithdrawCompetitorDecisionCommand, Response<CompetitorDecisionDto>>,
    IRequestHandler<ReviewCompetitorDecisionCommand, Response<CompetitorDecisionDto>>
{
    private readonly CompetitorProductService _service;

    public CompetitorProductHandlers(CompetitorProductService service) => _service = service;

    public Task<Response<CompetitorListDto>> Handle(ListCompetitorProductsQuery r, CancellationToken ct)
        => r.IsContract
            ? _service.ListPageAsync(r, ct)
            : _service.ListAsync(r.ProductId, r.Company, r.Ingredient, r.Market, r.Reimbursement, r.Status, r.Q, r.IncludeProposed, r.Page, r.PageSize, ct);

    public Task<Response<CompetitorProductDto>> Handle(GetCompetitorProductQuery r, CancellationToken ct) => _service.GetAsync(r.Id, ct);

    public Task<Response<IReadOnlyList<CompetitorLookupDto>>> Handle(LookupCompetitorProductsQuery r, CancellationToken ct)
        => _service.LookupAsync(r.ProductId, r.IndicationNodeId, r.Market, r.Q, ct);

    public Task<Response<IReadOnlyList<CompetitorSimilarDto>>> Handle(CompetitorMergeCandidatesQuery r, CancellationToken ct)
        => _service.MergeCandidatesAsync(r.SourceId, r.Q, ct);

    public Task<Response<CompetitorUsageDto>> Handle(GetCompetitorUsageQuery r, CancellationToken ct) => _service.UsageAsync(r.Id, ct);

    public Task<Response<IReadOnlyList<CompetitorProposalDto>>> Handle(ListCompetitorProposalsQuery r, CancellationToken ct) => _service.ProposalsAsync(ct);

    public Task<Response<CompetitorProposalDto>> Handle(GetCompetitorProposalQuery r, CancellationToken ct) => _service.ProposalAsync(r.ProposalId, ct);

    public Task<Response<Guid>> Handle(CreateCompetitorProductCommand r, CancellationToken ct) => _service.CreateAsync(r.Request, ct);

    public Task<Response<CompetitorProductDto>> Handle(UpdateCompetitorProductCommand r, CancellationToken ct)
        => _service.UpdateAsync(r.CompetitorProductId, r.Request, ct);

    public Task<Response<CompetitorProductDto>> Handle(DeactivateCompetitorProductCommand r, CancellationToken ct)
        => _service.DeactivateAsync(r.CompetitorProductId, r.ExpectedVersion, ct);

    public Task<Response<CompetitorProductDto>> Handle(MergeCompetitorProductCommand r, CancellationToken ct)
        => _service.MergeAsync(r.CompetitorProductId, r.Request, ct);

    public Task<Response<CompetitorProposalResult>> Handle(ProposeCompetitorProductCommand r, CancellationToken ct) => _service.ProposeAsync(r.Request, ct);

    public Task<Response<CompetitorDecisionDto>> Handle(SaveCompetitorDecisionCommand r, CancellationToken ct)
        => _service.SaveDecisionAsync(r.ProposalId, r.Request, ct);

    public Task<Response<CompetitorDecisionDto>> Handle(SubmitCompetitorDecisionCommand r, CancellationToken ct) => _service.SubmitDecisionAsync(r.ProposalId, ct);

    public Task<Response<CompetitorDecisionDto>> Handle(WithdrawCompetitorDecisionCommand r, CancellationToken ct) => _service.WithdrawDecisionAsync(r.ProposalId, ct);

    public Task<Response<CompetitorDecisionDto>> Handle(ReviewCompetitorDecisionCommand r, CancellationToken ct)
        => _service.ReviewDecisionAsync(r.ProposalId, r.Request, ct);
}

/// <summary>
/// WP-MDM-COMP-UI §NE 2 — the export's rows (<see cref="CompetitorProductService.ExportRowsAsync"/>) and the names of our
/// products they compete with (the caller's tenant only — the Global Product repository is tenant-scoped; an id it cannot
/// name stays unnamed and is written as "could not be resolved", never as the id).
/// </summary>
public sealed class CompetitorExportHandler : IRequestHandler<ExportCompetitorProductsQuery, Response<CompetitorExportDto>>
{
    private readonly CompetitorProductService _service;
    private readonly Domain.Repositories.IGlobalProductRepository _globalProducts;

    public CompetitorExportHandler(CompetitorProductService service, Domain.Repositories.IGlobalProductRepository globalProducts)
    {
        _service = service;
        _globalProducts = globalProducts;
    }

    public async Task<Response<CompetitorExportDto>> Handle(ExportCompetitorProductsQuery request, CancellationToken ct)
    {
        var rows = await _service.ExportRowsAsync(request.Filter, request.RowCap, ct);
        if (!rows.IsSuccessful || rows.Data is null || rows.Data.Matched > request.RowCap)
        {
            return rows;
        }

        var ids = rows.Data.Items.SelectMany(r => r.CompetesWithGlobalProductIds).Distinct().ToList();
        var names = ids.Count == 0
            ? new Dictionary<Guid, string>()
            : (await _globalProducts.GetByIdsAsync(ids, ct)).GroupBy(p => p.Id).ToDictionary(g => g.Key, g => g.First().GlobalProductName);
        return Response<CompetitorExportDto>.Success(rows.Data with { ProductNames = names });
    }
}
