using System.Text;
using Diten.ProcurementService.Domain.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.ProcurementService.Persistence.Repositories;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 — the Mongo side of a server-mode list, shared by the six Procurement lists. The repository
/// hands in its OWN tenant scope (TenantId + LegalEntityId + IsDeleted=false — never rebuilt here) and the list's criteria;
/// both counts and the rows come from that scope, so another tenant's or company's record is neither a row nor a count.
/// </summary>
internal static class ServerListMongo
{
    public static async Task<ServerListPage<T>> PageAsync<T>(
        IMongoCollection<T> collection,
        FilterDefinition<T> scope,
        FilterDefinition<T> criteria,
        SortDefinition<T> sort,
        ServerListWindow window,
        CancellationToken cancellationToken)
    {
        var total = await collection.CountDocumentsAsync(scope, cancellationToken: cancellationToken);
        var filter = Builders<T>.Filter.And(scope, criteria);
        var filteredTotal = await collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        // Export: more matches than the cap → the counts only; the controller refuses the file (413) without reading rows.
        if (window.RefuseAbove is { } cap && filteredTotal > cap)
            return new ServerListPage<T>([], total, filteredTotal);

        var find = collection.Find(filter).Sort(sort).Skip(window.Skip);
        if (window.Take is { } take)
            find = find.Limit(take);

        var items = await find.ToListAsync(cancellationToken);
        return new ServerListPage<T>(items, total, filteredTotal);
    }

    /// <summary>
    /// The order: the whitelisted field, then <c>_id</c> — equal sort values never make a row jump between pages.
    /// </summary>
    public static SortDefinition<T> Sort<T>(string elementName, bool descending)
    {
        var sort = Builders<T>.Sort;
        return sort.Combine(descending ? sort.Descending(elementName) : sort.Ascending(elementName), sort.Ascending("_id"));
    }

    /// <summary>
    /// The search: case-insensitive "contains" over the named string elements, as PLAIN TEXT — every character that is not
    /// a letter or a digit is escaped, so a typed <c>.*</c> or <c>(</c> is looked for, not run. Blank = no criterion.
    /// </summary>
    public static FilterDefinition<T> Search<T>(string? search, params string[] elementNames)
    {
        if (string.IsNullOrWhiteSpace(search) || elementNames.Length == 0)
            return Builders<T>.Filter.Empty;

        var pattern = new BsonRegularExpression(Escape(search.Trim()), "i");
        return Builders<T>.Filter.Or(elementNames.Select(name => Builders<T>.Filter.Regex(name, pattern)));
    }

    private static string Escape(string text)
    {
        var builder = new StringBuilder(text.Length * 2);
        foreach (var ch in text)
        {
            if (!char.IsLetterOrDigit(ch)) builder.Append('\\');
            builder.Append(ch);
        }

        return builder.ToString();
    }
}
