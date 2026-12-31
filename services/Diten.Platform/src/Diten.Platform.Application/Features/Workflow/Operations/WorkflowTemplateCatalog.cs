using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.Platform.Application.Features.Workflow.Validators;

namespace Diten.Platform.Application.Features.Workflow.Operations;

/// <summary>
/// WP-PLT-WORKFLOW-TEMPLATES-01 — the versioned approval-definition catalog in the repository
/// (<c>Seed/workflow-templates/product-identity-templates.json</c>, copied next to the API host): the templates the
/// <c>--ensure-workflow-templates</c> command creates and publishes when a tenant does not have them. Read only; nothing here
/// writes.
/// </summary>
public sealed record WorkflowTemplateCatalog(int CatalogVersion, IReadOnlyList<WorkflowTemplateCatalogEntry> Templates)
{
    /// <summary>The catalog's path relative to the API host's directory.</summary>
    public const string RelativePath = "Seed/workflow-templates/product-identity-templates.json";

    /// <summary>The publish reason every version this command writes carries — the measurable trace of the command (Create /
    /// Publish are not audited commands).</summary>
    public string PublishReason => $"{PublishReasonPrefix}{CatalogVersion}";

    /// <summary>What every publish reason of this command starts with (any catalog version): how the command recognises its
    /// own versions.</summary>
    public const string PublishReasonPrefix = "WP-PLT-WORKFLOW-TEMPLATES-01 catalog v";

    /// <summary>The catalog version a publish reason of this command names (<c>"WP-PLT-WORKFLOW-TEMPLATES-01 catalog v3"</c> → 3);
    /// false for any other text.</summary>
    public static bool TryReadCatalogVersion(string? publishReason, out int catalogVersion)
    {
        catalogVersion = 0;
        return publishReason is not null
               && publishReason.StartsWith(PublishReasonPrefix, StringComparison.Ordinal)
               && int.TryParse(publishReason.AsSpan(PublishReasonPrefix.Length), System.Globalization.NumberStyles.None,
                   System.Globalization.CultureInfo.InvariantCulture, out catalogVersion);
    }

    public static WorkflowTemplateCatalog Load(string path)
    {
        using var stream = File.OpenRead(path);
        var root = JsonNode.Parse(stream) as JsonObject
                   ?? throw new InvalidDataException("The workflow template catalog is not a JSON object.");
        var version = root["catalogVersion"]?.GetValue<int>() ?? 0;
        if (version < 1)
        {
            throw new InvalidDataException("The workflow template catalog has no catalogVersion (an integer, 1 or more).");
        }

        var entries = new List<WorkflowTemplateCatalogEntry>();
        foreach (var item in root["templates"] as JsonArray ?? [])
        {
            if (item is not JsonObject template)
            {
                throw new InvalidDataException("A workflow template catalog entry is not a JSON object.");
            }

            var definition = template["definition"] as JsonObject
                             ?? throw new InvalidDataException("A workflow template catalog entry has no definition object.");
            var entry = new WorkflowTemplateCatalogEntry(
                Required(template, "templateCode"),
                Required(template, "name"),
                template["description"]?.GetValue<string>(),
                Required(template, "schemaVersion"),
                Required(template, "expressionVersion"),
                Canonical(definition),
                template["restrictedContent"]?.GetValue<bool>() ?? false,
                ReasonCodesOf(template));
            RequireRestrictedShape(entry);
            entries.Add(entry);
        }

        if (entries.Count == 0 || entries.Select(e => e.TemplateCode).Distinct(StringComparer.Ordinal).Count() != entries.Count)
        {
            throw new InvalidDataException("The workflow template catalog must list at least one template, each code once.");
        }

        return new WorkflowTemplateCatalog(version, entries);
    }

