using System.Security.Claims;
using Diten.BuildingBlocks.ListExport;
using Diten.MdmService.Api.Export;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Features.BusinessPartner;
using Diten.MdmService.Application.Features.BusinessPartner.Commands;
using Diten.MdmService.Application.Features.BusinessPartner.Queries;
using Diten.MdmService.Infrastructure.Authorization;
using Diten.Shared.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Diten.MdmService.Api.Controllers;

/// <summary>
/// MOD-0049-FU01 — Business Partner master. MDM is the Source of Truth; MOD-0179 reads it (BUSINESS-PARTNER-READ) and
/// keeps only the id and the code.
///
/// <para>There is deliberately NO DELETE action and no role action (C-5): a partner is deactivated, roles are given on
/// create. Permission is on EVERY action, never on the class.</para>
///
/// <para>Every refusal of these eight endpoints has ONE body — <c>{ data: null, statusCode, isSuccessful: false, errors,
/// errorCodes: [{ code }] }</c> (the list-export refusal shape) — and at least one code (WP F-1 c). The Web screen's
/// shared refusal bridge reads <c>errorCodes[].code</c> and shows its own sentence under <c>Error.{CODE}</c>; what is in
/// <c>errors</c> is technical English, never shown and never holding a value.</para>
/// </summary>
[Authorize]
[ApiController]
[Route("api/mdm/business-partners")]
[BusinessPartnerUnreadableRequest]
public sealed class BusinessPartnersController : CustomBaseController
{
    private readonly IMediator _mediator;
    private readonly IRequestCorrelation _correlation;
    private readonly IPlatformAuditForwarder _audit;
    private readonly ILogger<BusinessPartnersController> _logger;

    public BusinessPartnersController(
        IMediator mediator, IRequestCorrelation correlation, IPlatformAuditForwarder audit, ILogger<BusinessPartnersController> logger)
    {
        _mediator = mediator;
        _correlation = correlation;
        _audit = audit;
        _logger = logger;
    }

    [HttpGet]
    [HasPermission("mdm.business-partners.read")]
    public async Task<IActionResult> GetList([FromQuery] GetBusinessPartnerListQuery query, CancellationToken cancellationToken)
        => Answer(await _mediator.Send(query, cancellationToken));

