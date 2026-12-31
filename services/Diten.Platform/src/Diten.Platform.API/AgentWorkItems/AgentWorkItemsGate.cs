using System.Diagnostics;
using System.Net;
using System.Text.RegularExpressions;
using Diten.Platform.API.Observability;
using Diten.Platform.Application.Common;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Diten.Platform.API.AgentWorkItems;

/// <summary>
/// MOD-0024-FU04 §10 — the door of the whole controller. It runs after authentication and tenant resolution and BEFORE
/// the permission question, so a caller without the permission also gets 404 while the endpoints are closed. In order:
/// closed → 404, not local → 403, tenant not listed or not synthetic → 403, tenant unreadable → 503. A refusal leaves one
/// line in the application log and nothing in the central audit trail: that would write into a tenant that is not allowed.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed partial class AgentWorkItemsGateAttribute : Attribute, IAsyncAuthorizationFilter, IOrderedFilter
{
    public const string LocalOnly = "LOCAL_ONLY";
    public const string TenantNotAllowed = "TENANT_NOT_ALLOWED";
    public const string TenantLookupUnavailable = "TENANT_LOOKUP_UNAVAILABLE";

    private const string Closed = "CLOSED";
    private static readonly object PassedKey = new();

    private static readonly string[] ProxyHeaders = ["Forwarded", "X-Forwarded-For"];

    /// <summary>Before every other authorization filter, <c>[HasPermission]</c> included.</summary>
    public int Order => int.MinValue;

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var http = context.HttpContext;
        var (refusal, failure) = await RefuseAsync(http);
        if (refusal is null)
        {
            http.Items[PassedKey] = Stopwatch.GetTimestamp();
            return;
        }

        var user = http.User;
        http.RequestServices.GetRequiredService<ILogger<AgentWorkItemsGateAttribute>>().LogWarning(
            "Agent call {RequestNumber} was refused at the gate: {StatusCode} {Code} (user {UserId}, tenant {TenantId}, failure {Failure})",
            http.RequestServices.GetRequiredService<ICorrelationContext>().CorrelationId, refusal.StatusCode,
            refusal.ReasonCode ?? Closed, IdOf(user, "sub"), IdOf(user, "tenant_id"), failure ?? "none");
        context.Result = new ObjectResult(refusal) { StatusCode = refusal.StatusCode };
    }

    /// <summary>When the request passed the gate; null when it did not.</summary>
    public static long? PassedAt(HttpContext http) => http.Items[PassedKey] as long?;

    /// <summary>Only an id is written, never what else a token may hold in that place.</summary>
    internal static string IdOf(System.Security.Claims.ClaimsPrincipal user, string claim)
        => Guid.TryParse(user.FindFirst(claim)?.Value, out var id) ? id.ToString() : "unknown";

    private static async Task<(Response<NoContent>? Refusal, string? Failure)> RefuseAsync(HttpContext http)
    {
        var endpoints = http.RequestServices.GetRequiredService<AgentWorkItemsOptions>();
        if (!endpoints.IsOpen)
        {
            return (Response<NoContent>.Fail("Not found.", StatusCodes.Status404NotFound), null);
        }

        if (!IsLocal(http))
        {
            return (Response<NoContent>.Fail("Only local requests are answered.", StatusCodes.Status403Forbidden, LocalOnly), null);
        }

        // From the TOKEN, not from the resolved tenant context: in Development a default tenant may stand in there.
        if (!Guid.TryParse(http.User.FindFirst("tenant_id")?.Value, out var tenantId) || !endpoints.Allows(tenantId))
        {
            return NotAllowed();
        }

        try
        {
            var tenants = http.RequestServices.GetRequiredService<ITenantRegistryRepository>();
            var tenant = await tenants.GetByIdAsync(tenantId, http.RequestAborted);

            // The list can hold a wrong id; the code cannot be changed after the tenant was opened. MCPDMO + four digits
            // is what opening a tenant whose name starts with "MCPDMO" gives.
            return tenant is { IsDeleted: false, Status: TenantStatus.Active } && SyntheticTenantCode().IsMatch(tenant.Code)
                ? (null, null)
                : NotAllowed();
        }
        catch (Exception failure) when (!http.RequestAborted.IsCancellationRequested)
        {
            return (Response<NoContent>.Fail(
                "The tenant could not be checked.", StatusCodes.Status503ServiceUnavailable, TenantLookupUnavailable), failure.GetType().Name);
        }
    }

    private static (Response<NoContent>? Refusal, string? Failure) NotAllowed()
        => (Response<NoContent>.Fail("This tenant is not allowed.", StatusCodes.Status403Forbidden, TenantNotAllowed), null);

    /// <summary>An unknown address is not a local one; a proxy header means the real caller is somewhere else.</summary>
    private static bool IsLocal(HttpContext http)
    {
        if (ProxyHeaders.Any(http.Request.Headers.ContainsKey) || http.Connection.RemoteIpAddress is not { } address)
        {
            return false;
        }

        return IPAddress.IsLoopback(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address);
    }

    [GeneratedRegex(@"\AMCPDMO[0-9]{4}\z", RegexOptions.CultureInvariant)]
    private static partial Regex SyntheticTenantCode();
}
