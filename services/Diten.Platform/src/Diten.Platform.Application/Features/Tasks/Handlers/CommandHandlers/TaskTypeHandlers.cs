using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Contracts.RecordCodes;
using Diten.Platform.Application.Features.Audit;
using Diten.Platform.Application.Features.DocumentManagementMasterRegister.Services;
using Diten.Platform.Application.Features.RecordCodes;
using Diten.Platform.Application.Features.Tasks.Commands;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Tasks.Handlers.CommandHandlers;

/// <summary>
/// DCP-005 slice 1 — the write side of the task-type catalogue.
///
/// <para>Modelled on <c>TaskFieldDefinitionHandlers</c> in this same folder: same layering, same validation
/// placement, same response shapes. Nothing here is a new pattern.</para>
/// </summary>
public sealed class CreateTaskTypeHandler : IRequestHandler<CreateTaskTypeCommand, Response<CreateTaskTypeResultDto>>
{
    private readonly ITaskTypeRepository _types;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUser;
    private readonly IControlledDocumentEffectivenessPort _effectiveness;
    private readonly IInProcessRecordCodeAssignments _recordCodes;
    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ITaskTypeTransactionalWriter _writer;

    /// <param name="recordCodes">MOD-0040-FU02 DL-4 — the type's code comes from the record-code engine, inside the
    /// transaction (<paramref name="transactions"/>) that writes the type through <paramref name="writer"/>.</param>
    public CreateTaskTypeHandler(
        ITaskTypeRepository types, ITenantContext tenantContext, ICurrentUserContext currentUser,
        IControlledDocumentEffectivenessPort effectiveness,
        IInProcessRecordCodeAssignments recordCodes, IPlatformTransactionExecutor transactions, ITaskTypeTransactionalWriter writer)
    {
        _types = types;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _effectiveness = effectiveness;
        _recordCodes = recordCodes;
        _transactions = transactions;
        _writer = writer;
    }

