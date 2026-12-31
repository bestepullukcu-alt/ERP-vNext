using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Domain.Entities;

namespace Diten.CrmService.Application.Features.Knowledge.Content;

/// <summary>What the Platform answered to a file question; anything but <see cref="Ok"/> carries no data.</summary>
public enum ControlledDocumentFileOutcome
{
    Ok = 0,
    NotFound = 1,
    RangeNotSatisfiable = 2,
    Unavailable = 3
}

/// <summary>The Platform's facts of one controlled document version. The statuses are the Platform's wire values.</summary>
public sealed record ControlledDocumentFileVersion(
    Guid DocumentId, Guid VersionId, string VersionStatus, string DocumentStatus, string Checksum)
{
    /// <summary>The only document status whose file is served, and so the only one an author can bind.</summary>
    public const string ServedDocumentStatus = "ACTIVE";
}

/// <summary>The open byte stream of a version. Disposing it closes the Platform response.</summary>
public sealed class ControlledDocumentFileContent(
    ControlledDocumentFileOutcome outcome, Stream? content = null, long? length = null, string? contentRange = null,
    IDisposable? owner = null) : IDisposable
{
    public ControlledDocumentFileOutcome Outcome { get; } = outcome;
    public Stream? Content { get; } = content;
    public long? Length { get; } = length;

    /// <summary>Set exactly when the Platform answered a range (206).</summary>
    public string? ContentRange { get; } = contentRange;

    public void Dispose() => owner?.Dispose();
}

/// <summary>
/// MOD-0162-FU06 — reads ONE controlled document version from the Platform's internal endpoint with CRM's service
/// identity. Called only after CRM decided that the caller may have the content's file: the ids come from the stored
/// <see cref="KnowledgeContent.PinnedFile"/>, never from a request.
/// </summary>
public interface IControlledDocumentFileReader
{
    Task<(ControlledDocumentFileOutcome Outcome, ControlledDocumentFileVersion? Version)> GetVersionAsync(
        Guid tenantId, Guid documentId, Guid versionId, CancellationToken cancellationToken);

    /// <param name="range">A single <c>bytes=</c> range, or null for the whole file.</param>
    Task<ControlledDocumentFileContent> OpenContentAsync(
        Guid tenantId, Guid documentId, Guid versionId, string? range, CancellationToken cancellationToken);
}

/// <summary>The current version of a document, as the Platform shows it to the AUTHOR; or the coded reason why the
/// author cannot bind it.</summary>
public sealed record KnowledgeFileVersionResolution(KnowledgeContentFilePin? Version, string? ErrorCode)
{
    public static KnowledgeFileVersionResolution Resolved(KnowledgeContentFilePin version) => new(version, null);
    public static KnowledgeFileVersionResolution Failed(string code) => new(null, code);
}

/// <summary>
/// MOD-0162-FU06 — resolves the document an author binds to a content, with the AUTHOR's own token: the author must be
/// able to see AND download it, because binding it lets every reader of the content download it.
/// </summary>
public interface IKnowledgeFileVersionResolver
{
    Task<KnowledgeFileVersionResolution> ResolveCurrentAsync(Guid documentId, CancellationToken cancellationToken);
}

/// <summary>The coded failures of the content file, rendered as the <c>[code, message]</c> error pair.</summary>
internal static class KnowledgeFileFailures
{
    public static Response<T> To<T>(string code) => code switch
    {
        KnowledgeReasonCodes.FileNotAvailable => Fail<T>(code, "This content has no file available.", 404),
        KnowledgeReasonCodes.FileVersionNotPinned => Fail<T>(code, "The file version of this content is not pinned yet.", 404),
        KnowledgeReasonCodes.FileUnavailable => Fail<T>(code, "The file of this content is no longer available.", 404),
        KnowledgeReasonCodes.FileIntegrityMismatch => Fail<T>(code, "The stored file does not match the pinned version.", 502),
        KnowledgeReasonCodes.FileDocumentNotFound => Fail<T>(code, "The document was not found.", 400),
        KnowledgeReasonCodes.FileDownloadNotPermitted => Fail<T>(code, "You cannot download this document, so it cannot be bound.", 400),
        _ => Fail<T>(KnowledgeReasonCodes.FileDependencyUnavailable, "The document service cannot be reached.", 503)
    };

    private static Response<T> Fail<T>(string code, string message, int status) => Response<T>.Fail(new[] { code, message }, status);
}
