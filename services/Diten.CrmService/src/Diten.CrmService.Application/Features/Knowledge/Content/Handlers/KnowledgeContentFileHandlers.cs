using System.Net.Http.Headers;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Knowledge.Content.Queries;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.CrmService.Application.Features.Knowledge.Content.Handlers;

/// <summary>
/// MOD-0162-FU06 — the checks both file endpoints share, in order: the content is the tenant's and consumable NOW (every
/// caller, author included; the states are not told apart) → it names a document → its version is pinned → the Platform
/// still serves that version → its digest is the pinned one. The version served is always the pinned one, never the
/// document's current one.
/// </summary>
internal static class KnowledgeContentFileGate
{
    // The Platform's wire values. A closed list: a status this service does not know is not served.
    private static readonly string[] ServedVersionStatuses = ["ACTIVE", "SUPERSEDED"];

    public static async Task<(KnowledgeContentFilePin? Pin, string? ErrorCode)> CheckAsync(
        Guid tenantId, Guid contentId, IKnowledgeContentRepository contents, IControlledDocumentFileReader files,
        ILogger logger, CancellationToken cancellationToken)
    {
        var content = await contents.GetByIdAsync(tenantId, contentId, cancellationToken);
        if (content is null || !content.IsConsumableAt(DateTimeOffset.UtcNow) || content.DocumentId() is null)
        {
            return (null, KnowledgeReasonCodes.FileNotAvailable);
        }

        if (content.PinnedFile is not { } pin)
        {
            return (null, KnowledgeReasonCodes.FileVersionNotPinned);
        }

        var (outcome, version) = await files.GetVersionAsync(tenantId, pin.DocumentId, pin.VersionId, cancellationToken);
        if (outcome == ControlledDocumentFileOutcome.NotFound)
        {
            return (null, KnowledgeReasonCodes.FileUnavailable);
        }

        if (outcome != ControlledDocumentFileOutcome.Ok || version is null)
        {
            return (null, KnowledgeReasonCodes.FileDependencyUnavailable);
        }

        if (!string.Equals(version.DocumentStatus, ControlledDocumentFileVersion.ServedDocumentStatus, StringComparison.Ordinal)
            || !ServedVersionStatuses.Contains(version.VersionStatus, StringComparer.Ordinal))
        {
            return (null, KnowledgeReasonCodes.FileUnavailable);
        }

        if (version.DocumentId != pin.DocumentId || version.VersionId != pin.VersionId
            || !string.Equals(version.Checksum, pin.Checksum, StringComparison.OrdinalIgnoreCase))
        {
            logger.LogError("knowledge.file.integrity_mismatch ContentId={ContentId}", contentId);
            return (null, KnowledgeReasonCodes.FileIntegrityMismatch);
        }

        return (pin, null);
    }
}

public sealed class GetKnowledgeContentFileHandler(
    ITenantContext tenant, IKnowledgeContentRepository contents, IControlledDocumentFileReader files,
    ILogger<GetKnowledgeContentFileHandler> logger)
    : IRequestHandler<GetKnowledgeContentFileQuery, Response<KnowledgeContentFileDto>>
{
    public async Task<Response<KnowledgeContentFileDto>> Handle(
        GetKnowledgeContentFileQuery request, CancellationToken cancellationToken)
    {
        if (tenant.TenantId is not { } tenantId)
        {
            return Response<KnowledgeContentFileDto>.Fail("Tenant context is required.", 400);
        }

        var (pin, error) = await KnowledgeContentFileGate.CheckAsync(
            tenantId, request.ContentId, contents, files, logger, cancellationToken);
        return pin is null
            ? KnowledgeFileFailures.To<KnowledgeContentFileDto>(error!)
            : Response<KnowledgeContentFileDto>.Success(new KnowledgeContentFileDto(
                KnowledgeMapper.ToDto(pin), $"/api/crm/knowledge/contents/{request.ContentId:D}/file/download"));
    }
}

