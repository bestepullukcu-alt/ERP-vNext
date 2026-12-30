using System.Diagnostics.CodeAnalysis;

namespace Diten.Platform.Application.Features.WorkingHours;

/// <summary>Which step of the chain answered (MOD-0024 pack §23).</summary>
public enum CompanyTimeZoneSource
{
    LegalEntity,
    TenantSetting,
    TenantDefault,
    UtcFallback,
    Unreadable
}

/// <summary>A resolved zone and where it came from. On <see cref="CompanyTimeZoneSource.Unreadable"/> the zone is still
/// filled (the tenant's), but no caller that writes a day may use it.</summary>
public sealed record CompanyTimeZone(TimeZoneInfo Zone, CompanyTimeZoneSource Source);

/// <summary>
/// The one rule for the zone a company lives in: company, then the tenant's runtime setting, then the tenant's profile
/// default, then UTC. It reads nothing: the caller reads, and says whether a read failed.
///
/// <para><b>"No value" is not "unreadable".</b> A company with no value takes the tenant's zone. A failed read, or a
/// written company value this server does not recognise, is <see cref="CompanyTimeZoneSource.Unreadable"/> — never a
/// silent fall back to the tenant's zone.</para>
/// </summary>
public static class CompanyTimeZoneResolver
{
    public static CompanyTimeZone Resolve(
        string? legalEntityTimeZoneId, string? tenantSetting, string? tenantDefault, bool readFailed)
    {
        var tenant = ResolveTenant(tenantSetting, tenantDefault);
        if (readFailed)
        {
            return tenant with { Source = CompanyTimeZoneSource.Unreadable };
        }

        if (string.IsNullOrWhiteSpace(legalEntityTimeZoneId))
        {
            return tenant;
        }

        return TryRecogniseCompanyZone(legalEntityTimeZoneId, out var zone)
            ? new CompanyTimeZone(zone, CompanyTimeZoneSource.LegalEntity)
            : tenant with { Source = CompanyTimeZoneSource.Unreadable };
    }

    /// <summary>An IANA id this server knows, written exactly as the server names it. Company values only: the tenant's
    /// two values keep the lenient reading the working-hours provider gives them.</summary>
    private static bool TryRecogniseCompanyZone(string id, [NotNullWhen(true)] out TimeZoneInfo? zone)
        => TimeZoneInfo.TryFindSystemTimeZoneById(id, out zone)
           && zone.HasIanaId
           && string.Equals(zone.Id, id, StringComparison.Ordinal);

    private static CompanyTimeZone ResolveTenant(string? setting, string? profileDefault)
    {
        if (TryFindTenantZone(setting, out var zone))
        {
            return new CompanyTimeZone(zone, CompanyTimeZoneSource.TenantSetting);
        }

        return TryFindTenantZone(profileDefault, out zone)
            ? new CompanyTimeZone(zone, CompanyTimeZoneSource.TenantDefault)
            : new CompanyTimeZone(TimeZoneInfo.Utc, CompanyTimeZoneSource.UtcFallback);
    }

    private static bool TryFindTenantZone(string? id, [NotNullWhen(true)] out TimeZoneInfo? zone)
    {
        zone = null;
        return !string.IsNullOrWhiteSpace(id) && TimeZoneInfo.TryFindSystemTimeZoneById(id.Trim(), out zone);
    }
}
