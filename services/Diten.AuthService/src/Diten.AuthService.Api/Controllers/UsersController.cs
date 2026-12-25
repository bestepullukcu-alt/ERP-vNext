using Diten.AuthService.Api.Controllers.Common;
using Diten.AuthService.Api.Export;
using Diten.AuthService.Api.Models;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.DTOs;
using Diten.AuthService.Application.Features.SessionRevocation.Queries;
using Diten.AuthService.Application.Features.Users.Commands;
using Diten.AuthService.Application.Features.Users.Models;
using Diten.AuthService.Application.Features.Users.Services;
using Diten.AuthService.Application.Features.Users.Queries;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Infrastructure.Authorization;
using Diten.BuildingBlocks.ListExport;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Diten.AuthService.Api.Controllers;

[Route("api/users")]
[Authorize]
public sealed class UsersController : CustomBaseController
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [HasPermission("auth.users.read")]
    public async Task<IActionResult> GetAll(
        int page = 1,
        int pageSize = 20,
        [FromQuery] int start = 0,
        [FromQuery] int length = UserListRules.DefaultLength,
        [FromQuery] string? search = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] string? orderDir = null,
        [FromQuery] string[]? status = null,
        [FromQuery] Guid[]? roleId = null,
        [FromQuery] string[]? accountKind = null,
        CancellationToken ct = default)
    {
        // WP-AUTH-USERS-LIST-QUERY-01 — any of the list parameters selects the server-side list contract
        // ({ success, data: { items, total, filteredTotal, summary } }). None of them = the legacy page/pageSize call,
        // which keeps answering the PaginatedResult its callers were written against.
        if (!ListParameters.Any(Request.Query.ContainsKey))
        {
            var legacy = await _mediator.Send(new GetAllUsersQuery(page, pageSize), ct);
            var data = legacy.Data!;
            return Ok(new PaginatedResult<UserDto>(data.Items, data.Total, Math.Max(page, 1), pageSize < 1 ? UserListRules.DefaultLength : pageSize));
        }

        var list = new UserListRequest(start, length, search, orderBy, orderDir, status, roleId, accountKind);
        var result = await _mediator.Send(new GetAllUsersQuery(List: list), ct);
        return result.IsSuccessful
            ? Ok(new { success = true, data = result.Data })
            : CreateActionResultInstance(result);
    }

    private static readonly string[] ListParameters =
        ["start", "length", "search", "orderBy", "orderDir", "status", "roleId", "accountKind"];

    /// <summary>
    /// BL-452 package 1 — THE FILE IS THE SCREEN: <c>GET api/users/export?format=csv|xlsx&amp;columns=…</c> plus the list's own
    /// search / orderBy / orderDir / status / roleId / accountKind. It runs the list's query (GetAllUsersQuery) with the
    /// same validation and the same <c>USERS_LIST_*</c> codes, so the file cannot disagree with what the reader filtered.
    /// <para>⚠ <c>start</c> and <c>length</c> are deliberately NOT parameters here: the file holds every matching row, not the
    /// page on screen. A caller that sends them anyway gets them ignored — they cannot even bind.</para>
    /// <para>Its own key, <c>auth.users.export</c> (BL-452 package 3): exporting is a right separate from reading the screen.</para>
    /// </summary>
    [HttpGet("export")]
    // BL-452 package 3 — exporting is its own right, separate from reading the screen (SAP/Oracle: a download is a role grant).
    [HasPermission("auth.users.export")]
    public async Task<IActionResult> Export(
        [FromQuery] string? format = null,
        [FromQuery] string[]? columns = null,
        [FromQuery] string? search = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] string? orderDir = null,
        [FromQuery] string[]? status = null,
        [FromQuery] Guid[]? roleId = null,
        [FromQuery] string[]? accountKind = null,
        CancellationToken ct = default)
    {
        if (!ListExportContract.TryParseFormat(format, out var fileFormat))
        {
            return CreateActionResultInstance(Response<UserListResult>.Fail("format must be 'csv' or 'xlsx'.",
                [new ResponseError(ListExportContract.FormatInvalidCode)], 400));
        }

        if (!UserExportColumns.Set.TryResolve(columns, out var exportColumns, out var columnsError))
        {
            return CreateActionResultInstance(Response<UserListResult>.Fail(columnsError!,
                [new ResponseError(ListExportContract.ColumnsInvalidCode)], 400));
        }

        var list = new UserListRequest(Search: search, OrderBy: orderBy, OrderDir: orderDir, Status: status, RoleId: roleId, AccountKind: accountKind);
        var result = await _mediator.Send(new GetAllUsersQuery(List: list, ExportRowCap: ListExportContract.MaxRows), ct);
        if (!result.IsSuccessful)
        {
            return CreateActionResultInstance(result);
        }

        var matched = result.Data!.FilteredTotal;
        if (matched > ListExportContract.MaxRows)
        {
            return CreateActionResultInstance(Response<UserListResult>.Fail(
                $"{matched} users match; an export carries at most {ListExportContract.MaxRows}. Narrow the filter.",
                [new ResponseError(ListExportContract.TooLargeCode, new Dictionary<string, string>
                {
                    ["max"] = ListExportContract.MaxRows.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    ["matched"] = matched.ToString(System.Globalization.CultureInfo.InvariantCulture)
                })], StatusCodes.Status413PayloadTooLarge));
        }

        var culture = ListExportContract.ResolveCulture(Request.Headers.AcceptLanguage.ToString());
        var content = ListExportWriter.Write(fileFormat, exportColumns, result.Data.Items, culture, UserExportColumns.Label("Title", culture));
        return File(content, ListExportContract.ContentType(fileFormat),
            ListExportContract.FileName(UserExportColumns.Screen, DateTimeOffset.UtcNow, fileFormat));
    }

    [HttpGet("{id:guid}")]
    [HasPermission("auth.users.read")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUserByIdQuery(id), ct);
        return CreateActionResultInstance(result);
    }

    private const string AccessHistoryActorType = "tenant_user";

    /// <summary>
    /// MOD-0360-FU02 DL-1 (AC-35) — the user's session access history (trail <c>auth-oturum-erisim-gecmisi</c>): every
    /// attempt to end the user's sessions, oldest first, an attempt with no outcome shown as <c>Unresolved</c>. Another
    /// tenant's user answers the same 404 as one that does not exist; the read itself is recorded centrally (503 if not).
    /// Pack §14: a tenant user only — any other actor type (or none) is 403 whatever permissions the token carries, and
    /// nothing is read or recorded.
    /// </summary>
    [HttpGet("{id:guid}/access-history")]
    [HasPermission("auth.users.read")]
    public async Task<IActionResult> GetAccessHistory(Guid id, [FromServices] ITenantContext tenantContext, CancellationToken ct)
    {
        if (!string.Equals(User.FindFirst("actor_type")?.Value, AccessHistoryActorType, StringComparison.Ordinal))
        {
            return CreateActionResultInstance(Response<NoContent>.Fail("Only a tenant user can read the access history.", 403));
        }

        var result = await _mediator.Send(new GetUserAccessHistoryQuery(tenantContext.TenantId, id), ct);
        return CreateActionResultInstance(result);
    }

    [HttpGet("{userId:guid}/lookup-validation")]
    [HasPermission("auth.users.lookup-validation")]
    public async Task<IActionResult> ValidateLookupReference(Guid userId, CancellationToken ct)
    {
        if (HasTenantHeaderJwtMismatch(User, Request.Headers))
        {
            return CreateActionResultInstance(
                Response<TenantUserLookupValidationDto>.Fail("Tenant context mismatch.", 400));
        }

        var result = await _mediator.Send(new ValidateUserReferenceQuery(userId), ct);
        return CreateActionResultInstance(result);
    }

    // ── WP-INFRA-AUTH-ACCOUNT-KIND-01 ─────────────────────────────────────────────────────────────────
    // Two reads under the ordinary tenant key auth.users.lookup, one write under the explicit-grant-only key
    // auth.users.account-kind.manage. "lookup" as a literal segment never collides with {id:guid}.

    // GET api/users/lookup?search=&limit=  →  [{ userId, displayLabel }] (no email, no roles)
    [HttpGet("lookup")]
    [HasPermission("auth.users.lookup")]
    public async Task<IActionResult> Lookup([FromQuery] string? search, [FromQuery] int limit = 20, CancellationToken ct = default)
    {
        var result = await _mediator.Send(new LookupUsersQuery(search, limit), ct);
        return CreateActionResultInstance(result);
    }

    // GET api/users/{id}/account-assertion  →  { userId, active, accountKind, assertedAt, userUpdatedAt }; 404 for a
    // missing user AND for another tenant's user, byte-identical.
    [HttpGet("{id:guid}/account-assertion")]
    [HasPermission("auth.users.lookup")]
    public async Task<IActionResult> GetAccountAssertion(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAccountAssertionQuery(id), ct);
        return CreateActionResultInstance(result);
    }

    // POST api/users/{id}/account-kind { kind }  →  the new assertion; audited (authAuditLogs) with old→new.
    [HttpPost("{id:guid}/account-kind")]
    [HasPermission(ExplicitGrantOnlyPermissions.UsersAccountKindManage)]
    public async Task<IActionResult> SetAccountKind(Guid id, [FromBody] SetAccountKindRequest request, CancellationToken ct)
    {
        // TraceIdentifier IS the correlation id here: CorrelationIdMiddleware assigns it from X-Correlation-Id
        // (or mints one) before this action runs, so the audit row and the request log share it.
        var result = await _mediator.Send(new SetAccountKindCommand(id, request.Kind, HttpContext.TraceIdentifier), ct);
        return CreateActionResultInstance(result);
    }

    // GET api/users/{id}/display-label → { userId, displayLabel, labelState }; a display/history label ONLY — never
    // eligibility, activity, or authorization evidence (see UserDisplayLabelDto remarks). 404 for a missing user AND
    // for another tenant's user, byte-identical (same shape as account-assertion).
    [HttpGet("{id:guid}/display-label")]
    [HasPermission("auth.users.lookup")]
    public async Task<IActionResult> GetDisplayLabel(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUserDisplayLabelQuery(id), ct);
        return CreateActionResultInstance(result);
    }

    [HttpPost]
    [HasPermission("auth.users.create")]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        // WP-INFRA-AUTH-ACCOUNT-KIND-01 — whether THIS caller may classify is read from the authenticated principal's
        // permission claims (the same claim set [HasPermission] evaluates), never from the request body. The handler
        // refuses a supplied kind without it (403 PERM_DENIED); an omitted kind never needs it.
        var callerCanManageAccountKind = User.HasClaim("permission", ExplicitGrantOnlyPermissions.UsersAccountKindManage);
        var command = new CreateUserCommand(
            request.Email ?? string.Empty, request.Password, request.FirstName ?? string.Empty, request.LastName ?? string.Empty,
            request.AccountKind, callerCanManageAccountKind);
        var result = await _mediator.Send(command, ct);
        return CreateActionResultInstance(result);
    }

    // Anonymous invitation redemption: the user (located by token hash) sets their own password.
    // No tenant header/JWT is required — see TenantResolutionMiddleware public-path allowance.
    [HttpPost("set-password")]
    [AllowAnonymous]
    [RequestSizeLimit(AnonymousLinkBodyLimit)] // FIX2 item 5 — an anonymous body is small: an address, a link, a password
    public async Task<IActionResult> SetPassword(
        [FromBody] SetTenantPasswordRequest request,
        [FromServices] Diten.AuthService.Infrastructure.Security.PasswordDoorRateLimiter passwordDoors,
        [FromServices] Diten.AuthService.Infrastructure.Security.ClientAddressResolver clientAddress,
        CancellationToken ct)
    {
        // WP-USERS-ROLES-CLOSE-FIX1 FIX2 item 4 — the redemption is limited too (it had no limit), with its own prefix.
        var asking = clientAddress.Identify(HttpContext);
        var door = passwordDoors.TryAcquireTenantLinkDoor(Diten.AuthService.Infrastructure.Security.PasswordDoorRateLimiter.TenantLinkDoor.Redeem,
            asking.Key, request.Email, asking.Identified);
        if (!door.Allowed)
        {
            return TenantLinkDoorTooManyRequests(door.RetryAfter);
        }

        var result = await _mediator.Send(new SetTenantPasswordCommand(request.Email, request.Token, request.NewPassword), ct);
        return CreateActionResultInstance(result);
    }

    // WP-USERS-ROLES-CLOSE-FIX1 item 3 (KR4) — the set-password page's READ-ONLY pre-check: which face to draw before anyone
    // types a password (the form, "deactivated", or "this link is no longer valid"). The same reader as the redemption above,
    // so it says nothing the redemption would not; nothing is written. POST, so the link stays out of the URL (and of every
    // access log). FIX2 item 4 — EVERY request is counted (per client, or per address bucket when clients cannot be told
    // apart), before the store is read, under its own prefix — the valid link's too: a pre-check cannot be used to sweep
    // links, nor to fill the store with reads. The link's 64 random bytes remain the real control.
    [HttpPost("set-password/check")]
    [AllowAnonymous]
    [RequestSizeLimit(AnonymousLinkBodyLimit)]
    public async Task<IActionResult> CheckSetPasswordLink(
        [FromBody] CheckSetPasswordLinkRequest request,
        [FromServices] Diten.AuthService.Infrastructure.Security.PasswordDoorRateLimiter passwordDoors,
        [FromServices] Diten.AuthService.Infrastructure.Security.ClientAddressResolver clientAddress,
        CancellationToken ct)
    {
        // FIX2 item 4 — counted FIRST (every request, the valid link's too), before the store is read.
        var asking = clientAddress.Identify(HttpContext);
        var door = passwordDoors.TryAcquireTenantLinkDoor(Diten.AuthService.Infrastructure.Security.PasswordDoorRateLimiter.TenantLinkDoor.Check,
            asking.Key, request.Email, asking.Identified);
        if (!door.Allowed)
        {
            return TenantLinkDoorTooManyRequests(door.RetryAfter);
        }

        return CreateActionResultInstance(await _mediator.Send(new CheckTenantPasswordLinkQuery(request.Email, request.Token), ct));
    }

    internal const long AnonymousLinkBodyLimit = 8 * 1024;

    // FIX5 addendum (small item) — Retry-After is the window that refused: 60 s for the per-minute address bucket, not 900.
    private IActionResult TenantLinkDoorTooManyRequests(TimeSpan retryAfter)
    {
        Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(System.Globalization.CultureInfo.InvariantCulture);
        return CreateActionResultInstance(Response<NoContent>.Fail(
            "Too many requests. Try again later.",
            [new ResponseError(AuthRefusalCodes.TooManyRequests)],
            429));
    }

    // Re-issue a fresh set-password token for a pending invited user and re-send the invitation email.
    [HttpPost("resend-invite/{id:guid}")]
    [HasPermission("auth.users.create")]
    public async Task<IActionResult> ResendInvite(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new ResendUserInvitationCommand(id), ct);
        return CreateActionResultInstance(result);
    }

    // Admin disable: deactivate + revoke refresh tokens (live sessions die).
    [HttpPost("{id:guid}/disable")]
    [HasPermission("auth.users.update")]
    public async Task<IActionResult> Disable(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new SetUserActiveStatusCommand(id, false), ct);
        return CreateActionResultInstance(result);
    }

    // Admin enable: reactivate the account.
    [HttpPost("{id:guid}/enable")]
    [HasPermission("auth.users.update")]
    public async Task<IActionResult> Enable(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new SetUserActiveStatusCommand(id, true), ct);
        return CreateActionResultInstance(result);
    }

    // Admin reset password for an already-active user (forces a change + emails a set-password link).
    [HttpPost("{id:guid}/reset-password")]
    [HasPermission("auth.users.update")]
    public async Task<IActionResult> AdminResetPassword(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new AdminResetPasswordCommand(id), ct);
        return CreateActionResultInstance(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission("auth.users.update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        // WP-AUTH-USER-KIND-UPDATE-01 — the classification right is read from the principal's claims exactly as Create
        // reads it, never from the body; the handler refuses a kind CHANGE without it (403 PERM_DENIED).
        var callerCanManageAccountKind = User.HasClaim("permission", ExplicitGrantOnlyPermissions.UsersAccountKindManage);
        var command = new UpdateUserCommand(
            id, request.FirstName ?? string.Empty, request.LastName ?? string.Empty, request.IsActive,
            request.AccountKind, callerCanManageAccountKind, HttpContext.TraceIdentifier);
        var result = await _mediator.Send(command, ct);
        return CreateActionResultInstance(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission("auth.users.delete")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteUserCommand(id), ct);
        return CreateActionResultInstance(result);
    }

    [HttpPost("{id:guid}/roles")]
    [HasPermission("auth.users.assign-role")]
    public async Task<IActionResult> AssignRole(Guid id, [FromBody] AssignRoleRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new AssignRoleCommand(id, request.RoleId), ct);
        return CreateActionResultInstance(result);
    }

    [HttpDelete("{id:guid}/roles/{roleId:guid}")]
    [HasPermission("auth.users.assign-role")]
    public async Task<IActionResult> RevokeRole(Guid id, Guid roleId, CancellationToken ct)
    {
        var result = await _mediator.Send(new RevokeRoleCommand(id, roleId), ct);
        return CreateActionResultInstance(result);
    }

    public static bool HasTenantHeaderJwtMismatch(ClaimsPrincipal user, IHeaderDictionary headers)
    {
        var jwtTenantValue = user.FindFirst("tenant_id")?.Value;
        if (!Guid.TryParse(jwtTenantValue, out var jwtTenantId))
        {
            return false;
        }

        if (!headers.TryGetValue("X-Tenant-Id", out var headerValue) || string.IsNullOrWhiteSpace(headerValue))
        {
            return false;
        }

        return Guid.TryParse(headerValue, out var headerTenantId) && headerTenantId != jwtTenantId;
    }
}
