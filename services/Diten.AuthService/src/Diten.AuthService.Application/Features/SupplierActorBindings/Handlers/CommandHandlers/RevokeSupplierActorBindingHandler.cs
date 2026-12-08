using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings.Commands;
using Diten.AuthService.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Handlers.CommandHandlers;

/// <summary>
/// MOD-0360-FU01 DL-1 — removes a binding. Soft delete only (<c>IsDeleted</c>, <c>DeletedAt</c>, status Revoked, one
/// revision up); the record and its history stay. Another tenant's binding, a missing one and an already removed one
/// answer the same 404. K2: the attempt audit row first; the binding and the outcome row in one transaction.
/// </summary>
public sealed class RevokeSupplierActorBindingHandler
    : IRequestHandler<RevokeSupplierActorBindingCommand, Response<SupplierActorBindingDto>>
{
    private readonly ISupplierActorBindingRepository _bindings;
    private readonly ISupplierAccessAuditWriter _audit;
    private readonly ISupplierAccessAuditReader _auditReader;
    private readonly ILogger<RevokeSupplierActorBindingHandler> _logger;

    public RevokeSupplierActorBindingHandler(
        ISupplierActorBindingRepository bindings,
        ISupplierAccessAuditWriter audit,
        ISupplierAccessAuditReader auditReader,
        ILogger<RevokeSupplierActorBindingHandler> logger)
    {
        _bindings = bindings;
        _audit = audit;
        _auditReader = auditReader;
        _logger = logger;
    }

    public async Task<Response<SupplierActorBindingDto>> Handle(RevokeSupplierActorBindingCommand request, CancellationToken ct)
    {
        var binding = await _bindings.GetByIdAsync(request.TenantId, request.Id, ct);
        if (binding is null || binding.Status != SupplierActorBindingStatus.Active || binding.IsDeleted)
        {
            return SupplierBindingErrorCodes.NotFoundRefusal<SupplierActorBindingDto>();
        }

        if (binding.Revision != request.ExpectedRevision)
        {
            return RevisionConflict();
        }

        var reason = request.Reason.Trim();
        var attemptId = Guid.NewGuid();
        var attempt = new SupplierAccessAuditEntry(
            attemptId, attemptId, SupplierAccessAuditEvents.BindingRevoked, request.TenantId, request.ActorUserId,
            SupplierAccessAuditEvents.BindingEntityType, binding.Id, binding.Id,
            new Dictionary<string, object?>
            {
                ["expectedRevision"] = request.ExpectedRevision,
                ["reason"] = reason
            });
        try
        {
            await _audit.WriteAttemptOnceAsync(attempt, ct);
        }
        catch (SupplierAccessAuditUnavailableException exception)
        {
            _logger.LogError(exception,
                "Supplier binding revoke stopped: the attempt audit row could not be written. TenantId={TenantId} BindingId={BindingId}",
                request.TenantId, binding.Id);
            return SupplierBindingErrorCodes.Refuse<SupplierActorBindingDto>(
                SupplierBindingErrorCodes.AuditUnavailable, "The audit record could not be written; nothing was changed.", 503);
        }

        var before = new { binding.Status, binding.Revision, binding.IsDeleted };
        binding.Revoke(request.ActorUserId, reason, DateTime.UtcNow);

        var outcomeId = Guid.NewGuid();
        var outcome = new SupplierAccessAuditEntry(
            outcomeId, attemptId, SupplierAccessAuditEvents.BindingRevoked, request.TenantId, request.ActorUserId,
            SupplierAccessAuditEvents.BindingEntityType, binding.Id, binding.Id,
            new Dictionary<string, object?>
            {
                ["statusBefore"] = before.Status.ToString(),
                ["statusAfter"] = binding.Status.ToString(),
                ["revisionBefore"] = before.Revision,
                ["revisionAfter"] = binding.Revision,
                ["isDeletedBefore"] = before.IsDeleted,
                ["isDeletedAfter"] = binding.IsDeleted,
                ["reason"] = reason
            });

        SupplierBindingWriteOutcome written;
        try
        {
            written = await _bindings.SaveRevisionAsync(binding, request.ExpectedRevision, outcome, ct);
        }
        catch (SupplierAccessAuditUnavailableException exception)
        {
            // The outcome row could not be written: the transaction did not commit, the binding is unchanged (K2).
            _logger.LogError(exception,
                "Supplier binding revoke rolled back: the outcome audit row could not be written. TenantId={TenantId} BindingId={BindingId}",
                request.TenantId, binding.Id);
            return SupplierBindingErrorCodes.Refuse<SupplierActorBindingDto>(
                SupplierBindingErrorCodes.AuditUnavailable, "The audit record could not be written; nothing was changed.", 503);
        }

        if (written == SupplierBindingWriteOutcome.CommitUnknown)
        {
            // Never a second write: read the outcome row by its id.
            written = await OutcomeIsRecordedAsync(request.TenantId, outcomeId, ct)
                ? SupplierBindingWriteOutcome.Written
                : SupplierBindingWriteOutcome.CommitUnknown;
            if (written == SupplierBindingWriteOutcome.CommitUnknown)
            {
                return SupplierBindingErrorCodes.Refuse<SupplierActorBindingDto>(
                    SupplierBindingErrorCodes.CommitUnconfirmed,
                    "The write could not be confirmed. Read the binding before trying again.", 503);
            }
        }

        if (written != SupplierBindingWriteOutcome.Written)
        {
            await WriteRefusalAsync(attempt, SupplierBindingErrorCodes.RevisionConflict, ct);
            return RevisionConflict();
        }

        _logger.LogInformation("Supplier binding revoked. TenantId={TenantId} BindingId={BindingId} Revision={Revision}",
            request.TenantId, binding.Id, binding.Revision);

        var accounts = await _bindings.GetAccountsAsync(request.TenantId, [binding.UserId], ct);
        return Response<SupplierActorBindingDto>.Success(SupplierActorBindingDto.From(binding, accounts.GetValueOrDefault(binding.UserId)));
    }

    private static Response<SupplierActorBindingDto> RevisionConflict() =>
        SupplierBindingErrorCodes.Refuse<SupplierActorBindingDto>(
            SupplierBindingErrorCodes.RevisionConflict, "The binding changed since it was read; reload it and try again.", 409);

    private async Task<bool> OutcomeIsRecordedAsync(Guid tenantId, Guid outcomeAuditId, CancellationToken ct)
    {
        try
        {
            return await _auditReader.OutcomeRecordedAsync(tenantId, outcomeAuditId, ct);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            _logger.LogError(exception, "Supplier binding revoke: the outcome audit row could not be read. TenantId={TenantId}", tenantId);
            return false;
        }
    }

    private async Task WriteRefusalAsync(SupplierAccessAuditEntry attempt, string code, CancellationToken ct)
    {
        try
        {
            await _audit.WriteRefusalAsync(attempt with
            {
                AuditId = Guid.NewGuid(),
                Details = new Dictionary<string, object?> { ["code"] = code }
            }, ct);
        }
        catch (SupplierAccessAuditUnavailableException exception)
        {
            _logger.LogWarning(exception, "Supplier binding revoke: the refusal row could not be written. AttemptId={AttemptId}", attempt.AttemptId);
        }
    }
}
