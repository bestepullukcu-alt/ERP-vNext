using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Application.Features.WorkingCalendar.Provider;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.WorkingHours;

/// <summary>
/// WP-TASK-CALENDAR-ENGINE-01 — the v1 resolution of <see cref="IWorkingHoursProvider"/>.
///
/// <para><b>The chain.</b> Registered <see cref="IWorkingHoursRing"/>s are asked in <see cref="IWorkingHoursRing.Order"/>
/// (person → assignment → unit → legal entity); the first that answers wins. v1 registers none, so the TENANT
/// DEFAULT answers for everybody. This class is the ONLY reader of the tenant's default hours
/// (<c>TaskCalendarGuardTests</c>).</para>
///
/// <para><b>The day type</b> comes from <see cref="IWorkingCalendarProvider"/>, scoped to the person's home unit and
/// its legal entity (primary seat first, as <see cref="ITaskSeatDirectory.ActiveForUserAsync"/> orders them) and the
/// tenant's country. When the calendar cannot answer, the day counts as a working day and says
/// <see cref="WorkingDay.CalendarUnresolved"/> — a guessed day off would hide work, a flagged working day does not.</para>
///
/// <para><b>The time zone is the person's company's</b> (MOD-0024 §23): primary seat → position → unit → legal entity
/// → that entity's Time setting, ordered by <see cref="CompanyTimeZoneResolver"/>; a person with no company, or a
/// company with no value, takes the tenant's. <see cref="Guid.Empty"/> asks about the tenant itself. The company is
/// looked up even when the tenant has no country (only the calendar scope needs that).</para>
///
/// <para><b>Never throws</b>: a failed read is logged and degrades (UTC, country-only scope); a failed read on the way
/// to the zone, or a written company zone this server does not know, answers
/// <see cref="CompanyTimeZoneSource.Unreadable"/>, never a silent fall back to the tenant's zone.</para>
/// </summary>
public sealed class WorkingHoursProvider : IWorkingHoursProvider
{
    /// <summary>A range longer than this is answered with no days — the calendar feed caps at 42 anyway.</summary>
    private const int MaxDays = 366;

    private readonly ITenantRegistryRepository _tenants;
    private readonly ITenantContext _tenantContext;
    private readonly ITaskSeatDirectory _seats;
    private readonly IPositionRepository _positions;
    private readonly IOrganizationUnitRepository _organizationUnits;
    private readonly IWorkingCalendarProvider _calendar;
    private readonly IReadOnlyList<IWorkingHoursRing> _rings;
    private readonly ILegalEntityTimeSettingRepository _companySettings;
    private readonly ILogger<WorkingHoursProvider>? _logger;
    private readonly IOrganizationReportingGraphRepository? _unitGraph;

    public WorkingHoursProvider(
        ITenantRegistryRepository tenants,
        ITenantContext tenantContext,
        ITaskSeatDirectory seats,
        IPositionRepository positions,
        IOrganizationUnitRepository organizationUnits,
        IWorkingCalendarProvider calendar,
        IEnumerable<IWorkingHoursRing> rings,
        ILegalEntityTimeSettingRepository companySettings,
        ILogger<WorkingHoursProvider>? logger = null,
        IOrganizationReportingGraphRepository? unitGraph = null)
    {
        // BL-484 — the units of many people in one read. Optional: a host that does not register the graph repository
        // (older test hosts) reads each distinct unit by id instead, with the same answer.
        _unitGraph = unitGraph;
        _tenants = tenants;
        _tenantContext = tenantContext;
        _seats = seats;
        _positions = positions;
        _organizationUnits = organizationUnits;
        _calendar = calendar;
        _rings = rings.OrderBy(r => r.Order).ToList();
        _companySettings = companySettings;
        _logger = logger;
    }