    public async Task<Response<CreateTaskTypeResultDto>> Handle(CreateTaskTypeCommand command, CancellationToken ct)
    {
        var request = command.Request;

        if (TaskTypeRules.ValidateShape(request.Code, request.Name, request.FunctionCode) is { } shapeInvalid)
        {
            return Response<CreateTaskTypeResultDto>.Fail(shapeInvalid.Message, 400, shapeInvalid.ReasonCode, command.CorrelationId);
        }

        if (TaskTypeRules.ValidateClassification(request.RecordClass, request.GqmsDomain) is { } classInvalid)
        {
            return Response<CreateTaskTypeResultDto>.Fail(classInvalid.Message, 400, classInvalid.ReasonCode, command.CorrelationId);
        }

        if (TaskTypeRules.ValidateReviewMeetingRequirement(request.ReviewMeetingRequirement) is { } meetingInvalid)
        {
            return Response<CreateTaskTypeResultDto>.Fail(meetingInvalid.Message, 400, meetingInvalid.ReasonCode, command.CorrelationId);
        }

        var (outcomes, outcomesInvalid) = TaskTypeRules.NormalizeClosureOutcomes(
            request.ClosureOutcomes?.Select(ToOutcome));
        if (outcomesInvalid is { } outcomeError)
        {
            return Response<CreateTaskTypeResultDto>.Fail(
                outcomeError.Message, 400, outcomeError.ReasonCode, command.CorrelationId);
        }

        var type = new TaskType
        {
            TenantId = _tenantContext.TenantId,
            // MOD-0040-FU02 DL-4 — given by the record-code engine inside the transaction below, never before it.
            Code = string.Empty,
            Name = request.Name.Trim(),
            Description = Trimmed(request.Description),
            RecordClass = request.RecordClass,
            GqmsDomain = request.GqmsDomain,
            // Stored in the canonical spelling the closed list uses, so `mfg` and `MFG` are one value.
            FunctionCode = TaskTypeRules.ParseFunctionCode(request.FunctionCode).Value?.ToString(),
            IsQualityEvent = request.IsQualityEvent,
            GroupDocuments = TaskTypeRules.NormalizeDocuments(request.GroupDocuments),
            LocalDocuments = TaskTypeRules.NormalizeLocalDocuments(request.LocalDocuments),
            ClosureOutcomes = outcomes!,
            // Null takes Optional — the entity's own default, which changes no type's behaviour.
            ReviewMeetingRequirement = request.ReviewMeetingRequirement ?? TaskReviewMeetingRequirement.Optional,
            RequiresDeliverableOnCompletion = request.RequiresDeliverableOnCompletion,
            CreatedBy = _currentUser.ActorName
        };

        // Kural 4 v2 (sahip 2026-09-15, Blueprint/SAP/Oracle kıyasıyla doğrulandı — WP-CT-DECISION-BENCHMARK-01):
        // creation is NEVER refused for a document reason. A type born with a non-Effective or unverifiable
        // governing document is simply saved INACTIVE — the same posture SAP's "Created" status and Veeva's
        // "draft document assigns no training" take. Only /active and an active type's own document-changing
        // edit are hard gates now.
        var check = await TaskTypeEffectivenessGate.CheckAsync(_effectiveness, type, ct);
        type.IsActive = check.Outcome == TaskTypeEffectivenessOutcome.AllEffective;

        /*
         * MOD-0040-FU02 DL-4 (§8.18 item 3) — ONE transaction: the engine's ownership row (and its audit row) and the type
         * itself commit together or not at all. A blank code takes the system code; a typed one is the engine's manual
         * code. The uniqueness this handler used to ask itself is now the engine's step 13: its ledger, plus the probe
         * below for codes held by types created before the engine — EVERY type, retired ones included, as before.
         */
        var manualCode = string.IsNullOrWhiteSpace(request.Code) ? null : request.Code;
        try
        {
            return await _transactions.ExecuteAsync(
                async (session, token) =>
                {
                    var claimed = await _recordCodes.ClaimWithinAsync(
                        session,
                        new InProcessRecordCodeClaimRequest(
                            TaskTypeRecordCodes.RecordType, type.Id, manualCode, request.CodeReason,
                            ExternalCodeTaken: (code, probeToken) => TaskTypeRecordCodes.HeldByAnotherTypeAsync(_types, code, null, probeToken)),
                        token);
                    if (!claimed.IsSuccessful || claimed.Data is not { } claim)
                    {
                        // Refused before anything was written: this body writes nothing either.
                        return Response<CreateTaskTypeResultDto>.Fail(
                            claimed.Errors, claimed.StatusCode, claimed.ReasonCode, command.CorrelationId);
                    }

                    type.Code = claim.Code;
                    await _writer.CreateAsync(session, type, token);
                    return Response<CreateTaskTypeResultDto>.Success(
                        new CreateTaskTypeResultDto(
                            type.Id,
                            type.IsActive,
                            BlockingDocuments: check.Outcome == TaskTypeEffectivenessOutcome.SomeBlocked ? check.BlockingDetails : [],
                            EffectivenessUnavailable: check.Outcome == TaskTypeEffectivenessOutcome.RegisterUnavailable,
                            Code: type.Code),
                        201,
                        command.CorrelationId);
                },
                ct);
        }
        catch (RecordCodeAssignmentAbortedException aborted)
        {
            return await aborted.ToResponseAsync<CreateTaskTypeResultDto>(ct);
        }
        catch (PlatformTransactionUnavailableException)
        {
            return TaskTypeRecordCodes.Unavailable<CreateTaskTypeResultDto>(command.CorrelationId);
        }
    }

    internal static string? Trimmed(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>The wire shape as the entity. Normalisation and refusal are the rules' job, not this mapping's.</summary>
    internal static TaskClosureOutcome ToOutcome(TaskClosureOutcomeDto dto) => new()
    {
        Code = dto.Code,
        LabelResourceKey = dto.LabelResourceKey,
        LabelText = dto.LabelText,
        Disposition = dto.Disposition,
        RequiresReason = dto.RequiresReason,
        SortOrder = dto.SortOrder
    };
}

/// <summary>
/// Edit a task type — everything except its code.
/// </summary>
public sealed class UpdateTaskTypeHandler : IRequestHandler<UpdateTaskTypeCommand, Response<NoContent>>
{
    private readonly ITaskTypeRepository _types;
    private readonly IControlledDocumentEffectivenessPort _effectiveness;

