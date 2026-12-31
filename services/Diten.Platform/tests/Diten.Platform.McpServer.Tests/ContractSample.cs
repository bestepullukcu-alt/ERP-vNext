using System.Text.Json.Nodes;

namespace Diten.Platform.McpServer.Tests;

/// <summary>One file of <c>tests/Shared/AgentWorkItems</c>: a request and Platform's answer to it.</summary>
internal sealed record ContractSample(
    string Name, string Method, string Path, IReadOnlyDictionary<string, string> Query, int Status, JsonNode Body)
{
    public static ContractSample Read(string name)
    {
        var file = System.IO.Path.Combine(AppContext.BaseDirectory, "AgentWorkItems", name + ".json");
        var json = JsonNode.Parse(File.ReadAllText(file))!;
        var request = json["request"]!;
        return new ContractSample(
            name,
            (string)request["method"]!,
            (string)request["path"]!,
            request["query"]!.AsObject().ToDictionary(pair => pair.Key, pair => (string)pair.Value!),
            (int)json["response"]!["status"]!,
            json["response"]!["body"]!);
    }

    /// <summary>The body with one change: how a test makes an answer that breaks the contract.</summary>
    public ContractSample With(Action<JsonNode> change)
    {
        var body = Body.DeepClone();
        change(body);
        return this with { Body = body };
    }
}
