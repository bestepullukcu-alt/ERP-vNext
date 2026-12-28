using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Domain.Enums;
using MediatR;

namespace Diten.Platform.Application.Features.TimeEntry.Commands;

/// <summary>
/// MOD-0280-FU01 DL-11 (pack §5.6) — set or remove one legal entity's time zone. Its own command on purpose: the timer
/// switch command renews <c>ChangedAtUtc</c>, which the timer reads as "switched off at", and closes running timers.
/// </summary>
public sealed record SetLegalEntityTimeZoneCommand(Guid LegalEntityId, SetLegalEntityTimeZoneRequest Request, string CorrelationId)
    : IRequest<Response<LegalEntityTimeSettingDto>>, IAuditableCommand, IAuditMetadataProvider
{
    /// <summary>
    /// The audit metadata, held by the command so the handler can add what only the store knows. The audit behaviour
    /// takes this dictionary before the handler runs and merges it into the entry only AFTER.
    /// </summary>
    private readonly Dictionary<string, object?> _metadata = new();

    /// <summary>The zone the row held before this write (null = none) — set by the handler once it has read the row.</summary>
    public string? PreviousTimeZoneId
    {
        get => _metadata.TryGetValue("previousTimeZoneId", out var value) ? value as string : null;
        set => _metadata["previousTimeZoneId"] = value;
    }

    /// <summary>The person making the change — set by the handler from the server context, never from the request.</summary>
    public Guid? ChangedByUserId
    {
        get => _metadata.TryGetValue("changedByUserId", out var value) ? value as Guid? : null;
        set => _metadata["changedByUserId"] = value;
    }

    public AuditRequestMetadata GetAuditMetadata()
    {
        _metadata["legalEntityId"] = LegalEntityId;
        _metadata["timeZoneId"] = Request?.TimeZoneId;
        return new AuditRequestMetadata(
            TimeEntryModule.AuditCategoryValue, AuditOperation.Update, "LegalEntityTimeSetting",
            EntityId: LegalEntityId, SourceModule: TimeEntryModule.AuditSourceModule,
            CorrelationId: TimeEntryModule.Correlation(CorrelationId),
            Metadata: _metadata);
    }
}
