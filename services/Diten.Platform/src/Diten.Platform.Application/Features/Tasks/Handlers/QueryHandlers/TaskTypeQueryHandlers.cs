using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.DocumentManagementMasterRegister.Models;
using Diten.Platform.Application.Features.DocumentManagementMasterRegister.Services;
using Diten.Platform.Application.Features.Tasks.Handlers.CommandHandlers;
using Diten.Platform.Application.Features.Tasks.Queries;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Tasks.Handlers.QueryHandlers;

/// <summary>DCP-005 slice 1 — the read side of the task-type catalogue.</summary>
public sealed class GetTaskTypeListHandler
    : IRequestHandler<GetTaskTypeListQuery, Response<IReadOnlyList<TaskTypeDto>>>
{
    private readonly ITaskTypeRepository _types;

    public GetTaskTypeListHandler(ITaskTypeRepository types) => _types = types;

    public async Task<Response<IReadOnlyList<TaskTypeDto>>> Handle(
        GetTaskTypeListQuery query, CancellationToken ct)
    {
        // Retired types included: a type switched off could otherwise never be switched back on.
        var types = await _types.ListAllAsync(ct);
        return Response<IReadOnlyList<TaskTypeDto>>.Success(
            types.Where(t => t.DeletedAt is null).Select(TaskTypeMapping.ToDto).ToList(),
            200, query.CorrelationId);
    }
}

/// <summary>
/// The types a NEW task may be given.
///
/// <para>Guarded by <c>Read</c>, not by the management permission: a person who can create a task has to be able
/// to choose its type. What they cannot do is mint one — that separation is what QA's control statement rests
/// on.</para>
/// </summary>
public sealed class GetActiveTaskTypesHandler
    : IRequestHandler<GetActiveTaskTypesQuery, Response<IReadOnlyList<TaskTypeDto>>>
{
    private readonly ITaskTypeRepository _types;

    public GetActiveTaskTypesHandler(ITaskTypeRepository types) => _types = types;

    public async Task<Response<IReadOnlyList<TaskTypeDto>>> Handle(
        GetActiveTaskTypesQuery query, CancellationToken ct)
    {
        var types = await _types.ListActiveAsync(ct);
        return Response<IReadOnlyList<TaskTypeDto>>.Success(
            types.Select(TaskTypeMapping.ToDto).ToList(), 200, query.CorrelationId);
    }
}

public sealed class GetTaskTypeByIdHandler : IRequestHandler<GetTaskTypeByIdQuery, Response<TaskTypeDto>>
{
    private readonly ITaskTypeRepository _types;

    public GetTaskTypeByIdHandler(ITaskTypeRepository types) => _types = types;

    public async Task<Response<TaskTypeDto>> Handle(GetTaskTypeByIdQuery query, CancellationToken ct)
    {
        var type = await _types.GetByIdAsync(query.Id, ct);
        return type is null || type.DeletedAt is not null
            ? Response<TaskTypeDto>.Fail("Task type not found.", 404, TaskReasonCodes.NotFound, query.CorrelationId)
            : Response<TaskTypeDto>.Success(TaskTypeMapping.ToDto(type), 200, query.CorrelationId);
    }
}

/// <summary>
/// MOD-0040-FU02 DL-4 — the code a new task type would be given if none is typed. The engine's read: no counter moves,
/// nothing is written, nothing is audited. Its refusals (no group prefix: 409 <c>GROUP_PREFIX_MISSING</c>) pass through.
/// </summary>
public sealed class GetTaskTypeCodePreviewHandler
    : IRequestHandler<GetTaskTypeCodePreviewQuery, Response<Diten.Platform.Application.Features.RecordCodes.RecordCodePreviewResult>>
{
    private readonly Diten.Platform.Application.Contracts.RecordCodes.IInProcessRecordCodeAssignments _recordCodes;

    public GetTaskTypeCodePreviewHandler(Diten.Platform.Application.Contracts.RecordCodes.IInProcessRecordCodeAssignments recordCodes)
        => _recordCodes = recordCodes;

    public Task<Response<Diten.Platform.Application.Features.RecordCodes.RecordCodePreviewResult>> Handle(
        GetTaskTypeCodePreviewQuery query, CancellationToken ct)
        => _recordCodes.PreviewAsync(TaskTypeRecordCodes.RecordType, ct);
}

