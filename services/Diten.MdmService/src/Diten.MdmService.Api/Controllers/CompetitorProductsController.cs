using Diten.BuildingBlocks.ListExport;
using Diten.MdmService.Api.Export;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Features.CompetitorProducts;
using Diten.MdmService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.MdmService.Api.Controllers;

/// <summary>
/// WP-VW-W4 (W4-BE-b2, §2.6) — competitor products (MOD-0290, a separate record from our Global Products). Read:
/// <c>mdm.competitor-products.read</c>; direct writes (create / update incl. prices / deactivate / merge two active records)
/// and the proposal decision: <c>.manage</c>; a rep's "not in the list" proposal: <c>.propose</c>. There is deliberately NO
/// DELETE: a record ends inactive, merged (→ survivor) or rejected. The decision on a proposal is approved through MOD-0023
/// (template MDM-COMP-PROPOSAL) — the MDM applies it when the approval outcome arrives.
/// </summary>
[Authorize]
[ApiController]
[Route("api/mdm/competitor-products")]
public sealed class CompetitorProductsController : CustomBaseController
{
    private readonly IMediator _mediator;
    private readonly IRequestCorrelation _correlation;
    private readonly IPlatformAuditForwarder _audit;
    private readonly ILogger<CompetitorProductsController> _logger;

    public CompetitorProductsController(
        IMediator mediator, IRequestCorrelation correlation, IPlatformAuditForwarder audit, ILogger<CompetitorProductsController> logger)
    {
        _mediator = mediator;
        _correlation = correlation;
        _audit = audit;
        _logger = logger;
    }

    // ── reads ──

