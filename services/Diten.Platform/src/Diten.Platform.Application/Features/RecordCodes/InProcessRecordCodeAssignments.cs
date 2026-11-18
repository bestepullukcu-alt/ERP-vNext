using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Contracts.RecordCodes;
using Diten.Platform.Application.Features.RecordCodes.Commands;
using Diten.Platform.Application.Features.RecordCodes.Queries;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Observability;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Features.RecordCodes;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Diten.Platform.Application.Features.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — the in-process port of the İKİSİ DE engine. It holds NO rule of its own: it builds the command
/// or query from the request's verified principal and sends it through <see cref="ISender"/> (the DL-2 port's pattern). What it
/// adds is what an HTTP caller would get from an executor: the tenant / actor defence (403 <c>RECORD_CODE_FORBIDDEN</c> before
/// anything is sent — no refusal row, a warning) and the permission verdict.
///
/// <para>No rate limiter: it guards against a leaked credential, and this path has none — every call is user-started
/// (§8.17, the DL-2 named decision).</para>
///
/// <para><b>DL-4 (§8.18).</b> Two additions. (1) The Platform arm: a platform administrator's request is defended by
/// <see cref="RecordCodeInProcessGuard.DefendPlatform"/> and built with NO tenant (<see cref="Guid.Empty"/>), the type
/// allowed only when the catalogue's <see cref="RecordCodeTypeDefinition.PlatformBinding"/> names this caller; everyone else
/// takes the tenant arm exactly as before. (2) The session-bound methods run the same evaluation order through
/// <see cref="RecordCodeAssignmentWriter"/> with the consumer's transaction session, and write Table E / F through the
/// in-transaction door from here.</para>
/// </summary>
public sealed class InProcessRecordCodeAssignments : IInProcessRecordCodeAssignments
{
    private readonly ISender _sender;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantAuthorizationContext _authorization;
    private readonly IActorPermissionContext _permissions;
    private readonly ICorrelationContext? _correlation;
    private readonly ILogger<InProcessRecordCodeAssignments> _logger;
    private readonly RecordCodeAssignmentWriter? _writer;
    private readonly ITransactionalAuditOutboxWriter? _auditWriter;

