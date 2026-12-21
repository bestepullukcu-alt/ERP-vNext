using Microsoft.Extensions.Diagnostics.HealthChecks;
namespace Diten.SupplyChainService.Persistence.Features.SandopPlans;
/// <summary>DL-4 (pack §27.4 r9 HH-3): the S&amp;OP schema state under its own tag. Program.cs maps it alone on
/// /health/sandop-schema, only where S&amp;OP is composed, and keeps it out of /health/central-audit.</summary>
public sealed class SandopSchemaHealthCheck(SandopSchemaState state) : IHealthCheck
{ public const string Name="sandop-schema"; public const string Tag="sandop-schema";
 public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context,CancellationToken cancellationToken=default)=>
  Task.FromResult(state.IsAvailable?HealthCheckResult.Healthy("S&OP schema installed."):HealthCheckResult.Unhealthy(state.IsClosed?"S&OP schema unavailable; the six S&OP operations answer 503.":"S&OP schema install not finished.")); }
