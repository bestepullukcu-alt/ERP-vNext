using System.Security.Claims;
using Diten.Platform.API.Controllers.Common;
using Diten.Platform.API.Observability;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Features.Tasks.Queries;
using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Features.WorkAggregation.Dispatch;
using Diten.Platform.Application.Features.WorkAggregation.Providers;
using Diten.Platform.Application.Features.WorkAggregation.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.Platform.API.Controllers;

// WC-1 (DCP-004) — personal work-item aggregation. The route stays version-explicit.
//
// ── THIS FILE'S HEADER USED TO SAY (and the decision was real): ────────────────────────────────────────────
//
//     "No command endpoint lives here — approve/reject/delegate stay on MOD-0023's existing endpoints."
//
// WC-D2 REVERSES IT DELIBERATELY, and the reason is what that sentence left unsaid: the endpoints stayed where
// they were, and NOTHING ROUTED TO THEM. The projection emits an authoritative actions[] carrying code, label,
// enabled and disabledReasonCode — and no endpoint, no method, no permission key. So each action's ADDRESS had
// to be hardcoded in the browser, and it was hardcoded for exactly one provider:
//
//     const isRealTaskItem = (item) =>
//         item && item.provenance !== 'fixture' && item.source?.providerCode === 'tasks';
//
// Every other provider's button ran a browser-side animation and logged "no backend owns it". MOD-0023 has had
// four live approval endpoints behind its items since WC-1 and not one button ever reached them.
//
// So ONE write endpoint lives here now — POST {itemId}/actions/{actionCode} — and Platform resolves where it
// goes, through IWorkItemActionDispatcher. This is NOT a second home for approval logic: the dispatcher forwards
// to the module's existing command, and MOD-0024 still never decides an approval (charter Binding A). What moved
// is the ADDRESS BOOK, from the browser to the server, so that a provider bound tomorrow inherits a working
// button instead of a dead one.
//
// The reversal is deliberately narrow: /Tasks and MOD-0023's own routes are untouched and keep serving their own
// screens. This slice ADDS an address; it does not migrate one.
[ApiController]
[Route("api/v1/work-items")]
[Authorize]
public sealed class WorkItemsController : CustomBaseController
{
    // The permission keys that gate projected actions[] are NOT listed here: every provider declares its own
    // (IWorkItemProvider.RequiredActionPermissions) and this controller evaluates the union against the caller's
    // claims via the existing PermissionClaimEvaluator seam, passing the granted set as data into the read query.
    // The Application handler stays pure and the browser is never an authority.
    //
    // A hardcoded list here is what broke MOD-0024: it collected only the four workflow keys, so every
    // platform.tasks.* check returned false and every task action was projected as PERMISSION_DENIED even though
    // the caller held the permission (proven live — the same action returned 409, not 403, when invoked).
    // Deriving the set from the providers means adding a third provider cannot reintroduce that.
    private readonly IMediator _mediator;
    private readonly ICorrelationContext _correlationContext;
    private readonly IEnumerable<IWorkItemProvider> _providers;
    private readonly IEnumerable<IWorkItemActionDispatcher> _dispatchers;
    private readonly ICurrentUserContext _currentUser;

    public WorkItemsController(
        IMediator mediator,
        ICorrelationContext correlationContext,
        IEnumerable<IWorkItemProvider> providers,
        IEnumerable<IWorkItemActionDispatcher> dispatchers,
        ICurrentUserContext currentUser)
    {
        _mediator = mediator;
        _correlationContext = correlationContext;
        _providers = providers;
        _dispatchers = dispatchers;
        _currentUser = currentUser;
    }

