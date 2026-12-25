using Diten.MdmService.Application.Features.LegalEntity.Commands;
using Diten.MdmService.Domain.Repositories;
using MediatR;

namespace Diten.MdmService.Api.Services.LegalEntities;

/// <summary>
/// MOD-0220 §22.3.1 B.1–B.2 (MDM-0220-DL1) — the one-time legacy approval backfill. It runs as one attempt of the
/// replica's readiness gate (<see cref="LegalEntityApprovalBackfillGate"/>, start-up maintenance on); until an attempt
/// returns, the Legal Entity endpoints answer 503 PENDING, so no replica answers DRAFT for an eligible row. Per
/// candidate tenant without a completion marker it sends one audited command per eligible row (its own scope); success =
/// transferred, NOT_APPLICABLE = already done (another replica or a concurrent write), anything else throws
/// LEGAL_ENTITY_APPROVAL_BACKFILL_FAILED and writes no marker — the attempt fails; the gate stays closed and retries. After every listed row it
/// writes the tenant's marker: a later start never transfers in that tenant again (review F-2; §22.3.1 B.6).
/// One log line per tenant: tenant id, counts, marker — no connection or company data.
/// </summary>
public sealed class LegalEntityApprovalStatusBackfillRunner
{
    public const string FailedCode = BackfillLegacyLegalEntityApprovalStatusCommand.FailedCode;

    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<LegalEntityApprovalStatusBackfillRunner> _logger;

    public LegalEntityApprovalStatusBackfillRunner(
        IServiceScopeFactory scopes, ILogger<LegalEntityApprovalStatusBackfillRunner> logger)
    {
        _scopes = scopes;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Guid> tenants;
        await using (var scope = _scopes.CreateAsyncScope())
        {
            tenants = await scope.ServiceProvider.GetRequiredService<ILegalEntityApprovalStatusBackfillStore>()
                .GetCandidateTenantsAsync(cancellationToken);
        }

        foreach (var tenantId in tenants)
        {
            await RunTenantAsync(tenantId, cancellationToken);
        }
    }

    private async Task RunTenantAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty)
        {
            _logger.LogError("Legal entity approval backfill refused a row without a usable tenant (empty tenant id).");
            throw new InvalidOperationException(FailedCode);
        }

        await using var scope = _scopes.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<ILegalEntityApprovalStatusBackfillStore>();
        if (await store.MarkerExistsAsync(tenantId, cancellationToken))
        {
            _logger.LogInformation(
                "Legal entity approval backfill: tenant {TenantId} transferred 0, not applicable 0, marker already present.",
                tenantId);
            return;
        }

        var ids = await store.GetEligibleIdsAsync(tenantId, cancellationToken);
        var transferred = 0;
        var notApplicable = 0;
        foreach (var legalEntityId in ids)
        {
            await using var commandScope = _scopes.CreateAsyncScope();
            var response = await commandScope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new BackfillLegacyLegalEntityApprovalStatusCommand(legalEntityId, tenantId), cancellationToken);
            if (response.IsSuccessful)
            {
                transferred++;
            }
            else if (response.StatusCode == 409
                     && response.Errors.FirstOrDefault() == BackfillLegacyLegalEntityApprovalStatusCommand.NotApplicableCode)
            {
                notApplicable++;
            }
            else
            {
                _logger.LogError(
                    "Legal entity approval backfill stopped in tenant {TenantId} after {Transferred} transfers: status {StatusCode}; no marker written.",
                    tenantId, transferred, response.StatusCode);
                throw new InvalidOperationException(FailedCode);
            }
        }

        var written = await store.MarkAsync(tenantId, transferred, cancellationToken);
        _logger.LogInformation(
            "Legal entity approval backfill: tenant {TenantId} transferred {Transferred}, not applicable {NotApplicable}, marker {Marker}.",
            tenantId, transferred, notApplicable, written ? "written" : "already present");
    }
}
