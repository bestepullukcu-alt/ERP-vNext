using Diten.HcmService.Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Infrastructure.Middleware;

public sealed class TenantResolutionMiddleware
{
    private const string TenantHeaderName = "X-Tenant-Id";
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantResolutionMiddleware> _logger;

    public TenantResolutionMiddleware(RequestDelegate next, ILogger<TenantResolutionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, TenantContext tenantContext)
    {
        var jwtTenant = ReadJwtTenant(context);
        var headerTenant = ReadHeaderTenant(context);

        // BL-324 case 1 — the header and the token NAME DIFFERENT TENANTS: refused 400 (DCP-004 §7.4, owner
        // decision 2026-08-29). A malformed request, not an access decision — the caller wrote both values, so
        // nothing is concealed by saying so.
        //
        // ⚠ WHAT THIS CLOSED. This middleware never read the JWT at all: the header alone named the tenant, so an
        // authenticated user of tenant A could send `X-Tenant-Id: B` and this service would act for B. The service
        // authenticates (AddAuthentication/UseAuthentication, [Authorize] on every controller) and the middleware
        // runs AFTER UseAuthentication, so the token's tenant was available and simply never consulted.
        // [Authorize] proves WHO you are, not WHICH TENANT you may act for.
        //
        // The verified token is the ONLY source of the tenant. The header may repeat it; alone it names nothing, so a request
        // without a tenant in its token has no tenant here and the handlers refuse it.
        if (jwtTenant.HasValue && headerTenant.HasValue && jwtTenant.Value != headerTenant.Value)
        {
            _logger.LogWarning(
                "Tenant mismatch in HcmService. HeaderTenant={HeaderTenant} JwtTenant={JwtTenant} Path={Path}",
                headerTenant,
                jwtTenant,
                context.Request.Path);
            await WriteProblemDetails(
                context,
                StatusCodes.Status400BadRequest,
                "Tenant mismatch",
                $"JWT tenant and '{TenantHeaderName}' must match.");
            return;
        }

        if (jwtTenant.HasValue)
        {
            tenantContext.SetTenant(jwtTenant.Value);
        }
        else
        {
            tenantContext.Clear();
        }

        await _next(context);
    }

    private static Guid? ReadJwtTenant(HttpContext context)
    {
        var claimValue = context.User.FindFirst("tenant_id")?.Value;
        return Guid.TryParse(claimValue, out var tenantId) ? tenantId : null;
    }

    /// <summary>
    /// The tenant the header names; nothing when there is no header. A header that is there and does not name exactly one tenant
    /// is the empty id: no token names that one, so it contradicts the token like any other tenant.
    /// </summary>
    private static Guid? ReadHeaderTenant(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(TenantHeaderName, out var header))
        {
            return null;
        }

        var named = header
            .SelectMany(line => (line ?? string.Empty).Split(','))
            .Select(text => Guid.TryParse(text, out var tenantId) ? tenantId : Guid.Empty)
            .Distinct()
            .ToArray();
        return named.Length == 1 ? named[0] : Guid.Empty;
    }

    private static async Task WriteProblemDetails(HttpContext context, int statusCode, string title, string detail)
    {
        context.Response.StatusCode = statusCode;
        // ⚠ contentType PASSED IN, never assigned to Response.ContentType beforehand. WriteAsJsonAsync sets
        // Response.ContentType UNCONDITIONALLY — an earlier assignment is overwritten, which is exactly how
        // this helper spent its whole life declaring problem+json and answering "application/json;
        // charset=utf-8" on the wire. The declaration only reaches the caller through this parameter.
        await context.Response.WriteAsJsonAsync(
            new
            {
                title,
                status = statusCode,
                detail,
                traceId = context.TraceIdentifier
            },
            options: null,
            contentType: "application/problem+json");
    }
}
