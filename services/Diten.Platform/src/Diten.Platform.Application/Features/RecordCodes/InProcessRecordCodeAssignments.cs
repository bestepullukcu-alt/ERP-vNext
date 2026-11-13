using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.RecordCodes;
using Diten.Platform.Application.Features.RecordCodes.Commands;
using Diten.Platform.Application.Features.RecordCodes.Queries;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Observability;
using Diten.Platform.Common.Tenancy;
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
/// </summary>
public sealed class InProcessRecordCodeAssignments : IInProcessRecordCodeAssignments
{
    private readonly ISender _sender;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantAuthorizationContext _authorization;
    private readonly IActorPermissionContext _permissions;
    private readonly ICorrelationContext? _correlation;
    private readonly ILogger<InProcessRecordCodeAssignments> _logger;

    /// <param name="correlation">Optional: registered only by the API's observability setup; the container validation builds
    /// the Application without it (F-14 of DL-2, the <c>CanonicalTransactionalAuditOutboxWriter</c> precedent).</param>
    public InProcessRecordCodeAssignments(
        ISender sender,
        ITenantContext tenantContext,
        ITenantAuthorizationContext authorization,
        IActorPermissionContext permissions,
        ICorrelationContext? correlation = null,
        ILogger<InProcessRecordCodeAssignments>? logger = null)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _authorization = authorization ?? throw new ArgumentNullException(nameof(authorization));
        _permissions = permissions ?? throw new ArgumentNullException(nameof(permissions));
        _correlation = correlation;
        _logger = logger ?? NullLogger<InProcessRecordCodeAssignments>.Instance;
    }

    public Task<Response<RecordCodePreviewResult>> PreviewAsync(string recordType, CancellationToken ct) =>
        SendAsync<RecordCodePreviewResult>(recordType, (tenantId, allowed, permitted, correlationId) =>
            new PreviewRecordCodeQuery(tenantId, _authorization.UserId, RecordCodeInProcessGuard.CallerService, allowed, recordType,
                permitted, correlationId), ct);

    public Task<Response<RecordCodeClaimResult>> ClaimAsync(InProcessRecordCodeClaimRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SendAsync<RecordCodeClaimResult>(request.RecordType, (tenantId, allowed, permitted, correlationId) =>
            new ClaimRecordCodeCommand(tenantId, _authorization.UserId, RecordCodeInProcessGuard.CallerService, allowed,
                request.RecordType, request.RecordId, request.ManualCode, request.Reason, permitted, correlationId), ct);
    }

    public Task<Response<RecordCodeChangeResult>> ChangeAsync(InProcessRecordCodeChangeRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SendAsync<RecordCodeChangeResult>(request.RecordType, (tenantId, allowed, permitted, correlationId) =>
            new ChangeRecordCodeCommand(tenantId, _authorization.UserId, RecordCodeInProcessGuard.CallerService, allowed,
                request.RecordType, request.RecordId, request.ExpectedCurrentCode, request.NewCode, request.Reason, permitted,
                correlationId), ct);
    }

    public Task<Response<RecordCodeLockResult>> LockAsync(string recordType, Guid recordId, CancellationToken ct) =>
        SendAsync<RecordCodeLockResult>(recordType, (tenantId, allowed, _, correlationId) =>
            new LockRecordCodeCommand(tenantId, _authorization.UserId, RecordCodeInProcessGuard.CallerService, allowed, recordType,
                recordId, correlationId), ct);

    public Task<Response<IReadOnlyList<RecordCodeHistoryEntry>>> GetHistoryAsync(string recordType, Guid recordId, CancellationToken ct) =>
        SendAsync<IReadOnlyList<RecordCodeHistoryEntry>>(recordType, (tenantId, allowed, permitted, correlationId) =>
            new GetRecordCodeHistoryQuery(tenantId, _authorization.UserId, RecordCodeInProcessGuard.CallerService, allowed, recordType,
                recordId, permitted, correlationId), ct);

    private async Task<Response<T>> SendAsync<T>(
        string recordType,
        Func<Guid, IReadOnlySet<string>, bool, string, IRequest<Response<T>>> build,
        CancellationToken ct)
    {
        var correlationId = string.IsNullOrWhiteSpace(_correlation?.CorrelationId)
            ? Guid.NewGuid().ToString("N")
            : _correlation!.CorrelationId!;

        // The tenant the code belongs to must be the token's tenant, and the actor a tenant user with a subject.
        if (RecordCodeInProcessGuard.Defend(_tenantContext, _authorization) is not { } tenantId)
        {
            _logger.LogWarning(
                "Record-code assignment refused before sending: no verified tenant user (actor type {ActorType}); correlation {CorrelationId}.",
                _authorization.ActorType, correlationId);
            return Response<T>.Fail(
                RecordCodeAssignmentSteps.Describe(RecordCodeReasonCodes.Forbidden), 403, RecordCodeReasonCodes.Forbidden, correlationId);
        }

        var allowed = RecordCodeInProcessGuard.AllowedRecordTypes(recordType, out var definition);
        var permitted = RecordCodeInProcessGuard.HoldsRequiredPermission(definition?.RequiredPermission, _permissions);
        return await _sender.Send(build(tenantId, allowed, permitted, correlationId), ct);
    }
}
