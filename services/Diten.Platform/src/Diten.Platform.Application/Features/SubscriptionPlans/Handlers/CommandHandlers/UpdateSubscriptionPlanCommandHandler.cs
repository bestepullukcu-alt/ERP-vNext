using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.RecordCodes;
using Diten.Platform.Application.Features.RecordCodes;
using Diten.Platform.Application.Features.SubscriptionPlans.Commands;
using Diten.Platform.Application.Features.SubscriptionPlans.Handlers.QueryHandlers;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using Diten.Platform.Application.Features.GlobalApplicability;
using Diten.Platform.Domain.Enums;

namespace Diten.Platform.Application.Features.SubscriptionPlans.Handlers.CommandHandlers;

public sealed class UpdateSubscriptionPlanCommandHandler : IRequestHandler<UpdateSubscriptionPlanCommand, Response<NoContent>>
{
    private readonly ITransactionalSubscriptionPlanRepository _repository;
    private readonly ILogger<UpdateSubscriptionPlanCommandHandler> _logger;
    private readonly IGlobalApplicabilityTransactionCoordinator _transaction;
    private readonly IGlobalApplicabilityStateRepository _state;
    private readonly IInProcessRecordCodeAssignments _recordCodes;

    /// <param name="recordCodes">MOD-0040-FU02 DL-4 (Q-24 B) — a changed code is a reasoned change in the record-code engine,
    /// inside the coordinator's transaction.</param>
    public UpdateSubscriptionPlanCommandHandler(ITransactionalSubscriptionPlanRepository repository, ILogger<UpdateSubscriptionPlanCommandHandler> logger,
        IGlobalApplicabilityTransactionCoordinator transaction, IGlobalApplicabilityStateRepository state,
        IInProcessRecordCodeAssignments recordCodes)
    {
        _repository = repository;
        _logger = logger;
        _transaction = transaction;
        _state = state;
        _recordCodes = recordCodes;
    }

    public async Task<Response<NoContent>> Handle(UpdateSubscriptionPlanCommand request, CancellationToken ct)
    {
        var normalizedCode = SubscriptionPlanCodeNormalizer.Normalize(request.Request.Code);
        try
        {
            return await ExecuteAsync(request, normalizedCode, ct);
        }
        catch (RecordCodeAssignmentAbortedException aborted)
        {
            // The engine failed after it began writing: the coordinator's transaction aborted as a whole.
            return await aborted.ToResponseAsync<NoContent>(ct);
        }
    }

