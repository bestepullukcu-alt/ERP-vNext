using Diten.CrmService.Api.Filters;
using Diten.CrmService.Application.Features.Knowledge.Content.Queries;
using Diten.CrmService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using Perms = Diten.CrmService.Application.Features.Knowledge.KnowledgePermissions;

namespace Diten.CrmService.Api.Controllers.CRM;

/// <summary>
/// MOD-0162-FU06 — the file of a published content, for whoever reads the catalog (the field rep included). The content
/// id is the only input: no document or version id is accepted. <see cref="RequireTokenTenantAttribute"/> is on both
/// actions because CRM names the tenant to the Platform's internal endpoint: it must come from the caller's token.
/// </summary>
[Authorize]
public sealed class KnowledgeContentFilesController : CustomBaseController
{
    private readonly IMediator _mediator;

    public KnowledgeContentFilesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("api/crm/knowledge/contents/{contentId:guid}/file")]
    [HasPermission(Perms.Read)]
    [RequireTokenTenant]
    public async Task<IActionResult> GetFile(Guid contentId, CancellationToken cancellationToken)
        => CreateActionResultInstance(await _mediator.Send(new GetKnowledgeContentFileQuery(contentId), cancellationToken));

    /// <summary>The bytes (200, or 206 for one range); 304 when the caller already has them. Never buffered here.</summary>
    [HttpGet("api/crm/knowledge/contents/{contentId:guid}/file/download")]
    [HasPermission(Perms.Read)]
    [RequireTokenTenant]
    public async Task<IActionResult> DownloadFile(Guid contentId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new OpenKnowledgeContentFileQuery(
                contentId, Request.Headers.Range, Request.Headers.IfNoneMatch, Request.Headers.IfRange),
            cancellationToken);
        if (!result.IsSuccessful || result.Data is null)
        {
            return CreateActionResultInstance(result);
        }

        using var file = result.Data;
        Response.StatusCode = file.StatusCode;
        Response.Headers.ETag = file.ETag;
        Response.Headers.AcceptRanges = "bytes";
        // The right to the file is checked on every request: a stored copy is used only after a 304.
        Response.Headers.CacheControl = "private, no-cache";
        // The media type is the document's own claim: a browser must not guess another one from the bytes.
        Response.Headers.XContentTypeOptions = "nosniff";
        if (file.ContentRange is not null)
        {
            Response.Headers.ContentRange = file.ContentRange;
        }

        if (file.Content is null)
        {
            return new EmptyResult();
        }

        var disposition = new ContentDispositionHeaderValue("attachment");
        disposition.SetHttpFileName(file.FileName);
        Response.Headers.ContentDisposition = disposition.ToString();
        Response.ContentType = file.MediaType;
        Response.ContentLength = file.ContentLength;
        await file.Content.CopyToAsync(Response.Body, cancellationToken);
        return new EmptyResult();
    }
}