    public async Task<WorkingHoursResult> GetWorkingWindowsAsync(
        Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var (tenant, tenantFailed) = await ReadTenantAsync(ct);
        var place = await ResolvePlaceAsync(userId, ct);
        var zone = await ResolveZoneAsync(tenant, tenantFailed, place, ct);

        // A range with no days still says which zone, and from where: it is the person's, not the range's.
        if (IsUnanswerable(from, to))
        {
            return new WorkingHoursResult(zone.Zone, [], zone.Source);
        }

        // ── Which days: the working calendar, scoped to the person's home unit / legal entity ──────────────
        var scope = ScopeOf(tenant?.Country, place);

        return await ComposeAsync(tenant, zone, userId, from, to, scope, dayKinds: null, ct);
    }

    /// <summary>
    /// BL-484 — many (person, range) questions with the inputs read ONCE: the tenant, the seats, the positions, the
    /// units, the companies' time settings. Every answer goes through the same <see cref="ComposeAsync"/> as the single question, with the scope the
    /// single question would have resolved for that person, so the two cannot answer differently. A (day, scope) the
    /// calendar already answered inside this call is not asked again.
    /// </summary>
    public async Task<IReadOnlyDictionary<WorkingHoursRequest, WorkingHoursResult>> GetWorkingWindowsForManyAsync(
        IReadOnlyCollection<WorkingHoursRequest> requests, CancellationToken ct = default)
    {
        var answers = new Dictionary<WorkingHoursRequest, WorkingHoursResult>();
        var wanted = requests.Distinct().ToList();
        if (wanted.Count == 0)
        {
            return answers;
        }

        var (tenant, tenantFailed) = await ReadTenantAsync(ct);
        var places = await ResolvePlacesAsync(wanted.Select(r => r.UserId).Distinct().ToList(), ct);
        var zones = await ResolveZonesAsync(tenant, tenantFailed, places, ct);
        var dayKinds = new Dictionary<(DateOnly Date, WorkingCalendarScope Scope), (string, string?, bool, bool)>();

        foreach (var request in wanted)
        {
            var zone = zones[request.UserId];
            answers[request] = IsUnanswerable(request.From, request.To)
                ? new WorkingHoursResult(zone.Zone, [], zone.Source)
                : await ComposeAsync(
                    tenant, zone, request.UserId, request.From, request.To,
                    ScopeOf(tenant?.Country, places[request.UserId]), dayKinds, ct);
        }

        return answers;
    }

    private static bool IsUnanswerable(DateOnly from, DateOnly to)
        => to < from || to.DayNumber - from.DayNumber + 1 > MaxDays;

    /// <summary>The days of one person's range, from inputs that were read by the caller — one person at a time or for
    /// many at once. <paramref name="dayKinds"/> remembers the calendar's answers across the people of one call.</summary>
    private async Task<WorkingHoursResult> ComposeAsync(
        Domain.Entities.Tenant? tenant, CompanyTimeZone zone, Guid userId, DateOnly from, DateOnly to,
        WorkingCalendarScope? scope,
        Dictionary<(DateOnly Date, WorkingCalendarScope Scope), (string, string?, bool, bool)>? dayKinds,
        CancellationToken ct)
    {
        // ── Which window: the first ring that answers, else the tenant default ──────────────────────────────
        var (schedule, source) = await ResolveScheduleAsync(userId, ct);
        schedule ??= tenant is null
            ? null
            : new WorkingHoursRingSchedule(tenant.DefaultWorkdayStart, tenant.DefaultWorkdayEnd);

        // ── How much: the tenant's daily target (MOD-0280-FU01 D13), never derived from the window ────────────
        var dailyTarget = tenant is null ? 0 : Math.Max(0, tenant.DefaultDailyTargetMinutes);

        var days = new List<WorkingDay>(to.DayNumber - from.DayNumber + 1);
        for (var date = from; date <= to; date = date.AddDays(1))
        {
            (string, string?, bool, bool) resolved;
            if (scope is null || dayKinds is null)
            {
                resolved = await ResolveDayKindAsync(date, scope, ct);
            }
            else if (!dayKinds.TryGetValue((date, scope), out resolved))
            {
                resolved = dayKinds[(date, scope)] = await ResolveDayKindAsync(date, scope, ct);
            }

            var (kind, holidayName, unresolved, halfDay) = resolved;
            var windows = kind == WorkingDayKinds.WorkingDay && schedule is not null
                ? WindowFor(date, schedule, zone.Zone)
                : [];
            var target = kind != WorkingDayKinds.WorkingDay ? 0 : halfDay ? dailyTarget / 2 : dailyTarget;
            days.Add(new WorkingDay(date, kind, holidayName, windows, source, unresolved, target, halfDay));
        }

        return new WorkingHoursResult(zone.Zone, days, zone.Source);
    }

