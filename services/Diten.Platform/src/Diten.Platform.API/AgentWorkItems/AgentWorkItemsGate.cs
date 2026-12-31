using System.Net;
using System.Text.RegularExpressions;
using Diten.Platform.Application.Common;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Diten.Platform.API.AgentWorkItems;

/// <summary>
/// MOD-0024-FU04 §10 — the door of the whole controller. It runs after authentication and tenant resolution and BEFORE
/// the permission question, so a caller without the permission also gets 404 while the endpoints are closed. In order:
/// closed → 404, not local → 403, tenant not listed or not synthetic → 403, tenant unreadable → 503.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed partial class AgentWorkItemsGateAttribute : Attribute, IAsyncAuthorizationFilter, IOrderedFilter
{
    public const string LocalOnly = "LOCAL_ONLY";
    public const string TenantNotAllowed = "TENANT_NOT_ALLOWED";
    public const string TenantLookupUnavailable = "TENANT_LOOKUP_UNAVAILABLE";

    private static readonly string[] ProxyHeaders = ["Forwarded", "X-Forwarded-For"];

    /// <summary>Before every other authorization filter, <c>[HasPermission]</c> included.</summary>
    public int Order => int.MinValue;

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (await RefuseAsync(context.HttpContext) is { } refusal)
        {
            context.Result = new ObjectResult(refusal) { StatusCode = refusal.StatusCode };
        }
    }

    private static async Task<Response<NoContent>?> RefuseAsync(HttpContext http)
    {
        var endpoints = http.RequestServices.GetRequiredService<AgentWorkItemsOptions>();
        if (!endpoints.IsOpen)
        {
            return Response<NoContent>.Fail("Not found.", StatusCodes.Status404NotFound);
        }

        if (!IsLocal(http))
        {
            return Response<NoContent>.Fail("Only local requests are answered.", StatusCodes.Status403Forbidden, LocalOnly);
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
                ? null
                : NotAllowed();
        }
        catch (Exception failure) when (!http.RequestAborted.IsCancellationRequested)
        {
            http.RequestServices.GetRequiredService<ILogger<AgentWorkItemsGateAttribute>>()
                .LogError("The tenant record could not be read: {Failure}", failure.GetType().Name);
            return Response<NoContent>.Fail(
                "The tenant could not be checked.", StatusCodes.Status503ServiceUnavailable, TenantLookupUnavailable);
        }
    }

    private static Response<NoContent> NotAllowed()
        => Response<NoContent>.Fail("This tenant is not allowed.", StatusCodes.Status403Forbidden, TenantNotAllowed);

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
