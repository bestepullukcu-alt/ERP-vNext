using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings.Queries;
using MediatR;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Handlers.QueryHandlers;

/// <summary>
/// MOD-0360-FU01 §21 — the supplier access history of one binding (rule AUD-001 §5.c-3: the record's own readable
/// trail, behind <c>auth.supplier-bindings.read</c>).
///
/// <para>Tenant: the rows are read with the caller's tenant. A binding of another tenant has no rows there and no
/// binding there, so it answers the same 404 as an id that never existed. An attempt whose create was rolled back has
/// rows but no binding: its history is still readable (that is where "Unresolved" shows).</para>
///
/// <para>Meta-audit (rule §7): reading the history is recorded in the central audit log through
/// <see cref="IPlatformAuditForwarder"/> before the rows are returned.</para>
/// </summary>
public sealed class GetSupplierActorBindingHistoryHandler
    : IRequestHandler<GetSupplierActorBindingHistoryQuery, Response<IReadOnlyList<SupplierActorBindingHistoryEntryDto>>>
{
    // Platform AuditOperation.Execute / AuditOutcome.Succeeded (mirrored like UserAuditEvents does; no Platform reference).
    private const int OperationExecute = 15;
    private const int OutcomeSucceeded = 1;

    private readonly ISupplierActorBindingRepository _bindings;
    private readonly ISupplierAccessAuditReader _history;
    private readonly IPlatformAuditForwarder _centralAudit;

    public GetSupplierActorBindingHistoryHandler(
        ISupplierActorBindingRepository bindings,
        ISupplierAccessAuditReader history,
        IPlatformAuditForwarder centralAudit)
    {
        _bindings = bindings;
        _history = history;
        _centralAudit = centralAudit;
    }

    public async Task<Response<IReadOnlyList<SupplierActorBindingHistoryEntryDto>>> Handle(
        GetSupplierActorBindingHistoryQuery request, CancellationToken ct)
    {
        var rows = await _history.GetHistoryAsync(request.TenantId, request.Id, ct);
        if (rows.Count == 0 && await _bindings.GetByIdAsync(request.TenantId, request.Id, ct) is null)
        {
            return SupplierBindingErrorCodes.NotFoundRefusal<IReadOnlyList<SupplierActorBindingHistoryEntryDto>>();
        }

        var delivered = await _centralAudit.TryForwardAsync(new PlatformAuditEvent(
            SupplierAccessAuditEvents.HistoryReadRequestType,
            request.TenantId,
            SupplierAccessAuditEvents.BindingEntityType,
            request.Id,
            OperationExecute,
            OutcomeSucceeded,
            new Dictionary<string, object?> { ["rows"] = rows.Count },
            IsMetaAudit: true), ct);
        if (!delivered)
        {
            // The read would leave no trace: the history is not shown (fail closed, like the commands' own audit).
            return SupplierBindingErrorCodes.Refuse<IReadOnlyList<SupplierActorBindingHistoryEntryDto>>(
                SupplierBindingErrorCodes.HistoryAuditUnavailable,
                "The history read could not be recorded in the audit log; the history is not shown.", 503);
        }

        return Response<IReadOnlyList<SupplierActorBindingHistoryEntryDto>>.Success(Group(rows));
    }

    /// <summary>One entry per attempt, oldest first; an attempt with no outcome or refusal row is Unresolved.</summary>
    public static IReadOnlyList<SupplierActorBindingHistoryEntryDto> Group(IReadOnlyList<SupplierAccessAuditRecord> rows)
    {
        var entries = new List<SupplierActorBindingHistoryEntryDto>();
        foreach (var attempt in rows.Where(row => row.Phase == SupplierAccessAuditEvents.PhaseAttempt).OrderBy(row => row.OccurredAt))
        {
            var results = rows
                .Where(row => row.AttemptId == attempt.AttemptId && row.Phase != SupplierAccessAuditEvents.PhaseAttempt)
                .OrderBy(row => row.OccurredAt)
                .ToArray();
            var outcome = results.Any(row => row.Phase == SupplierAccessAuditEvents.PhaseOutcome)
                ? SupplierBindingHistoryOutcomes.Succeeded
                : results.Any(row => row.Phase == SupplierAccessAuditEvents.PhaseRefusal)
                    ? SupplierBindingHistoryOutcomes.Refused
                    : SupplierBindingHistoryOutcomes.Unresolved;

            entries.Add(new SupplierActorBindingHistoryEntryDto(
                attempt.AttemptId,
                attempt.EventName,
                attempt.ActorUserId,
                attempt.OccurredAt,
                outcome,
                results.Length == 0 ? null : results[^1].OccurredAt,
                attempt.Details,
                results.Select(row => new SupplierActorBindingHistoryRowDto(
                    row.AuditId, row.EventName, row.Phase, row.EntityType, row.EntityId, row.OccurredAt, row.Details)).ToArray()));
        }

        return entries;
    }
}
