namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// The time zone a company works in, as the Platform resolves it (the company's own setting, else the tenant's). Nothing
/// when it cannot be read: the service never falls back to a time zone of its own.
/// </summary>
public interface ICompanyTimeZoneClient
{
    Task<TimeZoneInfo?> ReadAsync(Guid tenantId, Guid legalEntityId, CancellationToken cancellationToken);
}

/// <summary>"Today" of one company, from the injected clock and the company's time zone.</summary>
public static class CompanyDay
{
    public static DateOnly Today(TimeProvider clock, TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(zone);
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), zone).Date);
    }
}
