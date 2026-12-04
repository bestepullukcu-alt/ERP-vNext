using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings.Commands;
using Diten.AuthService.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Handlers.CommandHandlers;

/// <summary>
/// MOD-0360-FU01 DL-1 (owner decision M2) — the supplier's canonical code changed; an administrator of the tenant
/// (holder of <c>auth.supplier-bindings.manage</c>) corrects the binding. The eligibility is read again and the same
/// three conditions as at binding time must hold; the answer's canonical code is stored, one revision up.
/// </summary>
public sealed class CorrectSupplierActorBindingCodeHandler
    : IRequestHandler<CorrectSupplierActorBindingCodeCommand, Response<SupplierActorBindingDto>>
{
    private readonly ISupplierActorBindingRepository _bindings;
    private readonly ISupplierEligibilityClient _eligibility;
    private readonly ISupplierAccessAuditWriter _audit;
    private readonly ISupplierAccessAuditReader _auditReader;
    private readonly ILogger<CorrectSupplierActorBindingCodeHandler> _logger;

    public CorrectSupplierActorBindingCodeHandler(
        ISupplierActorBindingRepository bindings,
        ISupplierEligibilityClient eligibility,
        ISupplierAccessAuditWriter audit,
        ISupplierAccessAuditReader auditReader,
        ILogger<CorrectSupplierActorBindingCodeHandler> logger)
    {
        _bindings = bindings;
        _eligibility = eligibility;
        _audit = audit;
        _auditReader = auditReader;
        _logger = logger;
    }

    public async Task<Response<SupplierActorBindingDto>> Handle(CorrectSupplierActorBindingCodeCommand request, CancellationToken ct)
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

        // A fresh read, and the binding rule again (AC-8, AC-27): closed on everything but a complete, eligible 200.
        var requestedCode = request.SupplierCode.Trim();
        var reading = await _eligibility.GetAsync(binding.LegalEntityId, requestedCode, ct);
        var eligibilityRefusal = SupplierBindingEligibilityRule.Refusal<SupplierActorBindingDto>(reading);
        if (eligibilityRefusal is not null) return eligibilityRefusal;
        var facts = reading.Facts!;

        if (string.Equals(facts.SupplierId, binding.SupplierCode, StringComparison.Ordinal))
        {
            return SupplierBindingErrorCodes.Refuse<SupplierActorBindingDto>(
                SupplierBindingErrorCodes.CodeUnchanged, "The canonical supplier code is the one the binding already stores.", 422);
        }

        var reason = request.Reason.Trim();
        var attemptId = Guid.NewGuid();
        var attempt = new SupplierAccessAuditEntry(
            attemptId, attemptId, SupplierAccessAuditEvents.BindingCodeCorrected, request.TenantId, request.ActorUserId,
            SupplierAccessAuditEvents.BindingEntityType, binding.Id, binding.Id,
            new Dictionary<string, object?>
            {
                ["expectedRevision"] = request.ExpectedRevision,
                ["requestedSupplierCode"] = requestedCode,
                ["supplierCode"] = facts.SupplierId,
                ["reason"] = reason
            });
        try
        {
            await _audit.WriteAttemptOnceAsync(attempt, ct);
        }
        catch (SupplierAccessAuditUnavailableException exception)
        {
            _logger.LogError(exception,
                "Supplier binding code correction stopped: the attempt audit row could not be written. TenantId={TenantId} BindingId={BindingId}",
                request.TenantId, binding.Id);
            return SupplierBindingErrorCodes.Refuse<SupplierActorBindingDto>(
                SupplierBindingErrorCodes.AuditUnavailable, "The audit record could not be written; nothing was changed.", 503);
        }

        var before = new { binding.SupplierCode, binding.Revision };
        // The stored code is the eligibility answer's canonical code — never the code the administrator typed (M2).
        binding.CorrectCode(facts.SupplierId, facts.SupplierMasterId, request.ActorUserId, DateTime.UtcNow);

        var outcomeId = Guid.NewGuid();
        var outcome = new SupplierAccessAuditEntry(
            outcomeId, attemptId, SupplierAccessAuditEvents.BindingCodeCorrected, request.TenantId, request.ActorUserId,
            SupplierAccessAuditEvents.BindingEntityType, binding.Id, binding.Id,
            new Dictionary<string, object?>
            {
                ["supplierCodeBefore"] = before.SupplierCode,
                ["supplierCodeAfter"] = binding.SupplierCode,
                ["revisionBefore"] = before.Revision,
                ["revisionAfter"] = binding.Revision,
                ["requestedSupplierCode"] = requestedCode,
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
                "Supplier binding code correction rolled back: the outcome audit row could not be written. TenantId={TenantId} BindingId={BindingId}",
                request.TenantId, binding.Id);
            return SupplierBindingErrorCodes.Refuse<SupplierActorBindingDto>(
                SupplierBindingErrorCodes.AuditUnavailable, "The audit record could not be written; nothing was changed.", 503);
        }

        if (written == SupplierBindingWriteOutcome.CommitUnknown)
        {
            // Never a second write: read the outcome row by its id.
            if (!await OutcomeIsRecordedAsync(request.TenantId, outcomeId, ct))
            {
                return SupplierBindingErrorCodes.Refuse<SupplierActorBindingDto>(
                    SupplierBindingErrorCodes.CommitUnconfirmed,
                    "The write could not be confirmed. Read the binding before trying again.", 503);
            }

            written = SupplierBindingWriteOutcome.Written;
        }

        if (written != SupplierBindingWriteOutcome.Written)
        {
            await WriteRefusalAsync(attempt, SupplierBindingErrorCodes.RevisionConflict, ct);
            return RevisionConflict();
        }

        _logger.LogInformation("Supplier binding code corrected. TenantId={TenantId} BindingId={BindingId} Revision={Revision}",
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
            _logger.LogError(exception, "Supplier binding code correction: the outcome audit row could not be read. TenantId={TenantId}", tenantId);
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
            _logger.LogWarning(exception, "Supplier binding code correction: the refusal row could not be written. AttemptId={AttemptId}", attempt.AttemptId);
        }
    }
}