    /// <param name="correlation">Optional: registered only by the API's observability setup; the container validation builds
    /// the Application without it (F-14 of DL-2, the <c>CanonicalTransactionalAuditOutboxWriter</c> precedent).</param>
    /// <param name="writer">DL-4 — the shared core and, with it, <paramref name="auditWriter"/> (the in-transaction door):
    /// needed by the session-bound methods only. Trailing and optional so the DL-3 call sites keep building.</param>
    public InProcessRecordCodeAssignments(
        ISender sender,
        ITenantContext tenantContext,
        ITenantAuthorizationContext authorization,
        IActorPermissionContext permissions,
        ICorrelationContext? correlation = null,
        ILogger<InProcessRecordCodeAssignments>? logger = null,
        RecordCodeAssignmentWriter? writer = null,
        ITransactionalAuditOutboxWriter? auditWriter = null)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _authorization = authorization ?? throw new ArgumentNullException(nameof(authorization));
        _permissions = permissions ?? throw new ArgumentNullException(nameof(permissions));
        _correlation = correlation;
        _logger = logger ?? NullLogger<InProcessRecordCodeAssignments>.Instance;
        _writer = writer;
        _auditWriter = auditWriter;
    }

    public Task<Response<RecordCodePreviewResult>> PreviewAsync(string recordType, CancellationToken ct) =>
        SendAsync<RecordCodePreviewResult>(recordType, (tenantId, allowed, permitted, correlationId) =>
            new PreviewRecordCodeQuery(tenantId, _authorization.UserId, RecordCodeInProcessGuard.CallerService, allowed, recordType,
                permitted, correlationId), ct);

    public Task<Response<RecordCodeClaimResult>> ClaimAsync(InProcessRecordCodeClaimRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        RefuseSessionOnlyMember(request.ExternalCodeTaken is not null, nameof(InProcessRecordCodeClaimRequest.ExternalCodeTaken), nameof(ClaimWithinAsync));
        return SendAsync<RecordCodeClaimResult>(request.RecordType, (tenantId, allowed, permitted, correlationId) =>
            ClaimCommand(request, tenantId, allowed, permitted, correlationId), ct);
    }

    public Task<Response<RecordCodeChangeResult>> ChangeAsync(InProcessRecordCodeChangeRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        RefuseSessionOnlyMember(request.ExternalCodeTaken is not null, nameof(InProcessRecordCodeChangeRequest.ExternalCodeTaken), nameof(ChangeWithinAsync));
        RefuseSessionOnlyMember(request.LegacyAdoption is not null, nameof(InProcessRecordCodeChangeRequest.LegacyAdoption), nameof(ChangeWithinAsync));
        return SendAsync<RecordCodeChangeResult>(request.RecordType, (tenantId, allowed, permitted, correlationId) =>
            ChangeCommand(request, tenantId, allowed, permitted, correlationId), ct);
    }

    /// <summary>The usage lock is a tenant matter (a Platform type has none — FU-RCS-27): the tenant defence, as in DL-3.</summary>
    public Task<Response<RecordCodeLockResult>> LockAsync(string recordType, Guid recordId, CancellationToken ct) =>
        SendAsync<RecordCodeLockResult>(recordType, (tenantId, allowed, _, correlationId) =>
            new LockRecordCodeCommand(tenantId, _authorization.UserId, RecordCodeInProcessGuard.CallerService, allowed, recordType,
                recordId, correlationId), ct, tenantArmOnly: true);

    public Task<Response<IReadOnlyList<RecordCodeHistoryEntry>>> GetHistoryAsync(string recordType, Guid recordId, CancellationToken ct) =>
        SendAsync<IReadOnlyList<RecordCodeHistoryEntry>>(recordType, (tenantId, allowed, permitted, correlationId) =>
            new GetRecordCodeHistoryQuery(tenantId, _authorization.UserId, RecordCodeInProcessGuard.CallerService, allowed, recordType,
                recordId, permitted, correlationId), ct);

    public async Task<Response<RecordCodeClaimResult>> ClaimWithinAsync(
        IPlatformTransactionSession session, InProcessRecordCodeClaimRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(request);
        if (Resolve<RecordCodeClaimResult>(request.RecordType, tenantArmOnly: false, out var refused) is not { } principal)
        {
            return refused!;
        }

        var (writer, auditWriter) = RequireCore();
        return await writer.ClaimAsync(
            ClaimCommand(request, principal.TenantId, principal.Allowed, principal.Permitted, principal.CorrelationId),
            new RecordCodeAssignmentScope(_logger, session, request.ExternalCodeTaken),
            // Table E — with the consumer's session, so it commits with the consumer's record or not at all.
            (auditSession, claim, recordTenantId, targetTenantId, callerService, allocationIdempotencyKey, token) =>
                RecordCodeAuditIntent.EnqueueClaimedAsync(
                    auditWriter, auditSession, claim, recordTenantId, targetTenantId, callerService, allocationIdempotencyKey, token),
            ct);
    }

    public async Task<Response<RecordCodeChangeResult>> ChangeWithinAsync(
        IPlatformTransactionSession session, InProcessRecordCodeChangeRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(request);
        if (Resolve<RecordCodeChangeResult>(request.RecordType, tenantArmOnly: false, out var refused) is not { } principal)
        {
            return refused!;
        }

        var (writer, auditWriter) = RequireCore();
        return await writer.ChangeAsync(
            ChangeCommand(request, principal.TenantId, principal.Allowed, principal.Permitted, principal.CorrelationId),
            new RecordCodeAssignmentScope(_logger, session, request.ExternalCodeTaken, request.LegacyAdoption),
            // Table F — with the consumer's session (the retirement, the new row and the consumer's record are one transaction).
            (auditSession, retired, replacement, recordTenantId, targetTenantId, callerService, token) =>
                RecordCodeAuditIntent.EnqueueChangedAsync(
                    auditWriter, auditSession, retired, replacement, recordTenantId, targetTenantId, callerService, token),
            ct);
    }

    private ClaimRecordCodeCommand ClaimCommand(
        InProcessRecordCodeClaimRequest request, Guid tenantId, IReadOnlySet<string> allowed, bool permitted, string correlationId) =>
        new(tenantId, _authorization.UserId, RecordCodeInProcessGuard.CallerService, allowed,
            request.RecordType, request.RecordId, request.ManualCode, request.Reason, permitted, correlationId);

    private ChangeRecordCodeCommand ChangeCommand(
        InProcessRecordCodeChangeRequest request, Guid tenantId, IReadOnlySet<string> allowed, bool permitted, string correlationId) =>
        new(tenantId, _authorization.UserId, RecordCodeInProcessGuard.CallerService, allowed,
            request.RecordType, request.RecordId, request.ExpectedCurrentCode, request.NewCode, request.Reason, permitted, correlationId);

    private async Task<Response<T>> SendAsync<T>(
        string recordType,
        Func<Guid, IReadOnlySet<string>, bool, string, IRequest<Response<T>>> build,
        CancellationToken ct,
        bool tenantArmOnly = false)
    {
        if (Resolve<T>(recordType, tenantArmOnly, out var refused) is not { } principal)
        {
            return refused!;
        }

        return await _sender.Send(build(principal.TenantId, principal.Allowed, principal.Permitted, principal.CorrelationId), ct);
    }

    /// <summary>
    /// The defence and the principal's part of the command. A platform administrator takes the Platform arm (no tenant —
    /// <see cref="Guid.Empty"/>; the type allowed only through its <see cref="RecordCodeTypeDefinition.PlatformBinding"/>);
    /// everyone else the tenant arm, unchanged from DL-3. <c>null</c> = refused before anything is sent.
    /// </summary>
    private Principal? Resolve<T>(string recordType, bool tenantArmOnly, out Response<T>? refused)
    {
        refused = null;
        var correlationId = string.IsNullOrWhiteSpace(_correlation?.CorrelationId)
            ? Guid.NewGuid().ToString("N")
            : _correlation!.CorrelationId!;

        if (!tenantArmOnly && RecordCodeInProcessGuard.IsPlatformAdministrator(_authorization))
        {
            if (!RecordCodeInProcessGuard.DefendPlatform(_tenantContext, _authorization))
            {
                _logger.LogWarning(
                    "Platform record-code assignment refused before sending: no platform context or no subject (actor type {ActorType}); correlation {CorrelationId}.",
                    _authorization.ActorType, correlationId);
                refused = Forbidden<T>(correlationId);
                return null;
            }

            var platformDefinition = recordType is not null && RecordCodeTypeCatalog.TryGet(recordType, out var found) ? found : null;
            IReadOnlySet<string> platformAllowed =
                string.Equals(platformDefinition?.PlatformBinding?.Caller, RecordCodeInProcessGuard.CallerService, StringComparison.Ordinal)
                    ? new HashSet<string>(StringComparer.Ordinal) { platformDefinition!.RecordType }
                    : new HashSet<string>(StringComparer.Ordinal);
            return new Principal(
                Guid.Empty,
                platformAllowed,
                RecordCodeInProcessGuard.HoldsPlatformPermission(platformDefinition?.PlatformBinding, _permissions),
                correlationId);
        }

        // The tenant the code belongs to must be the token's tenant, and the actor a tenant user with a subject.
        if (RecordCodeInProcessGuard.Defend(_tenantContext, _authorization) is not { } tenantId)
        {
            _logger.LogWarning(
                "Record-code assignment refused before sending: no verified tenant user (actor type {ActorType}); correlation {CorrelationId}.",
                _authorization.ActorType, correlationId);
            refused = Forbidden<T>(correlationId);
            return null;
        }

        var allowed = RecordCodeInProcessGuard.AllowedRecordTypes(recordType, out var definition);
        var permitted = RecordCodeInProcessGuard.HoldsRequiredPermission(definition?.RequiredPermission, _permissions);
        return new Principal(tenantId, allowed, permitted, correlationId);
    }

    private static Response<T> Forbidden<T>(string correlationId) =>
        Response<T>.Fail(
            RecordCodeAssignmentSteps.Describe(RecordCodeReasonCodes.Forbidden), 403, RecordCodeReasonCodes.Forbidden, correlationId);

    private (RecordCodeAssignmentWriter Writer, ITransactionalAuditOutboxWriter AuditWriter) RequireCore() =>
        _writer is not null && _auditWriter is not null
            ? (_writer, _auditWriter)
            : throw new NotSupportedException(
                "The session-bound record-code methods need RecordCodeAssignmentWriter and the in-transaction audit door.");

    /// <summary>A member the sent command cannot carry is never silently dropped: the caller meant the session-bound method.</summary>
    private static void RefuseSessionOnlyMember(bool filled, string member, string method)
    {
        if (filled)
        {
            throw new ArgumentException($"{member} is honoured by {method} only.", member);
        }
    }

    private sealed record Principal(Guid TenantId, IReadOnlySet<string> Allowed, bool Permitted, string CorrelationId);
}
