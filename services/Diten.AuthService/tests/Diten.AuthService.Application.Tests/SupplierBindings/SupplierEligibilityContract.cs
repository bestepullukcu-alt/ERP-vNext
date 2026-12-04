using System.Globalization;
using System.Text.Json.Nodes;
using YamlDotNet.RepresentationModel;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 — the frozen supplier contract (<c>docs/analysis/contracts/supplier.openapi.yaml</c>), READ FROM THE
/// FILE at test time. The contract twin serves these bodies; no test keeps a hand copy of a contract body. A test
/// that needs a variation (another onboarding status, a missing member) starts from the file's example and changes
/// exactly that member.
/// </summary>
internal static class SupplierEligibilityContract
{
    public const string RelativePath = "docs/analysis/contracts/supplier.openapi.yaml";
    private const string EligibilityPath = "/{supplierId}/eligibility";
    private const string Json = "application/json";

    private static readonly Lazy<YamlMappingNode> Root = new(Load);

    public static string FilePath { get; } = Locate();

    public static string Version => Scalar(Map(Root.Value, "info"), "version");

    public static string ProducerStatus => Scalar(Map(Root.Value, "info"), "x-producer-status");

    /// <summary><c>servers[0].url</c> + the eligibility path, as the Gateway serves it.</summary>
    public static string EligibilityRouteTemplate
    {
        get
        {
            var servers = (YamlSequenceNode)Root.Value.Children[new YamlScalarNode("servers")];
            return Scalar((YamlMappingNode)servers.Children[0], "url") + EligibilityPath;
        }
    }

    /// <summary>The 200 example of <c>getSupplierEligibility</c> (a fresh copy every call).</summary>
    public static JsonObject EligibilityExample() =>
        (JsonObject)ToJson(Map(Map(Map(Map(EligibilityResponses(), "200"), "content"), Json), "example"))!;

    /// <summary>The <c>required</c> list of the <c>SupplierEligibility</c> schema.</summary>
    public static IReadOnlyList<string> EligibilityRequiredMembers =>
        ((YamlSequenceNode)Map(Map(Map(Root.Value, "components"), "schemas"), "SupplierEligibility")
            .Children[new YamlScalarNode("required")])
        .Children.Select(node => ((YamlScalarNode)node).Value!).ToArray();

    public static JsonObject UnknownSupplier() => NamedExample("UnknownSupplierOrLegalEntity", "unknownSupplier");

    public static JsonObject UnknownLegalEntity() => NamedExample("UnknownSupplierOrLegalEntity", "unknownLegalEntity");

    public static JsonObject LegalEntityLookupForbidden() => SingleExample("LegalEntityLookupForbidden");

    public static JsonObject DependencyUnavailable() => SingleExample("DependencyUnavailable");

    /// <summary>The response names the eligibility operation declares, by status code (e.g. "404" → UnknownSupplierOrLegalEntity).</summary>
    public static IReadOnlyDictionary<string, string> DeclaredResponseReferences =>
        EligibilityResponses().Children
            .Where(pair => pair.Value is YamlMappingNode mapping && mapping.Children.ContainsKey(new YamlScalarNode("$ref")))
            .ToDictionary(
                pair => ((YamlScalarNode)pair.Key).Value!,
                pair => Scalar((YamlMappingNode)pair.Value, "$ref").Split('/')[^1]);

    /// <summary>
    /// The surface the reader depends on, as one canonical text: the eligibility operation (path, parameters, every
    /// response), the <c>SupplierEligibility</c> and <c>Error</c> schemas, and the three error responses it references.
    /// Formatting (flow / block style, comments, line endings) does not count; a changed member, value or order does.
    /// </summary>
    public static string EligibilitySurface()
    {
        var schemas = Map(Map(Root.Value, "components"), "schemas");
        var text = new System.Text.StringBuilder();
        text.Append("path=").Append(Canonical(Map(Map(Root.Value, "paths"), EligibilityPath))).Append('\n');
        text.Append("SupplierEligibility=").Append(Canonical(Map(schemas, "SupplierEligibility"))).Append('\n');
        text.Append("Error=").Append(Canonical(Map(schemas, "Error"))).Append('\n');
        foreach (var response in new[] { "LegalEntityLookupForbidden", "UnknownSupplierOrLegalEntity", "DependencyUnavailable" })
        {
            text.Append(response).Append('=').Append(Canonical(ResponseNode(response))).Append('\n');
        }

        return text.ToString();
    }

