namespace Diten.ProcurementService.Domain.Repositories;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (the packs' DL-5; MOD-0141…MOD-0145 §16 AC-C3) — one page of a server-mode list.
/// <see cref="Total"/> = every live record of the caller's tenant + company; <see cref="FilteredTotal"/> = the same scope
/// after the filters and the search. Both are counted by the repository from its tenant-scoped filter
/// (frontend-datatable-template.md "Sunucu modu sözleşmesi").
/// </summary>
public sealed record ServerListPage<T>(IReadOnlyList<T> Items, long Total, long FilteredTotal);

/// <summary>
/// Which rows of the filtered, ordered set a server-mode read returns. A page: <c>Skip = start</c>, <c>Take = length</c>.
/// An export (BL-452): <c>Skip = 0</c>, no <c>Take</c>, and <see cref="RefuseAbove"/> = the export cap — when the filtered
/// count already exceeds it the repository returns the counts and NO row (the 413 is decided before 50 000 documents are
/// read for a file that will not be written).
/// </summary>
public sealed record ServerListWindow(int Skip, int? Take, long? RefuseAbove = null);

/// <summary>The order of a server-mode read: a whitelisted key (the list DTO's field name) and the direction.</summary>
public sealed record ServerListOrder(string Key, bool Descending);

/// <summary>
/// The list rules every Procurement server-mode list shares (frontend-datatable-template.md "Servis kuralları"):
/// <c>orderBy</c> only from the list's whitelist, <c>orderDir</c> asc|desc, <c>length</c> 1…500, <c>start</c> ≥ 0,
/// search = case-insensitive plain text (never a pattern). A broken rule is a 400 with <see cref="InvalidCode"/>.
/// </summary>
public static class ServerListRules
{
    /// <summary>The 400 code of a refused list request — the code the Procurement endpoints already answer for a bad input.</summary>
    public const string InvalidCode = "VALIDATION_FAILED";

    public const int MaxLength = 500;

    public static bool TryOrder(string? orderBy, string? orderDir, IReadOnlyCollection<string> whitelist, string defaultKey,
        out ServerListOrder order, out string? error)
    {
        order = new ServerListOrder(defaultKey, false);
        error = null;

        var descending = false;
        if (!string.IsNullOrWhiteSpace(orderDir))
        {
            switch (orderDir.Trim().ToLowerInvariant())
            {
                case "asc":
                    break;
                case "desc":
                    descending = true;
                    break;
                default:
                    error = "orderDir must be 'asc' or 'desc'.";
                    return false;
            }
        }

        if (string.IsNullOrWhiteSpace(orderBy))
        {
            order = new ServerListOrder(defaultKey, descending);
            return true;
        }

        var key = whitelist.FirstOrDefault(k => string.Equals(k, orderBy.Trim(), StringComparison.Ordinal));
        if (key is null)
        {
            error = $"orderBy may only name: {string.Join(", ", whitelist)}.";
            return false;
        }

        order = new ServerListOrder(key, descending);
        return true;
    }

    public static bool TryPage(int? start, int? length, out ServerListWindow window, out string? error)
    {
        window = new ServerListWindow(0, 25);
        error = null;
        var skip = start ?? 0;
        var take = length ?? 25;
        if (skip < 0)
        {
            error = "start must be 0 or more.";
            return false;
        }

        if (take < 1 || take > MaxLength)
        {
            error = $"length must be between 1 and {MaxLength}.";
            return false;
        }

        window = new ServerListWindow(skip, take);
        return true;
    }

    /// <summary>
    /// A repeated enum filter (<c>statuses=Draft&amp;statuses=Approved</c>): names (case-insensitive) or the numeric value of a
    /// declared member. Blank entries are ignored; an unknown value refuses the request (400) instead of silently matching
    /// nothing.
    /// </summary>
    public static bool TryEnums<TEnum>(IEnumerable<string?>? values, out IReadOnlyList<TEnum> parsed, out string? error)
        where TEnum : struct, Enum
    {
        var result = new List<TEnum>();
        foreach (var raw in values ?? [])
        {
            if (string.IsNullOrWhiteSpace(raw)) continue;
            // A comma would make Enum.TryParse OR two members into a third one ("Draft,Approved" → Approved): refused.
            if (raw.Contains(',') || !Enum.TryParse<TEnum>(raw.Trim(), ignoreCase: true, out var value) || !Enum.IsDefined(value))
            {
                parsed = [];
                error = $"'{raw}' is not a known {typeof(TEnum).Name} value.";
                return false;
            }

            if (!result.Contains(value)) result.Add(value);
        }

        parsed = result;
        error = null;
        return true;
    }
}
