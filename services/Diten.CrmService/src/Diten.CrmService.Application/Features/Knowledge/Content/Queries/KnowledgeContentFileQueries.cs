using Diten.CrmService.Application.Common.Models;
using MediatR;

namespace Diten.CrmService.Application.Features.Knowledge.Content.Queries;

/// <summary>MOD-0162-FU06 — the file of a content. The only input is the content: a document or version id is never
/// accepted, so a reader cannot reach a document no published content is bound to.</summary>
public sealed record GetKnowledgeContentFileQuery(Guid ContentId) : IRequest<Response<KnowledgeContentFileDto>>;

/// <summary>The same, opened for download. The three headers are the caller's, unparsed.</summary>
public sealed record OpenKnowledgeContentFileQuery(
    Guid ContentId, string? Range = null, string? IfNoneMatch = null, string? IfRange = null)
    : IRequest<Response<KnowledgeContentFileDownload>>;

/// <summary>What the download endpoint sends: 200 / 206 with <see cref="Content"/>, or 304 / 416 without it. Whoever
/// receives it disposes it.</summary>
public sealed record KnowledgeContentFileDownload(
    int StatusCode, string ETag, string FileName, string MediaType, long? ContentLength = null,
    string? ContentRange = null, ControlledDocumentFileContent? Source = null) : IDisposable
{
    public Stream? Content => Source?.Content;

    public void Dispose() => Source?.Dispose();
}