/// <summary>
/// MOD-0040-FU02 DL-4 — the codes one task type held. The type is read from THIS tenant first: another tenant's id, an
/// absent one or a deleted one is the one 404 body (<c>TASK_NOT_FOUND</c>). A type whose code was given before the engine
/// has no ownership row: the engine's 404 <c>RECORD_CODE_NOT_ASSIGNED</c> passes through.
/// </summary>
public sealed class GetTaskTypeCodeHistoryHandler
    : IRequestHandler<GetTaskTypeCodeHistoryQuery, Response<IReadOnlyList<TaskTypeCodeHistoryEntryDto>>>
{
    private readonly ITaskTypeRepository _types;
    private readonly Diten.Platform.Application.Contracts.RecordCodes.IInProcessRecordCodeAssignments _recordCodes;

    public GetTaskTypeCodeHistoryHandler(
        ITaskTypeRepository types, Diten.Platform.Application.Contracts.RecordCodes.IInProcessRecordCodeAssignments recordCodes)
    {
        _types = types;
        _recordCodes = recordCodes;
    }

    public async Task<Response<IReadOnlyList<TaskTypeCodeHistoryEntryDto>>> Handle(
        GetTaskTypeCodeHistoryQuery query, CancellationToken ct)
    {
        var type = await _types.GetByIdAsync(query.Id, ct);
        if (type is null || type.DeletedAt is not null)
        {
            return Response<IReadOnlyList<TaskTypeCodeHistoryEntryDto>>.Fail(
                "Task type not found.", 404, TaskReasonCodes.NotFound, query.CorrelationId);
        }

        var history = await _recordCodes.GetHistoryAsync(TaskTypeRecordCodes.RecordType, type.Id, ct);
        if (!history.IsSuccessful || history.Data is not { } rows)
        {
            return Response<IReadOnlyList<TaskTypeCodeHistoryEntryDto>>.Fail(
                history.Errors, history.StatusCode, history.ReasonCode, history.CorrelationId ?? query.CorrelationId);
        }

        // The engine's rows as this module's wire shape: the same members, origin and status by name.
        IReadOnlyList<TaskTypeCodeHistoryEntryDto> entries = rows
            .Select(row => new TaskTypeCodeHistoryEntryDto(
                row.Code, row.Origin.ToString(), row.Status.ToString(), row.Reason, row.ClaimedAtUtc, row.ClaimedBy,
                row.RetiredAtUtc, row.RetiredBy, row.ReplacedByCode, row.LockedAtUtc, row.LockedBy))
            .ToList();
        return Response<IReadOnlyList<TaskTypeCodeHistoryEntryDto>>.Success(entries, 200, history.CorrelationId ?? query.CorrelationId);
    }
}

/// <summary>
/// The system closure outcome catalogue, as the type editor reads it.
///
/// <para>No repository and no tenant: these are code-owned and identical everywhere. The handler exists only so
/// the screen reaches them the same way it reaches everything else — through the gateway, under the same
/// permission that guards editing a type.</para>
/// </summary>
public sealed class GetClosureOutcomeCatalogHandler
    : IRequestHandler<GetClosureOutcomeCatalogQuery, Response<IReadOnlyList<TaskClosureOutcomeDto>>>
{
    public Task<Response<IReadOnlyList<TaskClosureOutcomeDto>>> Handle(
        GetClosureOutcomeCatalogQuery query, CancellationToken ct)
        => Task.FromResult(Response<IReadOnlyList<TaskClosureOutcomeDto>>.Success(
            TaskClosureOutcomeCatalog.All
                .Select(outcome => new TaskClosureOutcomeDto(
                    outcome.Code,
                    outcome.LabelResourceKey,
                    // Always null for a system entry, and sent rather than omitted: the screen decides which half
                    // of the label to draw by asking which one is present.
                    outcome.LabelText,
                    outcome.Disposition,
                    outcome.RequiresReason,
                    outcome.SortOrder))
                .ToList(),
            200, query.CorrelationId));
}

/// <summary>One mapping, so the list and the single read cannot drift apart.</summary>
internal static class TaskTypeMapping
{
    public static TaskTypeDto ToDto(TaskType type) => new(
        type.Id,
        type.Code,
        type.Name,
        type.Description,
        type.RecordClass,
        type.GqmsDomain,
        type.FunctionCode,
        type.IsQualityEvent,
        type.GroupDocuments,
        type.LocalDocuments.ToDictionary(
            pair => pair.Key,
            pair => (IReadOnlyList<string>)pair.Value,
            StringComparer.OrdinalIgnoreCase),
        type.IsActive,
        /*
         * Emitted as an EMPTY LIST rather than null, unlike the request half where null carries the "not asking"
         * meaning. On the way out there is no such question: a type with no outcomes has none, and a reader that
         * has to distinguish null from empty to learn that is a reader we have made guess.
         */
        /*
         * `?? []` guards a state the APPLICATION cannot produce but a DOCUMENT can.
         *
         * The property is declared non-nullable with an initializer, so a type whose stored document simply
         * lacks the field deserializes to an empty list and this mapping is safe — measured: with the field
         * absent, GetTaskTypeListQuery answers 200.
         *
         * An EXPLICIT BSON null is different: the driver writes it straight onto the property, past the
         * initializer, and `null.Select(...)` then throws ArgumentNullException("source") — which surfaces as a
         * 500 on the whole list and a task-type page stuck on "Loading…". One bad document takes the tenant's
         * entire list with it.
         *
         * HOW THIS WAS FOUND, honestly: CONTROL TOWER put that null there while restoring a temporary test
         * dictionary with `$set: { ClosureOutcomes: null }` instead of `$unset`. Nothing in this product writes
         * an explicit null today. It is kept anyway because a migration, an import or a manual repair can, and
         * degrading one row beats refusing the list.
         */
        (type.ClosureOutcomes ?? [])
            .Select(outcome => new TaskClosureOutcomeDto(
                outcome.Code,
                outcome.LabelResourceKey,
                outcome.LabelText,
                outcome.Disposition,
                outcome.RequiresReason,
                outcome.SortOrder))
            .ToList(),
        type.ReviewMeetingRequirement,
        type.RequiresDeliverableOnCompletion,
        type.Version);
}

