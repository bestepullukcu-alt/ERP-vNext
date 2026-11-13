using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.RecordCodes.Queries;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.RecordCodes.Handlers.QueryHandlers;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — the change history of one record: every ownership row (active, retired, lock time, reason,
/// person), oldest first. A record with no row in this tenant — absent or another tenant's — is the one 404 body. A read:
/// refusals write no row (AUD-001 §7).
/// </summary>
public sealed class GetRecordCodeHistoryHandler
    : IRequestHandler<GetRecordCodeHistoryQuery, Response<IReadOnlyList<RecordCodeHistoryEntry>>>
{
    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ITenantRegistryRepository _tenants;
    private readonly IRecordCodeClaimRepository _claims;
    private readonly ILogger<GetRecordCodeHistoryHandler> _logger;

    public GetRecordCodeHistoryHandler(
        IPlatformTransactionExecutor transactions,
        ITenantRegistryRepository tenants,
        IRecordCodeClaimRepository claims,
        ILogger<GetRecordCodeHistoryHandler> logger)
    {
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Response<IReadOnlyList<RecordCodeHistoryEntry>>> Handle(
        GetRecordCodeHistoryQuery query, CancellationToken cancellationToken)
    {
        var info = new RecordCodeAssignmentRequestInfo(query.TenantId, query.CallerService, nameof(GetRecordCodeHistoryQuery),
            AuditOperation.Unknown, query.RecordType, query.RecordId, query.CorrelationId);

        var (_, refusal) = await RecordCodeAssignmentSteps.CommonAsync(
            _tenants, query.TenantId, query.RecordType, query.AllowedRecordTypes, query.HasRequiredPermission, cancellationToken);
        if (refusal is null && query.RecordId == Guid.Empty)
        {
            refusal = new RecordCodeAssignmentVerdict(400, RecordCodeReasonCodes.RequestInvalid, AuditOutcome.Failed, 6);
        }

        if (refusal is not null)
        {
            return await RefuseAsync(info, refusal, cancellationToken);
        }

        // Step 7 — no row at all is the one "not assigned" body.
        var rows = await _claims.ListHistoryAsync(query.TenantId, query.RecordType, query.RecordId, cancellationToken);
        if (rows.Count == 0)
        {
            return await RefuseAsync(info, new RecordCodeAssignmentVerdict(404, RecordCodeReasonCodes.NotAssigned, AuditOutcome.Denied, 7),
                cancellationToken);
        }

        IReadOnlyList<RecordCodeHistoryEntry> history = rows
            .Select(row => new RecordCodeHistoryEntry(
                row.Code, row.Origin, row.Status, row.Reason, row.ClaimedAtUtc, row.ClaimedBy, row.RetiredAtUtc, row.RetiredBy,
                row.ReplacedByCode, row.LockedAtUtc, row.LockedBy))
            .ToList();
        return Response<IReadOnlyList<RecordCodeHistoryEntry>>.Success(history, 200, query.CorrelationId);
    }

    private Task<Response<IReadOnlyList<RecordCodeHistoryEntry>>> RefuseAsync(
        RecordCodeAssignmentRequestInfo info, RecordCodeAssignmentVerdict verdict, CancellationToken cancellationToken) =>
        RecordCodeAssignmentSteps.RefuseAsync<IReadOnlyList<RecordCodeHistoryEntry>>(
            refusalWriter: null, _transactions, _logger, info, verdict, attemptedCode: null, cancellationToken);
}