    private async Task<Response<NoContent>> ExecuteAsync(UpdateSubscriptionPlanCommand request, string normalizedCode, CancellationToken ct)
    {
        return await _transaction.ExecuteAsync<Response<NoContent>>(
            new(nameof(UpdateSubscriptionPlanCommand), AuditOperation.Update, "SubscriptionPlan", request.Id),
            async (session, transactionCt) =>
            {
                var plan = await _repository.GetByIdAsync(session, request.Id, transactionCt);
                if (plan is null) return new(Response<NoContent>.Fail("Subscription plan not found.", 404), false);

                // MOD-0040-FU02 DL-4 (Q-24 B) — the code changes only when the normalised code differs from the stored one. A
                // reason sent with an unchanged code is refused, never silently ignored.
                var codeChanges = !string.Equals(plan.Code, normalizedCode, StringComparison.Ordinal);
                if (!codeChanges && !string.IsNullOrWhiteSpace(request.Request.CodeReason))
                    return new(Response<NoContent>.Fail(
                        "A code reason is given only when the code changes.", 400, RecordCodeReasonCodes.RequestInvalid), false);
                if (request.Request.IsDefault && request.Request.IsActive
                    && await _repository.GetActiveDefaultAsync(session, plan.Id, transactionCt) is not null)
                    return new(Response<NoContent>.Fail("Only one active default plan is allowed.", 409), false);

                var includedFeatures = request.Request.IncludedFeatures?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? [];
                var includedModules = request.Request.IncludedModuleKeys?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim().ToUpperInvariant()).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? [];
                var name = request.Request.Name.Trim();
                var description = string.IsNullOrWhiteSpace(request.Request.Description) ? null : request.Request.Description.Trim();
                var currency = string.IsNullOrWhiteSpace(request.Request.Currency) ? null : request.Request.Currency.Trim().ToUpperInvariant();
                var noOp = plan.Code == normalizedCode && plan.Name == name && plan.Description == description
                    && plan.IsActive == request.Request.IsActive && plan.IsDefault == request.Request.IsDefault
                    && plan.SortOrder == (request.Request.SortOrder ?? 0) && plan.PriceMonthly == request.Request.PriceMonthly
                    && plan.PriceYearly == request.Request.PriceYearly && plan.Currency == currency
                    && plan.IsTrialPlan == request.Request.IsTrialPlan
                    && plan.TrialDurationDays == (request.Request.IsTrialPlan ? request.Request.TrialDurationDays : null)
                    && DictionaryEqual(plan.DefaultQuotas, request.Request.DefaultQuotas)
                    // INTX FIX2 — code lists are SETS: the same codes in another order change nothing (they used to make an
                    // "update" with no changed field and a global version bump).
                    && plan.IncludedFeatures.ToHashSet(StringComparer.OrdinalIgnoreCase).SetEquals(includedFeatures)
                    && plan.IncludedModuleKeys.ToHashSet(StringComparer.OrdinalIgnoreCase).SetEquals(includedModules);
                if (noOp) return new(Response<NoContent>.Success(204), false);
                var auditBefore = GlobalApplicabilityAuditChange.StateOf(plan);

                if (codeChanges)
                {
                    // A reasoned change in the engine, in THIS transaction (§8.18 item 6): the old ownership retires, the
                    // new code is claimed and Table F-P is written with the plan. Its uniqueness check — the ledger (retired
                    // codes included) plus the probe for codes of plans created before the engine — replaces the one this
                    // handler made. A plan that has no ownership row yet (created before the engine, the seeded ones
                    // included) has its stored code taken into the ledger by this change (F-1 c): hence LegacyAdoption on
                    // every request — with an active row it has no effect.
                    var changed = await _recordCodes.ChangeWithinAsync(
                        session,
                        new InProcessRecordCodeChangeRequest(
                            SubscriptionPlanRecordCodes.RecordType, plan.Id, plan.Code, normalizedCode,
                            request.Request.CodeReason ?? string.Empty,
                            ExternalCodeTaken: (code, probeCt) => _repository.ExistsByCodeAsync(session, code, plan.Id, probeCt),
                            LegacyAdoption: new RecordCodeLegacyAdoption(plan.CreatedAt.UtcDateTime)),
                        transactionCt);
                    if (!changed.IsSuccessful || changed.Data is not { } change)
                        return new(Response<NoContent>.Fail(changed.Errors, changed.StatusCode, changed.ReasonCode, changed.CorrelationId), false);

                    plan.Code = change.Code;
                }

                plan.Name = name; plan.Description = description;
                plan.IsActive = request.Request.IsActive; plan.IsDefault = request.Request.IsDefault;
                plan.SortOrder = request.Request.SortOrder ?? 0; plan.PriceMonthly = request.Request.PriceMonthly;
                plan.PriceYearly = request.Request.PriceYearly; plan.Currency = currency;
                plan.IsTrialPlan = request.Request.IsTrialPlan;
                plan.TrialDurationDays = request.Request.IsTrialPlan ? request.Request.TrialDurationDays : null;
                plan.DefaultQuotas = request.Request.DefaultQuotas is null ? null : new Dictionary<string, decimal>(request.Request.DefaultQuotas, StringComparer.OrdinalIgnoreCase);
                plan.IncludedFeatures = includedFeatures; plan.IncludedModuleKeys = includedModules;
                await _repository.UpdateAsync(session, plan, transactionCt);
                _logger.LogInformation("SubscriptionPlan updated PlanId={PlanId} Code={Code}", plan.Id, plan.Code);
                return new(Response<NoContent>.Success(204), true,
                    (s, version, token) => _state.UpsertSubscriptionPlanAsync(s, plan, version, token),
                    GlobalApplicabilityAuditChange.Between(auditBefore, GlobalApplicabilityAuditChange.StateOf(plan)));
            }, ct);
    }

    private static bool DictionaryEqual(IReadOnlyDictionary<string, decimal>? left, IReadOnlyDictionary<string, decimal>? right)
    {
        left ??= new Dictionary<string, decimal>(); right ??= new Dictionary<string, decimal>();
        return left.Count == right.Count && left.All(pair => right.TryGetValue(pair.Key, out var value) && value == pair.Value);
    }
}
