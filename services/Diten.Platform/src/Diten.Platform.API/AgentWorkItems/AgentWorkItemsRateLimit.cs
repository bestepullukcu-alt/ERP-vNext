using System.Threading.RateLimiting;
using Diten.Platform.API.Observability;
using Diten.Platform.API.Security;
using Microsoft.AspNetCore.RateLimiting;

namespace Diten.Platform.API.AgentWorkItems;

/// <summary>
/// MOD-0024-FU04 §8 — 60 calls a minute per tenant AND user, over the three data endpoints together. In memory: with more
/// than one Platform instance the limit holds per instance. <c>…/access</c> does not carry the policy. A refusal leaves one
/// line in the application log (§21) and is answered by the 429 answer all policies share.
/// </summary>
public static class AgentWorkItemsRateLimit
{
    public const string PolicyName = "agent-work-items";
    public const int PermitsPerMinute = 60;

    public static IServiceCollection AddAgentWorkItemsRateLimit(this IServiceCollection services)
        => services.Configure<RateLimiterOptions>(options => options.AddPolicy(PolicyName, new Policy(options)));

    private static RateLimitPartition<(string? Tenant, string? User)> Partition(HttpContext http)
    {
        var key = (http.User.FindFirst("tenant_id")?.Value, http.User.FindFirst("sub")?.Value);

        // The limiter runs before the gate. While the endpoints are closed there is nothing to limit: the answer stays 404.
        return http.RequestServices.GetRequiredService<AgentWorkItemsOptions>().IsOpen
            ? RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = PermitsPerMinute,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            })
            : RateLimitPartition.GetNoLimiter(key);
    }

    /// <summary>A policy's own hook stands in for the shared one, so it hands over to it after writing the line.</summary>
    private sealed class Policy(RateLimiterOptions options) : IRateLimiterPolicy<(string? Tenant, string? User)>
    {
        public Func<OnRejectedContext, CancellationToken, ValueTask> OnRejected => async (rejected, ct) =>
        {
            var http = rejected.HttpContext;
            http.RequestServices.GetRequiredService<ILogger<AgentWorkItemsGateAttribute>>().LogWarning(
                "Agent call {RequestNumber} was refused by the call limit: {StatusCode} {Code} (user {UserId}, tenant {TenantId})",
                http.RequestServices.GetRequiredService<ICorrelationContext>().CorrelationId, StatusCodes.Status429TooManyRequests,
                PeopleSearchRateLimit.GenericRateLimited, AgentWorkItemsGateAttribute.IdOf(http.User, "sub"),
                AgentWorkItemsGateAttribute.IdOf(http.User, "tenant_id"));
            if (options.OnRejected is { } answer)
            {
                await answer(rejected, ct);
            }
        };

        public RateLimitPartition<(string? Tenant, string? User)> GetPartition(HttpContext httpContext) => Partition(httpContext);
    }
}
