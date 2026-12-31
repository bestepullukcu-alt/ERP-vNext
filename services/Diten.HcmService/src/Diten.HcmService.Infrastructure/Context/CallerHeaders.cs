using Diten.HcmService.Application.Common;
using Microsoft.AspNetCore.Http;

namespace Diten.HcmService.Infrastructure.Context;

/// <summary>What a call made for the caller carries: their token, and the tenant of that token.</summary>
internal static class CallerHeaders
{
    public static void Forward(HttpRequestMessage request, ITenantContext tenantContext, IHttpContextAccessor accessor)
    {
        // The tenant of the verified token, never the text the caller sent as a header.
        if (tenantContext.TenantId is { } tenantId)
        {
            request.Headers.Add("X-Tenant-Id", tenantId.ToString("D"));
        }

        if (accessor.HttpContext is { } context && context.Request.Headers.TryGetValue("Authorization", out var authorization))
        {
            request.Headers.TryAddWithoutValidation("Authorization", authorization.ToArray());
        }
    }
}
