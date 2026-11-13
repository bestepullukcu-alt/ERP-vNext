using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.RecordCodes.Queries;

/// <summary>MOD-0040-FU02 DL-3 §8.17 — the type's next system code, not reserved. A read: never audited (AUD-001 §7).</summary>
public sealed record PreviewRecordCodeQuery(
    Guid TenantId,
    Guid OnBehalfOfUserId,
    string CallerService,
    IReadOnlySet<string> AllowedRecordTypes,
    string RecordType,
    bool HasRequiredPermission,
    string CorrelationId)
    : IRequest<Response<RecordCodePreviewResult>>;