    public UpdateTaskTypeHandler(ITaskTypeRepository types, IControlledDocumentEffectivenessPort effectiveness)
    {
        _types = types;
        _effectiveness = effectiveness;
    }

    public async Task<Response<NoContent>> Handle(UpdateTaskTypeCommand command, CancellationToken ct)
    {
        var request = command.Request;
        var type = await _types.GetByIdAsync(command.Id, ct);
        if (type is null || type.DeletedAt is not null)
        {
            return Response<NoContent>.Fail(
                "Task type not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        /*
         * ⚠ THE CODE IS REFUSED, NOT IGNORED. The screen sends it read-only, so a request carrying a different
         * one is either a client bug or somebody bypassing the form — and quietly keeping the stored value would
         * report success for a change the caller asked for and did not get.
         */
        if (TaskTypeRules.ValidateCodeUnchanged(type.Code, request.Code) is { } codeChanged)
        {
            return Response<NoContent>.Fail(
                codeChanged.Message, 400, codeChanged.ReasonCode, command.CorrelationId);
        }

        if (TaskTypeRules.ValidateShape(type.Code, request.Name, request.FunctionCode) is { } shapeInvalid)
        {
            return Response<NoContent>.Fail(
                shapeInvalid.Message, 400, shapeInvalid.ReasonCode, command.CorrelationId);
        }

        if (TaskTypeRules.ValidateClassification(request.RecordClass, request.GqmsDomain) is { } classInvalid)
        {
            return Response<NoContent>.Fail(
                classInvalid.Message, 400, classInvalid.ReasonCode, command.CorrelationId);
        }

        if (TaskTypeRules.ValidateReviewMeetingRequirement(request.ReviewMeetingRequirement) is { } meetingInvalid)
        {
            return Response<NoContent>.Fail(
                meetingInvalid.Message, 400, meetingInvalid.ReasonCode, command.CorrelationId);
        }

        var newGroupDocuments = TaskTypeRules.NormalizeDocuments(request.GroupDocuments);
        var newLocalDocuments = TaskTypeRules.NormalizeLocalDocuments(request.LocalDocuments);

        // Kural 4 v2 (sahip 2026-09-15) — an ACTIVE type whose bound documents actually CHANGE is hard-gated,
        // the SAME refusal /active gives (409/503); editing anything else, or re-posting the same document set,
        // never re-checks (HaveDocumentsChanged — an already-active type is not retroactively re-examined just
        // because it was saved again). Checked BEFORE any field is assigned below, so a refusal here writes
        // NOTHING — not even the unrelated fields this same request carried.
        if (type.IsActive
            && TaskTypeEffectivenessGate.HaveDocumentsChanged(type.GroupDocuments, type.LocalDocuments, newGroupDocuments, newLocalDocuments))
        {
            var probe = new TaskType
            {
                TenantId = type.TenantId, Code = type.Code, Name = type.Name,
                GroupDocuments = newGroupDocuments, LocalDocuments = newLocalDocuments
            };
            var check = await TaskTypeEffectivenessGate.CheckAsync(_effectiveness, probe, ct);
            if (TaskTypeEffectivenessGate.ToBlockingResponse<NoContent>(check, command.CorrelationId) is { } blocked)
            {
                return blocked;
            }
        }

        type.Name = request.Name.Trim();
        type.Description = CreateTaskTypeHandler.Trimmed(request.Description);
        type.RecordClass = request.RecordClass;
        type.GqmsDomain = request.GqmsDomain;
        type.FunctionCode = TaskTypeRules.ParseFunctionCode(request.FunctionCode).Value?.ToString();
        type.IsQualityEvent = request.IsQualityEvent;
        type.GroupDocuments = newGroupDocuments;
        type.LocalDocuments = newLocalDocuments;

        /*
         * Null is "not asking" — the stored value stays. Only the TYPE changes: no task opened under it is read or
         * written here, so the setting is forward-looking by construction.
         */
        if (request.ReviewMeetingRequirement is { } reviewMeetingRequirement)
        {
            type.ReviewMeetingRequirement = reviewMeetingRequirement;
        }

        type.RequiresDeliverableOnCompletion = request.RequiresDeliverableOnCompletion;

        /*
         * ⚠ NULL IS "NOT ASKING", AND THIS BRANCH IS THE WHOLE REASON THE FIELD IS NULLABLE.
         *
         * An update is a FULL REPLACE everywhere else on this record, which is right for fields the editor
         * draws. The editor does NOT draw this one yet — so replacing on null would make every save from the
         * current screen silently delete a type's outcome dictionary, and the dictionary would look like it had
         * never been configured. An empty LIST still clears it: that is a caller who knows about the field and
         * is asking.
         */
        if (request.ClosureOutcomes is not null)
        {
            var (outcomes, outcomesInvalid) = TaskTypeRules.NormalizeClosureOutcomes(
                request.ClosureOutcomes.Select(CreateTaskTypeHandler.ToOutcome));
            if (outcomesInvalid is { } outcomeError)
            {
                return Response<NoContent>.Fail(
                    outcomeError.Message, 400, outcomeError.ReasonCode, command.CorrelationId);
            }

            type.ClosureOutcomes = outcomes!;
        }

        // WP-PSS-MOD0024-TASK-TYPE-CONCURRENCY-01 (BL-375) — two managers editing the same type at once used to
        // have the second silently overwrite the first's change with no warning at all.
        if (!await _types.UpdateAsync(type, request.ExpectedVersion, ct))
        {
            return Response<NoContent>.Fail(
                "The task type changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        return Response<NoContent>.Success(204, command.CorrelationId);
    }
}

/// <summary>
/// MOD-0040-FU02 DL-4 (§8.18 items 3, 4) — a reasoned change of a task type's code (<c>PUT task-types/{id}/code</c>).
///
/// <para>In the pack's order: the type is read from this tenant (absent, deleted or another tenant's: the one 404 body). A
/// code given before the engine has no ownership row and does not change here — 409 <c>RECORD_CODE_IMMUTABLE</c>, recorded
/// as a failed change (Q-22 A: such a code is not taken into the ledger). A type that was ever used keeps its code: if any
/// task — deleted ones included — was opened with it, the engine's usage lock is written and the answer is 409
/// <c>RECORD_CODE_LOCKED</c> (Q-21 C). Otherwise ONE transaction: the engine retires the old code and claims the new one,
/// and the type's code is written on the version the caller read — a version that moved on aborts it all (409
/// <c>TASK_CONCURRENCY_CONFLICT</c>).</para>
/// </summary>
public sealed class ChangeTaskTypeCodeHandler : IRequestHandler<ChangeTaskTypeCodeCommand, Response<RecordCodeChangeResult>>
{
    private readonly ITaskTypeRepository _types;
    private readonly ITaskTypeUsageReader _usage;
    private readonly ITaskTypeTransactionalWriter _writer;
    private readonly IInProcessRecordCodeAssignments _recordCodes;
    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ITransactionalAuditRefusalWriter _refusalWriter;

    public ChangeTaskTypeCodeHandler(
        ITaskTypeRepository types, ITaskTypeUsageReader usage, ITaskTypeTransactionalWriter writer,
        IInProcessRecordCodeAssignments recordCodes, IPlatformTransactionExecutor transactions,
        ITransactionalAuditRefusalWriter refusalWriter)
    {
        _types = types;
        _usage = usage;
        _writer = writer;
        _recordCodes = recordCodes;
        _transactions = transactions;
        _refusalWriter = refusalWriter;
    }

    public async Task<Response<RecordCodeChangeResult>> Handle(ChangeTaskTypeCodeCommand command, CancellationToken ct)
    {
        var request = command.Request;
        var type = await _types.GetByIdAsync(command.Id, ct);
        if (type is null || type.DeletedAt is not null)
        {
            return Response<RecordCodeChangeResult>.Fail(
                "Task type not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        // A code given before the engine has no ownership row: it does not change (Q-22 A). The engine's own refusals of
        // the read (tenant not active, no permission …) pass through as they are.
        var history = await _recordCodes.GetHistoryAsync(TaskTypeRecordCodes.RecordType, type.Id, ct);
        if (!history.IsSuccessful)
        {
            return history.ReasonCode == RecordCodeReasonCodes.NotAssigned
                ? await RefuseLegacyCodeAsync(type, command.CorrelationId, ct)
                : Response<RecordCodeChangeResult>.Fail(history.Errors, history.StatusCode, history.ReasonCode, command.CorrelationId);
        }

        // The usage lock (Q-21 C): tasks carry the type by id and show its code, so a used type's code stays.
        if (await _usage.HasTasksAsync(type.Id, ct))
        {
            var locked = await _recordCodes.LockAsync(TaskTypeRecordCodes.RecordType, type.Id, ct);
            return locked.IsSuccessful
                ? Response<RecordCodeChangeResult>.Fail(
                    "The task type's code no longer changes: tasks were opened with it.",
                    409, RecordCodeReasonCodes.Locked, command.CorrelationId)
                : Response<RecordCodeChangeResult>.Fail(locked.Errors, locked.StatusCode, locked.ReasonCode, command.CorrelationId);
        }

        try
        {
            return await _transactions.ExecuteAsync(
                async (session, token) =>
                {
                    var changed = await _recordCodes.ChangeWithinAsync(
                        session,
                        new InProcessRecordCodeChangeRequest(
                            TaskTypeRecordCodes.RecordType, type.Id, request.ExpectedCurrentCode, request.NewCode, request.Reason,
                            ExternalCodeTaken: (code, probeToken) => TaskTypeRecordCodes.HeldByAnotherTypeAsync(_types, code, type.Id, probeToken)),
                        token);
                    if (!changed.IsSuccessful || changed.Data is not { } change)
                    {
                        // Refused before anything was written: this body writes nothing either.
                        return Response<RecordCodeChangeResult>.Fail(
                            changed.Errors, changed.StatusCode, changed.ReasonCode, command.CorrelationId);
                    }

                    if (!await _writer.UpdateCodeAsync(session, type.Id, change.Code, request.ExpectedVersion, token))
                    {
                        // Another edit landed between the caller's read and now: the retirement must not stand without it.
                        throw new TaskTypeVersionMovedException();
                    }

                    return Response<RecordCodeChangeResult>.Success(change, 200, command.CorrelationId);
                },
                ct);
        }
        catch (TaskTypeVersionMovedException)
        {
            return Response<RecordCodeChangeResult>.Fail(
                "The task type changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }
        catch (RecordCodeAssignmentAbortedException aborted)
        {
            return await aborted.ToResponseAsync<RecordCodeChangeResult>(ct);
        }
        catch (PlatformTransactionUnavailableException)
        {
            return TaskTypeRecordCodes.Unavailable<RecordCodeChangeResult>(command.CorrelationId);
        }
    }

    /// <summary>
    /// 409 <c>RECORD_CODE_IMMUTABLE</c> for a code that predates the engine, and its refusal row — the engine's Table H
    /// (a failed change at step 7), in its own short transaction. Best effort, as every refusal row is: a row that cannot
    /// be written never changes the answer.
    /// </summary>
    private async Task<Response<RecordCodeChangeResult>> RefuseLegacyCodeAsync(TaskType type, string correlationId, CancellationToken ct)
    {
        try
        {
            await RecordCodeAuditIntent.EnqueueAssignmentRefusalAsync(
                _refusalWriter,
                _transactions,
                new RecordCodeAssignmentRefusal(
                    type.TenantId,
                    type.TenantId,
                    RecordCodeInProcessGuard.CallerService,
                    AuditOutcome.Failed,
                    RecordCodeAuditIntent.ChangeRequestType,
                    AuditOperation.Update,
                    RecordCodeReasonCodes.Immutable,
                    EvaluationStep: 7,
                    TaskTypeRecordCodes.RecordType,
                    type.Id,
                    AttemptedCode: null,
                    correlationId),
                ct);
        }
        catch (Exception exception) when (exception is TransactionOwnedAuditRefusedException or PlatformTransactionUnavailableException)
        {
            // The answer stands (K-10).
        }

        return Response<RecordCodeChangeResult>.Fail(
            TaskTypeRules.CodeImmutableMessage, 409, RecordCodeReasonCodes.Immutable, correlationId);
    }

    /// <summary>Aborts the transaction (not a Mongo exception — the executor rethrows it as it is).</summary>
    private sealed class TaskTypeVersionMovedException() : Exception("The task type's version moved on before its code was written.");
}

/// <summary>MOD-0040-FU02 DL-4 — what the task-type handlers share when they talk to the record-code engine.</summary>
internal static class TaskTypeRecordCodes
{
    /// <summary>The record type the task-type catalogue's codes are issued under (RCS-001 §3).</summary>
    public const string RecordType = "TTY";

    /// <summary>
    /// The engine's probe for codes held OUTSIDE its ledger (§8.18 item 5): does another type of this tenant — retired ones
    /// included — carry this code? The same question the create handler asked before DL-4
    /// (<see cref="TaskTypeRules.ValidateCodeUnique"/>).
    /// </summary>
    public static async Task<bool> HeldByAnotherTypeAsync(
        ITaskTypeRepository types, string code, Guid? excludingId, CancellationToken ct) =>
        TaskTypeRules.ValidateCodeUnique(code, await types.ListAllAsync(ct), excludingId) is not null;

    public static Response<T> Unavailable<T>(string correlationId) =>
        Response<T>.Fail(
            "The task type could not be saved; nothing was written.", 503, RecordCodeReasonCodes.Unavailable, correlationId);
}

/// <summary>
/// Retire or restore a task type.
///
/// <para><b>There is no delete, and that is the rule rather than an omission.</b> A type that has been used is
/// part of the identity of every task opened under it; removing it would make those tasks unreadable in exactly
/// the way this product refuses for folders and controlled documents. Retiring keeps the past legible and stops
/// the type appearing on new work — which is the whole of what "delete" was ever wanted for here.</para>
/// </summary>
public sealed class SetTaskTypeActiveHandler : IRequestHandler<SetTaskTypeActiveCommand, Response<NoContent>>
{
    private readonly ITaskTypeRepository _types;
    private readonly IControlledDocumentEffectivenessPort _effectiveness;

    public SetTaskTypeActiveHandler(ITaskTypeRepository types, IControlledDocumentEffectivenessPort effectiveness)
    {
        _types = types;
        _effectiveness = effectiveness;
    }

    public async Task<Response<NoContent>> Handle(SetTaskTypeActiveCommand command, CancellationToken ct)
    {
        var type = await _types.GetByIdAsync(command.Id, ct);
        if (type is null || type.DeletedAt is not null)
        {
            return Response<NoContent>.Fail(
                "Task type not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        // Kural 4 (DCP-005 Adım 3, G3 — sahip 2026-09-15, Kalite teyidi bekliyor) — ONLY the pasif→aktif edge is
        // gated: deactivating never checks (a manager must always be able to retire a type), and a type that is
        // already active never re-checks itself just because this endpoint was called with IsActive=true again.
        if (command.Request.IsActive && !type.IsActive)
        {
            var check = await TaskTypeEffectivenessGate.CheckAsync(_effectiveness, type, ct);
            if (TaskTypeEffectivenessGate.ToBlockingResponse<NoContent>(check, command.CorrelationId) is { } blocked)
            {
                return blocked;
            }
        }

        type.IsActive = command.Request.IsActive;

        // Same write path as the full edit, same protection (BL-375): a manager retiring a type must not silently
        // discard a colleague's edit that landed between this read and this write.
        if (!await _types.UpdateAsync(type, command.Request.ExpectedVersion, ct))
        {
            return Response<NoContent>.Fail(
                "The task type changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        return Response<NoContent>.Success(204, command.CorrelationId);
    }
}
