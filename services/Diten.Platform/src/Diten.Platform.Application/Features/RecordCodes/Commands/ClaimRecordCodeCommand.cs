using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.RecordCodes.Commands;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — the record's İKİSİ DE code at creation. Not <c>IAuditableCommand</c> and not
/// <c>ITransactionOwnedAuditCommand</c>: the handler writes Table E in the claim's own transaction and every refusal in its
/// own short transaction (the DL-1 <c>AllocateRecordCodeCommand</c> pattern, §21.5). The fields carry the DL-1 command's
/// names; everything comes from the verified principal, never from a body.
/// </summary>
public sealed record ClaimRecordCodeCommand(
    Guid TenantId,
    Guid OnBehalfOfUserId,
    string CallerService,
    IReadOnlySet<string> AllowedRecordTypes,
    string RecordType,
    Guid RecordId,
    string? ManualCode,
    string? Reason,
    bool HasRequiredPermission,
    string CorrelationId)
    : IRequest<Response<RecordCodeClaimResult>>;
