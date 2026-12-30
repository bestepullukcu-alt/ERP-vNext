using System.Security.Cryptography;
using System.Text;
using Diten.Platform.API.Controllers.Common;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Tenants;
using Diten.Platform.Application.Features.Tenants.Queries;
using Diten.Platform.Application.Features.WorkingHours;
using Diten.Platform.Common.Tenancy;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.Platform.API.Controllers.Internal;

// FIX-4 — per-request tenant liveness surface for the Web shell session guard. The Web app holds a valid JWT
// but cannot tell whether the tenant was deleted/suspended after the token was issued; it polls this S2S
// endpoint (short-cached) and signs the user out on a definitive missing/inactive answer. Gated by the shared
// internal API key like the other internal controllers; returns ONLY existence + active flag + status string.
//
// MOD-0024 pack §23 — the time-zone read lives here too (same key, same route family): a company's zone, resolved in
// the one order CompanyTimeZoneResolver states, with where it came from.
[ApiController]
[AllowAnonymous]
[Route("api/internal/tenants")]
public sealed class InternalTenantStatusController : CustomBaseController
{
    private const string InternalApiKeyHeader = "X-Internal-Api-Key";
    private const string CorrelationIdHeader = "X-Correlation-Id";

    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;
    private readonly ILogger<InternalTenantStatusController> _logger;
    private readonly ITenantContext _tenantContext;

    public InternalTenantStatusController(
        IMediator mediator,
        IConfiguration configuration,
        ILogger<InternalTenantStatusController> logger,
        ITenantContext tenantContext)
    {
        _mediator = mediator;
        _configuration = configuration;
        _logger = logger;
        _tenantContext = tenantContext;
    }

    [HttpGet("{tenantId:guid}/status")]
    public async Task<IActionResult> GetStatus(Guid tenantId, CancellationToken ct)
    {
        if (!IsInternalRequestAuthorized())
        {
            _logger.LogWarning(
                "Internal tenant status request rejected. TenantId={TenantId} CorrelationId={CorrelationId}",
                tenantId,
                Request.Headers[CorrelationIdHeader].FirstOrDefault() ?? HttpContext.TraceIdentifier);
            return CreateActionResultInstance(Response<TenantStatusDto>.Fail("Unauthorized.", 401));
        }

        var result = await _mediator.Send(new GetTenantStatusQuery(tenantId), ct);
        return CreateActionResultInstance(Response<TenantStatusDto>.Success(result));
    }

    [HttpGet("{tenantId:guid}/time-zone")]
    public async Task<IActionResult> GetTimeZone(Guid tenantId, [FromQuery] Guid? legalEntityId, CancellationToken ct)
    {
        if (!IsInternalRequestAuthorized())
        {
            _logger.LogWarning(
                "Internal tenant time zone request rejected. TenantId={TenantId} CorrelationId={CorrelationId}",
                tenantId,
                Request.Headers[CorrelationIdHeader].FirstOrDefault() ?? HttpContext.TraceIdentifier);
            return CreateActionResultInstance(Response<TenantTimeZoneDto>.Fail("Unauthorized.", 401));
        }

        // /api/internal bypasses tenant resolution: pin the tenant from the route before anything tenant-scoped is read.
        _tenantContext.SetTenant(tenantId);

        var response = await _mediator.Send(new GetTenantTimeZoneQuery(tenantId, legalEntityId), ct);
        return CreateActionResultInstance(response);
    }

    private bool IsInternalRequestAuthorized()
    {
        var expected = _configuration["AuthService:InternalApiKey"];
        if (string.IsNullOrWhiteSpace(expected))
        {
            return false;
        }

        if (!Request.Headers.TryGetValue(InternalApiKeyHeader, out var providedValues))
        {
            return false;
        }

        var provided = providedValues.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(provided))
        {
            return false;
        }

        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        var providedBytes = Encoding.UTF8.GetBytes(provided);
        return expectedBytes.Length == providedBytes.Length
               && CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);
    }
}
