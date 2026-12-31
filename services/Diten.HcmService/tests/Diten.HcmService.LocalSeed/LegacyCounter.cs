using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.LocalSeed;

/// <summary>
/// Runs the queries of <c>count-legacy.json</c> and prints how many records each one finds and in how many tenants. It does not
/// run the check of the service first: that one creates collections and indexes, and counting must change nothing.
/// </summary>
public static class LegacyCounter
{
    private const string FileName = "count-legacy.json";

    /// <summary>The steps that only read; <c>$out</c> and <c>$merge</c> write.</summary>
    private static readonly string[] ReadingSteps = ["$match", "$project", "$group"];

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static async Task RunAsync(LocalSeedTarget target, TextWriter output, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(output);

        var rows = await ReadAsync(cancellationToken);
        var database = new MongoClient(target.ConnectionString).GetDatabase(target.DatabaseName);
        foreach (var row in rows)
        {
            var steps = row.Pipeline.Select(step => BsonDocument.Parse(step!.ToJsonString())).ToArray();
            var cursor = await database.GetCollection<BsonDocument>(row.Collection)
                .AggregateAsync(PipelineDefinition<BsonDocument, BsonDocument>.Create(steps), cancellationToken: cancellationToken);
            var found = await cursor.FirstOrDefaultAsync(cancellationToken);
            await output.WriteLineAsync($"{row.Name}: total={Number(found, "total")} tenants={Number(found, "tenants")}");
        }
    }

    private static async Task<LegacyCountRow[]> ReadAsync(CancellationToken cancellationToken)
    {
        await using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, FileName));
        var rows = await JsonSerializer.DeserializeAsync<LegacyCountRow[]>(file, Options, cancellationToken) ?? [];
        if (rows.Any(row => row.Pipeline.Any(step => step!.AsObject().Any(part => !ReadingSteps.Contains(part.Key, StringComparer.Ordinal)))))
        {
            throw new LocalSeedRefusedException($"'{FileName}' holds a step that is not known to only read.");
        }

        return rows;
    }

    private static long Number(BsonDocument? found, string field) => found is null ? 0 : found[field].ToInt64();
}
