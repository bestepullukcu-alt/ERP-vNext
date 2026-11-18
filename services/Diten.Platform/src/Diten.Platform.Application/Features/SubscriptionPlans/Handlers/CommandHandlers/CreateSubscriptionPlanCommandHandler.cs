using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.RecordCodes;
using Diten.Platform.Application.Features.RecordCodes;
using Diten.Platform.Application.Features.SubscriptionPlans.Commands;
using Diten.Platform.Application.Features.SubscriptionPlans.Handlers.QueryHandlers;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Application.Features.GlobalApplicability;
using Diten.Platform.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.SubscriptionPlans.Handlers.CommandHandlers;

public sealed class CreateSubscriptionPlanCommandHandler : IRequestHandler<CreateSubscriptionPlanCommand, Response<Guid>>
{
    private readonly ITransactionalSubscriptionPlanRepository _repository;
    private readonly ILogger<CreateSubscriptionPlanCommandHandler> _logger;
    private readonly IGlobalApplicabilityTransactionCoordinator _transaction;
    private readonly IGlobalApplicabilityStateRepository _state;
    private readonly IInProcessRecordCodeAssignments _recordCodes;

    /// <param name="recordCodes">MOD-0040-FU02 DL-4 — the plan's code comes from the record-code engine, inside the
    /// coordinator's transaction.</param>
    public CreateSubscriptionPlanCommandHandler(ITransactionalSubscriptionPlanRepository repository, ILogger<CreateSubscriptionPlanCommandHandler> logger,
        IGlobalApplicabilityTransactionCoordinator transaction, IGlobalApplicabilityStateRepository state,
        IInProcessRecordCodeAssignments recordCodes)
    {
        _repository = repository;
        _logger = logger;
        _transaction = transaction;
        _state = state;
        _recordCodes = recordCodes;
    }

    public async Task<Response<Guid>> Handle(CreateSubscriptionPlanCommand request, CancellationToken ct)
    {
        // MOD-0040-FU02 DL-4 (Q-24 B) — today's normaliser first, the engine's manual-code rule after it. A blank code takes
        // the system code; a typed code that normalises to nothing is handed over as typed, so the engine refuses it.
        var normalizedCode = SubscriptionPlanCodeNormalizer.Normalize(request.Request.Code);
        var manualCode = string.IsNullOrWhiteSpace(request.Request.Code)
            ? null
            : normalizedCode.Length > 0 ? normalizedCode : request.Request.Code.Trim();
        var plan = new SubscriptionPlan
        {
            // Given by the record-code engine inside the transaction below.
            Code = string.Empty,
            Name = request.Request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Request.Description) ? null : request.Request.Description.Trim(),
            IsActive = request.Request.IsActive,
            IsDefault = request.Request.IsDefault,
            SortOrder = request.Request.SortOrder ?? 0,
            PriceMonthly = request.Request.PriceMonthly,
            PriceYearly = request.Request.PriceYearly,
            Currency = string.IsNullOrWhiteSpace(request.Request.Currency) ? null : request.Request.Currency.Trim().ToUpperInvariant(),
            IsTrialPlan = request.Request.IsTrialPlan,
            TrialDurationDays = request.Request.IsTrialPlan ? request.Request.TrialDurationDays : null,
            DefaultQuotas = request.Request.DefaultQuotas is null ? null : new Dictionary<string, decimal>(request.Request.DefaultQuotas, StringComparer.OrdinalIgnoreCase),
            IncludedFeatures = request.Request.IncludedFeatures?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? [],
            IncludedModuleKeys = request.Request.IncludedModuleKeys?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim().ToUpperInvariant()).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? []
        };

        Response<Guid> result;
        try
        {
            result = await _transaction.ExecuteAsync(
                new(nameof(CreateSubscriptionPlanCommand), AuditOperation.Create, "SubscriptionPlan", plan.Id),
                async (session, transactionCt) =>
                {
                    // Asked before the code is claimed: a refusal after the claim would leave its rows in this transaction.
                    if (plan.IsDefault && plan.IsActive
                        && await _repository.GetActiveDefaultAsync(session, excludeId: null, transactionCt) is not null)
                        return new GlobalApplicabilityMutation<Response<Guid>>(Response<Guid>.Fail("Only one active default plan is allowed.", 409), false);

                    // The code: the engine's ledger and counter move in THIS transaction (§8.18 item 6). Its uniqueness
                    // check replaces the one this handler made — the ledger, plus the probe for codes of plans created
                    // before the engine (the seeded ones included).
                    var claimed = await _recordCodes.ClaimWithinAsync(
                        session,
                        new InProcessRecordCodeClaimRequest(
                            SubscriptionPlanRecordCodes.RecordType, plan.Id, manualCode, request.Request.CodeReason,
                            ExternalCodeTaken: (code, probeCt) => _repository.ExistsByCodeAsync(session, code, ct: probeCt)),
                        transactionCt);
                    if (!claimed.IsSuccessful || claimed.Data is not { } claim)
                        return new GlobalApplicabilityMutation<Response<Guid>>(
                            Response<Guid>.Fail(claimed.Errors, claimed.StatusCode, claimed.ReasonCode, claimed.CorrelationId), false);

                    plan.Code = claim.Code;
                    await _repository.CreateAsync(session, plan, transactionCt);
                    return new GlobalApplicabilityMutation<Response<Guid>>(Response<Guid>.Success(plan.Id, 201), true,
                        (s, version, token) => _state.UpsertSubscriptionPlanAsync(s, plan, version, token));
                }, ct);
        }
        catch (RecordCodeAssignmentAbortedException aborted)
        {
            // The engine failed after it began writing: the coordinator's transaction aborted as a whole.
            return await aborted.ToResponseAsync<Guid>(ct);
        }

        _logger.LogInformation("SubscriptionPlan create completed PlanId={PlanId} Code={Code}", plan.Id, plan.Code);
        return result;
    }
}
