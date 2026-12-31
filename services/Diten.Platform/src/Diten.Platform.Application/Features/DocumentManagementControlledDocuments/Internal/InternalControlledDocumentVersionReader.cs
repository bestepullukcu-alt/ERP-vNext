using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.DocumentRepository;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Entities.DocumentManagement;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;

namespace Diten.Platform.Application.Features.DocumentManagementControlledDocuments.Internal;

/// <summary>
/// MOD-0162-FU06 §3.1 / AC-1 — one controlled-document version as a service reads it. Never the object key or the storage
/// provider: where the bytes live is the Platform's business.
/// </summary>
public sealed record InternalControlledDocumentVersionDto(
    Guid DocumentId,
    Guid VersionId,
    int VersionNumber,
    string VersionStatus,
    string DocumentStatus,
    string FileName,
    string MediaType,
    long ByteSize,
    string Checksum,
    string ChecksumAlgorithm,
    DateTimeOffset UploadedAt);

/// <summary>The bytes of the version that was ASKED for. The stream is seekable, so MVC can answer a byte range.</summary>
public sealed record InternalControlledDocumentVersionContent(Stream Content, string MediaType, string FileName);

/// <summary>
/// MOD-0162-FU06 §3.1 — which module may read a controlled-document version through the key-only door: an explicit list, CRM
/// only. The precedent is <c>InternalDocumentRepositoryAccess</c>; this one is separate because the two doors open different
/// stores.
/// </summary>
public static class InternalControlledDocumentReadAccess
{
    internal static readonly IReadOnlySet<string> Readers = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "CRM" };

    public static bool CanRead(string? sourceModule) =>
        !string.IsNullOrWhiteSpace(sourceModule) && Readers.Contains(sourceModule.Trim());
}

public interface IInternalControlledDocumentVersionReader
{
    Task<Response<InternalControlledDocumentVersionDto>> GetAsync(
        Guid tenantId, string? sourceModule, Guid documentId, Guid versionId, string correlationId, CancellationToken ct = default);

    Task<Response<InternalControlledDocumentVersionContent>> OpenContentAsync(
        Guid tenantId, string? sourceModule, Guid documentId, Guid versionId, string correlationId, CancellationToken ct = default);
}

/// <summary>
/// MOD-0162-FU06 DL-1 — the read behind <c>api/internal/document-management/controlled-documents/*</c>. The key check is the
/// controller's; everything after it is here, in this order: the request's shape (400) → the tenant exists and is Active (404)
/// → the asking module is on the list (404) → the tenant is pinned → the document and its version (404).
/// <para>
/// It answers the version it was asked for, whatever its status and whether or not a newer one exists, and reports both
/// statuses: whether a version may be shown is the consumer's decision (pack §2). The user path's Layer 1 / Layer 2 checks are
/// not repeated — the author proved them with their own token when they bound the document (pack §4.1 rule 2, §14).
/// </para>
/// </summary>
public sealed class InternalControlledDocumentVersionReader : IInternalControlledDocumentVersionReader
{
    public const string ReasonBadRequest = "INTERNAL_CONTROLLED_DOCUMENT_BAD_REQUEST";
    public const string ChecksumAlgorithm = "sha256";

    private readonly ITenantRegistryRepository _tenants;
    private readonly ITenantContext _tenantContext;
    private readonly IControlledDocumentRepository _documents;
    private readonly IControlledDocumentVersionRepository _versions;
    private readonly IContentStorageGateway _storage;

    public InternalControlledDocumentVersionReader(
        ITenantRegistryRepository tenants,
        ITenantContext tenantContext,
        IControlledDocumentRepository documents,
        IControlledDocumentVersionRepository versions,
        IContentStorageGateway storage)
    {
        _tenants = tenants;
        _tenantContext = tenantContext;
        _documents = documents;
        _versions = versions;
        _storage = storage;
    }

    public async Task<Response<InternalControlledDocumentVersionDto>> GetAsync(
        Guid tenantId, string? sourceModule, Guid documentId, Guid versionId, string correlationId, CancellationToken ct = default)
    {
        var (document, version, refusal) = await FindAsync(tenantId, sourceModule, documentId, versionId, ct);
        if (document is null || version is null)
        {
            return Refuse<InternalControlledDocumentVersionDto>(refusal, correlationId);
        }

        return Response<InternalControlledDocumentVersionDto>.Success(
            new InternalControlledDocumentVersionDto(
                document.Id,
                version.Id,
                version.VersionNumber,
                version.VersionStatus.ToWire(),
                document.Status.ToWire(),
                version.FileRef.FileName,
                version.FileRef.MediaType,
                version.FileRef.ByteSize,
                version.Checksum,
                ChecksumAlgorithm,
                version.UploadedAt),
            correlationId: correlationId);
    }

    public async Task<Response<InternalControlledDocumentVersionContent>> OpenContentAsync(
        Guid tenantId, string? sourceModule, Guid documentId, Guid versionId, string correlationId, CancellationToken ct = default)
    {
        var (_, version, refusal) = await FindAsync(tenantId, sourceModule, documentId, versionId, ct);
        if (version is null)
        {
            return Refuse<InternalControlledDocumentVersionContent>(refusal, correlationId);
        }

        var stream = await _storage.OpenReadAsync(version.FileRef.StorageProvider, version.FileRef.ObjectKey, ct);
        if (!stream.IsSuccessful || stream.Data is null)
        {
            return Response<InternalControlledDocumentVersionContent>.Fail(
                stream.Errors, stream.StatusCode == 0 ? 503 : stream.StatusCode,
                stream.ReasonCode ?? DocumentRepositoryReasonCodes.StorageUnavailable, correlationId);
        }

        return Response<InternalControlledDocumentVersionContent>.Success(
            new InternalControlledDocumentVersionContent(stream.Data.Content, version.FileRef.MediaType, version.FileRef.FileName),
            correlationId: correlationId);
    }

    private async Task<(ControlledDocument? Document, ControlledDocumentVersion? Version, int Refusal)> FindAsync(
        Guid tenantId, string? sourceModule, Guid documentId, Guid versionId, CancellationToken ct)
    {
        if (tenantId == Guid.Empty || documentId == Guid.Empty || versionId == Guid.Empty || string.IsNullOrWhiteSpace(sourceModule))
        {
            return (null, null, 400);
        }

        var tenant = await _tenants.GetByIdAsync(tenantId, ct);
        if (tenant is null || tenant.Status != TenantStatus.Active || !InternalControlledDocumentReadAccess.CanRead(sourceModule))
        {
            return (null, null, 404);
        }

        // The repositories filter by the pinned tenant and hide soft-deleted rows: another tenant's version and a deleted one
        // are simply not found, and the answer never says which.
        using var scope = TenantScope.Begin(_tenantContext, tenantId);
        var document = await _documents.GetByIdAsync(documentId, ct);
        var version = document is null ? null : await _versions.GetByIdAsync(versionId, ct);
        return document is null || version is null || version.DocumentId != document.Id
            ? (null, null, 404)
            : (document, version, 0);
    }

    private static Response<T> Refuse<T>(int statusCode, string correlationId) =>
        statusCode == 400
            ? Response<T>.Fail("tenantId, sourceModule, documentId and versionId are required.", 400, ReasonBadRequest, correlationId)
            : Response<T>.Fail("Not found.", 404, DocumentRepositoryReasonCodes.NotFoundNonLeakage, correlationId);
}