public sealed class OpenKnowledgeContentFileHandler(
    ITenantContext tenant, IKnowledgeContentRepository contents, IControlledDocumentFileReader files,
    ILogger<OpenKnowledgeContentFileHandler> logger)
    : IRequestHandler<OpenKnowledgeContentFileQuery, Response<KnowledgeContentFileDownload>>
{
    public async Task<Response<KnowledgeContentFileDownload>> Handle(
        OpenKnowledgeContentFileQuery request, CancellationToken cancellationToken)
    {
        if (tenant.TenantId is not { } tenantId)
        {
            return Response<KnowledgeContentFileDownload>.Fail("Tenant context is required.", 400);
        }

        var (pin, error) = await KnowledgeContentFileGate.CheckAsync(
            tenantId, request.ContentId, contents, files, logger, cancellationToken);
        if (pin is null)
        {
            return KnowledgeFileFailures.To<KnowledgeContentFileDownload>(error!);
        }

        // The Platform endpoint knows no conditional request: CRM answers them against the pinned digest.
        var etag = $"\"{pin.Checksum}\"";
        if (MatchesAny(request.IfNoneMatch, etag))
        {
            return Send(new KnowledgeContentFileDownload(304, etag, pin.FileName, pin.MediaType));
        }

        // A client resuming another version's download (or one that names a date) gets the whole file: its Range is not
        // forwarded, so two versions are never joined.
        var range = string.IsNullOrWhiteSpace(request.IfRange) || IsStrong(request.IfRange, etag) ? request.Range : null;
        if (!string.IsNullOrWhiteSpace(range) && !IsSatisfiable(range, pin.ByteSize))
        {
            return Send(NotSatisfiable(pin, etag));
        }

        var source = await files.OpenContentAsync(
            tenantId, pin.DocumentId, pin.VersionId, string.IsNullOrWhiteSpace(range) ? null : range, cancellationToken);
        if (source.Outcome == ControlledDocumentFileOutcome.Ok && source.Content is not null)
        {
            if (source.ContentRange is not null)
            {
                return Send(new KnowledgeContentFileDownload(
                    206, etag, pin.FileName, pin.MediaType, source.Length, source.ContentRange, source));
            }

            if (source.Length is null || source.Length == pin.ByteSize)
            {
                return Send(new KnowledgeContentFileDownload(
                    200, etag, pin.FileName, pin.MediaType, pin.ByteSize, null, source));
            }

            logger.LogError("knowledge.file.size_mismatch ContentId={ContentId}", request.ContentId);
            source.Dispose();
            return KnowledgeFileFailures.To<KnowledgeContentFileDownload>(KnowledgeReasonCodes.FileIntegrityMismatch);
        }

        source.Dispose();
        return source.Outcome switch
        {
            ControlledDocumentFileOutcome.RangeNotSatisfiable => Send(NotSatisfiable(pin, etag)),
            ControlledDocumentFileOutcome.NotFound =>
                KnowledgeFileFailures.To<KnowledgeContentFileDownload>(KnowledgeReasonCodes.FileUnavailable),
            _ => KnowledgeFileFailures.To<KnowledgeContentFileDownload>(KnowledgeReasonCodes.FileDependencyUnavailable)
        };
    }

    private static Response<KnowledgeContentFileDownload> Send(KnowledgeContentFileDownload file)
        => Response<KnowledgeContentFileDownload>.Success(file, file.StatusCode);

    private static KnowledgeContentFileDownload NotSatisfiable(KnowledgeContentFilePin pin, string etag)
        => new(416, etag, pin.FileName, pin.MediaType, ContentRange: $"bytes */{pin.ByteSize}");

    /// <summary>If-None-Match: a list; a weak tag matches (RFC 9110 weak comparison), <c>*</c> matches anything.</summary>
    private static bool MatchesAny(string? header, string etag)
        => !string.IsNullOrWhiteSpace(header)
           && header.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
               .Any(part => part == "*" || (EntityTagHeaderValue.TryParse(part, out var tag) && tag.Tag == etag));

    /// <summary>If-Range: strong comparison only; a date or anything unreadable does not match.</summary>
    private static bool IsStrong(string header, string etag)
        => EntityTagHeaderValue.TryParse(header, out var tag) && !tag.IsWeak && tag.Tag == etag;

    /// <summary>One <c>bytes</c> range that starts inside the file. Several ranges, another unit or an unreadable header
    /// are not served.</summary>
    private static bool IsSatisfiable(string header, long size)
        => RangeHeaderValue.TryParse(header, out var range)
           && string.Equals(range.Unit, "bytes", StringComparison.OrdinalIgnoreCase)
           && range.Ranges.Count == 1
           && range.Ranges.First() is var only
           && (only.From is { } from ? from < size : only.To is > 0 && size > 0);
}
