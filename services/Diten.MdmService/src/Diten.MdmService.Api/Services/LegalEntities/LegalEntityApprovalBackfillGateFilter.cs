using Diten.Shared.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Diten.MdmService.Api.Services.LegalEntities;

/// <summary>
/// MOD-0220 §22.3.1 G.2 (MDM-0220-DL1) — the resource filter of the Legal Entity surface, applied once at class level on
/// <c>LegalEntitiesController</c> (G.1 rows 1–10). While the replica's <see cref="LegalEntityApprovalBackfillGate"/> is
/// closed it answers 503 with first error LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING (the service's own envelope, as
/// CustomBaseController writes any other status) before model binding: no handler, no repository, no database call.
/// Authorization runs before it (app.UseAuthorization), so 401 / 403 come first and say nothing of the gate.
/// </summary>
public sealed class LegalEntityApprovalBackfillGateFilter : IAsyncResourceFilter
{
    public const string PendingCode = "LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING";

    private readonly LegalEntityApprovalBackfillGate _gate;

    public LegalEntityApprovalBackfillGateFilter(LegalEntityApprovalBackfillGate gate)
    {
        _gate = gate;
    }

    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        if (!_gate.IsOpen)
        {
            _gate.CountRefused();
            context.Result = new ObjectResult(Response<NoContent>.Fail("LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING", 503)) { StatusCode = 503 };
            return;
        }

        await next();
    }
}