    /// <summary>
    /// BL-023 — <c>?scope=team</c> lists the caller's SUBORDINATES' own work instead of their own.
    ///
    /// <para>A query parameter rather than a second endpoint, because it is the same question about a different
    /// owner. Left out, it is <see cref="WorkItemScope.Self"/>. An unrecognised value is not read as either: model binding
    /// refuses it with 400 before the query is sent.</para>
    ///
    /// <para><b>Login-only (DCP-004 "Decision amendment 2026-09-15", BL-410).</b> Every signed-in tenant user has a
    /// personal inbox; the tenant-route actor check (BL-413, <c>TenantResolutionMiddleware</c>) is what makes the
    /// caller a tenant user. Opening the inbox grants no write: each projected action is computed against the source
    /// module's own key, and pressing one goes through <see cref="DispatchAction"/>, which checks that key again.
    /// WHO the team is comes from the org chart (<c>ITaskTeamResolver</c>): a user with no subordinate positions gets
    /// an empty team, and no grant can widen it.</para>
    /// </summary>
    [HttpGet("mine")]
    [LoginOnly("The caller's own work items; the caller cannot name another subject, and team membership is the org chart's answer, not a grant.")]
    public async Task<IActionResult> GetMine(
        CancellationToken ct,
        [FromQuery] WorkItemScope scope = WorkItemScope.Self)
    {
        var isPlatformActor = IsPlatformActor(User);

        var response = await _mediator.Send(
            new GetMyWorkItemsQuery(isPlatformActor, GrantedActionPermissions(isPlatformActor), CorrelationId, scope),
            ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// MOD-0024-FU01 — ONE PAGE of the same list, filtered: <c>tab</c>, <c>status</c>, <c>segment</c>,
    /// <c>slaRiskOnly</c>, <c>dueBefore</c>, up to 25 items, and an opaque <c>cursor</c> for the next page.
    ///
    /// <para>The filters are bound as TEXT on purpose. Bound as typed values, a malformed one would be answered by the
    /// framework before the query exists, without a reason code; <c>GetMyWorkItemPageValidator</c> reads them and names
    /// what it refuses. <c>scope</c> stays bound as it is on the list, so both answer an unknown value alike.</para>
    ///
    /// <para><b>Login-only</b> for the list's reason: it is the caller's own board, and nothing in the query string can
    /// name anybody else's.</para>
    /// </summary>
    [HttpGet("mine/page")]
    [LoginOnly("One page of the caller's own work items; the filters narrow the caller's list and cannot name another subject.")]
    public async Task<IActionResult> GetMinePage(
        CancellationToken ct,
        [FromQuery] WorkItemScope scope = WorkItemScope.Self,
        [FromQuery] string? tab = null,
        [FromQuery] string? status = null,
        [FromQuery] string? segment = null,
        [FromQuery] string? slaRiskOnly = null,
        [FromQuery] string? dueBefore = null,
        [FromQuery] string? pageSize = null,
        [FromQuery] string? cursor = null)
    {
        var isPlatformActor = IsPlatformActor(User);

        var response = await _mediator.Send(
            new GetMyWorkItemPageQuery(
                isPlatformActor, GrantedActionPermissions(isPlatformActor), CorrelationId, scope,
                tab, status, segment, slaRiskOnly, dueBefore, pageSize, cursor),
            ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// MOD-0024-FU01 — the same list, COUNTED: per tab, segment, status and SLA state, and how many the reader snoozed.
    /// Login-only for the list's reason; it answers about the caller's own board only.
    /// </summary>
    [HttpGet("mine/summary")]
    [LoginOnly("Counts of the caller's own work items; the caller cannot name another subject.")]
    public async Task<IActionResult> GetMineSummary(
        CancellationToken ct,
        [FromQuery] WorkItemScope scope = WorkItemScope.Self)
    {
        var isPlatformActor = IsPlatformActor(User);

        var response = await _mediator.Send(
            new GetMyWorkItemSummaryQuery(isPlatformActor, GrantedActionPermissions(isPlatformActor), CorrelationId, scope),
            ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// BL-023 — whether the caller has anybody reporting to them, so the scope control can be DISABLED with a
    /// reason instead of offering a view that will always be empty. Login-only for the same reason as the list:
    /// who your team is comes from the org chart, so no key could widen or narrow it.
    /// </summary>
    [HttpGet("team-availability")]
    [LoginOnly("Whether the caller has subordinate positions in the org chart; it answers about the caller only.")]
    public async Task<IActionResult> GetTeamAvailability(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetMyTeamAvailabilityQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// BL-414 — ONE work item by id: the Task Center detail acting as the task's record view for ANY reader the
    /// task read rule admits, not only for whoever has the task on their own list.
    /// </summary>
    /// <remarks>
    /// <para><b>Who may read it is the task read rule's decision</b> (<c>ITaskReadAccessPolicy</c>, BL-349) — the
    /// rule the module's own record endpoint (<c>GET api/v1/tasks/{id}</c>) asks. A task that does not exist, lives
    /// in another tenant, or exists but is not readable by the caller all answer the SAME 404.</para>
    ///
    /// <para><b>One key: <c>platform.tasks.read</c></b>, the key the record endpoint demands for the very same read.
    /// Without it, a watcher or scope reader who lacks it would read here what the record page refuses them — this
    /// endpoint would WIDEN the rule it exists to reuse. <c>inbox.view</c> is no longer asked (DCP-004 "Decision
    /// amendment 2026-09-15", BL-414): the Task Center is every tenant user's surface, and the read rule, not a
    /// surface key, decides who may open a task.</para>
    ///
    /// <para><b>Which list a task appears in does not change</b> (BL-016's tabs, BL-023's scopes): this returns one
    /// item and feeds no list. Tasks only — the one provider whose items a read rule governs by id; any other id
    /// answers 404.</para>
    /// </remarks>
    [HttpGet("{itemId:guid}")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> GetById(Guid itemId, CancellationToken ct)
    {
        var isPlatformActor = IsPlatformActor(User);

        var response = await _mediator.Send(
            new GetTaskWorkItemByIdQuery(itemId, isPlatformActor, GrantedActionPermissions(isPlatformActor), CorrelationId),
            ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// WC-D2 — THE ONE ADDRESS THE BROWSER WRITES TO. Platform resolves which module carries out the action.
    /// </summary>
    /// <remarks>
    /// <para><b>The permission is decided HERE, from claims.</b> Each dispatcher names the key its underlying
    /// endpoint requires — always one of the module's own constants, and always one the matching provider already
    /// declares in <c>RequiredActionPermissions</c> (WorkItemActionDispatchTests pins that containment, so no new
    /// permission list can grow at this seam). The key is evaluated through the same side-effect-free
    /// <c>PermissionClaimEvaluator</c> the enforcement filter uses. The module's own handler re-checks its own
    /// rules underneath — being permitted to press <c>cancel</c> is not the same as being the requester — so this
    /// is the outer gate, never the only one. The browser is authority for nothing.</para>
    ///
    /// <para><b>No [HasPermission] attribute on the method.</b> The required key depends on the ACTION, which is
    /// a route value; a fixed attribute would have to name one key for eleven different verbs. Attributing
    /// <c>inbox.view</c> here would be worse than nothing: it would gate a write behind a read. It is not
    /// <c>[LoginOnly]</c> either — it is a named exception in <c>LoginOnlyEndpointGuardTests</c>, because its key
    /// is decided in the body.</para>
    ///
    /// <para><b>A dispatcher that names no key is refused (fail closed).</b> DCP-004 "Decision amendment
    /// 2026-09-15", point 4: opening the inbox to every tenant user must not authorize any action by itself.</para>
    ///
    /// <para><b>Every refusal is explicit and stable.</b> A provider nobody bound, a provider with no dispatcher,
    /// an action code the dispatcher does not publish, a permission the caller lacks — each answers its own
    /// reason code. Silent success is the one outcome that is forbidden: it is exactly what the browser-side
    /// "transition" did, and it is why this endpoint exists.</para>
    /// </remarks>
    [HttpPost("{itemId:guid}/actions/{actionCode}")]
    public async Task<IActionResult> DispatchAction(
        Guid itemId,
        string actionCode,
        [FromBody] WorkItemActionRequestDto request,
        CancellationToken ct)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.ProviderCode))
        {
            return CreateActionResultInstance(Fail(
                "A providerCode is required.", 400, WorkItemActionReasonCodes.ProviderUnknown));
        }

        // "Which source is this?" is answered against the BOUND providers first, so "there is no such source"
        // and "that source cannot be written to" stay two different answers to two different questions.
        var isBoundProvider = _providers.Any(p =>
            string.Equals(p.ProviderCode, request.ProviderCode, StringComparison.OrdinalIgnoreCase));

        var dispatcher = _dispatchers.FirstOrDefault(d =>
            string.Equals(d.ProviderCode, request.ProviderCode, StringComparison.OrdinalIgnoreCase));

        if (dispatcher is null)
        {
            return CreateActionResultInstance(isBoundProvider
                ? Fail(
                    $"Provider '{request.ProviderCode}' publishes actions but has no dispatcher.",
                    501,
                    WorkItemActionReasonCodes.ProviderNotDispatchable)
                : Fail(
                    $"Provider '{request.ProviderCode}' is not bound.",
                    404,
                    WorkItemActionReasonCodes.ProviderUnknown));
        }

        if (!dispatcher.CanDispatch(actionCode))
        {
            return CreateActionResultInstance(Fail(
                $"Action '{actionCode}' is not published by provider '{dispatcher.ProviderCode}'.",
                400,
                WorkItemActionReasonCodes.ActionUnknown));
        }

        var isPlatformActor = IsPlatformActor(User);
        var required = dispatcher.RequiredPermission(actionCode);

        /*
         * FAIL CLOSED (DCP-004 "Decision amendment 2026-09-15", point 4). This check used to read
         * `!IsNullOrWhiteSpace(required) && !Evaluate(...)`, so a dispatcher that named no key for a code it claims to
         * dispatch let EVERY signed-in caller through to the module. With the inbox open to every tenant user that
         * is a hole anyone can reach. No shipped dispatcher does it today (WorkItemActionDispatchTests pins that each
         * names a declared key); this makes a future one unable to. Refused for every actor, platform included: a
         * key-less write is a dispatcher defect, not a question about the caller's grants.
         */
        if (string.IsNullOrWhiteSpace(required))
        {
            return CreateActionResultInstance(Fail(
                "The action names no permission, so it cannot be authorized.",
                403,
                WorkItemActionReasonCodes.ActionForbidden));
        }

        if (!isPlatformActor && !PermissionClaimEvaluator.Evaluate(User.Claims, required).IsSatisfied)
        {
            return CreateActionResultInstance(Fail(
                "The caller does not hold the permission this action requires.",
                403,
                WorkItemActionReasonCodes.ActionForbidden));
        }

        /*
         * The SAME actor the read path builds, and built the same way: the union of the providers' declared keys,
         * evaluated against this caller's claims. Not just the one key this action needs — a dispatcher may have
         * to pass a SECOND authority to its handler as data (cancel carries "may cancel any task"), and an actor
         * carrying only the action's own key would silently answer false for it.
         */
        // UserId is resolved server-side, never read off the payload.
        var actor = new WorkItemActor(_currentUser.UserId, isPlatformActor, GrantedActionPermissions(isPlatformActor));

        var response = await dispatcher.DispatchAsync(
            new WorkItemActionDispatchRequest(
                itemId,
                actionCode,
                request.Payload ?? new WorkItemActionPayloadDto(),
                actor,
                CorrelationId),
            ct);

        return CreateActionResultInstance(response);
    }

    private Response<WorkItemActionResultDto> Fail(string error, int statusCode, string reasonCode)
        => Response<WorkItemActionResultDto>.Fail(error, statusCode, reasonCode, CorrelationId);

    /// <summary>
    /// The caller's granted subset of the providers' declared action keys, evaluated against the principal's claims
    /// with the same side-effect-free evaluator the enforcement filter uses. ONE method for every path that builds an
    /// actor — the list, the single read and the action write — so the three cannot answer "may press" differently.
    /// Empty for a platform actor, who passes every key anyway (<see cref="WorkItemActor.Has"/>).
    /// </summary>
    private HashSet<string> GrantedActionPermissions(bool isPlatformActor)
    {
        var granted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (isPlatformActor)
        {
            return granted;
        }

        foreach (var key in RequiredActionPermissions())
        {
            if (PermissionClaimEvaluator.Evaluate(User.Claims, key).IsSatisfied)
            {
                granted.Add(key);
            }
        }

        return granted;
    }

    /// <summary>
    /// The union of every bound provider's declared action permissions, de-duplicated case-insensitively.
    /// </summary>
    private IEnumerable<string> RequiredActionPermissions()
        => _providers
            .SelectMany(provider => provider.RequiredActionPermissions ?? [])
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .Distinct(StringComparer.OrdinalIgnoreCase);

    private static bool IsPlatformActor(ClaimsPrincipal user)
    {
        var actorType = user.FindFirst("actor_type")?.Value;
        return string.Equals(actorType, "platform_admin", StringComparison.OrdinalIgnoreCase)
               || string.Equals(actorType, "partner_admin", StringComparison.OrdinalIgnoreCase);
    }

    private string CorrelationId =>
        string.IsNullOrWhiteSpace(_correlationContext.CorrelationId)
            ? HttpContext.TraceIdentifier
            : _correlationContext.CorrelationId!;
}
