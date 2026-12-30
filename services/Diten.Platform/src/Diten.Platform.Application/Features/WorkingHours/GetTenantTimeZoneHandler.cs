using Diten.Platform.Application.Common;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.WorkingHours;

/// <summary>
/// MOD-0024 pack §23 — does the reads and hands them to <see cref="CompanyTimeZoneResolver"/>. A read that fails is
/// answered 503, never the next step of the chain: the caller must be able to tell "no value" from "could not read".
/// </summary>
public sealed class GetTenantTimeZoneHandler : IRequestHandler<GetTenantTimeZoneQuery, Response<TenantTimeZoneDto>>
{
    private const string UnreadableMessage = "The time zone could not be read.";

    private readonly ITenantRegistryRepository _tenants;
    private readonly ILegalEntityTimeSettingRepository _companySettings;
    private readonly ILogger<GetTenantTimeZoneHandler> _logger;

    public GetTenantTimeZoneHandler(
        ITenantRegistryRepository tenants,
        ILegalEntityTimeSettingRepository companySettings,
        ILogger<GetTenantTimeZoneHandler> logger)
    {
        _tenants = tenants;
        _companySettings = companySettings;
        _logger = logger;
    }

    public async Task<Response<TenantTimeZoneDto>> Handle(GetTenantTimeZoneQuery request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        Tenant? tenant = null;
        string? companyZoneId = null;
        var readFailed = false;

        try
        {
            tenant = await _tenants.GetByIdAsync(request.TenantId, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Time zone: tenant {TenantId} could not be read.", request.TenantId);
            readFailed = true;
        }

        if (!readFailed && tenant is null)
        {
            return Response<TenantTimeZoneDto>.Fail("Tenant not found.", 404);
        }

        if (!readFailed && request.LegalEntityId is { } legalEntityId)
        {
            try
            {
                // Tenant-scoped repository: another tenant's row for the same legal entity id is not found.
                companyZoneId = (await _companySettings.GetByLegalEntityIdAsync(legalEntityId, ct))?.TimeZoneId;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex,
                    "Time zone: the time setting of legal entity {LegalEntityId} (tenant {TenantId}) could not be read.",
                    legalEntityId, request.TenantId);
                readFailed = true;
            }
        }

        var resolved = CompanyTimeZoneResolver.Resolve(
            companyZoneId, tenant?.Settings?.Timezone, tenant?.DefaultTimezone, readFailed);

        if (resolved.Source == CompanyTimeZoneSource.Unreadable)
        {
            if (!readFailed)
            {
                _logger.LogError(
                    "Time zone: legal entity {LegalEntityId} (tenant {TenantId}) holds a zone id this server does not know.",
                    request.LegalEntityId, request.TenantId);
            }

            return Response<TenantTimeZoneDto>.Fail(UnreadableMessage, 503);
        }

        return Response<TenantTimeZoneDto>.Success(new TenantTimeZoneDto(
            request.TenantId, request.LegalEntityId, resolved.Zone.Id, WireSource(resolved.Source)));
    }

    private static string WireSource(CompanyTimeZoneSource source) => source switch
    {
        CompanyTimeZoneSource.LegalEntity => "legal-entity",
        CompanyTimeZoneSource.TenantSetting => "tenant-setting",
        CompanyTimeZoneSource.TenantDefault => "tenant-default",
        CompanyTimeZoneSource.UtcFallback => "utc-fallback",
        _ => throw new ArgumentOutOfRangeException(nameof(source), source, "This source has no wire value.")
    };
}
