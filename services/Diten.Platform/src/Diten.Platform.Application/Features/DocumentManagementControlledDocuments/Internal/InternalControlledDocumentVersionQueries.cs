using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.DocumentRepository;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.DocumentManagementControlledDocuments.Internal;

/// <summary>MOD-0162-FU06 AC-1 — the version's record.</summary>
public sealed record GetInternalControlledDocumentVersionQuery(
    Guid TenantId, string? SourceModule, Guid DocumentId, Guid VersionId, string CorrelationId)
    : IRequest<Response<InternalControlledDocumentVersionDto>>;

/// <summary>MOD-0162-FU06 AC-4 — the version's bytes.</summary>
public sealed record OpenInternalControlledDocumentVersionQuery(
    Guid TenantId, string? SourceModule, Guid DocumentId, Guid VersionId, string CorrelationId)
    : IRequest<Response<InternalControlledDocumentVersionContent>>;

public sealed class GetInternalControlledDocumentVersionHandler
    : IRequestHandler<GetInternalControlledDocumentVersionQuery, Response<InternalControlledDocumentVersionDto>>
{
    private readonly IInternalControlledDocumentVersionReader _reader;

    public GetInternalControlledDocumentVersionHandler(
        ITenantRegistryRepository tenants,
        ITenantContext tenantContext,
        IControlledDocumentRepository documents,
        IControlledDocumentVersionRepository versions,
        IContentStorageGateway storage) =>
        _reader = new InternalControlledDocumentVersionReader(tenants, tenantContext, documents, versions, storage);

    public Task<Response<InternalControlledDocumentVersionDto>> Handle(
        GetInternalControlledDocumentVersionQuery request, CancellationToken ct) =>
        _reader.GetAsync(request.TenantId, request.SourceModule, request.DocumentId, request.VersionId, request.CorrelationId, ct);
}

public sealed class OpenInternalControlledDocumentVersionHandler
    : IRequestHandler<OpenInternalControlledDocumentVersionQuery, Response<InternalControlledDocumentVersionContent>>
{
    private readonly IInternalControlledDocumentVersionReader _reader;

    public OpenInternalControlledDocumentVersionHandler(
        ITenantRegistryRepository tenants,
        ITenantContext tenantContext,
        IControlledDocumentRepository documents,
        IControlledDocumentVersionRepository versions,
        IContentStorageGateway storage) =>
        _reader = new InternalControlledDocumentVersionReader(tenants, tenantContext, documents, versions, storage);

    public Task<Response<InternalControlledDocumentVersionContent>> Handle(
        OpenInternalControlledDocumentVersionQuery request, CancellationToken ct) =>
        _reader.OpenContentAsync(request.TenantId, request.SourceModule, request.DocumentId, request.VersionId, request.CorrelationId, ct);
}