    /// <summary>
    /// The list. Legacy (none, or <c>page</c> / <c>pageSize</c>): answered exactly as before. WP-MDM-COMP-UI §NE 1 — with
    /// <c>start</c> or <c>length</c> it is the shared server-mode list (<c>search</c>, <c>orderBy</c> name | company | status |
    /// updatedAt, <c>orderDir</c>; <c>length</c> ≤ 500; anything else a 400) answering <c>filteredTotal</c> too.
    /// </summary>
    [HttpGet]
    [HasPermission(CompetitorPermissions.Read)]
    public async Task<IActionResult> List([FromQuery] Guid? productId, [FromQuery] string? company, [FromQuery] string? ingredient,
        [FromQuery] string? market, [FromQuery] string? reimbursement, [FromQuery] string? status, [FromQuery] string? q,
        [FromQuery] string? includeProposed, [FromQuery] int? page, [FromQuery] int? pageSize,
        [FromQuery] int? start, [FromQuery] int? length, [FromQuery] string? search, [FromQuery] string? orderBy, [FromQuery] string? orderDir,
        CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new ListCompetitorProductsQuery(productId, company, ingredient, market,
            reimbursement, status, q, includeProposed, page, pageSize, start, length, search, orderBy, orderDir), ct));

    /// <summary>
    /// WP-MDM-COMP-UI §NE 2 — THE FILE IS THE SCREEN: <c>GET api/mdm/competitor-products/export?format=csv|xlsx&amp;columns=…</c>
    /// plus the list's own filters, search and order. Every matching row up to 50 000 (more is 413 EXPORT_TOO_LARGE, no
    /// partial file); the same 400 as the list for a bad order. Reading the list is enough (no new key: whoever reads it could
    /// already save it from the screen).
    /// </summary>
    [HttpGet("export")]
    [HasPermission(CompetitorPermissions.Read)]
    public async Task<IActionResult> Export([FromQuery] string? format, [FromQuery] string[]? columns,
        [FromQuery] Guid? productId, [FromQuery] string? company, [FromQuery] string? ingredient, [FromQuery] string? market,
        [FromQuery] string? reimbursement, [FromQuery] string? status, [FromQuery] string? includeProposed,
        [FromQuery] string? search, [FromQuery] string? orderBy, [FromQuery] string? orderDir, CancellationToken ct)
    {
        if (!ListExportContract.TryParseFormat(format, out var fileFormat))
            return ExportRefusal(400, "format must be 'csv' or 'xlsx'.", ListExportContract.FormatInvalidCode);
        if (!CompetitorExportColumns.For(new Dictionary<Guid, string>()).TryResolve(columns, out _, out var columnsError))
            return ExportRefusal(400, columnsError!, ListExportContract.ColumnsInvalidCode);

        var response = await _mediator.Send(new ExportCompetitorProductsQuery(
            new ListCompetitorProductsQuery(productId, company, ingredient, market, reimbursement, status, null, includeProposed,
                Search: search, OrderBy: orderBy, OrderDir: orderDir),
            ListExportContract.MaxRows), ct);
        if (!response.IsSuccessful)
            return CreateActionResultInstance(response);

        var matched = Math.Max(response.Data!.Matched, response.Data.Items.Count);
        if (matched > ListExportContract.MaxRows)
            return ExportRefusal(StatusCodes.Status413PayloadTooLarge,
                $"{matched} records match; an export carries at most {ListExportContract.MaxRows}. Narrow the filter.", ListExportContract.TooLargeCode);

        CompetitorExportColumns.For(response.Data.ProductNames).TryResolve(columns, out var exportColumns, out _);
        var culture = ListExportContract.ResolveCulture(Request.Headers.AcceptLanguage.ToString());
        var content = ListExportWriter.Write(fileFormat, exportColumns, response.Data.Items, culture, CompetitorExportColumns.Label("Title", culture));

        // A tenant's list file is never kept by a browser or a proxy cache.
        Response.Headers.CacheControl = "no-store";

        // The brand export's rule (AUD-001 §7): no PERSONAL data leaves (no person column), so the event is best effort — who
        // took the list, when, under which correlation id; a failed hand-over never withholds the file.
        try
        {
            await _audit.ForwardAsync(new AuditForwardRequest(
                RequestType: "CompetitorProductListExport",
                Category: (int)AuditCategory.DataExport,
                Operation: (int)AuditOperation.Export,
                EntityType: "CompetitorProduct",
                SourceModule: "competitor-products",
                EntityId: null,
                Outcome: 1,
                CorrelationId: _correlation.CorrelationId), ct);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Competitor products export audit hand-over failed; the file was still served.");
        }

        return File(content, ListExportContract.ContentType(fileFormat),
            ListExportContract.FileName(CompetitorExportColumns.Screen, DateTimeOffset.UtcNow, fileFormat));
    }

    // The refusal body every list-export service speaks (isSuccessful, statusCode, errors, errorCodes[{ code }]).
    private ObjectResult ExportRefusal(int statusCode, string message, string code) => StatusCode(statusCode, new
    {
        data = (object?)null,
        statusCode,
        isSuccessful = false,
        errors = new[] { message },
        errorCodes = new[] { new { code } }
    });

    /// <summary>The report's short list (active + the caller's own proposals; the market card).</summary>
    [HttpGet("lookup")]
    [HasPermission(CompetitorPermissions.Read)]
    public async Task<IActionResult> Lookup([FromQuery] Guid? productId, [FromQuery] Guid? indicationNodeId, [FromQuery] string? market,
        [FromQuery] string? q, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new LookupCompetitorProductsQuery(productId, indicationNodeId, market, q), ct));

    [HttpGet("{id:guid}")]
    [HasPermission(CompetitorPermissions.Read)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetCompetitorProductQuery(id), ct));

    [HttpGet("{id:guid}/usage")]
    [HasPermission(CompetitorPermissions.Read)]
    public async Task<IActionResult> Usage(Guid id, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetCompetitorUsageQuery(id), ct));

    [HttpGet("merge-candidates")]
    [HasPermission(CompetitorPermissions.Manage)]
    public async Task<IActionResult> MergeCandidates([FromQuery] Guid? sourceId, [FromQuery] string? q, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new CompetitorMergeCandidatesQuery(sourceId, q), ct));

    // ── direct writes (no approval) ──

    [HttpPost]
    [HasPermission(CompetitorPermissions.Manage)]
    public async Task<IActionResult> Create([FromBody] CompetitorProductWriteRequest request, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new CreateCompetitorProductCommand(request), ct));

    [HttpPut("{id:guid}")]
    [HasPermission(CompetitorPermissions.Manage)]
    public async Task<IActionResult> Update(Guid id, [FromBody] CompetitorProductWriteRequest request, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new UpdateCompetitorProductCommand(id, request), ct));

    [HttpPost("{id:guid}/deactivate")]
    [HasPermission(CompetitorPermissions.Manage)]
    public async Task<IActionResult> Deactivate(Guid id, [FromBody] CompetitorVersionRequest? request, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new DeactivateCompetitorProductCommand(id, request?.ExpectedVersion), ct));

    /// <summary>Two ACTIVE records, directly (<c>confirm: true</c> — irreversible).</summary>
    [HttpPost("{id:guid}/merge")]
    [HasPermission(CompetitorPermissions.Manage)]
    public async Task<IActionResult> Merge(Guid id, [FromBody] CompetitorMergeRequest request, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new MergeCompetitorProductCommand(id, request), ct));

    // ── the rep proposal + the decision ──

    [HttpPost("proposals")]
    [HasPermission(CompetitorPermissions.Propose)]
    public async Task<IActionResult> Propose([FromBody] CompetitorProposalRequest request, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new ProposeCompetitorProductCommand(request), ct));

    [HttpGet("proposals")]
    [HasPermission(CompetitorPermissions.Manage)]
    public async Task<IActionResult> Proposals(CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new ListCompetitorProposalsQuery(), ct));

    [HttpGet("proposals/{proposalId:guid}")]
    [HasPermission(CompetitorPermissions.Manage)]
    public async Task<IActionResult> Proposal(Guid proposalId, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetCompetitorProposalQuery(proposalId), ct));

    [HttpPut("proposals/{proposalId:guid}/decision")]
    [HasPermission(CompetitorPermissions.Manage)]
    public async Task<IActionResult> SaveDecision(Guid proposalId, [FromBody] CompetitorDecisionRequest request, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new SaveCompetitorDecisionCommand(proposalId, request), ct));

    [HttpPost("proposals/{proposalId:guid}/decision/submit")]
    [HasPermission(CompetitorPermissions.Manage)]
    public async Task<IActionResult> SubmitDecision(Guid proposalId, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new SubmitCompetitorDecisionCommand(proposalId), ct));

    [HttpPost("proposals/{proposalId:guid}/decision/withdraw")]
    [HasPermission(CompetitorPermissions.Manage)]
    public async Task<IActionResult> WithdrawDecision(Guid proposalId, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new WithdrawCompetitorDecisionCommand(proposalId), ct));

    /// <summary>The reviewer's decision on the SAME Work Center task: <c>approve</c> | <c>return</c> (a return needs a note).</summary>
    [HttpPost("proposals/{proposalId:guid}/decision/approve-reject")]
    [HasPermission(CompetitorPermissions.Manage)]
    public async Task<IActionResult> ReviewDecision(Guid proposalId, [FromBody] CompetitorReviewDecisionRequest request, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new ReviewCompetitorDecisionCommand(proposalId, request), ct));
}
