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
    private readonly IRecordCodePlatformClaimRepository? _platformClaims;

    public GetRecordCodeHistoryHandler(
        IPlatformTransactionExecutor transactions,
        ITenantRegistryRepository tenants,
        IRecordCodeClaimRepository claims,
        ILogger<GetRecordCodeHistoryHandler> logger,
        IRecordCodePlatformClaimRepository? platformClaims = null)
    {
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _platformClaims = platformClaims;
    }

    public async Task<Response<IReadOnlyList<RecordCodeHistoryEntry>>> Handle(
        GetRecordCodeHistoryQuery query, CancellationToken cancellationToken)
    {
        var info = new RecordCodeAssignmentRequestInfo(query.TenantId, query.CallerService, nameof(GetRecordCodeHistoryQuery),
            AuditOperation.Unknown, query.RecordType, query.RecordId, query.CorrelationId);

        // DL-4 §8.18 item 2 — the Platform arm (a query with no tenant): the tenant-less ledger's rows of the record.
        if (query.TenantId == Guid.Empty)
        {
            return await HandlePlatformAsync(query, info, cancellationToken);
        }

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

    private async Task<Response<IReadOnlyList<RecordCodeHistoryEntry>>> HandlePlatformAsync(
        GetRecordCodeHistoryQuery query, RecordCodeAssignmentRequestInfo info, CancellationToken cancellationToken)
    {
        var (definition, refusal) = RecordCodePlatformSteps.Common(query.RecordType, query.AllowedRecordTypes, query.HasRequiredPermission);
        if (refusal is null && query.RecordId == Guid.Empty)
        {
            refusal = new RecordCodeAssignmentVerdict(400, RecordCodeReasonCodes.RequestInvalid, AuditOutcome.Failed, 6);
        }

        if (refusal is not null)
        {
            return await RefusePlatformAsync(info, refusal, cancellationToken);
        }

        var platformClaims = _platformClaims
                             ?? throw new PlatformTransactionUnavailableException("The platform record-code claim store is not registered.");
        var rows = await platformClaims.ListHistoryAsync(definition!.RecordType, query.RecordId, cancellationToken);
        if (rows.Count == 0)
        {
            // Step 7 — a record whose code was given before the engine (and never changed since) has no row: the one 404 body.
            return await RefusePlatformAsync(
                info, new RecordCodeAssignmentVerdict(404, RecordCodeReasonCodes.NotAssigned, AuditOutcome.Denied, 7), cancellationToken);
        }

        IReadOnlyList<RecordCodeHistoryEntry> history = rows
            .Select(row => new RecordCodeHistoryEntry(
                row.Code, row.Origin, row.Status, row.Reason, row.ClaimedAtUtc, row.ClaimedBy, row.RetiredAtUtc, row.RetiredBy,
                row.ReplacedByCode, row.LockedAtUtc, row.LockedBy))
            .ToList();
        return Response<IReadOnlyList<RecordCodeHistoryEntry>>.Success(history, 200, query.CorrelationId);
    }

    private Task<Response<IReadOnlyList<RecordCodeHistoryEntry>>> RefusePlatformAsync(
        RecordCodeAssignmentRequestInfo info, RecordCodeAssignmentVerdict verdict, CancellationToken cancellationToken) =>
        RecordCodePlatformSteps.RefuseAsync<IReadOnlyList<RecordCodeHistoryEntry>>(
            refusalWriter: null, _transactions, _logger, info, verdict, attemptedCode: null, cancellationToken);

    private Task<Response<IReadOnlyList<RecordCodeHistoryEntry>>> RefuseAsync(
        RecordCodeAssignmentRequestInfo info, RecordCodeAssignmentVerdict verdict, CancellationToken cancellationToken) =>
        RecordCodeAssignmentSteps.RefuseAsync<IReadOnlyList<RecordCodeHistoryEntry>>(
            refusalWriter: null, _transactions, _logger, info, verdict, attemptedCode: null, cancellationToken);
}