    private static string Canonical(YamlNode node) => node switch
    {
        YamlMappingNode mapping => "{" + string.Join(",", mapping.Children.Select(pair => Canonical(pair.Key) + ":" + Canonical(pair.Value))) + "}",
        YamlSequenceNode sequence => "[" + string.Join(",", sequence.Children.Select(Canonical)) + "]",
        YamlScalarNode scalar => System.Text.Json.JsonSerializer.Serialize(scalar.Value ?? string.Empty),
        _ => throw new InvalidOperationException("Unsupported YAML node in the supplier contract.")
    };

    private static YamlMappingNode EligibilityResponses() =>
        Map(Map(Map(Map(Root.Value, "paths"), EligibilityPath), "get"), "responses");

    private static JsonObject SingleExample(string response) =>
        (JsonObject)ToJson(Map(Map(Map(ResponseNode(response), "content"), Json), "example"))!;

    private static JsonObject NamedExample(string response, string example) =>
        (JsonObject)ToJson(Map(Map(Map(Map(Map(ResponseNode(response), "content"), Json), "examples"), example), "value"))!;

    private static YamlMappingNode ResponseNode(string name) => Map(Map(Map(Root.Value, "components"), "responses"), name);

    private static YamlMappingNode Map(YamlMappingNode parent, string key) =>
        parent.Children.TryGetValue(new YamlScalarNode(key), out var node) && node is YamlMappingNode mapping
            ? mapping
            : throw new InvalidOperationException($"The supplier contract has no mapping '{key}'.");

    private static string Scalar(YamlMappingNode parent, string key) =>
        parent.Children.TryGetValue(new YamlScalarNode(key), out var node) && node is YamlScalarNode { Value: { } value }
            ? value
            : throw new InvalidOperationException($"The supplier contract has no scalar '{key}'.");

    // YAML → JSON with the core-schema reading of PLAIN scalars (true / false / null / numbers); a quoted scalar is a string.
    private static JsonNode? ToJson(YamlNode node)
    {
        switch (node)
        {
            case YamlMappingNode mapping:
                var result = new JsonObject();
                foreach (var (key, value) in mapping.Children)
                {
                    result[((YamlScalarNode)key).Value!] = ToJson(value);
                }

                return result;

            case YamlSequenceNode sequence:
                var array = new JsonArray();
                foreach (var item in sequence.Children)
                {
                    array.Add(ToJson(item));
                }

                return array;

            case YamlScalarNode scalar:
                var text = scalar.Value ?? string.Empty;
                if (scalar.Style != YamlDotNet.Core.ScalarStyle.Plain) return JsonValue.Create(text);
                if (text is "null" or "~" or "") return null;
                if (text == "true") return JsonValue.Create(true);
                if (text == "false") return JsonValue.Create(false);
                if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var whole)) return JsonValue.Create(whole);
                return JsonValue.Create(text);

            default:
                throw new InvalidOperationException("Unsupported YAML node in the supplier contract.");
        }
    }

    private static YamlMappingNode Load()
    {
        using var reader = new StreamReader(FilePath);
        var stream = new YamlStream();
        stream.Load(reader);
        return (YamlMappingNode)stream.Documents[0].RootNode;
    }

    private static string Locate()
    {
        for (var probe = new DirectoryInfo(AppContext.BaseDirectory); probe is not null; probe = probe.Parent)
        {
            var candidate = Path.Combine(probe.FullName, RelativePath.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(candidate)) return candidate;
        }

        throw new FileNotFoundException($"{RelativePath} was not found above the test assembly.");
    }
}