/// <summary>
/// DCP-005 slice 3 — a task type's governing documents, resolved against the CURRENT register (§6.4).
///
/// <para><b>Empty is not one answer, it is three</b>, and the three are told apart because they mean different
/// things to the person choosing:</para>
/// <list type="bullet">
///   <item>the type names no document at all — nothing is missing, this kind of work is not governed;</item>
///   <item>the type names documents the register does not contain — the register is behind, or the type is;</item>
///   <item>the type names documents the register refuses to link — the document exists and cannot be cited.</item>
/// </list>
///
/// <para>MEASURED against the counterparty's own seed (2026-08-26): of 31 types, <b>15</b> have no citable
/// governing document — 1 names nothing (GEN-ADMIN), 7 name UIDs absent from the register, 7 name UIDs the
/// register blocks. Two more (DEV-GMP, DEV-GDP) name one citable and one blocked, so their suggestion is
/// PARTIAL rather than empty. A screen that drew a bare empty box would be wrong about all of them.</para>
///
/// <para>DCP-005 Step 2 — repointed from the CSV list to the live Document Master Register
/// (<see cref="IControlledDocumentCitationPort"/>). A read-only suggestion, unchanged in shape: this handler
/// decides nothing and rejects nothing (a suggestion is never a requirement, per the guard test below), so the
/// citable/blocked/unresolved split is exactly the register's own answer, carried through.</para>
/// </summary>
public sealed class GetTaskTypeGoverningDocumentsHandler
    : IRequestHandler<GetTaskTypeGoverningDocumentsQuery, Response<TaskTypeGoverningDocumentsDto>>
{
    private readonly ITaskTypeRepository _types;
    private readonly IControlledDocumentCitationPort _citations;

    public GetTaskTypeGoverningDocumentsHandler(
        ITaskTypeRepository types, IControlledDocumentCitationPort citations)
    {
        _types = types;
        _citations = citations;
    }

    public async Task<Response<TaskTypeGoverningDocumentsDto>> Handle(
        GetTaskTypeGoverningDocumentsQuery query, CancellationToken ct)
    {
        var type = await _types.GetByIdAsync(query.TaskTypeId, ct);
        if (type is null || type.DeletedAt is not null)
        {
            return Response<TaskTypeGoverningDocumentsDto>.Fail(
                "Task type not found.", 404, TaskReasonCodes.NotFound, query.CorrelationId);
        }

        // §6.4 — two layers, never a cross product: the group layer always, plus THIS organisation's local layer.
        var named = new List<string>(type.GroupDocuments);
        if (!string.IsNullOrWhiteSpace(query.OrganizationCode)
            && type.LocalDocuments.TryGetValue(query.OrganizationCode!, out var local))
        {
            named.AddRange(local);
        }

        named = named
            .Select(u => (u ?? string.Empty).Trim())
            .Where(u => u.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (named.Count == 0)
        {
            return Response<TaskTypeGoverningDocumentsDto>.Success(
                new TaskTypeGoverningDocumentsDto([], 0, [], []), 200, query.CorrelationId);
        }

        // ResolveAsync omits identifiers with no register row (Unresolved is "absent"), so the same fail-closed
        // exception the freezer relies on propagates here too — an unreachable register must not read as "this
        // type governs nothing".
        var result = await _citations.ResolveAsync(
            new DocumentCitationQuery(named, DocumentIdentifierKind.Uid), ct);
        var byUid = result.Items.ToDictionary(i => i.Uid, StringComparer.OrdinalIgnoreCase);

        var unresolved = named.Where(u => !byUid.ContainsKey(u)).ToList();
        var citable = new List<DocumentReferenceEntryDto>();
        var blocked = new List<DocumentReferenceEntryDto>();

        foreach (var uid in named)
        {
            if (!byUid.TryGetValue(uid, out var item)) { continue; }
            var dto = new DocumentReferenceEntryDto(
                item.Uid, item.Code, item.Title, item.Version, item.Lifecycle,
                GqmsDomain: null, IsMandatoryGroupSop: false,
                LinkableInErp: item.Citable, LinkBlockedReason: item.BlockedReason);
            (item.Citable ? citable : blocked).Add(dto);
        }

        return Response<TaskTypeGoverningDocumentsDto>.Success(
            new TaskTypeGoverningDocumentsDto(citable, named.Count, unresolved, blocked),
            200, query.CorrelationId);
    }
}