    /// <summary>The tenant row, and whether reading it FAILED — a row that is simply absent is not a failure.</summary>
    private async Task<(Domain.Entities.Tenant? Tenant, bool Failed)> ReadTenantAsync(CancellationToken ct)
    {
        try
        {
            return (await _tenants.GetByIdAsync(_tenantContext.TenantId, ct), false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger?.LogError(ex, "Working hours: tenant {TenantId} could not be read; answering with UTC and no window.",
                _tenantContext.TenantId);
            return (null, true);
        }
    }

    private async Task<(WorkingHoursRingSchedule? Schedule, string Source)> ResolveScheduleAsync(
        Guid userId, CancellationToken ct)
    {
        foreach (var ring in _rings)
        {
            try
            {
                var answer = await ring.ResolveAsync(userId, ct);
                if (answer is not null)
                {
                    return (answer, ring.Source);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // A broken ring must not take the calendar down; the next ring (ultimately the tenant) answers.
                _logger?.LogError(ex, "Working hours ring {Source} failed for {UserId}; falling through.", ring.Source, userId);
            }
        }

        return (null, WorkingHoursSources.TenantDefault);
    }

    /// <summary>
    /// Where the person works: their PRIMARY seat's position, its unit, the unit's legal entity. No seat or a position
    /// that is gone → nowhere; a unit that is gone → the unit id with no legal entity; the org chart unreadable →
    /// <see cref="WorkingPlace.Unreadable"/>. <see cref="Guid.Empty"/> is nobody: nothing is read for it.
    /// </summary>
    private async Task<WorkingPlace> ResolvePlaceAsync(Guid userId, CancellationToken ct)
    {
        if (userId == Guid.Empty)
        {
            return default;
        }

        try
        {
            var seats = await _seats.ActiveForUserAsync(userId, ct);
            if (seats.Count == 0)
            {
                return default;
            }

            var position = await _positions.GetByIdAsync(seats[0].PositionId, ct);
            if (position is null)
            {
                return default;
            }

            var unit = await _organizationUnits.GetByIdAsync(position.OrganizationUnitId, ct);
            return new WorkingPlace(position.OrganizationUnitId, unit?.LegalEntityId, Unreadable: false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger?.LogError(ex, "Working hours: org scope for {UserId} could not be read; using the country only.", userId);
            return new WorkingPlace(null, null, Unreadable: true);
        }
    }

    /// <summary>
    /// <see cref="ResolvePlaceAsync"/> for many people: one read of the seats, one of their home positions, one of those
    /// positions' units. Person by person the rule is the single one, step for step — and a read that fails leaves
    /// unreadable exactly the people the single question would have read it for.
    /// </summary>
    private async Task<IReadOnlyDictionary<Guid, WorkingPlace>> ResolvePlacesAsync(
        IReadOnlyCollection<Guid> userIds, CancellationToken ct)
    {
        var places = userIds.ToDictionary(id => id, _ => default(WorkingPlace));
        var wanted = userIds.Where(id => id != Guid.Empty).ToHashSet();
        if (wanted.Count == 0)
        {
            return places;
        }

        // Who the NEXT read is for: everybody, then the people with a seat, then the people with a position.
        IReadOnlyCollection<Guid> asking = wanted;
        try
        {
            var homePositionByUser = (await _seats.ActiveAsync(ct))
                .Where(seat => wanted.Contains(seat.UserId))
                .GroupBy(seat => seat.UserId)
                // The same order ActiveForUserAsync gives one person: PRIMARY first, the rest as stored.
                .ToDictionary(seats => seats.Key, seats => seats.OrderBy(seat => seat.AssignmentType).First().PositionId);
            asking = homePositionByUser.Keys;

            var positions = (await _positions.GetByIdsAsync(homePositionByUser.Values.Distinct().ToList(), ct))
                .ToDictionary(position => position.Id);
            var positioned = homePositionByUser.Where(x => positions.ContainsKey(x.Value)).ToList();
            asking = positioned.Select(x => x.Key).ToList();

            var units = await ReadUnitsAsync(positions.Values.Select(position => position.OrganizationUnitId).Distinct().ToList(), ct);
            foreach (var (userId, positionId) in positioned)
            {
                var unitId = positions[positionId].OrganizationUnitId;
                units.TryGetValue(unitId, out var unit);
                places[userId] = new WorkingPlace(unitId, unit?.LegalEntityId, Unreadable: false);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger?.LogError(ex, "Working hours: org scope for {Count} people could not be read; using the country only.", asking.Count);
            foreach (var userId in asking)
            {
                places[userId] = new WorkingPlace(null, null, Unreadable: true);
            }
        }

        return places;
    }

    /// <summary>The working calendar's scope: none without a tenant country; else the country, narrowed to where the person
    /// works when that could be read.</summary>
    private static WorkingCalendarScope? ScopeOf(string? country, WorkingPlace place)
        => string.IsNullOrWhiteSpace(country)
            ? null
            : new WorkingCalendarScope(country, place.OrganizationUnitId, place.LegalEntityId);

    /// <summary>One person's zone: at most one extra read, the company's time setting.</summary>
    private async Task<CompanyTimeZone> ResolveZoneAsync(
        Domain.Entities.Tenant? tenant, bool tenantFailed, WorkingPlace place, CancellationToken ct)
    {
        var readFailed = tenantFailed || place.Unreadable;
        string? companyZoneId = null;
        if (!readFailed && place.LegalEntityId is { } legalEntityId)
        {
            try
            {
                companyZoneId = (await _companySettings.GetByLegalEntityIdAsync(legalEntityId, ct))?.TimeZoneId;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogSettingUnreadable(ex, legalEntityId);
                readFailed = true;
            }
        }

        return ZoneFor(tenant, place.LegalEntityId, companyZoneId, readFailed);
    }

    /// <summary><see cref="ResolveZoneAsync"/> for many people: ONE settings query for all their companies.</summary>
    private async Task<IReadOnlyDictionary<Guid, CompanyTimeZone>> ResolveZonesAsync(
        Domain.Entities.Tenant? tenant, bool tenantFailed, IReadOnlyDictionary<Guid, WorkingPlace> places, CancellationToken ct)
    {
        var companies = tenantFailed
            ? []
            : places.Values.Select(place => place.LegalEntityId).OfType<Guid>().Distinct().ToList();

        var written = new Dictionary<Guid, string?>();
        var settingsFailed = false;
        if (companies.Count > 0)
        {
            try
            {
                foreach (var setting in await _companySettings.ListByLegalEntityIdsAsync(companies, ct))
                {
                    written[setting.LegalEntityId] = setting.TimeZoneId;
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                foreach (var legalEntityId in companies)
                {
                    LogSettingUnreadable(ex, legalEntityId);
                }

                settingsFailed = true;
            }
        }

        var byCompany = companies.ToDictionary(
            id => id, id => ZoneFor(tenant, id, written.GetValueOrDefault(id), settingsFailed));
        var tenantZone = ZoneFor(tenant, legalEntityId: null, companyZoneId: null, tenantFailed);
        var unreadable = ZoneFor(tenant, legalEntityId: null, companyZoneId: null, readFailed: true);

        return places.ToDictionary(
            x => x.Key,
            x => x.Value.Unreadable ? unreadable
                : x.Value.LegalEntityId is { } id && byCompany.TryGetValue(id, out var zone) ? zone
                : tenantZone);
    }

    private CompanyTimeZone ZoneFor(Domain.Entities.Tenant? tenant, Guid? legalEntityId, string? companyZoneId, bool readFailed)
    {
        var zone = CompanyTimeZoneResolver.Resolve(
            companyZoneId, tenant?.Settings?.Timezone, tenant?.DefaultTimezone, readFailed);
        if (zone.Source == CompanyTimeZoneSource.Unreadable && !readFailed)
        {
            _logger?.LogError(
                "Working hours: legal entity {LegalEntityId} (tenant {TenantId}) holds a zone id this server does not know.",
                legalEntityId, _tenantContext.TenantId);
        }

        return zone;
    }

    private void LogSettingUnreadable(Exception ex, Guid legalEntityId)
        => _logger?.LogError(ex,
            "Working hours: the time setting of legal entity {LegalEntityId} (tenant {TenantId}) could not be read.",
            legalEntityId, _tenantContext.TenantId);

    private async Task<IReadOnlyDictionary<Guid, Domain.Entities.Organization.OrganizationUnit>> ReadUnitsAsync(
        IReadOnlyCollection<Guid> unitIds, CancellationToken ct)
    {
        if (unitIds.Count == 0)
        {
            return new Dictionary<Guid, Domain.Entities.Organization.OrganizationUnit>();
        }

        if (_unitGraph is not null)
        {
            return (await _unitGraph.GetByIdsAsync(unitIds, ct)).ToDictionary(unit => unit.Id);
        }

        var units = new Dictionary<Guid, Domain.Entities.Organization.OrganizationUnit>();
        foreach (var unitId in unitIds)
        {
            if (await _organizationUnits.GetByIdAsync(unitId, ct) is { } unit)
            {
                units[unitId] = unit;
            }
        }

        return units;
    }

    private async Task<(string Kind, string? HolidayName, bool Unresolved, bool HalfDay)> ResolveDayKindAsync(
        DateOnly date, WorkingCalendarScope? scope, CancellationToken ct)
    {
        if (scope is null)
        {
            return (WorkingDayKinds.WorkingDay, null, true, false);
        }

        var answer = await _calendar.IsWorkingDayAsync(date, scope, ct);
        if (answer.Resolution != WorkingCalendarResolution.Resolved || answer.IsWorkingDay is null)
        {
            return (WorkingDayKinds.WorkingDay, null, true, false);
        }

        if (answer.IsWorkingDay.Value)
        {
            // A half-day holiday is reported by the calendar as a WORKING day that still carries its holiday
            // (half_day_treated_as_working). The window and the holiday name stay exactly as before — the calendar
            // feed reads both — and only the target halves (D13).
            return (WorkingDayKinds.WorkingDay, null, false, answer.Holiday is { IsHalfDay: true });
        }

        return answer.Holiday is { } holiday
            ? (WorkingDayKinds.Holiday, holiday.DayName, false, false)
            : (WorkingDayKinds.Weekend, null, false, false);
    }

    private static IReadOnlyList<WorkingWindow> WindowFor(
        DateOnly date, WorkingHoursRingSchedule schedule, TimeZoneInfo timeZone)
    {
        if (schedule.End <= schedule.Start)
        {
            return [];
        }

        return [new WorkingWindow(ToUtc(date, schedule.Start, timeZone), ToUtc(date, schedule.End, timeZone))];
    }

    /// <summary>A local wall-clock moment as a UTC instant. A time skipped by a DST jump moves forward an hour.</summary>
    private static DateTimeOffset ToUtc(DateOnly date, TimeOnly time, TimeZoneInfo timeZone)
    {
        var local = date.ToDateTime(time, DateTimeKind.Unspecified);
        if (timeZone.IsInvalidTime(local))
        {
            local = local.AddHours(1);
        }

        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(local, timeZone), TimeSpan.Zero);
    }

    /// <summary>Where a person works, as far as it could be read.</summary>
    private readonly record struct WorkingPlace(Guid? OrganizationUnitId, Guid? LegalEntityId, bool Unreadable);
}
