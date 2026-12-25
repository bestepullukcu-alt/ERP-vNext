using System.Text.RegularExpressions;

namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-2 (F-3, AC-35, AC-42) — the service catalog (<see cref="ICentralAuditEventCatalog"/>) is the only way a
/// name or a code reaches a record: a format alone would let a person's name through. Request-scoped; with no catalog
/// registered every set is empty (every event name refused, every service reason code recorded as <see cref="InvalidReason"/>).
/// Refusals never echo the refused value.
/// </summary>
public sealed partial class CentralAuditEventCatalogGuard
{
    /// <summary>The library's code for a reason outside the format or the catalog. Exempt from the catalog.</summary>
    public const string InvalidReason = "invalid-reason";

    /// <summary>The library's own codes: a fixed set, exempt from the service catalog.</summary>
    public static readonly IReadOnlySet<string> LibraryReasons = new HashSet<string>(StringComparer.Ordinal)
    {
        CentralAuditNotEnlistedException.Code,
        InvalidReason
    };

    private const int MaxEventNameLength = 120;

    /// <summary>Platform's <c>RequestType</c> limit (<c>AuditService</c>).</summary>
    private const int MaxReadRequestTypeLength = 240;

    private readonly HashSet<string> _eventNames = new(StringComparer.Ordinal);
    private readonly HashSet<string> _failureReasons = new(StringComparer.Ordinal);
    private readonly HashSet<string> _readRequestTypes = new(StringComparer.Ordinal);

    public CentralAuditEventCatalogGuard(IEnumerable<ICentralAuditEventCatalog> catalogs)
    {
        foreach (var catalog in catalogs)
        {
            _eventNames.UnionWith(catalog.EventNames ?? (IEnumerable<string>)[]);
            _failureReasons.UnionWith(catalog.FailureReasons ?? (IEnumerable<string>)[]);
            _readRequestTypes.UnionWith(catalog.ReadRequestTypes ?? (IEnumerable<string>)[]);
        }
    }

    /// <summary>
    /// The event name a write declaration carries: format and catalog, before the command runs. Throws
    /// <see cref="ArgumentException"/> naming the request type only.
    /// </summary>
    public string EnsureEventName(string? eventName, string requestType)
    {
        if (eventName is null
            || eventName.Length > MaxEventNameLength
            || !EventNameFormat().IsMatch(eventName)
            || !_eventNames.Contains(eventName))
        {
            throw new ArgumentException(
                $"CentralAuditEventNameRefused: the event name of {requestType} is not in the service's central-audit event catalog.");
        }

        return eventName;
    }

    /// <summary>
    /// DL-4 (AC-29, AC-42) — the request type of a single-entity read: not empty, within Platform's limit and in the service's
    /// <see cref="ICentralAuditEventCatalog.ReadRequestTypes"/>, checked before the read loads anything. Throws
    /// <see cref="ArgumentException"/> that names no value.
    /// </summary>
    public string EnsureReadRequestType(string? requestType)
    {
        if (string.IsNullOrWhiteSpace(requestType) || requestType.Length > MaxReadRequestTypeLength)
        {
            throw new ArgumentException("CentralAuditReadRequestTypeRefused: the read request type is empty or too long.");
        }

        if (!_readRequestTypes.Contains(requestType))
        {
            throw new ArgumentException(
                "CentralAuditReadRequestTypeRefused: the read request type is not in the service's central-audit catalog.");
        }

        return requestType;
    }

    /// <summary>
    /// The code that may be recorded for a reason: a library code as it is, a service code in format and in the catalog as
    /// it is, anything else <see cref="InvalidReason"/>. The raw value is never returned, never logged.
    /// </summary>
    public string RecordableReason(string? reasonCode)
    {
        if (reasonCode is null || !ReasonFormat().IsMatch(reasonCode))
        {
            return InvalidReason;
        }

        if (LibraryReasons.Contains(reasonCode))
        {
            return reasonCode;
        }

        return _failureReasons.Contains(reasonCode) ? reasonCode : InvalidReason;
    }

    [GeneratedRegex("^[a-z][a-z0-9-]*(\\.[a-z][a-z0-9-]*)+\\z", RegexOptions.CultureInvariant)]
    private static partial Regex EventNameFormat();

    [GeneratedRegex("^[A-Za-z0-9_.-]{1,64}\\z", RegexOptions.CultureInvariant)]
    private static partial Regex ReasonFormat();
}