    /// <summary>
    /// THE FILE IS THE SCREEN (BL-452): <c>GET …/export?format=csv|xlsx&amp;columns=…</c> plus the list's own role / status /
    /// search / countryCode / orderBy / orderDir. The same filters and the same 400s as the list; every matching row up to
    /// 50 000 (more is 413 EXPORT_TOO_LARGE, no partial file). Its own key: reading a partner does not mean taking all of
    /// them away.
    /// </summary>
    [HttpGet("export")]
    [HasPermission("mdm.business-partners.export")]
    public async Task<IActionResult> Export(
        [FromQuery] string? format,
        [FromQuery] string[]? columns,
        [FromQuery] string? role,
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] string? countryCode,
        [FromQuery] string? orderBy,
        [FromQuery] string? orderDir,
        CancellationToken cancellationToken)
    {
        if (!ListExportContract.TryParseFormat(format, out var fileFormat))
            return Refusal(400, ["format must be 'csv' or 'xlsx'."], [ListExportContract.FormatInvalidCode]);
        if (!BusinessPartnerExportColumns.Set.TryResolve(columns, out var exportColumns, out _))
            return Refusal(400, ["columns holds a key that is not an exportable column."], [ListExportContract.ColumnsInvalidCode]);

        var response = await _mediator.Send(new GetBusinessPartnerExportQuery(
            new GetBusinessPartnerListQuery
            {
                Role = role, Status = status, Search = search, CountryCode = countryCode, OrderBy = orderBy, OrderDir = orderDir
            },
            ListExportContract.MaxRows), cancellationToken);
        if (!response.IsSuccessful)
            return Answer(response);

        if (Math.Max(response.Data!.TotalCount, response.Data.Items.Count) > ListExportContract.MaxRows)
            return Refusal(StatusCodes.Status413PayloadTooLarge,
                [BusinessPartnerErrorCodes.Describe(BusinessPartnerErrorCodes.ExportTooLarge)], [BusinessPartnerErrorCodes.ExportTooLarge]);

        var culture = ListExportContract.ResolveCulture(Request.Headers.AcceptLanguage.ToString());
        var content = ListExportWriter.Write(
            fileFormat, exportColumns, response.Data.Items, culture, BusinessPartnerExportColumns.Label("Title", culture));

        // The file is never kept by a browser or a proxy cache.
        Response.Headers.CacheControl = "no-store";

        // §21 read row — AUD-001 §7 requires a (fail-closed) read audit only when PERSONAL data leaves in bulk; this export
        // carries none (AC-12), so the event is best effort like every MDM write (path b): who took the register, when,
        // under which correlation id. The row count is not recorded. A failed hand-over never withholds the file.
        try
        {
            await _audit.ForwardAsync(new AuditForwardRequest(
                RequestType: BusinessPartnerAudit.ExportRequestType,
                Category: (int)AuditCategory.DataExport,
                Operation: (int)AuditOperation.Export,
                EntityType: BusinessPartnerAudit.EntityType,
                SourceModule: BusinessPartnerAudit.SourceModule,
                EntityId: null,
                Outcome: 1,
                CorrelationId: _correlation.CorrelationId), cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Business partner export audit hand-over failed; the file was still served.");
        }

        return File(content, ListExportContract.ContentType(fileFormat),
            ListExportContract.FileName(BusinessPartnerExportColumns.Screen, DateTimeOffset.UtcNow, fileFormat));
    }

    [HttpGet("{id:guid}")]
    [HasPermission("mdm.business-partners.read")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        => Answer(await _mediator.Send(new GetBusinessPartnerByIdQuery(id), cancellationToken));

    [HttpGet("{id:guid}/history")]
    [HasPermission("mdm.business-partners.read")]
    public async Task<IActionResult> GetHistory(Guid id, CancellationToken cancellationToken)
        => Answer(await _mediator.Send(new GetBusinessPartnerHistoryQuery(id), cancellationToken));

    // TenantId, Code, Status and Version are absent from the request shapes by design: a caller cannot influence them even
    // by sending them.
    [HttpPost]
    [HasPermission("mdm.business-partners.create")]
    public async Task<IActionResult> Create([FromBody] CreateBusinessPartnerRequest request, CancellationToken cancellationToken)
        => Answer(await _mediator.Send(new CreateBusinessPartnerCommand(request, Actor, CorrelationId), cancellationToken));

    // The update shape has no Roles (C-5): a `roles` member in the body is not bound and changes nothing.
    [HttpPut("{id:guid}")]
    [HasPermission("mdm.business-partners.update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] BusinessPartnerWriteRequest request, CancellationToken cancellationToken)
        => Answer(await _mediator.Send(new UpdateBusinessPartnerCommand(id, request, Actor, CorrelationId), cancellationToken));

    [HttpPost("{id:guid}/deactivate")]
    [HasPermission("mdm.business-partners.deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, [FromBody] BusinessPartnerStatusChangeRequest request, CancellationToken cancellationToken)
        => Answer(await _mediator.Send(new DeactivateBusinessPartnerCommand(id, request, Actor, CorrelationId), cancellationToken));

    [HttpPost("{id:guid}/activate")]
    [HasPermission("mdm.business-partners.activate")]
    public async Task<IActionResult> Activate(Guid id, [FromBody] BusinessPartnerStatusChangeRequest request, CancellationToken cancellationToken)
        => Answer(await _mediator.Send(new ActivateBusinessPartnerCommand(id, request, Actor, CorrelationId), cancellationToken));

    /// <summary>
    /// A success goes out as every MDM answer does; a failure goes out in the one refusal body, its codes read from what
    /// the handler or the validators said (WP F-1 c) — MDM's shared Response and ValidationBehavior are untouched.
    /// </summary>
    private IActionResult Answer<T>(Response<T> response)
    {
        if (response.IsSuccessful) return CreateActionResultInstance(response);
        var (codes, messages) = BusinessPartnerRefusal.Read(response.Errors, response.StatusCode);
        return Refusal(response.StatusCode, messages, codes);
    }

    internal static ObjectResult Refusal(int statusCode, IReadOnlyList<string> messages, IReadOnlyList<string> codes)
        => new(new
        {
            data = (object?)null,
            statusCode,
            isSuccessful = false,
            errors = messages,
            errorCodes = codes.Select(code => new { code }).ToArray()
        })
        {
            StatusCode = statusCode
        };

    /// <summary>The request's ONE normalised correlation id (Guid "D") — the history entry and the central audit share it.</summary>
    private string CorrelationId => _correlation.CorrelationId.ToString("D");

    /// <summary>Audit identity only — authorization is enforced by [HasPermission], never by this value.</summary>
    private string? Actor =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? User.FindFirst("sub")?.Value
        ?? User.Identity?.Name;
}

/// <summary>
/// A body or query the framework could not read (malformed JSON, a missing body, <c>page=abc</c>) would otherwise leave
/// as the framework's own 400 with no code. Here it leaves in this controller's refusal body with
/// MDM_BP_VALIDATION_FAILED. Only the NAMES of the unreadable members are written — the framework's messages quote the
/// rejected value, so they are not passed on. Runs before the framework's own invalid-model filter (order -2000).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
internal sealed class BusinessPartnerUnreadableRequestAttribute : ActionFilterAttribute
{
    public BusinessPartnerUnreadableRequestAttribute() => Order = -3000;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ModelState.IsValid) return;
        var members = context.ModelState
            .Where(x => x.Value is { Errors.Count: > 0 })
            .Select(x => string.IsNullOrEmpty(x.Key) ? "body" : x.Key)
            .Order(StringComparer.Ordinal);
        context.Result = BusinessPartnersController.Refusal(
            StatusCodes.Status400BadRequest,
            ["The request could not be read: " + string.Join(", ", members) + "."],
            [BusinessPartnerErrorCodes.ValidationFailed]);
    }
}
