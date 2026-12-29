using Serilog.Core;
using Serilog.Events;

namespace Diten.CrmService.Api.Observability;

/// <summary>OBS-001: the caller's tenant (from the validated token only) and the gateway's correlation id on every line.</summary>
public sealed class CrmRequestLogEnricher(IHttpContextAccessor http) : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        if (http.HttpContext is not { } context)
        {
            return;
        }

        if (Guid.TryParse(context.User.FindFirst("tenant_id")?.Value, out var tenant))
        {
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("TenantId", tenant));
        }

        // a header is the caller's text: only a Guid is written
        if (Guid.TryParse(context.Request.Headers["X-Correlation-Id"].ToString(), out var correlation))
        {
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("CorrelationId", correlation));
        }
    }
}
