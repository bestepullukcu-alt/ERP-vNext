using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.RecordCodes.Commands;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — the usage lock of an İKİSİ DE code. No permission verdict on purpose (step 4 is absent): the
/// lock is the result of the consumer's own <c>[HasPermission]</c>-gated command, whose user need not manage the type; the
/// actor is still the verified tenant user (defence, steps 1–3 and 5). Not <c>IAuditableCommand</c> (§21.5, Table G).
/// </summary>
public sealed record LockRecordCodeCommand(
    Guid TenantId,
    Guid OnBehalfOfUserId,
    string CallerService,
    IReadOnlySet<string> AllowedRecordTypes,
    string RecordType,
    Guid RecordId,
    string CorrelationId)
    : IRequest<Response<RecordCodeLockResult>>;
