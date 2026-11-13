using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.RecordCodes.Queries;

/// <summary>MOD-0040-FU02 DL-3 §8.17 — every ownership row of one record, oldest first. A read: never audited (AUD-001 §7).</summary>
public sealed record GetRecordCodeHistoryQuery(
    Guid TenantId,
    Guid OnBehalfOfUserId,
    string CallerService,
    IReadOnlySet<string> AllowedRecordTypes,
    string RecordType,
    Guid RecordId,
    bool HasRequiredPermission,
    string CorrelationId)
    : IRequest<Response<IReadOnlyList<RecordCodeHistoryEntry>>>;
