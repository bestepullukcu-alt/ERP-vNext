using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.DocumentManagementIdentifiers;
using Diten.Platform.Application.Features.RecordCodes.Queries;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Enums.RecordCodes;
using Diten.Platform.Domain.Features.RecordCodes;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Diten.Platform.Application.Features.RecordCodes.Handlers.QueryHandlers;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — the suggestion: <c>{prefix}-{type}-{last number + 1}</c>, read and NOT reserved. No counter
/// moves, no counter document is created, the group-prefix setting is not locked, nothing is audited (a read). A preview is a
/// promise, not an allocation: a claim in between takes the next number. The Group prefix rule is DL-1 step 11's
/// (<c>AllocateRecordCodeHandler</c>) — two lines of equality; a parity test pins that both answer alike (AC-65).
/// </summary>
public sealed class PreviewRecordCodeHandler : IRequestHandler<PreviewRecordCodeQuery, Response<RecordCodePreviewResult>>
{
    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ITenantRegistryRepository _tenants;
    private readonly IRecordCodeGroupPrefixRepository _groupPrefixes;
    private readonly IRecordCodeCounterReader _counters;
    private readonly IOptions<DocumentCodingOptions> _documentCoding;
    private readonly ILogger<PreviewRecordCodeHandler> _logger;
    private readonly IRecordCodePlatformCounterRepository? _platformCounters;

    public PreviewRecordCodeHandler(
        IPlatformTransactionExecutor transactions,
        ITenantRegistryRepository tenants,
        IRecordCodeGroupPrefixRepository groupPrefixes,
        IRecordCodeCounterReader counters,
        IOptions<DocumentCodingOptions> documentCoding,
        ILogger<PreviewRecordCodeHandler> logger,
        IRecordCodePlatformCounterRepository? platformCounters = null)
    {
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _groupPrefixes = groupPrefixes ?? throw new ArgumentNullException(nameof(groupPrefixes));
        _counters = counters ?? throw new ArgumentNullException(nameof(counters));
        _documentCoding = documentCoding ?? throw new ArgumentNullException(nameof(documentCoding));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _platformCounters = platformCounters;
    }

    public async Task<Response<RecordCodePreviewResult>> Handle(PreviewRecordCodeQuery query, CancellationToken cancellationToken)
    {
        var info = new RecordCodeAssignmentRequestInfo(query.TenantId, query.CallerService, nameof(PreviewRecordCodeQuery),
            AuditOperation.Unknown, query.RecordType, Guid.Empty, query.CorrelationId);

        // DL-4 §8.18 item 2 — the Platform arm (a query with no tenant; only the port's platform defence builds one): no
        // tenant, no prefix — {TYPE}-{platform counter + 1}, read and NOT reserved.
        if (query.TenantId == Guid.Empty)
        {
            var (platformDefinition, platformRefusal) =
                RecordCodePlatformSteps.Common(query.RecordType, query.AllowedRecordTypes, query.HasRequiredPermission);
            if (platformRefusal is not null)
            {
                return await RecordCodePlatformSteps.RefuseAsync<RecordCodePreviewResult>(
                    refusalWriter: null, _transactions, _logger, info, platformRefusal, attemptedCode: null, cancellationToken);
            }

            var platformCounters = _platformCounters
                                   ?? throw new PlatformTransactionUnavailableException("The platform record-code counter store is not registered.");
            var lastPlatformNumber = await platformCounters.PeekLastNumberAsync(platformDefinition!.RecordType, cancellationToken);
            return Response<RecordCodePreviewResult>.Success(
                new RecordCodePreviewResult(
                    RecordCodeAssignmentWriter.PlatformCode(platformDefinition.RecordType, lastPlatformNumber + 1), IsReserved: false),
                200,
                query.CorrelationId);
        }

        // Steps 1–5. A read: refusals answer with the same status and reason_code but write no row (AUD-001 §7).
        var (definition, refusal) = await RecordCodeAssignmentSteps.CommonAsync(
            _tenants, query.TenantId, query.RecordType, query.AllowedRecordTypes, query.HasRequiredPermission, cancellationToken);
        if (refusal is not null)
        {
            return await RefuseAsync(info, refusal, cancellationToken);
        }

        // Step 14 — the prefix. DL-3's catalogue has Group types only; the LegalEntity arm (an MDM read) comes with the slice
        // that opens such a type (§2.5).
        if (!definition!.Allows(RecordCodePrefixScope.Group))
        {
            return await RefuseAsync(info, new RecordCodeAssignmentVerdict(422, RecordCodeReasonCodes.ScopeInvalid, AuditOutcome.Failed, 14),
                cancellationToken);
        }

        var setting = await _groupPrefixes.GetAsync(query.TenantId, cancellationToken);
        if (setting is null)
        {
            return await RefuseAsync(info, new RecordCodeAssignmentVerdict(409, RecordCodeReasonCodes.GroupPrefixMissing, AuditOutcome.Failed, 14),
                cancellationToken);
        }

        var orgPrefix = _documentCoding.Value.OrgPrefix;
        if (!string.Equals(setting.GroupPrefix, orgPrefix, StringComparison.Ordinal))
        {
            _logger.LogError(
                "Record-code group prefix {GroupPrefix} of tenant {TenantId} differs from the effective document OrgPrefix {OrgPrefix}; no code suggested.",
                setting.GroupPrefix, query.TenantId, orgPrefix);
            return await RefuseAsync(info, new RecordCodeAssignmentVerdict(409, RecordCodeReasonCodes.GroupPrefixMismatch, AuditOutcome.Failed, 14),
                cancellationToken);
        }

        var last = await _counters.PeekLastNumberAsync(query.TenantId, orgPrefix, definition.RecordType, cancellationToken);
        return Response<RecordCodePreviewResult>.Success(
            new RecordCodePreviewResult(RecordCodeFormat.Format(orgPrefix, definition.RecordType, last + 1), IsReserved: false),
            200,
            query.CorrelationId);
    }

    private Task<Response<RecordCodePreviewResult>> RefuseAsync(
        RecordCodeAssignmentRequestInfo info, RecordCodeAssignmentVerdict verdict, CancellationToken cancellationToken) =>
        RecordCodeAssignmentSteps.RefuseAsync<RecordCodePreviewResult>(
            refusalWriter: null, _transactions, _logger, info, verdict, attemptedCode: null, cancellationToken);
}
