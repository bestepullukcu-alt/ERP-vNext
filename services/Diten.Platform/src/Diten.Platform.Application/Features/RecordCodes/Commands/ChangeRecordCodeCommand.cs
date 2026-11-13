using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.RecordCodes.Commands;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — a reasoned change of an İKİSİ DE code (RCS-001 §2): the active code retires and is never given
/// again, the new typed code becomes active, and Table F (old code, new code, reason, person, time) is written in the same
/// transaction. Not <c>IAuditableCommand</c> / <c>ITransactionOwnedAuditCommand</c> (§21.5).
/// </summary>
public sealed record ChangeRecordCodeCommand(
    Guid TenantId,
    Guid OnBehalfOfUserId,
    string CallerService,
    IReadOnlySet<string> AllowedRecordTypes,
    string RecordType,
    Guid RecordId,
    string? ExpectedCurrentCode,
    string? NewCode,
    string? Reason,
    bool HasRequiredPermission,
    string CorrelationId)
    : IRequest<Response<RecordCodeChangeResult>>;
