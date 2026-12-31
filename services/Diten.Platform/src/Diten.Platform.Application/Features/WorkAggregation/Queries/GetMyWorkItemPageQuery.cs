using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.WorkAggregation.Queries;

/// <summary>
/// MOD-0024-FU01 §3.2 — one page of the caller's own work items, filtered.
///
/// <para>The filters travel as the caller SENT them and are read once, by <see cref="WorkItemPageFilter"/>: bound as
/// typed values, a malformed one would be answered by the framework's own 400, which carries no reason code. As with
/// <see cref="GetMyWorkItemsQuery"/>, the caller is not named here — the handler resolves them server-side.</para>
/// </summary>
public sealed record GetMyWorkItemPageQuery(
    bool IsPlatformActor,
    IReadOnlySet<string> GrantedPermissions,
    string CorrelationId,
    WorkItemScope Scope = WorkItemScope.Self,
    string? Tab = null,
    string? Status = null,
    string? Segment = null,
    string? SlaRiskOnly = null,
    string? DueBefore = null,
    string? PageSize = null,
    string? Cursor = null)
    : IRequest<Response<WorkItemPageDto>>;

/// <summary>
/// The page query, read (§12). One reading for the validator, the cursor and the handler, so what was validated is what
/// is applied. A value nobody sent is null and filters nothing.
/// </summary>
public sealed partial record WorkItemPageFilter(
    WorkItemScope Scope,
    string? Tab,
    string? Status,
    string? Segment,
    bool SlaRiskOnly,
    DateTimeOffset? DueBefore,
    int PageSize)
{
    public const int MaxPageSize = 25;

    public static bool TryRead(GetMyWorkItemPageQuery query, [NotNullWhen(true)] out WorkItemPageFilter? filter)
    {
        filter = TryReadCode(query.Tab, WorkItemContract.Tabs, out var tab)
                 & TryReadCode(query.Status, WorkItemContract.NormalizedStatuses, out var status)
                 & TryReadCode(query.Segment, WorkItemContract.Segments, out var segment)
                 & TryReadFlag(query.SlaRiskOnly, out var slaRiskOnly)
                 & TryReadInstant(query.DueBefore, out var dueBefore)
                 & TryReadPageSize(query.PageSize, out var pageSize)
                 && (segment is null || tab == WorkItemContract.TabMine)
            ? new WorkItemPageFilter(query.Scope, tab, status, segment, slaRiskOnly, dueBefore, pageSize)
            : null;

        return filter is not null;
    }

    /// <summary>Whether the item answers every filter that was sent.</summary>
    public bool Admits(WorkItemProjectionDto item)
        => (Tab is null || item.Tab == Tab)
           && (Status is null || item.NormalizedStatus == Status)
           && (Segment is null || item.Segment == Segment)
           && (!SlaRiskOnly || item.SlaState is WorkItemContract.SlaOverdue or WorkItemContract.SlaDueSoon)
           // An item with no due date compares false: it is not due before anything.
           && (DueBefore is null || item.DueAt < DueBefore);

    /// <summary>One code of a closed vocabulary, in any letter case; read back in the contract's own spelling.</summary>
    internal static bool TryReadCode(string? raw, IReadOnlyList<string> vocabulary, out string? code)
    {
        code = raw is null
            ? null
            : vocabulary.FirstOrDefault(known => string.Equals(known, raw, StringComparison.OrdinalIgnoreCase));
        return raw is null || code is not null;
    }

    internal static bool TryReadFlag(string? raw, out bool flag)
    {
        flag = false;
        return raw is null || bool.TryParse(raw, out flag);
    }

    /// <summary>An ISO 8601 instant that states its offset. Without one it would mean a different moment per server.</summary>
    internal static bool TryReadInstant(string? raw, out DateTimeOffset? instant)
    {
        instant = raw is not null
                  && IsoInstant().IsMatch(raw)
                  && DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? parsed
            : null;
        return raw is null || instant is not null;
    }

    internal static bool TryReadPageSize(string? raw, out int pageSize)
    {
        pageSize = MaxPageSize;
        return raw is null
               || (int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out pageSize)
                   && pageSize is >= 1 and <= MaxPageSize);
    }

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}(:\d{2}(\.\d{1,7})?)?(Z|[+-]\d{2}:\d{2})\z", RegexOptions.CultureInvariant)]
    private static partial Regex IsoInstant();
}