    /// <summary>
    /// The definition's canonical JSON: object keys in ordinal order at every depth, no insignificant whitespace. Two
    /// definitions are the same when their canonical forms are equal (key order and spacing do not matter). Null when the
    /// text is not JSON.
    /// </summary>
    public static string? CanonicalOrNull(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return Canonical(JsonNode.Parse(json));
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>MOD-0023-FU06 (DL-2) — the entry's fixed reason code list (<c>reasonCodes</c>, strings); absent = empty.</summary>
    private static IReadOnlyList<string> ReasonCodesOf(JsonObject template)
    {
        if (template["reasonCodes"] is null)
        {
            return [];
        }

        if (template["reasonCodes"] is not JsonArray array || array.Any(item => item is not JsonValue value || !value.TryGetValue<string>(out _)))
        {
            throw new InvalidDataException("A workflow template catalog entry's 'reasonCodes' is not a list of strings.");
        }

        return array.Select(item => item!.GetValue<string>()).ToList();
    }

    /// <summary>
    /// MOD-0023-FU06 (DL-2, AC-7) — a restricted entry carries a valid fixed reason code list and a definition a restricted
    /// approval may have (the same rules the publish applies); an entry that is not restricted carries no list. A violation
    /// names the entry's code and the places, never a value, and stops the load: nothing is written from a bad catalog.
    /// </summary>
    private static void RequireRestrictedShape(WorkflowTemplateCatalogEntry entry)
    {
        if (!entry.RestrictedContent)
        {
            if (entry.ReasonCodes.Count > 0)
            {
                throw new InvalidDataException($"The workflow template catalog entry '{entry.TemplateCode}' has reasonCodes but is not restricted.");
            }

            return;
        }

        var violations = RestrictedWorkflowDefinitionRules.ReasonCodeViolations(entry.ReasonCodes)
            .Concat(RestrictedWorkflowDefinitionRules.Violations(entry.DefinitionJson))
            .ToList();
        if (violations.Count > 0)
        {
            throw new InvalidDataException(
                $"The restricted workflow template catalog entry '{entry.TemplateCode}' is not valid: {string.Join(", ", violations)}.");
        }
    }

    private static string Canonical(JsonNode? node) => Sorted(node)?.ToJsonString() ?? "null";

    private static JsonNode? Sorted(JsonNode? node) => node switch
    {
        JsonObject obj => new JsonObject(obj
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => KeyValuePair.Create(pair.Key, Sorted(pair.Value)))),
        JsonArray array => new JsonArray(array.Select(Sorted).ToArray()),
        null => null,
        _ => JsonNode.Parse(node.ToJsonString())
    };

    private static string Required(JsonObject template, string property)
    {
        var value = template[property]?.GetValue<string>();
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidDataException($"A workflow template catalog entry has no '{property}'.");
        }

        return value.Trim();
    }
}

/// <param name="DefinitionJson">The definition in its canonical JSON form (what is published and what is compared).</param>
public sealed record WorkflowTemplateCatalogEntry(
    string TemplateCode,
    string Name,
    string? Description,
    string SchemaVersion,
    string ExpressionVersion,
    string DefinitionJson,
    bool RestrictedContent = false,
    IReadOnlyList<string>? ReasonCodesOrNull = null)
{
    /// <summary>MOD-0023-FU06 (DL-2) — the fixed reason code list of a restricted entry, in the catalog's order (empty when the
    /// entry is not restricted).</summary>
    public IReadOnlyList<string> ReasonCodes { get; } = ReasonCodesOrNull ?? [];

    /// <summary>The stored version carries exactly this entry's reason code list, in order (both empty when the entry is not
    /// restricted).</summary>
    public bool MatchesReasonCodes(IReadOnlyList<string>? stored) =>
        ReasonCodes.SequenceEqual(stored ?? [], StringComparer.Ordinal);

    /// <summary>The same definition: canonical JSON equal, schema and expression versions equal (name / description are not
    /// compared).</summary>
    public bool Matches(string? definitionJson, string? schemaVersion, string? expressionVersion) =>
        string.Equals(WorkflowTemplateCatalog.CanonicalOrNull(definitionJson), DefinitionJson, StringComparison.Ordinal)
        && string.Equals(schemaVersion?.Trim(), SchemaVersion, StringComparison.Ordinal)
        && string.Equals(expressionVersion?.Trim(), ExpressionVersion, StringComparison.Ordinal);
}
