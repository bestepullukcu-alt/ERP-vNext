using Diten.Platform.API.Controllers.Common;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.SubscriptionPlans;
using Diten.Platform.Application.Features.SubscriptionPlans.Commands;
using Diten.Platform.Application.Features.SubscriptionPlans.Queries;
using Diten.Platform.Application.Features.SubscriptionFeatures;
using Diten.Platform.Application.Features.SubscriptionFeatures.Commands;
using Diten.Platform.Application.Features.SubscriptionFeatures.Queries;
using Diten.Platform.Application.Features.Tenants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.Platform.API.Controllers.Platform;

[ApiController]
[Route("api/platform/subscription-plans")]
[Authorize(Policy = "PlatformActor")]
public sealed class SubscriptionPlansController : CustomBaseController
{
    private readonly IMediator _mediator;

    public SubscriptionPlansController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [HasPermission("platform.subscription-plans.read")]
    public async Task<IActionResult> GetPlans([FromQuery] SubscriptionPlanFilterRequest filter, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetSubscriptionPlansQuery(filter), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("active")]
    [HasPermission("platform.subscription-plans.read")]
    public async Task<IActionResult> GetActivePlans(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetActiveSubscriptionPlansQuery(), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("by-module/{moduleKey}")]
    [HasPermission("platform.subscription-plans.read")]
    public async Task<IActionResult> GetByIncludedModuleKey(string moduleKey, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetSubscriptionPlansByModuleKeyQuery(moduleKey), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("summary")]
    [HasPermission("platform.subscription-plans.read")]
    public async Task<IActionResult> GetSummary(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetSubscriptionPlanSummaryQuery(), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>MOD-0040-FU02 DL-4 — the system code a new plan would get if none is typed (<c>PLN-…</c>): a suggestion, never reserved.</summary>
    [HttpGet("code-preview")]
    [HasPermission("platform.subscription-plans.create")]
    public async Task<IActionResult> GetCodePreview(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetSubscriptionPlanCodePreviewQuery(), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>MOD-0040-FU02 DL-4 — every code the plan held, oldest first.</summary>
    [HttpGet("{id:guid}/code-history")]
    [HasPermission("platform.subscription-plans.read")]
    public async Task<IActionResult> GetCodeHistory(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetSubscriptionPlanCodeHistoryQuery(id), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("{id:guid}")]
    [HasPermission("platform.subscription-plans.read")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetSubscriptionPlanByIdQuery(id), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost]
    [HasPermission("platform.subscription-plans.create")]
    public async Task<IActionResult> Create([FromBody] CreateSubscriptionPlanRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new CreateSubscriptionPlanCommand(request), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPut("{id:guid}")]
    [HasPermission("platform.subscription-plans.update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSubscriptionPlanRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new UpdateSubscriptionPlanCommand(id, request), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost("{id:guid}/activate")]
    [HasPermission("platform.subscription-plans.activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new ActivateSubscriptionPlanCommand(id), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost("{id:guid}/deactivate")]
    [HasPermission("platform.subscription-plans.deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new DeactivateSubscriptionPlanCommand(id), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("{id:guid}/features")]
    [HasPermission("platform.subscription-features.read")]
    public async Task<IActionResult> GetFeatures(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetPlanFeatureMappingsQuery(id), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPut("{id:guid}/features")]
    [HasPermission("platform.subscription-features.manage-mappings")]
    public async Task<IActionResult> UpdateFeatures(Guid id, [FromBody] UpdatePlanFeatureMappingsRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new UpdatePlanFeatureMappingsCommand(id, request), ct);
        return CreateActionResultInstance(response);
    }
}
