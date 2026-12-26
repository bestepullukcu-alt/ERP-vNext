using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.TimeEntry.Commands;
using Diten.Platform.Application.Features.TimeEntry.Services;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.TimeEntry;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.TimeEntry.Handlers.CommandHandlers;

/// <summary>
/// MOD-0280-FU01 DL-11 (pack §5.6) — one legal entity's time zone, on the same row and under the same version as its
/// timer switch. It writes the three time zone fields only: the switch, its time, its author and its reason stay as they
/// are, and no timer is closed. A row first created here has the timer OFF.
///
/// <para>As with the switch, the legal entity id is not looked up: legal entities are MDM's, and a row for an unknown one
/// is inert.</para>
/// </summary>
public sealed class SetLegalEntityTimeZoneHandler
    : IRequestHandler<SetLegalEntityTimeZoneCommand, Response<LegalEntityTimeSettingDto>>
{
    private readonly ILegalEntityTimeSettingRepository _settings;
    private readonly ICurrentUserContext _currentUser;
    private readonly ITenantContext _tenantContext;
    private readonly TimeProvider _clock;

    public SetLegalEntityTimeZoneHandler(
        ILegalEntityTimeSettingRepository settings,
        ICurrentUserContext currentUser,
        ITenantContext tenantContext,
        TimeProvider clock)
    {
        _settings = settings;
        _currentUser = currentUser;
        _tenantContext = tenantContext;
        _clock = clock;
    }

    public async Task<Response<LegalEntityTimeSettingDto>> Handle(SetLegalEntityTimeZoneCommand request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var actor = _currentUser.UserId;
        var now = _clock.GetUtcNow().UtcDateTime;
        request.ChangedByUserId = actor;
        var row = await _settings.GetByLegalEntityIdAsync(request.LegalEntityId, ct);
        request.PreviousTimeZoneId = row?.TimeZoneId;
        bool written;

        if (row is null)
        {
            // No row yet. Creating one is a write like any other: the caller must have read "no row" (version 0).
            row = new LegalEntityTimeSetting
            {
                TenantId = _tenantContext.TenantId,
                LegalEntityId = request.LegalEntityId,
                TimeZoneId = request.Request.TimeZoneId,
                TimeZoneChangedAtUtc = now,
                TimeZoneChangedByUserId = actor,
                CreatedBy = actor.ToString()
            };
            written = request.Request.ExpectedVersion == 0 && await _settings.TryCreateAsync(row, ct);
        }
        else
        {
            row.TimeZoneId = request.Request.TimeZoneId;
            row.TimeZoneChangedAtUtc = now;
            row.TimeZoneChangedByUserId = actor;
            row.UpdatedBy = actor.ToString();
            written = await _settings.UpdateAsync(row, request.Request.ExpectedVersion, ct);
        }

        return written
            ? Response<LegalEntityTimeSettingDto>.Success(WorkCategoryMapping.ToDto(row), correlationId: request.CorrelationId)
            : Response<LegalEntityTimeSettingDto>.Fail(
                "The company setting changed meanwhile; reload and retry.", 409,
                TimeEntryReasonCodes.TimerSwitchConcurrencyConflict, request.CorrelationId);
    }
}
